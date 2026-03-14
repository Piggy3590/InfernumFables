using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using InfernumMode.Content.BossIntroScreens;
using Terraria.ModLoader;

namespace InfernumFables.Systems
{
    public sealed class DisableInfernumIntroSystem : ModSystem
    {
        private static FieldInfo introScreensField;

        public override void OnModLoad()
        {
            if (ModLoader.TryGetMod("InfernumMode", out _))
            {
                introScreensField = typeof(IntroScreenManager)
                    .GetField("IntroScreens", BindingFlags.NonPublic | BindingFlags.Static);
            }
        }

        public override void PostUpdateEverything()
        {
            if (introScreensField == null)
                return;

            var screens = introScreensField.GetValue(null) as IEnumerable;

            if (screens == null)
                return;

            foreach (BaseIntroScreen screen in screens)
            {
                screen.AnimationTimer = 0;
                screen.HasPlayedMainSound = false;
                screen.CachedText = string.Empty;
            }
        }
    }
}