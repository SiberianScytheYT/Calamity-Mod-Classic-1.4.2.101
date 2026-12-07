using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace CalamityModClassicPreTrailer.NPCs.LootConditions.MiscConditions;

public class ArmageddonDropRuleCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => CalamityWorldPreTrailer.armageddon;
    public bool CanShowItemDropInUI() => CalamityWorldPreTrailer.armageddon;
    public string GetConditionDescription() => null;
}

public class DeathCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => CalamityWorldPreTrailer.death;
        
    public bool CanShowItemDropInUI() => CalamityWorldPreTrailer.death;
        
    public string GetConditionDescription() => null;
}

public class DefiledCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => CalamityWorldPreTrailer.defiled;
        
    public bool CanShowItemDropInUI() => CalamityWorldPreTrailer.defiled;
        
    public string GetConditionDescription() => null;
}

public class FVodkaCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => info.player.GetModPlayer<CalamityPlayerPreTrailer>().fabsolVodka;

    public bool CanShowItemDropInUI() => true;
        
    public string GetConditionDescription() => null;
}

public class HardcorePlayerCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => info.player.difficulty == 2;
    public bool CanShowItemDropInUI() => true;
    public string GetConditionDescription() => Language.GetTextValue("Mods.CalamityModClassicPreTrailer.Misc.LootConditions.HardcorePlayerCondition");
}

public class RevCondition : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => CalamityWorldPreTrailer.revenge;
        
    public bool CanShowItemDropInUI() => CalamityWorldPreTrailer.revenge;
        
    public string GetConditionDescription() => null;
}