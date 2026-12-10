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
        StatModifierText.AppendCore(parts, bonuses);
        StatModifierText.AddInt(parts, item.Opening.StartingShield, "SHD");
        if (bonuses.Haste > 0.0) StatModifierText.AddDecimal(parts, bonuses.Haste, "HST");
        if (bonuses.CritChance > 0.0) StatModifierText.AddPercent(parts, bonuses.CritChance, "CRIT");
        if (bonuses.Leech > 0.0) StatModifierText.AddPercent(parts, bonuses.Leech, "LEECH");
        if (bonuses.ManaRegen > 0.0) StatModifierText.AddDecimal(parts, bonuses.ManaRegen, "MANA/s");
        if (item.Opening.StartingManaPercent > 0.0) StatModifierText.AddPercent(parts, item.Opening.StartingManaPercent, "START MANA");
        StatModifierText.AddInt(parts, item.Passives.ThornsDamage, "THORNS");
        if (item.Passives.ExecuteThresholdPercent > 0.0) StatModifierText.AddPercent(parts, item.Passives.ExecuteThresholdPercent, "EXEC", signed: false);
        return string.Join(" · ", parts);
    }
}
