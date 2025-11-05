using FishingInPeace.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FishingInPeace.Content.Items.Consumables
{
    public class SerenityPotion : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 26;
            Item.useStyle = ItemUseStyleID.DrinkLiquid;
            Item.useAnimation = 17;
            Item.useTime = 17;
            Item.useTurn = true;
            Item.UseSound = SoundID.Item3;
            Item.maxStack = 30;
            Item.consumable = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(silver: 10);
            Item.buffType = ModContent.BuffType<LazyDayBuff>();
            Item.buffTime = 2 * 60 * 60;
        }

        public override void AddRecipes()
        {
            Recipe r = CreateRecipe();
            r.AddIngredient(ItemID.CalmingPotion);
            r.AddIngredient(ItemID.ArmoredCavefish);
            r.AddIngredient(ItemID.Daybloom, 3);
            r.AddTile(TileID.Bottles);
            r.Register();
        }
    }
}