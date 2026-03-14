using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace InfernumFables
{
    public sealed class InfernumBossIntroRegistry : ModSystem
    {
        internal static readonly Dictionary<int, IntroSpec> SpecsByNpcType = new();

        public override void OnModLoad()
        {
            BuildRegistry();
        }

        private static void BuildRegistry()
        {
            SpecsByNpcType.Clear();
            
            RegisterCalamity(
                candidateNames: new[] { "HiveMind" },
                infernumIntroKey: "HiveMindIntroScreen",
                edgeColor: new Color(150, 40, 190) * 0.45f,
                name1: new Color(220, 110, 255),
                name2: new Color(120, 255, 180));

            RegisterCalamity(
                candidateNames: new[] { "PerforatorHive" },
                infernumIntroKey: "PerforatorsIntroScreen",
                edgeColor: new Color(200, 30, 60) * 0.45f,
                name1: new Color(255, 110, 130),
                name2: new Color(255, 210, 210));

            RegisterCalamity(
                candidateNames: new[] { "SlimeGodCore" },
                infernumIntroKey: "SlimeGodIntroScreen",
                edgeColor: new Color(180, 80, 255) * 0.45f,
                name1: new Color(255, 180, 255),
                name2: new Color(100, 220, 255));

            RegisterCalamity(
                candidateNames: new[] { "Cryogen" },
                infernumIntroKey: "CryogenIntroScreen",
                edgeColor: new Color(120, 190, 255) * 0.45f,
                name1: new Color(220, 245, 255),
                name2: new Color(120, 180, 255));

            RegisterCalamity(
                candidateNames: new[] { "AquaticScourgeHead" },
                infernumIntroKey: "AquaticScourgeIntroScreen",
                edgeColor: new Color(70, 200, 120) * 0.45f,
                name1: new Color(150, 255, 200),
                name2: new Color(100, 200, 255));

            RegisterCalamity(
                candidateNames: new[] { "BrimstoneElemental" },
                infernumIntroKey: "BrimstoneElementalIntroScreen",
                edgeColor: new Color(255, 60, 80) * 0.45f,
                name1: new Color(255, 120, 130),
                name2: new Color(255, 200, 90));

            RegisterCalamity(
                candidateNames: new[] { "CalamitasClone" },
                infernumIntroKey: "CalamitasCloneIntroScreen",
                edgeColor: new Color(255, 70, 100) * 0.45f,
                name1: new Color(255, 120, 160),
                name2: new Color(255, 210, 120));

            RegisterCalamity(
                candidateNames: new[] { "Leviathan", "LeviathanStart" },
                infernumIntroKey: "LeviathanIntroScreen",
                edgeColor: new Color(80, 200, 255) * 0.45f,
                name1: new Color(130, 255, 255),
                name2: new Color(130, 170, 255),
                delayTicks: 18);

            RegisterCalamity(
                candidateNames: new[] { "AstrumAureus" },
                infernumIntroKey: "AstrumAureusIntroScreen",
                edgeColor: new Color(255, 180, 80) * 0.45f,
                name1: new Color(255, 220, 130),
                name2: new Color(150, 200, 255));

            RegisterCalamity(
                candidateNames: new[] { "AstrumDeusHead" },
                infernumIntroKey: "AstrumDeusIntroScreen",
                edgeColor: new Color(120, 160, 255) * 0.45f,
                name1: new Color(190, 210, 255),
                name2: new Color(170, 140, 255));

            RegisterCalamity(
                candidateNames: new[] { "PlaguebringerGoliath" },
                infernumIntroKey: "PBGIntroScreen",
                edgeColor: new Color(170, 255, 60) * 0.45f,
                name1: new Color(220, 255, 120),
                name2: new Color(255, 220, 80));

            RegisterCalamity(
                candidateNames: new[] { "RavagerBody" },
                infernumIntroKey: "RavagerIntroScreen",
                edgeColor: new Color(170, 100, 70) * 0.45f,
                name1: new Color(240, 200, 170),
                name2: new Color(255, 140, 90));

            RegisterCalamity(
                candidateNames: new[] { "GreatSandShark" },
                infernumIntroKey: "GreatSandSharkIntroScreen",
                edgeColor: new Color(220, 190, 120) * 0.45f,
                name1: new Color(255, 235, 180),
                name2: new Color(180, 220, 255));

            RegisterCalamity(
                candidateNames: new[] { "ProfanedGuardianCommander" },
                infernumIntroKey: "ProfanedGuardiansIntroScreen",
                edgeColor: new Color(255, 190, 120) * 0.45f,
                name1: new Color(255, 235, 170),
                name2: new Color(255, 150, 100));

            RegisterCalamity(
                candidateNames: new[] { "Providence" },
                infernumIntroKey: "ProvidenceIntroScreen",
                edgeColor: new Color(255, 210, 130) * 0.45f,
                name1: new Color(255, 240, 200),
                name2: new Color(255, 180, 120),
                delayTicks: 20);

            RegisterCalamity(
                candidateNames: new[] { "CeaselessVoid" },
                infernumIntroKey: "CeaselessVoidIntroScreen",
                edgeColor: new Color(130, 70, 220) * 0.45f,
                name1: new Color(200, 150, 255),
                name2: new Color(110, 180, 255));

            RegisterCalamity(
                candidateNames: new[] { "StormWeaverHead" },
                infernumIntroKey: "StormWeaverIntroScreen",
                edgeColor: new Color(90, 220, 255) * 0.45f,
                name1: new Color(170, 245, 255),
                name2: new Color(130, 160, 255));

            RegisterCalamity(
                candidateNames: new[] { "Signus" },
                infernumIntroKey: "SignusIntroScreen",
                edgeColor: new Color(150, 80, 220) * 0.45f,
                name1: new Color(220, 150, 255),
                name2: new Color(170, 220, 255));

            RegisterCalamity(
                candidateNames: new[] { "Polterghast" },
                infernumIntroKey: "PolterghastIntroScreen",
                edgeColor: new Color(160, 210, 255) * 0.45f,
                name1: new Color(220, 245, 255),
                name2: new Color(170, 190, 255));

            RegisterCalamity(
                candidateNames: new[] { "OldDuke" },
                infernumIntroKey: "OldDukeIntroScreen",
                edgeColor: new Color(180, 220, 90) * 0.45f,
                name1: new Color(220, 255, 130),
                name2: new Color(150, 200, 255));

            RegisterCalamity(
                candidateNames: new[] { "DevourerofGodsHead" },
                infernumIntroKey: "DoGIntroScreen",
                edgeColor: new Color(123, 76, 255) * 0.45f,
                name1: new Color(255, 80, 240),
                name2: new Color(90, 220, 255),
                delayTicks: 0,
                useDoGSpecialTrigger: true);

            RegisterCalamity(
                candidateNames: new[] { "Yharon" },
                infernumIntroKey: "YharonIntroScreen",
                edgeColor: new Color(255, 140, 40) * 0.45f,
                name1: new Color(255, 200, 100),
                name2: new Color(255, 100, 60),
                delayTicks: 28);

            RegisterCalamity(
                candidateNames: new[] { "AresBody", "Artemis", "Apollo", "ThanatosHead", "ExoMechdusaHead" },
                infernumIntroKey: "DraedonIntroScreen",
                edgeColor: new Color(120, 220, 255) * 0.45f,
                name1: new Color(210, 245, 255),
                name2: new Color(120, 170, 255),
                delayTicks: 24);

            RegisterCalamity(
                candidateNames: new[] { "SupremeCalamitas" },
                infernumIntroKey: "SupremeCalamitasIntroScreen",
                edgeColor: new Color(255, 60, 90) * 0.45f,
                name1: new Color(255, 120, 150),
                name2: new Color(255, 200, 110),
                delayTicks: 30);

            RegisterCalamity(
                candidateNames: new[] { "AdultEidolonWyrmHead" },
                infernumIntroKey: "AEWIntroScreen",
                edgeColor: new Color(70, 170, 255) * 0.45f,
                name1: new Color(150, 220, 255),
                name2: new Color(80, 120, 255));

            RegisterCalamity(
                candidateNames: new[] { "Dragonfolly" },
                infernumIntroKey: "DragonfollyIntroScreen",
                edgeColor: new Color(255, 230, 70) * 0.45f,
                name1: new Color(255, 245, 140),
                name2: new Color(255, 170, 70));
        }

        private static void RegisterCalamity(
            string[] candidateNames,
            string infernumIntroKey,
            Color edgeColor,
            Color name1,
            Color name2,
            int delayTicks = 10,
            bool useDoGSpecialTrigger = false)
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                return;

            foreach (string candidate in candidateNames)
            {
                if (calamity.TryFind<ModNPC>(candidate, out ModNPC modNpc))
                {
                    SpecsByNpcType[modNpc.Type] = new IntroSpec
                    {
                        InfernumIntroKey = infernumIntroKey,
                        EdgeColor = edgeColor,
                        NameColor1 = name1,
                        NameColor2 = name2,
                        DelayTicks = delayTicks,
                        UseDoGSpecialTrigger = useDoGSpecialTrigger
                    };
                    return;
                }
            }
        }

        internal sealed class IntroSpec
        {
            public string InfernumIntroKey = "";
            public Color EdgeColor;
            public Color NameColor1;
            public Color NameColor2;
            public int DelayTicks = 10;
            public bool UseDoGSpecialTrigger;
        }
    }
}