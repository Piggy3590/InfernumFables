using System;
using InfernumFables.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernumFables.Projectiles
{
    public sealed class CosmicWormCinematicProjectile : ModProjectile
    {
        public override string Texture => "CalamityMod/Items/SummonItems/CosmicWorm";

        public ref float Time => ref Projectile.ai[0];
        public ref float Phase => ref Projectile.ai[1];

        private const int ArcTime = 50;
        private const int ArcTimeShort = 24;
        private const int HomingTime = 15;
        private const int HomingTimeShort = 10;
        private const float ArrivalDistance = 250f;
        
        public ref float SpinVelocity => ref Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.hostile = false;
            Projectile.friendly = false;
        }
        
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            Rectangle frame = texture.Frame();
            Vector2 origin = frame.Size() * 0.5f;

            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            
            Color outerGlow = new Color(255, 80, 220, 0);
            Color innerGlow = new Color(255, 255, 255, 0);

            float speedFactor = MathHelper.Clamp(Projectile.velocity.Length() / 18f, 0f, 1f);
            float glowScale = 1f + speedFactor * 0.15f;
            
            Vector2[] glowOffsets =
            {
                new Vector2(-2f, 0f),
                new Vector2( 2f, 0f),
                new Vector2(0f, -2f),
                new Vector2(0f,  2f),
                new Vector2(-1.5f, -1.5f),
                new Vector2( 1.5f, -1.5f),
                new Vector2(-1.5f,  1.5f),
                new Vector2( 1.5f,  1.5f),
            };

            foreach (Vector2 offset in glowOffsets)
            {
                Main.EntitySpriteDraw(
                    texture,
                    drawPos + offset,
                    frame,
                    outerGlow * 0.45f,
                    Projectile.rotation,
                    origin,
                    Projectile.scale * (1.08f * glowScale),
                    effects,
                    0);
            }
            
            Main.EntitySpriteDraw(
                texture,
                drawPos,
                frame,
                innerGlow * 0.35f,
                Projectile.rotation,
                origin,
                Projectile.scale * 1.03f,
                effects,
                0);
            
            Color cyanGlow = new Color(80, 255, 255, 0);

            foreach (Vector2 offset in glowOffsets)
            {
                Main.EntitySpriteDraw(
                    texture,
                    drawPos + offset * 0.6f,
                    frame,
                    cyanGlow * 0.4f,
                    Projectile.rotation,
                    origin,
                    Projectile.scale * (1.04f * glowScale),
                    effects,
                    0);
            }
            
            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
            {
                Vector2 oldDrawPos = Projectile.oldPos[i] + Projectile.Size * 0.5f - Main.screenPosition;
                float opacity = (1f - i / (float)Projectile.oldPos.Length) * 0.28f;

                Main.EntitySpriteDraw(
                    texture,
                    oldDrawPos,
                    frame,
                    outerGlow * opacity,
                    Projectile.oldRot[i],
                    origin,
                    Projectile.scale * (0.95f + opacity * 0.15f),
                    effects,
                    0);
            }
            
            Main.EntitySpriteDraw(
                texture,
                drawPos,
                frame,
                Projectile.GetAlpha(lightColor),
                Projectile.rotation,
                origin,
                Projectile.scale,
                effects,
                0);

            return false;
        }

        public override bool ShouldUpdatePosition() => true;

        public override void AI()
        {
            if (Main.netMode != NetmodeID.Server && Time == 0f)
            {
                DoGCinematicSystem.NotifyWormProjectileSpawned(Projectile.whoAmI);
                SoundStyle style = new SoundStyle("InfernumMode/Assets/Sounds/Custom/BereftVassal/MyrindaelThrow") with
                {
                    Volume = .4f, MaxInstances = -1, Pitch = 0.2f
                };
                SoundStyle style2 = new SoundStyle("CalamityFables/Sounds/CrabulonDrops/MyceliumHookThrow") with
                {
                    Volume = .3f, MaxInstances = -1, Pitch = 0.2f
                };
                SoundEngine.PlaySound(style, Projectile.position);
                SoundEngine.PlaySound(style2, Projectile.position);
            }
            
            Time++;

            Vector2 target = DoGCinematicSystem.PortalCenter;
            Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
            
            if (Phase == 0f)
            {
                Projectile.rotation += 0.38f;
                SpinVelocity = 0.38f;

                Projectile.velocity.Y += 0.20f;
                Projectile.velocity *= 0.992f;

                float arcT = DoGCinematicSystem.ShouldSkipCutscene() ? ArcTimeShort : ArcTime;
                
                if (Time >= arcT)
                {
                    Phase = 1f;
                    Time = 0f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                Vector2 toTarget = Projectile.Center.DirectionTo(target);

                float homingT = DoGCinematicSystem.ShouldSkipCutscene() ? HomingTimeShort : HomingTime;
                
                float homingInterpolant = Utils.GetLerpValue(0f, homingT, Time, true);
                float speed = MathHelper.Lerp(1f, 140f, homingInterpolant);
                
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toTarget * speed, 0.12f);
                
                SpinVelocity *= 0.90f;
                if (MathF.Abs(SpinVelocity) < 0.01f)
                    SpinVelocity = 0f;
                
                Projectile.rotation += SpinVelocity;
                
                float desiredRotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
                float rotationSnap = MathHelper.Lerp(0.04f, 0.24f, homingInterpolant);

                Projectile.rotation = MathHelper.WrapAngle(
                    Projectile.rotation.AngleLerp(desiredRotation, rotationSnap));

                if (Projectile.Distance(target) <= ArrivalDistance)
                {
                    Projectile.Center = target;
                    Projectile.velocity = Vector2.Zero;

                    DoGCinematicSystem.NotifyWormProjectileArrived();

                    Projectile.Kill();
                }
            }
        }
    }
}