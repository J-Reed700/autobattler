using System.Collections.Immutable;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Cumulative difficulty modifiers for Breach Depth ascension levels (0..5).
/// </summary>
/// <param name="Depth">The breach depth these modifiers are for.</param>
/// <param name="Enemies">How much tougher and sooner the enemies come.</param>
/// <param name="Start">How much less a run starts with.</param>
/// <param name="ShopPriceMultiplier">What the Void Market's prices are multiplied by.</param>
/// <param name="ScoreMultiplierPercent">Expedition score multiplier in percent for this depth.</param>
/// <param name="ActiveRules">The rules in force at the depth, in depth order; their figures are the modifiers above.</param>
public sealed record BreachDepthModifiers(
    int Depth,
    BreachEnemyModifiers Enemies,
    BreachStartModifiers Start,
    double ShopPriceMultiplier,
    int ScoreMultiplierPercent,
    IReadOnlyList<BreachDepthRuleKind> ActiveRules)
{
    public const int MinBreachDepth = 0;
    public const int MaxBreachDepth = 5;

    private static readonly ImmutableArray<BreachDepthModifiers> Presets = BuildPresets();

    /// <summary>Every playable breach depth in ascending order.</summary>
    public static ImmutableArray<BreachDepthModifiers> All => Presets;

    /// <summary>Every playable breach depth number in ascending order.</summary>
    public static ImmutableArray<int> AllDepths { get; } = [.. Presets.Select(static preset => preset.Depth)];

    /// <summary>The lowest breach depth at which <see cref="BreachDepthRuleKind.AstralSingularity"/> takes effect.</summary>
    public static int AstralSingularityDepth { get; } = DepthOf(BreachDepthRuleKind.AstralSingularity);

    /// <summary>The lowest breach depth at which <paramref name="rule"/> takes effect.</summary>
    /// <exception cref="ArgumentOutOfRangeException">No playable breach depth enables <paramref name="rule"/>.</exception>
    public static int DepthOf(BreachDepthRuleKind rule)
    {
        foreach (BreachDepthModifiers preset in Presets)
        {
            if (preset.ActiveRules.Contains(rule))
            {
                return preset.Depth;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(rule), rule, $"No breach depth enables rule '{rule}'.");
    }

    /// <summary>The depths a run is played at, in words, for a refusal of any other depth to give as its reason.</summary>
    public static string PlayedRange { get; } = $"a run is played at breach depth {MinBreachDepth} to {MaxBreachDepth}";

    /// <summary>Whether <paramref name="depth"/> is one of the depths a run can be played at.</summary>
    public static bool IsBreachDepth(int depth) => depth is >= MinBreachDepth and <= MaxBreachDepth;

    /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is not a depth a run is played at.</exception>
    public static BreachDepthModifiers ForDepth(int depth) => IsBreachDepth(depth)
        ? Presets[depth]
        : throw new ArgumentOutOfRangeException(nameof(depth), depth, $"{depth} is not a breach depth; {PlayedRange}.");

    /// <summary>The standard breach, then each depth as the one before it with the next rule applied.</summary>
    private static ImmutableArray<BreachDepthModifiers> BuildPresets()
    {
        ImmutableArray<BreachDepthModifiers>.Builder presets =
            ImmutableArray.CreateBuilder<BreachDepthModifiers>(MaxBreachDepth - MinBreachDepth + 1);
        ImmutableArray<BreachDepthRuleKind> activeRules = [];
        BreachDepthModifiers preset = BreachDepthRules.Standard;
        presets.Add(preset);
        foreach (BreachDepthRule rule in BreachDepthRules.Deeper)
        {
            activeRules = activeRules.Add(rule.Kind);
            preset = rule.ApplyTo(preset, activeRules);
            presets.Add(preset);
        }

        // MoveToImmutable throws unless there is exactly one preset per depth from MinBreachDepth to MaxBreachDepth.
        return presets.MoveToImmutable();
    }
}
