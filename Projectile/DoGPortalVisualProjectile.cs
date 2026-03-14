using CalamityMod;
using InfernumMode.Assets.ExtraTextures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace InfernumFables.Projectiles
{
    public sealed class DoGPortalVisualProjectile : ModProjectile
    {
        public ref float Time => ref Projectile.ai[0];

        public const int Phase2AnimationTime = 280;

        public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

        public override void SetStaticDefaults()
        {
        }

        public override void SetDefaults()
        {
            Projectile.width = 420;
            Projectile.height = 420;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.timeLeft = Phase2AnimationTime;
            Projectile.penetrate = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            if (Projectile.localAI[1] == 0f)
            {
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                Projectile.localAI[1] = 1f;
            }

            Time++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float leftCleaveAngularOffset = MathHelper.Pi * -0.18f;
            float rightCleaveAngularOffset = MathHelper.Pi * 0.18f;

            Texture2D lineTexture = ModContent.Request<Texture2D>("CalamityMod/Projectiles/StarProj").Value;
            Texture2D noiseTexture = InfernumTextureRegistry.VoronoiShapes.Value;

            Vector2 leftStart = Projectile.Center - Vector2.UnitY.RotatedBy(leftCleaveAngularOffset) * 2700f;
            Vector2 leftEnd = Projectile.Center + Vector2.UnitY.RotatedBy(leftCleaveAngularOffset) * 2700f;
            Vector2 rightStart = Projectile.Center - Vector2.UnitY.RotatedBy(rightCleaveAngularOffset) * 2700f;
            Vector2 rightEnd = Projectile.Center + Vector2.UnitY.RotatedBy(rightCleaveAngularOffset) * 2700f;
            Vector2 centerStart = Projectile.Center - Vector2.UnitY * 2900f;
            Vector2 centerEnd = Projectile.Center + Vector2.UnitY * 2900f;

            Color lineColor = Color.Cyan;
            lineColor.A = 0;

            /*
            DrawLineFromPoints(leftStart, Vector2.Lerp(leftStart, leftEnd, Utils.GetLerpValue(0f, 60f, Time, true)));

            if (Time > 60f)
                DrawLineFromPoints(rightStart, Vector2.Lerp(rightStart, rightEnd, Utils.GetLerpValue(60f, 120f, Time, true)));

            if (Time > 120f)
                DrawLineFromPoints(centerStart, Vector2.Lerp(centerStart, centerEnd, Utils.GetLerpValue(120f, 180f, Time, true)));
*/
            Main.spriteBatch.EnterShaderRegion();

            float fade = Utils.GetLerpValue(Phase2AnimationTime, Phase2AnimationTime - 45f, Projectile.timeLeft, true);
            if (Projectile.timeLeft <= 45f)
                fade = Utils.GetLerpValue(0f, 45f, Projectile.timeLeft, true);

            Vector2 drawPosition = Projectile.Center - Main.screenPosition;
            Vector2 origin = noiseTexture.Size() * 0.5f;

            GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(fade);
            GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(Color.Cyan);
            GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(Color.Fuchsia);
            GameShaders.Misc["CalamityMod:DoGPortal"].Apply();

            Main.spriteBatch.Draw(
                noiseTexture,
                drawPosition,
                null,
                Color.White,
                0f,
                origin,
                3.5f,
                SpriteEffects.None,
                0f);

            Main.spriteBatch.ExitShaderRegion();
            return false;

            void DrawLineFromPoints(Vector2 startingPosition, Vector2 endingPosition)
            {
                Vector2 drawPosition = startingPosition;
                float rotation = (endingPosition - startingPosition).ToRotation() - MathHelper.PiOver2;

                while (Vector2.Distance(drawPosition, endingPosition) > 90f)
                {
                    drawPosition += (endingPosition - drawPosition).SafeNormalize(Vector2.UnitY) * lineTexture.Width * 0.2f;

                    Main.spriteBatch.Draw(
                        lineTexture,
                        drawPosition - Main.screenPosition,
                        null,
                        lineColor,
                        rotation,
                        lineTexture.Size() * 0.5f,
                        1f,
                        SpriteEffects.None,
                        0f);

                    Main.spriteBatch.Draw(
                        lineTexture,
                        drawPosition - Main.screenPosition,
                        null,
                        Color.Lerp(lineColor, Color.White, 0.5f),
                        rotation,
                        lineTexture.Size() * 0.5f,
                        new Vector2(0.5f, 1f),
                        SpriteEffects.None,
                        0f);
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
        }
    }
}