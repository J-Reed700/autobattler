using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;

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
        StatModifier bonuses = item.StatBonuses;
        if (bonuses.MaxHp != 0) parts.Add($"+{bonuses.MaxHp} HP");
        if (bonuses.Attack != 0) parts.Add($"+{bonuses.Attack} ATK");
        if (bonuses.Flux != 0) parts.Add($"+{bonuses.Flux} FLX");
        if (bonuses.Armor != 0) parts.Add($"+{bonuses.Armor} ARM");
        if (item.Opening.StartingShield != 0) parts.Add($"+{item.Opening.StartingShield} SHD");
        if (bonuses.Haste > 0.0) parts.Add($"+{bonuses.Haste:0.##} HST");
        if (bonuses.CritChance > 0.0) parts.Add($"+{bonuses.CritChance * 100:0}% CRIT");
        if (bonuses.Leech > 0.0) parts.Add($"+{bonuses.Leech * 100:0}% LCH");
        if (bonuses.ManaRegen > 0.0) parts.Add($"+{bonuses.ManaRegen:0.##} MP/s");
        if (item.Opening.StartingManaPercent > 0.0) parts.Add($"+{item.Opening.StartingManaPercent * 100:0}% START MP");
        if (item.Passives.ThornsDamage != 0) parts.Add($"+{item.Passives.ThornsDamage} THRN");
        if (item.Passives.ExecuteThresholdPercent > 0.0) parts.Add($"{item.Passives.ExecuteThresholdPercent * 100:0}% EXEC");
        return string.Join(" · ", parts);
    }
}
