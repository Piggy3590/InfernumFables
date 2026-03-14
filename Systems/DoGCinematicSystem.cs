using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using CalamityFables.Core;
using CalamityFables.Helpers;
using CalamityMod.Skies;
using InfernumFables.Core;

namespace InfernumFables.Systems
{
    public sealed class DoGCinematicSystem : ModSystem
    {
        public enum CutsceneState
        {
            Inactive,
            WaitingForSpawn,
            PanToSpawn,
            PrePortalDelay,
            OpenPortal,
            BurstOutFast,
            ReleaseFight
        }
        
        public static int OwnerPlayer = -1;
        public static bool WormProjectileArrived;

        public static CutsceneState State = CutsceneState.Inactive;
        public static bool Active => State != CutsceneState.Inactive;

        public static int DoGWhoAmI = -1;
        
        public static int RiftProjectileWhoAmI = -1;
        public static bool RiftHasBeenSpawned;
        
        public static int FinalPortalVisualProjectileWhoAmI = -1;
        public static bool FinalPortalVisualSpawned;
        
        public static int WormProjectileWhoAmI = -1;
        public static bool WaitingForProjectileArrival;
        
        public static Vector2 SpawnFocusPosition;
        public static Vector2 PortalCenter;
        public static Vector2 RiftTargetPosition;
        public static Vector2 EmergenceDirection = Vector2.UnitX;
        
        public static bool AwaitingTeleport;
        public static bool IntroCardPlayed;

        // Timers
        public static int Timer;
        public static int PendingSpawnTimer;

        // Emergence control
        public static int ReleasedSegmentCount;
        public static int ReleaseSegmentCooldown;
        
        public static int GodslayerVisualTime;

        public const int WaitingForSpawnTime = 240;
        public const int PanToSpawnTime = 1;
        public const int PrePortalDelayTime = 1;
        public const int PostTeleportCinematicTime = 120;
        public const int CameraReleaseTime = 24;

        public const int GodslayerVisualDuration = 30;

        public const int BurstPeakTime = 8;
        public const int BurstSlowdownEndTime = 30;
        public const int BurstPauseEndTime = 42;
        public const int BurstRecoverEndTime = 95;

        public static int SequenceTimeoutTimer;
        public const int SequenceTimeoutLimit = 60 * 12;
        
        public static void SwitchState(CutsceneState next)
        {
            State = next;
            Timer = 0;
        }
        
        public static bool ShouldSkipCutscene()
        {
            var cfg = ModContent.GetInstance<InfernumFablesConfig>();
            
            return InfernumFablesWorld.DoGTries >= cfg.DoG.SkipAfterTries;
        }

        public static void BeginPending(Vector2 spawnPos, int ownerPlayer)
        {
            if (ShouldSkipCutscene())
            {
                var cfg = ModContent.GetInstance<InfernumFablesConfig>();

                switch (cfg.DoG.SkipMode)
                {
                    case CutsceneSkipMode.Short:
                        State = CutsceneState.OpenPortal;
                        Timer = 179;
                        break;

                    case CutsceneSkipMode.Skip:
                        Reset();
                        return;
                }
            }
            
            SpawnFocusPosition = spawnPos;
            WormProjectileArrived = false;
            
            CameraManager.HideUI();
            
            SpawnFocusPosition = spawnPos;
            PortalCenter = spawnPos;
            RiftTargetPosition = spawnPos;

            DoGWhoAmI = -1;

            RiftProjectileWhoAmI = -1;
            RiftHasBeenSpawned = false;

            FinalPortalVisualProjectileWhoAmI = -1;
            FinalPortalVisualSpawned = false;

            WormProjectileWhoAmI = -1;
            WaitingForProjectileArrival = true;

            AwaitingTeleport = true;
            IntroCardPlayed = false;

            ReleasedSegmentCount = 0;
            ReleaseSegmentCooldown = 0;
            GodslayerVisualTime = 0;

            PendingSpawnTimer = WaitingForSpawnTime;

            Timer = 0;
            State = CutsceneState.WaitingForSpawn;
            SequenceTimeoutTimer = 0;

            Player player = Main.LocalPlayer;
            Vector2 toPlayer = player.Center - PortalCenter;
            EmergenceDirection = toPlayer.LengthSquared() < 0.001f
                ? Vector2.UnitX
                : Vector2.Normalize(toPlayer);
        }

        public static void BeginSpawned(int dogID)
        {
            DoGWhoAmI = dogID;
            PortalCenter = SpawnFocusPosition;
            RiftTargetPosition = SpawnFocusPosition;

            Timer = 0;
            
            if (!WaitingForProjectileArrival)
                State = CutsceneState.PanToSpawn;
        }

        public static void NotifyWormProjectileSpawned(int whoAmI)
        {
            WormProjectileWhoAmI = whoAmI;
        }

        public static void NotifyWormProjectileArrived()
        {
            WaitingForProjectileArrival = false;

            if (DoGWhoAmI >= 0 && DoGWhoAmI < Main.maxNPCs && Main.npc[DoGWhoAmI].active)
            {
                State = CutsceneState.PanToSpawn;
                Timer = 0;
            }
        }

        public static void Reset()
        {
            OwnerPlayer = -1;
            WormProjectileArrived = false;
            
            CameraManager.UnHideUI();
            State = CutsceneState.Inactive;

            DoGWhoAmI = -1;

            KillRift();
            KillFinalPortalVisual();

            RiftProjectileWhoAmI = -1;
            RiftHasBeenSpawned = false;

            FinalPortalVisualProjectileWhoAmI = -1;
            FinalPortalVisualSpawned = false;

            WormProjectileWhoAmI = -1;
            WaitingForProjectileArrival = false;

            AwaitingTeleport = false;
            IntroCardPlayed = false;

            SpawnFocusPosition = Vector2.Zero;
            PortalCenter = Vector2.Zero;
            RiftTargetPosition = Vector2.Zero;
            EmergenceDirection = Vector2.UnitX;

            ReleasedSegmentCount = 0;
            ReleaseSegmentCooldown = 0;
            GodslayerVisualTime = 0;

            Timer = 0;
            PendingSpawnTimer = 0;
            SequenceTimeoutTimer = 0;
        }

        public static bool HasTimedOut()
        {
            return Active && SequenceTimeoutTimer >= SequenceTimeoutLimit;
        }
        
        public static bool IsDoGMissing()
        {
            if (DoGWhoAmI < 0 || DoGWhoAmI >= Main.maxNPCs)
                return true;

            NPC npc = Main.npc[DoGWhoAmI];
            return !npc.active || npc.life <= 0;
        }
        
        public static bool IsWormProjectileMissing()
        {
            if (WormProjectileWhoAmI < 0 || WormProjectileWhoAmI >= Main.maxProjectiles)
                return true;

            return !Main.projectile[WormProjectileWhoAmI].active;
        }
        
        public override void PostUpdateEverything()
        {
            if (!Active)
                return;
            
            /*
            if (State != CutsceneState.Inactive && IsDoGMissing() && !WaitingForProjectileArrival)
            {
                Main.NewText("Devourer of Gods is missing. It is highly likely to be a bug.", 255, 0, 0);
                Reset();
                return;
            }
            
            if (State == CutsceneState.WaitingForSpawn && WaitingForProjectileArrival && IsWormProjectileMissing())
            {
                Main.NewText("Cosmic Worm projectile is missing. It is highly likely to be a bug.", 255, 0, 0);
                Reset();
                return;
            }
            */

            KeepRiftCentered();
            KeepFinalPortalCentered();
            UpdatePresentationCamera();
            
            Timer++;
            SequenceTimeoutTimer++;

            //Main.NewText($"State: {State.ToString()}, Timer: {Timer}");
            switch (State)
            {
                case CutsceneState.WaitingForSpawn:
                    PendingSpawnTimer--;
                    if (PendingSpawnTimer <= 0)
                    {
                        Reset();
                        CameraManager.HideUI();
                    }
                    break;

                case CutsceneState.PanToSpawn:
                    if (Timer >= PanToSpawnTime)
                        SwitchState(CutsceneState.PrePortalDelay);
                    break;

                case CutsceneState.PrePortalDelay:
                    if (Timer >= PrePortalDelayTime)
                        SwitchState(CutsceneState.OpenPortal);
                    break;

                case CutsceneState.OpenPortal:
                    CameraManager.HideUI();
                    break;

                case CutsceneState.BurstOutFast:
                    if (Timer >= PostTeleportCinematicTime)
                    {
                        SwitchState(CutsceneState.ReleaseFight);
                        InfernumFablesWorld.DoGTries++;
                    }
                    break;

                case CutsceneState.ReleaseFight:
                    if (Timer >= CameraReleaseTime)
                        Reset();
                    break;
            }
        }

        public static void UpdatePresentationCamera()
        {
            if (State == CutsceneState.Inactive)
                return;

            Vector2 anchor = PortalCenter;
            Vector2 focus = PortalCenter;

            bool hasDog = DoGWhoAmI >= 0 && DoGWhoAmI < Main.maxNPCs && Main.npc[DoGWhoAmI].active;
            NPC dog = hasDog ? Main.npc[DoGWhoAmI] : null;
            Player player = Main.LocalPlayer;

            bool hasWormProjectile = WormProjectileWhoAmI >= 0 &&
                                     WormProjectileWhoAmI < Main.maxProjectiles &&
                                     Main.projectile[WormProjectileWhoAmI].active;

            switch (State)
            {
                case CutsceneState.WaitingForSpawn:
                    if (WaitingForProjectileArrival && hasWormProjectile)
                    {
                        Projectile wormProj = Main.projectile[WormProjectileWhoAmI];
                        anchor = wormProj.Center;
                        focus = wormProj.Center;
                    }
                    else
                    {
                        anchor = PortalCenter;
                        focus = PortalCenter;
                    }
                    break;

                case CutsceneState.PanToSpawn:
                case CutsceneState.PrePortalDelay:
                case CutsceneState.OpenPortal:
                    anchor = PortalCenter;
                    focus = PortalCenter;
                    break;

                case CutsceneState.BurstOutFast:
                    if (hasDog)
                    {
                        anchor = dog.Center;
                        focus = dog.Center;
                    }
                    break;

                case CutsceneState.ReleaseFight:
                    if (hasDog)
                    {
                        float t = Utils.GetLerpValue(0f, CameraReleaseTime, Timer, true);
                        anchor = Vector2.Lerp(dog.Center, player.Center, t);
                        focus = Vector2.Lerp(dog.Center, player.Center, t);
                    }
                    else
                    {
                        anchor = player.Center;
                        focus = player.Center;
                    }
                    break;
            }

            float speed = State switch
            {
                CutsceneState.WaitingForSpawn => 1.75f,
                CutsceneState.PanToSpawn => 1.45f,
                CutsceneState.PrePortalDelay => 1.20f,
                CutsceneState.OpenPortal => 1.10f,
                CutsceneState.BurstOutFast => 1.55f,
                CutsceneState.ReleaseFight => 0.85f,
                _ => 1f
            };

            bool applied = CameraManager.PanMagnet.SetMagnetPositionAndImmunityForEveryone(
                anchor,
                focus,
                30000,
                speed,
                FablesUtils.PolyInOutEasing,
                4f
            );

            if (applied)
            {
                float panAdd = State switch
                {
                    CutsceneState.WaitingForSpawn => 0.07f,
                    CutsceneState.PanToSpawn => 0.04f,
                    CutsceneState.PrePortalDelay => 0.025f,
                    CutsceneState.OpenPortal => 0.02f,
                    CutsceneState.BurstOutFast => 0.06f,
                    CutsceneState.ReleaseFight => -0.045f,
                    _ => 0.02f
                };

                CameraManager.PanMagnet.PanProgress = MathHelper.Clamp(
                    CameraManager.PanMagnet.PanProgress + panAdd,
                    0f,
                    1f);
            }

            if (State == CutsceneState.OpenPortal)
                CameraManager.Shake = System.Math.Max(CameraManager.Shake, 8f);

            if (State == CutsceneState.BurstOutFast)
                CameraManager.Shake = System.Math.Max(CameraManager.Shake, 18f);
        }

        public static void KeepRiftCentered()
        {
            if (RiftProjectileWhoAmI < 0 || RiftProjectileWhoAmI >= Main.maxProjectiles)
                return;

            Projectile proj = Main.projectile[RiftProjectileWhoAmI];
            if (proj.active)
                proj.Center = PortalCenter;
        }

        public static void KeepFinalPortalCentered()
        {
            if (FinalPortalVisualProjectileWhoAmI < 0 || FinalPortalVisualProjectileWhoAmI >= Main.maxProjectiles)
                return;

            Projectile proj = Main.projectile[FinalPortalVisualProjectileWhoAmI];
            if (proj.active)
                proj.Center = PortalCenter;
        }

        public static void KillRift()
        {
            if (RiftProjectileWhoAmI < 0 || RiftProjectileWhoAmI >= Main.maxProjectiles)
                return;

            Projectile proj = Main.projectile[RiftProjectileWhoAmI];
            if (proj.active)
                proj.Kill();
        }

        public static void KillFinalPortalVisual()
        {
            if (FinalPortalVisualProjectileWhoAmI < 0 || FinalPortalVisualProjectileWhoAmI >= Main.maxProjectiles)
                return;

            Projectile proj = Main.projectile[FinalPortalVisualProjectileWhoAmI];
            if (proj.active)
                proj.Kill();
        }
    }
}