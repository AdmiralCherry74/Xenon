using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Xenon.Common;
using Xenon.Content.Items.Placeable.Banner;

namespace Xenon.Content.NPCs.UndergroundMobs
{
    public class IndigoSlime : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_1";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 2;

            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Velocity = 1f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Bleeding] = true;
            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
        }

        public override void SetDefaults()
        {
            NPC.color = new Color(60, 0, 255, 100);

            NPC.width = 28;
            NPC.height = 21;
            NPC.scale = 1.15f;
            NPC.damage = 17;
            NPC.defense = 7;
            NPC.lifeMax = 63;
            NPC.alpha = 100;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 30;
            NPC.knockBackResist = 0.95f;
            NPC.aiStyle = NPCAIStyleID.Slime;
            AIType = NPCID.PurpleSlime;
            AnimationType = NPCID.BlueSlime;
			//Banner = NPC.type;
			//BannerItem = ModContent.ItemType<SporeSlimeBanner>();
		}

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {

            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.Xenon.Bestiary.SlimeDefault")),
            ]);
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return !Main.hardMode && NPC.downedSlimeKing && SpawnHelper.Purity(ref spawnInfo) && SpawnHelper.Underground(ref spawnInfo) ? 0.7f : 0;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0 && Main.netMode != NetmodeID.Server)
            {
                for (int i = 0; i < 30; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.t_Slime, 16, 94, 135, default, Main.rand.NextFloat(1, 1.2f));
                    Main.dust[d].color = new Color(5, 24, 130);
                    Main.dust[d].velocity = new Vector2(Main.rand.NextFloat(-1.5f, 5) * MathHelper.Clamp(NPC.velocity.X, -1, 1), Main.rand.NextFloat(-1, -5));
                }
            }
            else
                for (int i = 0; i < Math.Min(hit.Damage / 3, 30) + 1; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.t_Slime, 16, 94, 135, default, Main.rand.NextFloat(1, 1.2f));
                    Main.dust[d].color = new Color(5, 24, 130);
                    Main.dust[d].velocity = new Vector2(Main.rand.NextFloat(-1.3f, 4) * MathHelper.Clamp(NPC.velocity.X, -1, 1), Main.rand.NextFloat(-1, -3));
                }
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.Gel, 1, 3, 6));
            npcLoot.Add(ItemDropRule.Common(ItemID.SlimeStaff, 95, 1, 1));
        }
    }
}