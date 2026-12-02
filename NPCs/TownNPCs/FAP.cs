using System.Collections.Generic;
using CalamityModClassicPreTrailer.Items.FabsolStuff;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.Localization;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityModClassicPreTrailer.NPCs.TownNPCs
{
    [AutoloadHead]
    public class FAP : ModNPC
	{
        public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Drunk Princess");

            Main.npcFrameCount[NPC.type] = 25;
            NPCID.Sets.ExtraFramesCount[NPC.type] = 9;
            NPCID.Sets.AttackFrameCount[NPC.type] = 4;
            NPCID.Sets.DangerDetectRange[NPC.type] = 400;
            NPCID.Sets.AttackType[NPC.type] = 0;
            NPCID.Sets.AttackTime[NPC.type] = 60;
            NPCID.Sets.AttackAverageChance[NPC.type] = 15;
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
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
                new FlavorTextBestiaryInfoElement("Mods.CalamityModClassicPreTrailer.Bestiary.DrunkPrincess")
            });
        }
        
        public override bool CanTownNPCSpawn(int numTownNPCs)/* tModPorter Suggestion: Copy the implementation of NPC.SpawnAllowed_Merchant in vanilla if you to count money, and be sure to set a flag when unlocked, so you don't count every tick. */
        {
            for (int k = 0; k < 255; k++)
            {
                Player player = Main.player[k];
                if (player.active)
                {
                    for (int j = 0; j < player.inventory.Length; j++)
                    {
                        if (player.inventory[j].type == Mod.Find<ModItem>("FabsolsVodka").Type)
                        {
                            return Main.hardMode;
                        }
                    }
                }
            }
            return false;
        }

        public override List<string> SetNPCNameList() => new List<string>() {this.GetLocalizedValue("Name.Cirrus")};

        public override string GetChat()
        {
            if (CalamityWorldPreTrailer.bossRushActive)
                return this.GetLocalizedValue("Chat.BossRush");

            if (NPC.homeless)
            {
                this.GetLocalizedValue("Chat.Homeless" + Main.rand.Next(1, 2 + 1));
            }

            if (Main.bloodMoon)
            {
                int random = Main.rand.Next(4);
                if (random == 0)
                {
                    return this.GetLocalizedValue("Chat.BloodMoon1");
                }
                else if (random == 1)
                {
                    return this.GetLocalizedValue("Chat.BloodMoon2");
                }
                else if (random == 2)
                {
                    return this.GetLocalizedValue("Chat.BloodMoon3");
                }
                else
                {
                    Main.player[Main.myPlayer].Hurt(PlayerDeathReason.ByOther(4), Main.player[Main.myPlayer].statLife / 2, -Main.player[Main.myPlayer].direction, false, false, 0, false);
                    return this.GetLocalizedValue("Chat.BloodMoonSlap");
                }
            }

            if (CalamityGlobalNPC.AnyBossNPCS())
                return this.GetLocalizedValue("Chat.BossAlive");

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
                dialogue.Add(this.GetLocalization("Chat.Night5").Format(Main.player[Main.myPlayer].name));
                dialogue.Add(this.GetLocalizedValue("Chat.Night6"));
            }
            
            dialogue.Add(this.GetLocalizedValue("Chat.Normal1"));
            dialogue.Add(this.GetLocalizedValue("Chat.Normal2"));

            if (BirthdayParty.PartyIsUp)
                dialogue.Add(this.GetLocalizedValue("Chat.Party"));

            if (Main.invasionType == 4)
                dialogue.Add(this.GetLocalizedValue("Chat.Martians"));

            if (CalamityWorldPreTrailer.downedCryogen)
                dialogue.Add(this.GetLocalizedValue("Chat.CryogenDefeated"));

            if (CalamityWorldPreTrailer.downedLeviathan)
                dialogue.Add(this.GetLocalizedValue("Chat.LeviathanDefeated"));

            if (NPC.downedMoonlord)
            {
                dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated1"));
                dialogue.Add(this.GetLocalizedValue("Chat.MoonLordDefeated2"));
                if (Main.raining)
                {
                    dialogue.Add(this.GetLocalizedValue("Chat.AcidRain"));
                }
            }

            if (CalamityWorldPreTrailer.downedPolterghast)
                dialogue.Add(this.GetLocalizedValue("Chat.PolterghastDefeated"));

            if (CalamityWorldPreTrailer.downedDoG)
                dialogue.Add(this.GetLocalizedValue("Chat.PolterghastDefeated"));

            int tavernKeep = NPC.FindFirstNPC(NPCID.DD2Bartender);
            if (tavernKeep != -1)
            {
                dialogue.Add(this.GetLocalization("Chat.Tavernkeep1").Format(Main.npc[tavernKeep].GivenName));
                dialogue.Add(this.GetLocalization("Chat.Tavernkeep2").Format(Main.npc[tavernKeep].GivenName));
            }

            int dryad = NPC.FindFirstNPC(NPCID.Dryad);
            if (dryad != -1)
                dialogue.Add(this.GetLocalization("Chat.Dryad").Format(Main.npc[dryad].GivenName));

            int permadong = NPC.FindFirstNPC(Mod.Find<ModNPC>("DILF").Type);
            if (permadong != -1)
                dialogue.Add(this.GetLocalization("Chat.Archmage").Format(Main.npc[permadong].GivenName));

            int waifu = NPC.FindFirstNPC(NPCID.Stylist);
            if (waifu != -1)
            {
                dialogue.Add(this.GetLocalization("Chat.Stylist1").Format(Main.npc[waifu].GivenName));
                dialogue.Add(this.GetLocalization("Chat.Stylist2").Format(Main.npc[waifu].GivenName));
                dialogue.Add(this.GetLocalization("Chat.Stylist3").Format(Main.npc[waifu].GivenName));
            }

            if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().chibii)
                dialogue.Add(this.GetLocalizedValue("Chat.Chibii"));

            if ((Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobs && !Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsHide) ||
                (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsAlt && !Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().sirenBoobsAltHide))
                dialogue.Add(this.GetLocalizedValue("Chat.Siren"));

            if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().fabsolVodka)
                dialogue.Add(this.GetLocalizedValue("Chat.Vodka"));

            if (Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().fab)
            {
                dialogue.Add(this.GetLocalizedValue("Chat.Alicorn1"));
                dialogue.Add(this.GetLocalizedValue("Chat.Alicorn2"));
                dialogue.Add(this.GetLocalizedValue("Chat.Alicorn3"));
            }

			int donorAmt = CalamityModClassicPreTrailer.donatorList.Count;
			string firstDonor = CalamityModClassicPreTrailer.donatorList[Main.rand.Next(donorAmt)];

			string secondDonor = CalamityModClassicPreTrailer.donatorList[Main.rand.Next(donorAmt)];
			while (secondDonor == firstDonor)
				secondDonor = CalamityModClassicPreTrailer.donatorList[Main.rand.Next(donorAmt)];

			string thirdDonor = CalamityModClassicPreTrailer.donatorList[Main.rand.Next(donorAmt)];
			while (thirdDonor == firstDonor || thirdDonor == secondDonor)
				thirdDonor = CalamityModClassicPreTrailer.donatorList[Main.rand.Next(donorAmt)];

			dialogue.Add(this.GetLocalization("Chat.DonorShoutout").Format(firstDonor, secondDonor, thirdDonor));

            return dialogue[Main.rand.Next(dialogue.Count)];
        }

		public string Death()
		{
			return this.GetLocalization("DeathCount").Format(Main.player[Main.myPlayer].GetModPlayer<CalamityPlayerPreTrailer>().deathCount);
		}

		public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28");
			button2 = this.GetLocalizedValue("DeathCountButton");
		}

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
			if (firstButton)
			{
                shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Death();
			}
		}
        public override void AddShops() //charges 50% extra than the original item value
        {
            NPCShop shop = new(Type);
            shop.AddWithCustomValue(ModContent.ItemType<GrapeBeer>(), Item.buyPrice(0, 1, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<RedWine>(), Item.buyPrice(0, 3, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Moonshine>(), Item.buyPrice(0, 5, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Vodka>(), Item.buyPrice(0, 5, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Whiskey>(), Item.buyPrice(0, 5, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Tequila>(), Item.buyPrice(0, 7, 50, 0))
            .AddWithCustomValue(ModContent.ItemType<Rum>(), Item.buyPrice(0, 7, 50, 0))
            .AddWithCustomValue(ModContent.ItemType<Fireball>(), Item.buyPrice(0, 10, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Everclear>(), Item.buyPrice(0, 10, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<FabsolsVodka>(), Item.buyPrice(0, 15, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<BloodyMary>(), Item.buyPrice(0, 15, 0, 0), Condition.BloodMoon)
            .AddWithCustomValue(ModContent.ItemType<StarBeamRye>(), Item.buyPrice(0, 20, 0, 0), new Condition("Mods.CalamityModClassicPreTrailer.Misc.Condition.downedStarGod",() =>  CalamityWorldPreTrailer.downedStarGod),Condition.TimeNight)
            .AddWithCustomValue(ModContent.ItemType<Screwdriver>(), Item.buyPrice(0, 25, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<MoscowMule>(), Item.buyPrice(0, 25, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<WhiteWine>(), Item.buyPrice(0, 25, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<EvergreenGin>(), Item.buyPrice(0, 25, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<CinnamonRoll>(), Item.buyPrice(0, 25, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<TequilaSunrise>(), Item.buyPrice(0, 30, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<CaribbeanRum>(), Item.buyPrice(0, 30, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<Margarita>(), Item.buyPrice(0, 35, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<BlueCandle>(), Item.buyPrice(2, 0, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<PinkCandle>(), Item.buyPrice(2, 0, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<PurpleCandle>(), Item.buyPrice(2, 0, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<YellowCandle>(), Item.buyPrice(2, 0, 0, 0))
            .AddWithCustomValue(ModContent.ItemType<OddMushroom>(), Item.buyPrice(3, 0, 0, 0))
            .Register();
		}

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = 15;
            knockback = 2f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 180;
            randExtraCooldown = 60;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = Mod.Find<ModProjectile>("FabRay").Type;
            attackDelay = 1;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 2f;
        }
    }
}
