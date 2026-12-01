using System.Collections.Generic;
using CalamityModClassicPreTrailer.Items;
using CalamityModClassicPreTrailer.Items.CalamityCustomThrowingDamage;
using CalamityModClassicPreTrailer.Items.Permafrost;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityModClassicPreTrailer.NPCs.TownNPCs
{
	[AutoloadHead]
	public class DILF : ModNPC
	{
		public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Archmage");

			Main.npcFrameCount[NPC.type] = 25;
			NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
			NPCID.Sets.AttackFrameCount[NPC.type] = 4;
			NPCID.Sets.DangerDetectRange[NPC.type] = 700;
			NPCID.Sets.AttackType[NPC.type] = 0;
			NPCID.Sets.AttackTime[NPC.type] = 90;
			NPCID.Sets.AttackAverageChance[NPC.type] = 30;
		}

		public override void SetDefaults()
		{
			NPC.townNPC = true;
			NPC.friendly = true;
			NPC.width = 18;
			NPC.height = 40;
			NPC.aiStyle = 7;
			NPC.damage = 10;
			NPC.defense = 15;
			NPC.lifeMax = 20000;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.8f;
			AnimationType = NPCID.Guide;
		}
		
		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
		{
			bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
			{
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
				new FlavorTextBestiaryInfoElement("Mods.CalamityModClassicPreTrailer.Bestiary.Permafrost")
			});
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)/* tModPorter Suggestion: Copy the implementation of NPC.SpawnAllowed_Merchant in vanilla if you to count money, and be sure to set a flag when unlocked, so you don't count every tick. */
		{
			return CalamityWorldPreTrailer.downedCryogen;
		}

		public override List<string> SetNPCNameList() => new List<string>() {this.GetLocalizedValue("Name.Permafrost")};

		public override string GetChat()
		{
			if (NPC.homeless) //not sure how to check if he has ever found a home before (to make this dialogue only run when he first spawns)
				return this.GetLocalizedValue("Chat.Homeless" + Main.rand.Next(1, 2 + 1));

			IList<string> dialogue = new List<string>();

			if (Main.dayTime)
			{
				dialogue.Add(this.GetLocalizedValue("Chat.Day1"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day2"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day3"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day4"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day5"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day6"));
			}
			else
			{
				dialogue.Add(this.GetLocalizedValue("Chat.Night1"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night2"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night3"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night4"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night5"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night6"));
			}

			dialogue.Add(this.GetLocalizedValue("Chat.Normal"));

			if (BirthdayParty.PartyIsUp)
				dialogue.Add(this.GetLocalizedValue("Chat.Party"));

			if (NPC.downedMoonlord)
			{
				dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated2"));
			}

			if (CalamityWorldPreTrailer.downedPolterghast)
				dialogue.Add(this.GetLocalizedValue("Chat.PolterghastDefeated"));

			if (CalamityWorldPreTrailer.downedYharon)
				dialogue.Add(this.GetLocalizedValue("Chat.YharonDefeated"));

			int dryad = NPC.FindFirstNPC(NPCID.Dryad);
			if (dryad != -1)
				dialogue.Add(this.GetLocalization("Chat.DryadAlive").Format(Main.npc[dryad].GivenName));

			if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().chibii)
				dialogue.Add(this.GetLocalizedValue("Chat.Chibii"));

			if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().cryogenSoul)
				dialogue.Add(this.GetLocalization("Chat.CryogenSoul").Format(Main.player[Main.myPlayer].name));

			if (CalamityWorldPreTrailer.spawnAstralMeteor)
				dialogue.Add(this.GetLocalizedValue("Chat.Hardmode"));

			return dialogue[Main.rand.Next(dialogue.Count)];
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
				shopName = "Shop";
		}

		public override void AddShops()
		{
			NPCShop shop = new(Type);
			shop.Add(ModContent.ItemType<ColdheartIcicle>())
				.Add(ModContent.ItemType<AbsoluteZero>())
				.Add(ModContent.ItemType<FrostbiteBlaster>())
				.Add(ModContent.ItemType<EternalBlizzard>())
				.Add(ModContent.ItemType<WintersFury>())
				.Add(ModContent.ItemType<ArcticBearPaw>())
				.Add(ModContent.ItemType<IcicleTrident>())
				.Add(ModContent.ItemType<FrostyFlare>())
				.Add(ModContent.ItemType<CryogenicStaff>())
				.Add(ModContent.ItemType<PermafrostsConcoction>())
				.Add(ModContent.ItemType<IcyBullet>())
				.Add(ModContent.ItemType<IcicleArrow>())
				.Add(ItemID.SuperManaPotion)
				.Add(ModContent.ItemType<DeliciousMeat>())
				.Add(ModContent.ItemType<EnchantedMetal>())
				.Add(ModContent.ItemType<BearEye>())
				.Add(ModContent.ItemType<Popo>())
				.Register();
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 20;
			knockback = 9f;
		}

		public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
		{
			cooldown = 10;
			randExtraCooldown = 50;
		}

		public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
		{
			projType = Mod.Find<ModProjectile>("DarkIce").Type;
			attackDelay = 1;
		}

		public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
		{
			multiplier = 2f;
		}
	}
}
