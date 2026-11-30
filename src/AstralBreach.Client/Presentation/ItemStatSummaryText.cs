using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The stats a piece of gear grants, as one line under its name, e.g. "+2 ATK · +10% CRIT". The armory, the vault and
/// the deck viewer's stash all describe gear with it, so every screen lists the same stats for the same item.
/// </summary>
public static class ItemStatSummaryText
{
    /// <summary>Each stat <paramref name="item"/> grants, joined with " · "; empty for an item that grants none.</summary>
    public static string For(ItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        var parts = new List<string>();
        if (item.BonusMaxHp != 0) parts.Add($"+{item.BonusMaxHp} HP");
        if (item.BonusAttack != 0) parts.Add($"+{item.BonusAttack} ATK");
        if (item.BonusFlux != 0) parts.Add($"+{item.BonusFlux} FLX");
        if (item.BonusArmor != 0) parts.Add($"+{item.BonusArmor} ARM");
        if (item.StartingShield != 0) parts.Add($"+{item.StartingShield} SHD");
        if (item.BonusHaste > 0.0) parts.Add($"+{item.BonusHaste:0.##} HST");
        if (item.BonusCritChance > 0.0) parts.Add($"+{item.BonusCritChance * 100:0}% CRIT");
        if (item.BonusLeech > 0.0) parts.Add($"+{item.BonusLeech * 100:0}% LCH");
        if (item.BonusManaRegen > 0.0) parts.Add($"+{item.BonusManaRegen:0.##} MP/s");
        if (item.StartingManaPercent > 0.0) parts.Add($"+{item.StartingManaPercent * 100:0}% START MP");
        if (item.ThornsDamage != 0) parts.Add($"+{item.ThornsDamage} THRN");
        if (item.ExecuteThresholdPercent > 0.0) parts.Add($"{item.ExecuteThresholdPercent * 100:0}% EXEC");
        return string.Join(" · ", parts);
    }
}
