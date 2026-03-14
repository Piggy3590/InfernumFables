using CalamityFables.Core;
using CalamityMod.NPCs.DevourerofGods;
using InfernumFables.Core;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernumFables.Systems
{
    public sealed class InfernumFablesPlayer : ModPlayer
    {
        private int introProtectionTimer;
        
        public override void ResetEffects()
        {
            if (BossIntroScreens.currentCard is not null)
                introProtectionTimer = 90;
            else if (introProtectionTimer > 0)
                introProtectionTimer--;

            if (DoGCinematicSystem.Active)
            {
                Player.immune = true;
                Player.immuneTime = 2;
            }
        }

        public override void SetControls()
        {
            if (!DoGCinematicSystem.Active)
                return;

            Player.controlUp = false;
            Player.controlDown = false;
            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlJump = false;
            Player.controlHook = false;
            Player.controlUseItem = false;
            Player.controlUseTile = false;
            Player.controlThrow = false;
            Player.controlInv = false;
            Player.controlMount = false;
            Player.controlQuickHeal = false;
            Player.controlQuickMana = false;
            Player.controlSmart = false;

            Player.releaseUp = false;
            Player.releaseDown = false;
            Player.releaseLeft = false;
            Player.releaseRight = false;
            Player.releaseJump = false;
            Player.releaseHook = false;
            Player.releaseUseItem = false;
            Player.releaseUseTile = false;

            if (Player.grapCount > 0)
                Player.RemoveAllGrapplingHooks();

            Player.velocity *= 0.85f;
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot)
        {
            if (introProtectionTimer > 0 && npc.boss)
                return false;
            
            if (DoGCinematicSystem.Active && npc.boss)
                return false;

            return true;
        }

        public override bool CanBeHitByProjectile(Projectile proj)
        {
            if (introProtectionTimer <= 0)
                return true;
            
            if (DoGCinematicSystem.Active && proj.hostile)
                return false;

            return true;
        }

        public override bool PreItemCheck()
        {
            if (DoGCinematicSystem.Active)
                return false;

            return base.PreItemCheck();
        }
    }
}