using CalamityFables.Core;
using CalamityMod.NPCs.DevourerofGods;
using InfernumMode;
using InfernumMode.Content.BehaviorOverrides.BossAIs.DoG;
using InfernumMode.Core.GlobalInstances;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernumFables.NPCs
{
    public sealed class InfernumBossIntroGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private bool playedIntro;
        
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            if (!entity.boss)
                return false;

            return entity.type != ModContent.NPCType<DevourerofGodsHead>();
        }
        
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            playedIntro = false;
            npc.localAI[3] = 0f;
        }

        public override void PostAI(NPC npc)
        {
            if (Main.dedServ || Main.netMode == NetmodeID.Server)
                return;

            if (!npc.active || !npc.boss || npc.life <= 0)
                return;

            if (playedIntro)
                return;

            if (!InfernumBossIntroRegistry.SpecsByNpcType.TryGetValue(npc.type, out var spec))
                return;

            if (BossIntroScreens.currentCard is not null)
                return;

            bool canPlay = CanPlayGenericIntro(npc, spec);

            if (!canPlay)
                return;

            BossIntroScreens.currentCard = CreateCard(npc, spec);
            playedIntro = true;
        }

        public override void OnKill(NPC npc)
        {
            playedIntro = false;
        }

        private static bool CanPlayGenericIntro(NPC npc, InfernumBossIntroRegistry.IntroSpec spec)
        {
            if (npc.Opacity <= 0.08f)
                return false;

            if (npc.target < 0 || npc.target >= Main.maxPlayers)
                return false;

            Player target = Main.player[npc.target];
            if (!target.active || target.dead)
                return false;

            if (npc.Distance(target.Center) > 12000f)
                return false;

            npc.localAI[3]++;
            return npc.localAI[3] >= spec.DelayTicks;
        }

        private static BossIntroCard CreateCard(NPC npc, InfernumBossIntroRegistry.IntroSpec spec)
        {
            bool flipped = npc.Center.X < Main.LocalPlayer.Center.X;

            string title = "";
            string name = npc.FullName;

            if (InfernumIntroLocalizationHelper.TryGetIntroText(spec.InfernumIntroKey, out string locTitle, out string locName))
            {
                title = locTitle;
                name = locName;
            }

            BossIntroCard card = new BossIntroCard(
                bossNameFunction: () => name,
                bossTitle: title,
                duration: (int)(1.9f * 60f),
                flipped: flipped,
                edgeColor: spec.EdgeColor,
                titleColor: new Color(225, 230, 255) * 0.9f,
                nameColorChroma1: spec.NameColor1,
                nameColorChroma2: spec.NameColor2
            )
            {
                music = new MusicTrackInfo("Scourge of The Universe", "DM DOKURO"),
                slant = 0.30f,
                shiftDown = 0.08f
            };

            return card;
        }
    }
}