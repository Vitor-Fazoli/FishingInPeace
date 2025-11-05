using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishingInPeace.Content.Buffs
{
    public class LazyDayBuff : ModBuff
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
                player.AddBuff(ModContent.BuffType<SerenityBuff>(), 10 * 60 * 60);
                player.DelBuff(buffIndex);
                buffIndex--;
            }
        }
    }
}