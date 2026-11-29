using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Xenon.Content.Items.Materials;
using Xenon.Content.Items.Materials.BarsGems;
using Xenon.Content.Items.Materials.BarsGems.PreHardBars;
using Xenon.Content.Projectiles.Ranged.Ammo.Bullet;
using Xenon.Content.Projectiles.Ranged.Ammo.Flames;

namespace Xenon.Content.Items.Ammo.Gel;

public class CombustionGelCanister : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 9999;
    }

    public override void SetDefaults()
    {
        Item.width = 12;
        Item.height = 18;

        Item.DamageType = DamageClass.Ranged;
        Item.maxStack = Item.CommonMaxStack;

        Item.damage = 4;
        Item.knockBack = 0.1f;
        Item.shootSpeed = 2;
        Item.shoot = ModContent.ProjectileType<CombustionFlames>();

        Item.consumable = true;
        Item.value = Item.sellPrice(0, 0, 0, 5);
        Item.ammo = AmmoID.Gel;
        Item.rare = ItemRarityID.Green;
    }

    // TODO: add these to global recipes
    public override void AddRecipes()
    {
        CreateRecipe(50)
            .AddIngredient(ModContent.ItemType<GelCanister>(), 50)
            .AddIngredient(ItemID.HellstoneBar, 1)
            .AddIngredient(ModContent.ItemType<WhiteGel>(), 5)
            .AddTile(TileID.Anvils)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkGelCanister>())
            .Register();
    }
}