using Terraria.ModLoader.Config;
using System.ComponentModel;
using System.Text.Json.Serialization;
using InfernumFables.Core;

namespace InfernumFables
{
    public class InfernumFablesConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header("$Mods.InfernumFables.Config.DoGIntroSettings")]
        [Expand(true)]
        public DoGConfig DoG { get; set; } = new();
    }

    public class DoGConfig
    {
        [DefaultValue(5)]
        [Range(0, 999)]
        public int SkipAfterTries { get; set; } = 0;

        [DefaultValue(CutsceneSkipMode.None)]
        public CutsceneSkipMode SkipMode { get; set; } = CutsceneSkipMode.Short;
        
        [JsonIgnore]
        public string DoGTriesCountDisplay => $"Current DoG Tries: {InfernumFablesWorld.DoGTries}";
    }
    
    public enum CutsceneSkipMode
    {
        None,
        Short,
        Skip
    }
}