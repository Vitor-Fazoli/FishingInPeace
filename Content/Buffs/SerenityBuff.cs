using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishingInPeace.Content.Buffs
{
    public class SerenityBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.buffNoSave[Type] = false;
            Main.buffNoTimeDisplay[Type] = false;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.HeldItem.fishingPole > 0)
            {
                player.GetModPlayer<SerenityBuffPlayer>().serenityBuff = true;
            }
            else
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }

    public class SerenityBuffPlayer : ModPlayer
    {
        public bool serenityBuff;

        public override void ResetEffects()
        {
            serenityBuff = false;
        }
    }
}