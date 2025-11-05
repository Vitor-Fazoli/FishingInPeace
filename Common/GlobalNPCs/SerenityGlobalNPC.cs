using Terraria;
using Terraria.ModLoader;

namespace FishingInPeace.Common.GlobalNPCs
{
    public class SerenityGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool serenityDebuff;

        public override void ResetEffects(NPC npc)
        {
            serenityDebuff = false;
        }

        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (player.GetModPlayer<Content.Buffs.SerenityBuffPlayer>().serenityBuff)
            {
                spawnRate = (int)(spawnRate * 0.05f);
                maxSpawns = (int)(maxSpawns * 0.5f);
            }
        }
    }
}