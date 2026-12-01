using System.Collections.Generic;
using CalamityModClassicPreTrailer.BiomeManagers;
using CalamityModClassicPreTrailer.Items.Amidias;
using CalamityModClassicPreTrailer.Items.CalamityCustomThrowingDamage;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityModClassicPreTrailer.NPCs.TownNPCs
{
	[AutoloadHead]
	public class SEAHOE : ModNPC
	{
		public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Sea King");

			Main.npcFrameCount[NPC.type] = 25;
			NPCID.Sets.ExtraFramesCount[NPC.type] = 5;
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
			NPC.width = 30;
			NPC.height = 58;
			NPC.aiStyle = 7;
			NPC.damage = 10;
			NPC.defense = 25;
			NPC.lifeMax = 7500;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.65f;
			AnimationType = NPCID.Guide;
			SpawnModBiomes = new int[] { ModContent.GetInstance<SunkenSea>().Type };
		}
		
		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
		{
			bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
			{
				new FlavorTextBestiaryInfoElement("Mods.CalamityModClassicPreTrailer.Bestiary.SeaKing")
			});
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)/* tModPorter Suggestion: Copy the implementation of NPC.SpawnAllowed_Merchant in vanilla if you to count money, and be sure to set a flag when unlocked, so you don't count every tick. */
		{
			return CalamityWorldPreTrailer.downedCLAM && CalamityWorldPreTrailer.downedDesertScourge;
		}

		public override List<string> SetNPCNameList() => new List<string>() {this.GetLocalizedValue("Name.Amidias")};

		public override void AI()
		{
			NPC.breath += 2;
		}

		public override string GetChat()
		{
			IList<string> dialogue = new List<string>();
			Player player = Main.player[Main.myPlayer];

			if (NPC.homeless)
				return this.GetLocalizedValue("Chat.Homeless" + Main.rand.Next(1, 2 + 1));
			if (Main.dayTime)
			{
				dialogue.Add(this.GetLocalizedValue("Chat.Day1"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day2"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day3"));
				dialogue.Add(this.GetLocalizedValue("Chat.Day4"));
			}
			else
			{
				dialogue.Add(this.GetLocalizedValue("Chat.Night1"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night2"));
				dialogue.Add(this.GetLocalizedValue("Chat.Night3"));
			}

			int partyGirl = NPC.FindFirstNPC(NPCID.PartyGirl);
			if (partyGirl != -1)
			{
				dialogue.Add(this.GetLocalization("Chat.PartyGirl").Format(Main.npc[partyGirl].GivenName));
			}

			int lilBitch = NPC.FindFirstNPC(NPCID.Angler);
			if (lilBitch != -1)
			{
				dialogue.Add(this.GetLocalization("Chat.Angler1").Format(Main.npc[lilBitch].GivenName));
				dialogue.Add(this.GetLocalization("Chat.Angler2").Format(Main.npc[lilBitch].GivenName));
			}

			int cirrus = NPC.FindFirstNPC(Mod.Find<ModNPC>("FAP").Type);
			if (cirrus != -1)
				dialogue.Add(this.GetLocalization("Chat.DrunkPrincess").Format(Main.npc[cirrus].GivenName));

			if (Main.bloodMoon)
				dialogue.Add(this.GetLocalizedValue("Chat.BloodMoon"));

			/*
			int yharim = NPC.FindFirstNPC(NPCID.Yharim);
			if (yharim != -1)
			{
				dialogue.Add("Oh, Yharim... did he ever realize what he was doing? He seems so...calm, as if his rage had been satiated.");
			}*/

			if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenPet)
				dialogue.Add(this.GetLocalizedValue("Chat.SirenPet"));

			if ((Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobs && !Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsHide) ||
				(Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsAlt && !Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsAltHide))
				dialogue.Add(this.GetLocalizedValue("Chat.Siren"));

			if (Main.hardMode)
			{
				dialogue.Add(this.GetLocalizedValue("Chat.Hardmode1"));
				dialogue.Add(this.GetLocalizedValue("Chat.Hardmode2"));
			}

			if (NPC.downedMoonlord)
			{
				dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated3"));
			}

			if (CalamityWorldPreTrailer.downedDoG)
				dialogue.Add(this.GetLocalizedValue("Chat.DoGDefeated"));

			/*if (CalamityWorld.downedYharon)
			{
				dialogue.Add("I'm worried for Lord Yharim. He was not in a particular good mood once we found out you defeated his close friend.");
			}*/

			return dialogue[Main.rand.Next(dialogue.Count)];
		}

		public string Lore()
		{
			IList<string> dialogue = new List<string>();
			string worldEvil = Language.GetTextValue("LegacyMisc." + (WorldGen.crimson ? 102 : 101));

			if (CalamityWorldPreTrailer.downedYharon)
			{
				dialogue.Add(this.GetLocalizedValue("Help.Yharon1"));
				dialogue.Add(this.GetLocalizedValue("Help.Yharon2"));
				dialogue.Add(this.GetLocalizedValue("Help.Yharon3"));
			}
			else if (CalamityWorldPreTrailer.downedDoG)
			{
				dialogue.Add(this.GetLocalizedValue("Help.DoGDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Help.DoGDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Help.DoGDefeated3"));
				dialogue.Add(this.GetLocalizedValue("Help.DoGDefeated4"));
			}
			else if (CalamityWorldPreTrailer.downedProvidence)
			{
				dialogue.Add(this.GetLocalizedValue("Help.ProvidenceDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Help.ProvidenceDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Help.ProvidenceDefeated3"));
			}
			else if (NPC.downedMoonlord)
			{
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated3"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated4"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated5"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated6"));
				dialogue.Add(this.GetLocalizedValue("Help.MoonLordDefeated7"));
			}
			else if (NPC.downedGolemBoss)
			{
				dialogue.Add(this.GetLocalizedValue("Help.GolemDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Help.GolemDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Help.GolemDefeated3"));
			}
			else if (CalamityWorldPreTrailer.downedCryogen)
			{
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated1"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated2"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated3"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated4"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated5"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated6"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated7"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated8"));
				dialogue.Add(this.GetLocalizedValue("Help.CryogenDefeated9"));
			}
			else if (Main.hardMode)
			{
				dialogue.Add(this.GetLocalizedValue("Help.Hardmode"));
			}
			else
			{
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode1"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode2"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode3"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode4"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode5"));
				dialogue.Add(this.GetLocalization("Help.PreHardmode6").Format(worldEvil));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode7"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode8"));
				dialogue.Add(this.GetLocalizedValue("Help.PreHardmode9"));
				dialogue.Add(this.GetLocalization("Help.PreHardmode10").Format(worldEvil));
			}

			return dialogue[Main.rand.Next(dialogue.Count)];

		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
			button2 = Language.GetTextValue("LegacyInterface.51");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
			{
				shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Lore();
				Player player = Main.player[Main.myPlayer];
				player.AddBuff(Mod.Find<ModBuff>("AmidiasBlessing").Type, 36000);
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new(Type);
			shop.Add(ModContent.ItemType<Shellshooter>())
				.Add(ModContent.ItemType<SnapClam>())
				.Add(ModContent.ItemType<SandDollar>())
				.Add(ModContent.ItemType<Waywasher>())
				.Add(ModContent.ItemType<CoralCannon>())
				.Add(ModContent.ItemType<UrchinFlail>())
				.Add(ModContent.ItemType<AmidiasTrident>())
				.Add(ModContent.ItemType<MagicalConch>())
				.AddWithCustomValue(ItemID.TruffleWorm, Item.buyPrice(0, 40, 0, 0), Condition.DownedDukeFishron)
				.Register();
		}

		public override void HitEffect(NPC.HitInfo hit)
		{
			if (NPC.life <= 0)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					Gore.NewGore(NPC.GetSource_FromThis(null), NPC.position, NPC.velocity,
						Mod.Find<ModGore>("Amidias").Type, 1f);
					Gore.NewGore(NPC.GetSource_FromThis(null), NPC.position, NPC.velocity,
						Mod.Find<ModGore>("Amidias2").Type, 1f);
					Gore.NewGore(NPC.GetSource_FromThis(null), NPC.position, NPC.velocity,
						Mod.Find<ModGore>("Amidias3").Type, 1f);
					Gore.NewGore(NPC.GetSource_FromThis(null), NPC.position, NPC.velocity,
						Mod.Find<ModGore>("Amidias4").Type, 1f);
				}
			}
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 30;
			knockback = 2f;
		}

		public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
		{
			cooldown = 5;
		}

		public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
		{
			projType = Mod.Find<ModProjectile>("SnapClamProj").Type;
			attackDelay = 1;
		}

		public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
		{
			multiplier = 16f;
			gravityCorrection = 10f;
		}
	}
}