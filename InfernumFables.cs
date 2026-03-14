using System.IO;
using System.Collections.Generic;
using InfernumFables.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernumFables;

public class InfernumFables : Mod
{
    internal static InfernumFables Instance { get; private set; }
    
    public enum InfernumFablesMessageType : byte
    {
        DoGBeginPending
    }
    
    public override void Load()
    {
        
    }

    public override void Unload()
    {
        
    }
    
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        InfernumFablesMessageType messageType = (InfernumFablesMessageType)reader.ReadByte();

        switch (messageType)
        {
            case InfernumFablesMessageType.DoGBeginPending:
            {
                Vector2 portalTarget = reader.ReadVector2();
                int playerWhoAmI = reader.ReadInt32();
                
                if (Main.netMode == Terraria.ID.NetmodeID.Server)
                {
                    DoGCinematicSystem.BeginPending(portalTarget, playerWhoAmI);

                    ModPacket packet = GetPacket();
                    packet.Write((byte)InfernumFablesMessageType.DoGBeginPending);
                    packet.WriteVector2(portalTarget);
                    packet.Write(playerWhoAmI);
                    packet.Send(ignoreClient: whoAmI);

                    break;
                }
                
                DoGCinematicSystem.BeginPending(portalTarget, playerWhoAmI);
                break;
            }
        }
    }
    
    public static void SendDoGBeginPending(Vector2 portalTarget, int playerWhoAmI)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
            return;
        ModPacket packet = ModContent.GetInstance<InfernumFables>().GetPacket();
        packet.Write((byte)InfernumFablesMessageType.DoGBeginPending);
        packet.WriteVector2(portalTarget);
        packet.Write(playerWhoAmI);
        packet.Send();
    }
}