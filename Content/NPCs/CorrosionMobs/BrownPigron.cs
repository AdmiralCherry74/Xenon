using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Xenon.Common;
using Xenon.Content.Biomes.Corrosion;

namespace Xenon.Content.NPCs.CorrosionMobs
{
    public class BrownPigron : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 14;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Position = new Vector2(10, 5),
                PortraitPositionXOverride = 0,
                PortraitPositionYOverride = -12,
                Velocity = 1f  // Draws the NPC in the bestiary as if its walking +1 tiles in the x direction
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
            new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Xenon.Bestiary.FilthyMummy"))
            });
        }
        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.PigronCorruption);
            NPC.aiStyle = NPCAIStyleID.DemonEye;
            NPC.damage = 70;
            NPC.defense = 16;
            NPC.lifeMax = 210;
            NPC.HitSound = SoundID.NPCHit27;
            NPC.DeathSound = SoundID.NPCDeath30;
            NPC.value = 2000f;
            NPC.npcSlots = 0.5f;
            AIType = NPCID.PigronCorruption;
            AnimationType = NPCID.PigronCorruption;
            SpawnModBiomes = [ModContent.GetInstance<Biomes.Corrosion.CorrosionIce>().Type];
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0)
            {
                return;
            }
            else
            {
                for (int num689 = 0; num689 < 10; num689++)
                {
                    int num690 = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Cloud, 0f, 0f, 0, default, 1.5f);
                    Dust dust103 = Main.dust[num690];
                    Dust dust190 = dust103;
                    dust190.velocity *= 2f;
                    Main.dust[num690].noGravity = true;
                }
                for (int num685 = 0; num685 < 4; num685++)
                {
                    int num686 = Gore.NewGore(NPC.GetSource_Death(), new Vector2(NPC.position.X, NPC.position.Y + NPC.height / 2 - 10f), new Vector2(hit.HitDirection, 0f), 99, NPC.scale);
                    Gore gore10 = Main.gore[num686];
                    Gore gore32 = gore10;
                    gore32.velocity *= 0.3f;
                }
            }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.Bacon, 16));
            npcLoot.Add(ItemDropRule.Common(ItemID.HamBat, 25));
            npcLoot.Add(ItemDropRule.Common(ItemID.PigronMinecart, 100));
            npcLoot.Add(ItemDropRule.ByCondition(new Conditions.WindyEnoughForKiteDrops(), ItemID.KitePigron, 25));
        }
        public override float SpawnChance(NPCSpawnInfo spawnInfo) =>
    spawnInfo.Player.InModBiome<Corrosion>() && SpawnHelper.NotNoWorms(ref spawnInfo) && SpawnHelper.Cavern(ref spawnInfo) &&
    (spawnInfo.SpawnTileType is TileID.SnowBlock or TileID.BreakableIce || TileID.Sets.Conversion.Ice[spawnInfo.SpawnTileType]) &&
    Main.hardMode ? 0.033f : 0f;
    }
}