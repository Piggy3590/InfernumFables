using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using System.Collections.Generic;

namespace InfernumFables.Core
{
    public class InfernumFablesWorld : ModSystem
    {
        public static int DoGTries;

        public override void OnWorldLoad()
        {
            DoGTries = 0;
        }

        public override void OnWorldUnload()
        {
            DoGTries = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["DoGTries"] = DoGTries;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            DoGTries = tag.GetInt("DoGTries");
        }
    }
}