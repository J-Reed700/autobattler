using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Domain.Content;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>What every screen calls a breach depth and the rules it puts in force.</summary>
public static class BreachDepthText
{
    // The standard breach has no rule of its own, so its line says the campaign is unchanged; the acts it names are the run's.
    private static readonly string StandardRules =
        $"Standard campaign rules across Acts {Amount(RuleFigures.Current.Run.FirstAct)}–{Amount(RuleFigures.Current.Run.LastAct)}.";

    /// <summary>The depth's name: the standard breach, or the rule the depth added last.</summary>
    public static string Title(BreachDepthModifiers depth)
    {
        ArgumentNullException.ThrowIfNull(depth);
        return depth.ActiveRules.Count == 0 ? "Standard Breach" : RuleTitle(depth.ActiveRules[^1]);
    }

    /// <summary>The depth spelled out with its name, e.g. "Breach Depth 3 (Volatile Economy)".</summary>
    public static string Named(BreachDepthModifiers depth) =>
        string.Create(CultureInfo.InvariantCulture, $"Breach Depth {depth.Depth} ({Title(depth)})");

    /// <summary>The depth's badge, e.g. "DEPTH 3".</summary>
    public static string Badge(int depth) => string.Create(CultureInfo.InvariantCulture, $"DEPTH {depth}");

    /// <summary>The depth's badge and title, e.g. "DEPTH 3 — VOLATILE ECONOMY".</summary>
    public static string BadgeWithTitle(BreachDepthModifiers depth) => $"{Badge(depth.Depth)} — {Title(depth).ToUpperInvariant()}";

    /// <summary>The depth's short tag and title, e.g. "D3 VOLATILE ECONOMY".</summary>
    public static string Compact(BreachDepthModifiers depth)
    {
        ArgumentNullException.ThrowIfNull(depth);
        return string.Create(CultureInfo.InvariantCulture, $"D{depth.Depth} {Title(depth).ToUpperInvariant()}");
    }

    /// <summary>The depth's rules as sentences, in depth order, joined with a space.</summary>
    public static string Rules(BreachDepthModifiers depth)
    {
        ArgumentNullException.ThrowIfNull(depth);
        return depth.ActiveRules.Count == 0
            ? StandardRules
            : string.Join(" ", depth.ActiveRules.Select(rule => Sentence(rule, depth)));
    }

    /// <summary>The tooltip of a depth's badge: its title, then its rules.</summary>
    public static string Tooltip(BreachDepthModifiers depth) => $"{Title(depth)}: {Rules(depth)}";

    /// <summary>The line the run setup shows under its depth stepper.</summary>
    public static string SetupRules(BreachDepthModifiers depth) =>
        string.Create(CultureInfo.InvariantCulture, $"Breach Depth {depth.Depth}: ") + Rules(depth);

    /// <summary>The line the run end shows under its commendation.</summary>
    public static string ActiveModifiers(BreachDepthModifiers depth) => $"Active Depth Modifiers: {Rules(depth)}";

    private static string RuleTitle(BreachDepthRuleKind rule) => rule switch
    {
        BreachDepthRuleKind.ReinforcedVanguard => "Reinforced Vanguard",
        BreachDepthRuleKind.HardenedOrdnance => "Hardened Ordnance",
        BreachDepthRuleKind.VolatileEconomy => "Volatile Economy",
        BreachDepthRuleKind.AcceleratedWaves => "Accelerated Waves",
        BreachDepthRuleKind.AstralSingularity => "Astral Singularity",
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Not a breach depth rule.")
    };

    private static string Sentence(BreachDepthRuleKind rule, BreachDepthModifiers depth) => rule switch
    {
        BreachDepthRuleKind.ReinforcedVanguard => $"Enemies gain +{PercentOver(depth.Enemies.HpMultiplier)}% Max HP.",
        BreachDepthRuleKind.HardenedOrdnance => $"Enemies gain +{PercentOver(depth.Enemies.DamageMultiplier)}% Attack & Flux.",
        BreachDepthRuleKind.VolatileEconomy =>
            $"Void Market prices +{PercentOver(depth.ShopPriceMultiplier)}%; start with {Amount(depth.Start.SalvageDelta)} Salvage.",
        BreachDepthRuleKind.AcceleratedWaves =>
            $"Reinforcement waves (Pulse {Amount(ReinforcementWaves.FirstHastenedPulse)}+) arrive " +
            $"{Amount(depth.Enemies.WavePulseReduction)} Pulse sooner.",
        BreachDepthRuleKind.AstralSingularity =>
            $"Elites & Bosses gain +{PercentOver(depth.Enemies.EliteBossHpBonusMultiplier)}% HP & " +
            $"{PercentUnder(depth.Enemies.EliteBossCooldownMultiplier)}% shorter attack cooldowns; " +
            $"Commander {Amount(depth.Start.CommanderMaxHpDelta)} Max HP.",
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Not a breach depth rule.")
    };
}
