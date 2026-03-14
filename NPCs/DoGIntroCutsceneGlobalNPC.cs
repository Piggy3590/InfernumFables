using CalamityFables.Core;
using CalamityFables.Helpers;
using CalamityMod.NPCs.DevourerofGods;
using CalamityMod.Particles;
using CalamityMod.Projectiles.Boss;
using InfernumFables.Core;
using InfernumFables.Projectiles;
using InfernumFables.Systems;
using InfernumMode;
using InfernumMode.Content.BehaviorOverrides.BossAIs.DoG;
using InfernumMode.Core.GlobalInstances;
using InfernumMode.Core.GlobalInstances.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Particle = CalamityMod.Particles.Particle;

namespace InfernumFables.NPCs
{
    public sealed class DoGCinematicGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private bool cutsceneStarted;

        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return entity.type == ModContent.NPCType<DevourerofGodsHead>() ||
                   entity.type == ModContent.NPCType<DevourerofGodsBody>() ||
                   entity.type == ModContent.NPCType<DevourerofGodsTail>();
        }

        public override void PostAI(NPC npc)
        {
            if (DoGCinematicSystem.HasTimedOut())
            {
                ForceEnd();
                return;
            }
            
            if (!npc.active || npc.life <= 0)
            {
                ForceEnd();
                return;
            }

            bool isHead = npc.type == ModContent.NPCType<DevourerofGodsHead>();
            bool isBody = npc.type == ModContent.NPCType<DevourerofGodsBody>();
            bool isTail = npc.type == ModContent.NPCType<DevourerofGodsTail>();

            if (!isHead && !isBody && !isTail)
                return;

            bool inPhase2 = false;
            if (WorldSaveSystem.InfernumModeEnabled)
            {
                try
                {
                    inPhase2 = DoGPhase2HeadBehaviorOverride.InPhase2;
                }
                catch
                {
                    inPhase2 = false;
                }
            }
            else if (npc.ModNPC is DevourerofGodsHead head)
            {
                inPhase2 = head.Phase2Started;
            }

            if (inPhase2)
            {
                ForceEnd();
                return;
            }

            if (DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.WaitingForSpawn ||
                DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.PanToSpawn ||
                DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.PrePortalDelay ||
                DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.OpenPortal)
            {
                FreezeSegmentIndividuallyAtPortal(npc);
            }

            if (!isHead)
                return;

            ref float universalFightTimer = ref npc.Infernum().ExtraAI[DoGPhase1HeadBehaviorOverride.UniversalFightTimerIndex];
            ref float hasTeleportedAboveTarget = ref npc.Infernum().ExtraAI[DoGPhase1HeadBehaviorOverride.HasTeleportedAboveTargetFlagIndex];
            ref float initialUncoilTimer = ref npc.Infernum().ExtraAI[DoGPhase1HeadBehaviorOverride.InitialUncoilTimerIndex];
            ref float segmentFadeType = ref npc.Infernum().ExtraAI[DoGPhase1HeadBehaviorOverride.BodySegmentFadeTypeIndex];

            if (Main.netMode != NetmodeID.MultiplayerClient)
                npc.TargetClosestIfTargetIsInvalid();
            
            Player target = Main.player[npc.target];
            if (!target.active || target.dead)
            {
                ForceEnd();
                return;
            }

            if (!cutsceneStarted && DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.WaitingForSpawn)
            {
                cutsceneStarted = true;
                DoGCinematicSystem.BeginSpawned(npc.whoAmI);

                if (Main.netMode != NetmodeID.MultiplayerClient)
                    npc.Center = DoGCinematicSystem.SpawnFocusPosition;
                npc.netUpdate = true;
            }

            if (!cutsceneStarted &&
                universalFightTimer <= 3f &&
                DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.Inactive)
            {
                return;
            }

            if (DoGCinematicSystem.State == DoGCinematicSystem.CutsceneState.Inactive)
                return;

            switch (DoGCinematicSystem.State)
            {
                case DoGCinematicSystem.CutsceneState.WaitingForSpawn:
                    break;

                case DoGCinematicSystem.CutsceneState.PanToSpawn:
                case DoGCinematicSystem.CutsceneState.PrePortalDelay:
                    segmentFadeType = (int)DoGPhase2HeadBehaviorOverride.BodySegmentFadeType.InhertHeadOpacity;
                    break;

                case DoGCinematicSystem.CutsceneState.OpenPortal:
                    segmentFadeType = (int)DoGPhase2HeadBehaviorOverride.BodySegmentFadeType.InhertHeadOpacity;

                    if (!DoGCinematicSystem.RiftHasBeenSpawned)
                        SpawnRift(npc);
                    
                    TrySpawnFinalPortalVisualAtLastCrack();
                    
                    if (DoGCinematicSystem.AwaitingTeleport && IsRiftAtFinalCrack())
                    {
                        TeleportEntireDoGToPortalCenter(npc);
                        DoGCinematicSystem.ReleasedSegmentCount = 0;

                        if (!DoGCinematicSystem.IntroCardPlayed && BossIntroScreens.currentCard is null)
                        {
                            BossIntroScreens.currentCard = CreateDoGIntroCard(npc);
                            DoGCinematicSystem.IntroCardPlayed = true;
                        }

                        SoundStyle style = new SoundStyle("CalamityMod/Sounds/NPCKilled/DevourerDeathImpact") with
                        {
                            Volume = .4f, MaxInstances = -1
                        };
                        SoundEngine.PlaySound(style);
                        DoGCinematicSystem.SwitchState(DoGCinematicSystem.CutsceneState.BurstOutFast);
                    }
                    break;

                case DoGCinematicSystem.CutsceneState.BurstOutFast:
                    if (DoGCinematicSystem.Timer == 1)
                    {
                        npc.velocity = DoGCinematicSystem.PortalCenter.SafeDirectionTo(target.Center) * 32f;
                        DoGCinematicSystem.GodslayerVisualTime = DoGCinematicSystem.GodslayerVisualDuration;
                    }

                    ApplyBurstSlowResumeMotion(npc, target);
                    ApplyGodslayerBurstVisuals(npc);
                    UpdateReleasedSegmentCountByHeadDistance(npc);
                    ConstrainSegmentsDuringEmergence(npc);
                    break;

                case DoGCinematicSystem.CutsceneState.ReleaseFight:
                    ReleaseAllSegments(npc);
                    ReleaseToNormalFight(npc, ref hasTeleportedAboveTarget, ref initialUncoilTimer);
                    cutsceneStarted = false;
                    break;
            }
        }

        public override void OnKill(NPC npc)
        {
            ForceEnd();
        }
        
        public static bool ShouldSkipCutscene()
        {
            var cfg = ModContent.GetInstance<InfernumFablesConfig>();

            if (cfg.DoG.SkipAfterTries <= 0)
                return false;

            return InfernumFablesWorld.DoGTries >= cfg.DoG.SkipAfterTries;
        }

        private static void FreezeSegmentIndividuallyAtPortal(NPC npc)
        {
            Vector2 portalCenter = DoGCinematicSystem.PortalCenter;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                npc.Center = portalCenter;
                npc.position = portalCenter - npc.Size * 0.5f;
                npc.velocity = Vector2.Zero;
                npc.rotation = 0f;
                npc.dontTakeDamage = true;
                npc.netUpdate = true;
            }

            npc.hide = true;
            npc.Opacity = 0f;
        }

        private static void SpawnRift(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (DoGCinematicSystem.RiftHasBeenSpawned)
                return;

            if (DoGCinematicSystem.DoGWhoAmI < 0 || DoGCinematicSystem.DoGWhoAmI >= Main.maxNPCs)
                return;

            int riftType = ModContent.ProjectileType<DoGTeleportRift>();

            int p = Projectile.NewProjectile(
                new EntitySource_Misc("InfernumFables_DoGRiftIntro"),
                DoGCinematicSystem.PortalCenter,
                Vector2.Zero,
                riftType,
                0,
                0f,
                Main.myPlayer,
                Main.npc[DoGCinematicSystem.DoGWhoAmI].whoAmI
            );

            if (p >= 0 && p < Main.maxProjectiles)
            {
                Projectile proj = Main.projectile[p];
                proj.Center = DoGCinematicSystem.PortalCenter;
                proj.timeLeft = 999999;

                if (proj.ModProjectile is DoGTeleportRift rift)
                    rift.RiftLifetime = 180;

                proj.netUpdate = true;
            }
        }

        private static bool IsRiftAtFinalCrack()
        {
            int p = DoGCinematicSystem.RiftProjectileWhoAmI;
            if (p < 0 || p >= Main.maxProjectiles)
                return false;

            Projectile proj = Main.projectile[p];
            if (!proj.active)
                return false;

            if (proj.ModProjectile is not DoGTeleportRift rift)
                return false;

            return rift.Timer >= rift.RiftLifetime - 6f;
        }

        private static void TrySpawnFinalPortalVisualAtLastCrack()
        {
            if (DoGCinematicSystem.FinalPortalVisualSpawned)
                return;

            int p = DoGCinematicSystem.RiftProjectileWhoAmI;
            if (p < 0 || p >= Main.maxProjectiles)
                return;

            Projectile proj = Main.projectile[p];
            if (!proj.active)
                return;

            if (proj.ModProjectile is not DoGTeleportRift rift)
                return;

            if (rift.Timer < rift.RiftLifetime * 2f / 3f)
                return;

            SpawnFinalPortalVisual();
            DoGCinematicSystem.FinalPortalVisualSpawned = true;
        }

        private static void SpawnFinalPortalVisual()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int portalType = ModContent.ProjectileType<DoGPortalVisualProjectile>();

            int p = Projectile.NewProjectile(
                new EntitySource_Misc("InfernumFables_DoGFinalPortalVisual"),
                DoGCinematicSystem.PortalCenter,
                Vector2.Zero,
                portalType,
                0,
                0f,
                Main.myPlayer
            );

            if (p >= 0 && p < Main.maxProjectiles)
            {
                Projectile proj = Main.projectile[p];
                proj.Center = DoGCinematicSystem.PortalCenter;
                proj.netUpdate = true;

                DoGCinematicSystem.FinalPortalVisualProjectileWhoAmI = p;
            }
        }

        private static void TeleportEntireDoGToPortalCenter(NPC head)
        {
            Vector2 portalCenter = DoGCinematicSystem.PortalCenter;

            head.Center = portalCenter;
            head.velocity = Vector2.Zero;
            head.hide = false;
            head.Opacity = 1f;
            head.dontTakeDamage = false;

            int current = head.whoAmI;

            for (int i = 0; i < 400; i++)
            {
                NPC npc = Main.npc[current];
                int next = (int)npc.ai[0];

                if (next < 0 || next >= Main.maxNPCs)
                    break;

                NPC segment = Main.npc[next];
                if (!segment.active || segment.realLife != head.whoAmI)
                    break;

                segment.Center = portalCenter;
                segment.position = portalCenter - segment.Size * 0.5f;
                segment.velocity = Vector2.Zero;
                segment.rotation = 0f;
                segment.hide = false;
                segment.Opacity = 1f;
                segment.dontTakeDamage = false;

                current = next;
            }

            DoGCinematicSystem.AwaitingTeleport = false;
            head.netUpdate = true;
        }

        private static void UpdateReleasedSegmentCountByHeadDistance(NPC head)
        {
            if (DoGCinematicSystem.ReleaseSegmentCooldown > 0)
            {
                DoGCinematicSystem.ReleaseSegmentCooldown--;
                return;
            }

            Vector2 portalCenter = DoGCinematicSystem.PortalCenter;
            Vector2 direction = DoGCinematicSystem.EmergenceDirection;

            float distance = Vector2.Dot(head.Center - portalCenter, direction);
            int desiredReleased = System.Math.Max(0, (int)(distance / 54f));

            if (desiredReleased > DoGCinematicSystem.ReleasedSegmentCount)
            {
                DoGCinematicSystem.ReleasedSegmentCount++;
                DoGCinematicSystem.ReleaseSegmentCooldown = 2;
            }
        }

        private static void ConstrainSegmentsDuringEmergence(NPC head)
        {
            int current = head.whoAmI;
            int index = 0;
            Vector2 portalCenter = DoGCinematicSystem.PortalCenter;

            for (int i = 0; i < 400; i++)
            {
                NPC npc = Main.npc[current];
                int next = (int)npc.ai[0];

                if (next < 0 || next >= Main.maxNPCs)
                    break;

                NPC segment = Main.npc[next];
                if (!segment.active || segment.realLife != head.whoAmI)
                    break;

                index++;

                bool released = index <= DoGCinematicSystem.ReleasedSegmentCount;

                if (!released)
                {
                    segment.Center = portalCenter;
                    segment.position = portalCenter - segment.Size * 0.5f;
                    segment.velocity = Vector2.Zero;
                    segment.hide = true;
                    segment.Opacity = 0f;
                    segment.dontTakeDamage = true;
                }
                else
                {
                    segment.hide = false;
                    segment.Opacity = 1f;
                    segment.dontTakeDamage = false;
                }

                current = next;
            }
        }

        private static void ApplyBurstSlowResumeMotion(NPC npc, Player target)
        {
            int t = DoGCinematicSystem.Timer;
            Vector2 releaseDirection = DoGCinematicSystem.PortalCenter.SafeDirectionTo(target.Center);

            float speedScale;

            if (t <= DoGCinematicSystem.BurstPeakTime)
            {
                float peakLerp = Utils.GetLerpValue(0f, DoGCinematicSystem.BurstPeakTime, t, true);
                speedScale = MathHelper.Lerp(1.85f, 1.35f, peakLerp);

                float burstSpeed = MathHelper.Lerp(36f, 24f, peakLerp);
                npc.velocity = Vector2.Lerp(npc.velocity, releaseDirection * burstSpeed, 0.55f);
            }
            else if (t <= DoGCinematicSystem.BurstSlowdownEndTime)
            {
                float slowLerp = Utils.GetLerpValue(
                    DoGCinematicSystem.BurstPeakTime,
                    DoGCinematicSystem.BurstSlowdownEndTime,
                    t,
                    true);

                speedScale = MathHelper.Lerp(1.2f, 0.08f, slowLerp);
                npc.velocity *= speedScale;
            }
            else if (t <= DoGCinematicSystem.BurstPauseEndTime)
            {
                speedScale = 0.05f;
                npc.velocity *= speedScale;
            }
            else if (t <= DoGCinematicSystem.BurstRecoverEndTime)
            {
                float recoverLerp = Utils.GetLerpValue(
                    DoGCinematicSystem.BurstPauseEndTime,
                    DoGCinematicSystem.BurstRecoverEndTime,
                    t,
                    true);

                speedScale = MathHelper.Lerp(0.10f, 1f, recoverLerp);
                npc.velocity *= speedScale;
            }
            else
            {
                speedScale = 1f;
            }

            if (npc.velocity.Length() < 0.1f && t <= DoGCinematicSystem.BurstRecoverEndTime)
                npc.velocity = releaseDirection * 0.1f;
        }

        private static void ApplyGodslayerBurstVisuals(NPC head)
        {
            if (DoGCinematicSystem.GodslayerVisualTime <= 0)
                return;

            DoGCinematicSystem.GodslayerVisualTime--;

            Vector2 velocity = head.velocity;
            if (velocity.LengthSquared() < 0.001f)
                velocity = DoGCinematicSystem.EmergenceDirection * 0.1f;

            float progress = 1f - DoGCinematicSystem.GodslayerVisualTime / (float)DoGCinematicSystem.GodslayerVisualDuration;
            float size = MathHelper.Lerp(2.2f, 1.3f, progress);
            float rotation = velocity.ToRotation() + MathHelper.PiOver2;

            Particle jaws = new Jaws(
                head.Center + velocity * 0.5f,
                velocity,
                Color.Fuchsia,
                new Vector2(0.8f, 1f),
                rotation,
                size,
                size,
                2);
            GeneralParticleHandler.SpawnParticle(jaws);

            Particle jaws2 = new Jaws(
                head.Center + velocity * 0.45f,
                velocity,
                Color.Aqua,
                new Vector2(0.8f, 1f),
                rotation,
                size - 0.3f,
                size - 0.3f,
                2);
            GeneralParticleHandler.SpawnParticle(jaws2);

            float radiusFactor = MathHelper.Lerp(0f, 1f, Utils.GetLerpValue(0f, 6f, progress * 10f, true));
            for (int i = 0; i < 3; i++)
            {
                float offsetRotationAngle = velocity.ToRotation() + (30 - DoGCinematicSystem.GodslayerVisualTime) / 20f;
                float radius = (30f + (float)System.Math.Cos((30 - DoGCinematicSystem.GodslayerVisualTime) / 3f) * 24f) * radiusFactor;

                Vector2 dustPosition = head.Center + velocity * 0.8f;
                dustPosition += offsetRotationAngle.ToRotationVector2().RotatedBy(i / 5f * MathHelper.TwoPi) * radius;

                Dust dust = Dust.NewDustPerfect(dustPosition, Main.rand.NextBool(5) ? 181 : 295);
                dust.noGravity = true;
                dust.velocity = velocity * 0.5f;
                dust.scale = Main.rand.NextFloat(2.7f, 3.0f);

                Dust dust2 = Dust.NewDustPerfect(
                    head.Center +
                    new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-15f, 15f)) +
                    velocity * 0.5f,
                    Main.rand.NextBool(14) ? 180 : 295,
                    -velocity.RotatedByRandom(MathHelper.ToRadians(30f)) * Main.rand.NextFloat(0.1f, 0.8f),
                    0,
                    default,
                    Main.rand.NextFloat(2.7f, 3.9f));

                dust2.noGravity = true;
            }

            if (DoGCinematicSystem.GodslayerVisualTime % 2 == 0)
            {
                float sparkScale = size * 1.3f;

                Vector2 sparkVelocity1 = velocity.RotatedBy(-4f) * 0.08f - velocity / 2f;
                SparkParticle spark1 = new SparkParticle(
                    head.Center + velocity.RotatedBy(2f) * 1.2f,
                    sparkVelocity1,
                    false,
                    Main.rand.Next(11, 13),
                    sparkScale,
                    Main.rand.NextBool(3) ? Color.Aqua : Color.Fuchsia);
                GeneralParticleHandler.SpawnParticle(spark1);

                Vector2 sparkVelocity2 = velocity.RotatedBy(4f) * 0.08f - velocity / 2f;
                SparkParticle spark2 = new SparkParticle(
                    head.Center + velocity.RotatedBy(-2f) * 1.2f,
                    sparkVelocity2,
                    false,
                    Main.rand.Next(11, 13),
                    sparkScale,
                    Main.rand.NextBool(3) ? Color.Aqua : Color.Fuchsia);
                GeneralParticleHandler.SpawnParticle(spark2);
            }

            if (DoGCinematicSystem.GodslayerVisualTime == 1)
            {
                Particle pulse = new DirectionalPulseRing(
                    head.Center - velocity * 0.52f,
                    velocity / 1.5f,
                    Color.Fuchsia,
                    new Vector2(1f, 2f),
                    velocity.ToRotation(),
                    0.82f,
                    0.32f,
                    60);
                GeneralParticleHandler.SpawnParticle(pulse);

                Particle pulse2 = new DirectionalPulseRing(
                    head.Center - velocity * 0.40f,
                    velocity / 1.5f * 0.9f,
                    Color.Aqua,
                    new Vector2(0.8f, 1.5f),
                    velocity.ToRotation(),
                    0.58f,
                    0.28f,
                    50);
                GeneralParticleHandler.SpawnParticle(pulse2);
            }
        }

        private static void ReleaseAllSegments(NPC head)
        {
            int current = head.whoAmI;

            for (int i = 0; i < 400; i++)
            {
                NPC npc = Main.npc[current];
                int next = (int)npc.ai[0];

                if (next < 0 || next >= Main.maxNPCs)
                    break;

                NPC segment = Main.npc[next];
                if (!segment.active || segment.realLife != head.whoAmI)
                    break;

                segment.hide = false;
                segment.Opacity = 1f;
                segment.dontTakeDamage = false;

                current = next;
            }
        }

        private static void ReleaseToNormalFight(NPC npc, ref float hasTeleportedAboveTarget, ref float initialUncoilTimer)
        {
            npc.hide = false;
            npc.Opacity = 1f;
            npc.dontTakeDamage = false;

            hasTeleportedAboveTarget = 1f;

            if (initialUncoilTimer < 1f)
                initialUncoilTimer = 1f;

            npc.netUpdate = true;
        }

        private static BossIntroCard CreateDoGIntroCard(NPC npc)
        {
            bool flipped = npc.Center.X < Main.LocalPlayer.Center.X;

            string title = "";
            string name = npc.FullName;

            if (InfernumIntroLocalizationHelper.TryGetIntroText("DoGIntroScreen", out string locTitle, out string locName))
            {
                title = locTitle;
                name = locName;
            }

            BossIntroCard card = new BossIntroCard(
                bossNameFunction: () => name,
                bossTitle: title,
                duration: (int)(1.9f * 60f),
                flipped: flipped,
                edgeColor: new Color(123, 76, 255) * 0.45f,
                titleColor: new Color(225, 230, 255) * 0.9f,
                nameColorChroma1: new Color(255, 80, 240),
                nameColorChroma2: new Color(90, 220, 255)
            )
            {
                music = new MusicTrackInfo("Scourge of The Universe", "DM DOKURO"),
                slant = 0.30f,
                shiftDown = 0.08f
            };

            return card;
        }

        private void ForceEnd()
        {
            cutsceneStarted = false;
            DoGCinematicSystem.Reset();
        }
    }
}