using CalamityFables.Core;
using Terraria;
using Terraria.ModLoader;

namespace InfernumFables
{
    public sealed class InfernumBossIntroPlayerProtection : ModPlayer
    {
        private int introProtectionTimer;

        public override void ResetEffects()
        {
            if (BossIntroScreens.currentCard is not null)
                introProtectionTimer = 90;
            else if (introProtectionTimer > 0)
                introProtectionTimer--;
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot)
        {
            if (introProtectionTimer > 0 && npc.boss)
                return false;

            return true;
        }

        public override bool CanBeHitByProjectile(Projectile proj)
        {
            if (introProtectionTimer <= 0)
                return true;

            if (proj.hostile)
                return false;

            return true;
        }
    }
}