using CalamityMod.Projectiles.Boss;
using InfernumFables.Systems;
using Terraria;
using Terraria.ModLoader;

namespace InfernumFables.Projectiles;

public class DoGTeleportRiftGlobalProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;

    private bool initialized;
    
    
    public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
    {
        return lateInstantiation && entity.type == ModContent.ProjectileType<DoGTeleportRift>();
    }

    public override void AI(Projectile projectile)
    {
        if (initialized)
            return;

        if (!projectile.active)
            return;

        if (projectile.type != ModContent.ProjectileType<DoGTeleportRift>())
            return;

        initialized = true;

        if (projectile.ModProjectile is DoGTeleportRift rift)
        {
            if (DoGCinematicSystem.ShouldSkipCutscene())
            {
                var cfg = ModContent.GetInstance<InfernumFablesConfig>();

                switch (cfg.DoG.SkipMode)
                {
                    case CutsceneSkipMode.Short:
                        rift.Timer = 160;
                        break;
                }
            }
        }
        
        DoGCinematicSystem.RiftProjectileWhoAmI = projectile.whoAmI;
        DoGCinematicSystem.RiftHasBeenSpawned = true;
    }
}