using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The forge camp worded from the run snapshot: the rest's repair from the forge-rest data the commander carries, so
/// retuning the rest changes every line, and the upgrade offered only while a deck card can still take one.
/// </summary>
public static class ForgeCampText
{
    /// <summary>The rest's tooltip on the forge's tab, e.g. "Restore +30% Max HP".</summary>
    public static string RestTooltip(ForgeRestSnapshot rest) => $"Restore {Repair(rest)}";

    /// <summary>What the rest repairs and the hull it would leave the commander with.</summary>
    public static string RestDetail(RunCommanderSnapshot commander)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ForgeRestSnapshot rest = commander.ForgeRest;
        int gain = Math.Max(0, rest.HpAfter - commander.CurrentHp);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Forge drones mend your Commander's hull for {Repair(rest)} (+{rest.Heal} HP).\n" +
            $"Projected Hull: {commander.CurrentHp} → {rest.HpAfter} / {commander.MaxHp} (+{gain} HP)");
    }

    /// <summary>The forge as the map's preview offers it: the rest, an upgrade while a deck card can take one, and an enchant.</summary>
    public static string MapPreview(ForgeRestSnapshot rest, IEnumerable<RunCardSnapshot> deck) =>
        CardUpgradeText.AnyCardCanTakeOne(deck)
            ? $"Repair Hull ({Repair(rest)}), Upgrade a Card, or Enchant a Unit/Banner."
            : $"Repair Hull ({Repair(rest)}) or Enchant a Unit/Banner.";

    /// <summary>The share of max HP the rest repairs, e.g. "+30% Max HP".</summary>
    private static string Repair(ForgeRestSnapshot rest)
    {
        ArgumentNullException.ThrowIfNull(rest);
        return string.Create(CultureInfo.InvariantCulture, $"+{rest.MaxHpPercent}% Max HP");
    }
}
