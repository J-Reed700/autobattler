using System.Collections.Immutable;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>
/// The breach depths a run is played at, 0 to 5: the standard rules, then each depth adding its rule. Every field of
/// every depth is written out as the game plays it, so building each depth from the one before it changes no value
/// or title, nor the order of the rules in force.
/// </summary>
public sealed class BreachDepthModifiersTests
{
    private const BreachDepthRuleKind Rule1 = BreachDepthRuleKind.ReinforcedVanguard;
    private const BreachDepthRuleKind Rule2 = BreachDepthRuleKind.HardenedOrdnance;
    private const BreachDepthRuleKind Rule3 = BreachDepthRuleKind.VolatileEconomy;
    private const BreachDepthRuleKind Rule4 = BreachDepthRuleKind.AcceleratedWaves;
    private const BreachDepthRuleKind Rule5 = BreachDepthRuleKind.AstralSingularity;

    private static readonly ImmutableArray<BreachDepthModifiers> Expected =
    [
        new(0, new BreachEnemyModifiers(1.0, 1.0, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, 100, []),
        new(1, new BreachEnemyModifiers(1.12, 1.0, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, 115, [Rule1]),
        new(2, new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, 130, [Rule1, Rule2]),
        new(3, new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 0), new BreachStartModifiers(-15, 0), 1.15, 150, [Rule1, Rule2, Rule3]),
        new(4, new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 1), new BreachStartModifiers(-15, 0), 1.15, 175, [Rule1, Rule2, Rule3, Rule4]),
        new(5, new BreachEnemyModifiers(1.12, 1.12, 1.15, 0.85, 1), new BreachStartModifiers(-15, -10), 1.15, 200, [Rule1, Rule2, Rule3, Rule4, Rule5]),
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
        Assert.Equal(expected.Enemies.HpMultiplier, actual.Enemies.HpMultiplier);
        Assert.Equal(expected.Enemies.DamageMultiplier, actual.Enemies.DamageMultiplier);
        Assert.Equal(expected.ShopPriceMultiplier, actual.ShopPriceMultiplier);
        Assert.Equal(expected.ScoreMultiplierPercent, actual.ScoreMultiplierPercent);
        Assert.Equal(expected.Start.SalvageDelta, actual.Start.SalvageDelta);
        Assert.Equal(expected.Enemies.WavePulseReduction, actual.Enemies.WavePulseReduction);
        Assert.Equal(expected.Enemies.EliteBossHpBonusMultiplier, actual.Enemies.EliteBossHpBonusMultiplier);
        Assert.Equal(expected.Enemies.EliteBossCooldownMultiplier, actual.Enemies.EliteBossCooldownMultiplier);
        Assert.Equal(expected.Start.CommanderMaxHpDelta, actual.Start.CommanderMaxHpDelta);
        Assert.Equal(expected.ActiveRules, actual.ActiveRules);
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

    [Fact]
    public void AstralSingularityDepthMatchesFirstPresetWithRule()
    {
        Assert.Equal(5, BreachDepthModifiers.AstralSingularityDepth);
        Assert.Equal(BreachDepthModifiers.AstralSingularityDepth, BreachDepthModifiers.DepthOf(Rule5));
        Assert.Throws<ArgumentOutOfRangeException>(() => BreachDepthModifiers.DepthOf((BreachDepthRuleKind)99));
    }
}
