using CalamityMod.Items.SummonItems;
using InfernumFables.Projectiles;
using InfernumFables.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernumFables.Projectiles
{
    public sealed class DoGSummonCinematicGlobalItem : GlobalItem
    {
        public override bool InstancePerEntity => false;

        public override bool? UseItem(Item item, Player player)
        {
            if (Main.netMode == NetmodeID.Server)
                return null;

            if (item.type == ModContent.ItemType<CosmicWorm>())
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    Vector2 toMouse = Main.MouseWorld - player.Center;
                    if (toMouse.LengthSquared() < 0.001f)
                        toMouse = new Vector2(player.direction, 0f);
                    
                    player.direction = toMouse.X >= 0f ? 1 : -1;
                    player.ChangeDir(player.direction);
                    
                    Vector2 portalTarget = player.Center + toMouse.SafeNormalize(Vector2.UnitX * player.direction) * 4000f;
                    
                    DoGCinematicSystem.BeginPending(portalTarget, player.whoAmI);
                    if (Main.netMode != NetmodeID.SinglePlayer)
                        InfernumFables.SendDoGBeginPending(portalTarget, player.whoAmI);
                    
                    Vector2 throwVelocity = toMouse.SafeNormalize(Vector2.UnitX * player.direction) * 10f;
                    throwVelocity.Y -= 7f;

                    int p = Projectile.NewProjectile(
                        new EntitySource_Misc("InfernumFables_CosmicWormThrow"),
                        player.Center,
                        throwVelocity,
                        ModContent.ProjectileType<CosmicWormCinematicProjectile>(),
                        0,
                        0f,
                        player.whoAmI
                    );
                }
            }

            return null;
        }
    }
}