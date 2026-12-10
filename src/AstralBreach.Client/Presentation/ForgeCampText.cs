using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The Astral Foundry worded from the run snapshot: the rest's repair from the forge-rest data the commander carries, so
/// retuning the rest changes every line, and the upgrade offered only while a deck card can still take one.
/// </summary>
public static class ForgeCampText
{
    /// <summary>The rest's tooltip on the foundry's tab, e.g. "Restore +N% Max HP".</summary>
    public static string RestTooltip(ForgeRestSnapshot rest) => $"Restore {Repair(rest)}";

    /// <summary>What the rest repairs and the hull it would leave the commander with.</summary>
    public static string RestDetail(RunCommanderSnapshot commander)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ForgeRestSnapshot rest = commander.ForgeRest;
        int gain = Math.Max(0, rest.HpAfter - commander.CurrentHp);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Foundry drones mend your Commander's hull for {Repair(rest)} (+{rest.Heal} HP).\n" +
            $"Projected Hull: {commander.CurrentHp} → {rest.HpAfter} / {commander.MaxHp} (+{gain} HP)");
    }

    /// <summary>The forge as the map's preview offers it: rest, upgrade (while eligible), enchant, or ascend a unit.</summary>
    public static string MapPreview(ForgeRestSnapshot rest, IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.AnyCardCanTakeOne(deck)
            ? $"Repair Hull ({Repair(rest)}), Upgrade a Card, Enchant a Unit/Banner, or Ascend a Unit."
            : $"Repair Hull ({Repair(rest)}), Enchant a Unit/Banner, or Ascend a Unit.";

    /// <summary>The share of max HP the rest repairs, e.g. "+N% Max HP".</summary>
    private static string Repair(ForgeRestSnapshot rest)
    {
        ArgumentNullException.ThrowIfNull(rest);
        return string.Create(CultureInfo.InvariantCulture, $"+{rest.MaxHpPercent}% Max HP");
    }
}
