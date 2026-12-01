using System.Collections.Immutable;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>
/// The breach depths a run is played at, 0 to 5: the standard rules, then each depth adding its rule. Every field of
/// every depth is written out as the game plays it, so building each depth from the one before it changes no value,
/// title or summary, nor the order of the summaries. A summary states what its rule's values do: the damage rule
/// raises enemy Attack and Flux alike, and the elite and boss cooldown multiplier of 0.85 shortens their attack
/// cooldowns by 15%, which is not a 15% rise in attack speed.
/// </summary>
public sealed class BreachDepthModifiersTests
{
    private const string StandardRule = "Standard campaign rules across Acts 1–3.";
    private const string Rule1 = "Enemies gain +12% Max HP.";
    private const string Rule2 = "Enemies gain +12% Attack & Flux.";
    private const string Rule3 = "Void Market prices +15%; start with -15 Salvage.";
    private const string Rule4 = "Reinforcement waves (Pulse 3+) arrive 1 Pulse sooner.";
    private const string Rule5 = "Elites & Bosses gain +15% HP & 15% shorter attack cooldowns; Commander -10 Max HP.";

    private static readonly ImmutableArray<BreachDepthModifiers> Expected =
    [
        new(0, "Standard Breach", 1.0, 1.0, 1.0, 0, 0, 1.0, 1.0, 0, [StandardRule]),
        new(1, "Reinforced Vanguard", 1.12, 1.0, 1.0, 0, 0, 1.0, 1.0, 0, [Rule1]),
        new(2, "Hardened Ordnance", 1.12, 1.12, 1.0, 0, 0, 1.0, 1.0, 0, [Rule1, Rule2]),
        new(3, "Volatile Economy", 1.12, 1.12, 1.15, -15, 0, 1.0, 1.0, 0, [Rule1, Rule2, Rule3]),
        new(4, "Accelerated Waves", 1.12, 1.12, 1.15, -15, 1, 1.0, 1.0, 0, [Rule1, Rule2, Rule3, Rule4]),
        new(5, "Astral Singularity", 1.12, 1.12, 1.15, -15, 1, 1.15, 0.85, -10, [Rule1, Rule2, Rule3, Rule4, Rule5]),
    ];

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void EachDepthIsTheStandardBreachWithItsRulesApplied(int depth)
    {
        BreachDepthModifiers expected = Expected[depth];
        BreachDepthModifiers actual = BreachDepthModifiers.ForDepth(depth);

        Assert.Equal(expected.Depth, actual.Depth);
        Assert.Equal(expected.Title, actual.Title);
        Assert.Equal(expected.EnemyHpMultiplier, actual.EnemyHpMultiplier);
        Assert.Equal(expected.EnemyDamageMultiplier, actual.EnemyDamageMultiplier);
        Assert.Equal(expected.ShopPriceMultiplier, actual.ShopPriceMultiplier);
        Assert.Equal(expected.StartingSalvageDelta, actual.StartingSalvageDelta);
        Assert.Equal(expected.WavePulseReduction, actual.WavePulseReduction);
        Assert.Equal(expected.EliteBossHpBonusMultiplier, actual.EliteBossHpBonusMultiplier);
        Assert.Equal(expected.EliteBossCooldownMultiplier, actual.EliteBossCooldownMultiplier);
        Assert.Equal(expected.StartingCommanderMaxHpDelta, actual.StartingCommanderMaxHpDelta);
        Assert.Equal(expected.ActiveRuleSummaries, actual.ActiveRuleSummaries);
    }

    [Fact]
    public void EveryDepthARunIsPlayedAtHasAPreset()
    {
        for (int depth = BreachDepthModifiers.MinBreachDepth; depth <= BreachDepthModifiers.MaxBreachDepth; depth++)
        {
            Assert.Equal(depth, BreachDepthModifiers.ForDepth(depth).Depth);
        }

        Assert.Equal(BreachDepthModifiers.MaxBreachDepth, Expected.Length - 1);
    }

    [Theory]
    [InlineData(BreachDepthModifiers.MinBreachDepth - 1)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth + 1)]
    public void ADepthNoRunIsPlayedAtHasNoModifiers(int depth)
    {
        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => BreachDepthModifiers.ForDepth(depth));

        Assert.Equal(depth, thrown.ActualValue);
    }
}
