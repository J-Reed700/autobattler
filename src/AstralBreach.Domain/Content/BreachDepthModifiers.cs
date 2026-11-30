using System.Collections.Immutable;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Cumulative difficulty modifiers for Breach Depth ascension levels (0..5).
/// </summary>
public sealed record BreachDepthModifiers(
    int Depth,
    string Title,
    double EnemyHpMultiplier,
    double EnemyDamageMultiplier,
    double ShopPriceMultiplier,
    int StartingSalvageDelta,
    int WavePulseReduction,
    double EliteBossHpBonusMultiplier,
    double EliteBossCooldownMultiplier,
    int StartingCommanderMaxHpDelta,
    IReadOnlyList<string> ActiveRuleSummaries)
{
    public const int MinBreachDepth = 0;
    public const int MaxBreachDepth = 5;

    private static readonly ImmutableArray<BreachDepthModifiers> Presets = BuildPresets();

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
        ImmutableArray<string> activeRuleSummaries = [];
        BreachDepthModifiers preset = BreachDepthRules.Standard;
        presets.Add(preset);
        foreach (BreachDepthRule rule in BreachDepthRules.Deeper)
        {
            activeRuleSummaries = activeRuleSummaries.Add(rule.Summary);
            preset = rule.ApplyTo(preset, activeRuleSummaries);
            presets.Add(preset);
        }

        // MoveToImmutable throws unless there is exactly one preset per depth from MinBreachDepth to MaxBreachDepth.
        return presets.MoveToImmutable();
    }
}
