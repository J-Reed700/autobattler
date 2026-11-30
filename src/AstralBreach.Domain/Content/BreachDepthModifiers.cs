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

    private static ImmutableArray<BreachDepthModifiers> BuildPresets()
    {
        const string rule1 = "Enemies gain +12% Max HP.";
        const string rule2 = "Enemies gain +12% Attack Damage.";
        const string rule3 = "Void Market prices +15%; start with -15 Salvage.";
        const string rule4 = "Reinforcement waves (Pulse 3+) arrive 1 Pulse sooner.";
        const string rule5 = "Elites & Bosses gain +15% HP & Attack Speed; Commander -10 Max HP.";

        return
        [
            new BreachDepthModifiers(
                Depth: 0,
                Title: "Standard Breach",
                EnemyHpMultiplier: 1.0,
                EnemyDamageMultiplier: 1.0,
                ShopPriceMultiplier: 1.0,
                StartingSalvageDelta: 0,
                WavePulseReduction: 0,
                EliteBossHpBonusMultiplier: 1.0,
                EliteBossCooldownMultiplier: 1.0,
                StartingCommanderMaxHpDelta: 0,
                ActiveRuleSummaries: ["Standard campaign rules across Acts 1–3."]),
            new BreachDepthModifiers(
                Depth: 1,
                Title: "Reinforced Vanguard",
                EnemyHpMultiplier: 1.12,
                EnemyDamageMultiplier: 1.0,
                ShopPriceMultiplier: 1.0,
                StartingSalvageDelta: 0,
                WavePulseReduction: 0,
                EliteBossHpBonusMultiplier: 1.0,
                EliteBossCooldownMultiplier: 1.0,
                StartingCommanderMaxHpDelta: 0,
                ActiveRuleSummaries: [rule1]),
            new BreachDepthModifiers(
                Depth: 2,
                Title: "Hardened Ordnance",
                EnemyHpMultiplier: 1.12,
                EnemyDamageMultiplier: 1.12,
                ShopPriceMultiplier: 1.0,
                StartingSalvageDelta: 0,
                WavePulseReduction: 0,
                EliteBossHpBonusMultiplier: 1.0,
                EliteBossCooldownMultiplier: 1.0,
                StartingCommanderMaxHpDelta: 0,
                ActiveRuleSummaries: [rule1, rule2]),
            new BreachDepthModifiers(
                Depth: 3,
                Title: "Volatile Economy",
                EnemyHpMultiplier: 1.12,
                EnemyDamageMultiplier: 1.12,
                ShopPriceMultiplier: 1.15,
                StartingSalvageDelta: -15,
                WavePulseReduction: 0,
                EliteBossHpBonusMultiplier: 1.0,
                EliteBossCooldownMultiplier: 1.0,
                StartingCommanderMaxHpDelta: 0,
                ActiveRuleSummaries: [rule1, rule2, rule3]),
            new BreachDepthModifiers(
                Depth: 4,
                Title: "Accelerated Waves",
                EnemyHpMultiplier: 1.12,
                EnemyDamageMultiplier: 1.12,
                ShopPriceMultiplier: 1.15,
                StartingSalvageDelta: -15,
                WavePulseReduction: 1,
                EliteBossHpBonusMultiplier: 1.0,
                EliteBossCooldownMultiplier: 1.0,
                StartingCommanderMaxHpDelta: 0,
                ActiveRuleSummaries: [rule1, rule2, rule3, rule4]),
            new BreachDepthModifiers(
                Depth: 5,
                Title: "Astral Singularity",
                EnemyHpMultiplier: 1.12,
                EnemyDamageMultiplier: 1.12,
                ShopPriceMultiplier: 1.15,
                StartingSalvageDelta: -15,
                WavePulseReduction: 1,
                EliteBossHpBonusMultiplier: 1.15,
                EliteBossCooldownMultiplier: 0.85,
                StartingCommanderMaxHpDelta: -10,
                ActiveRuleSummaries: [rule1, rule2, rule3, rule4, rule5])
        ];
    }
}
