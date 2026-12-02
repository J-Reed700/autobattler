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
        new(0, "Standard Breach", new BreachEnemyModifiers(1.0, 1.0, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, [StandardRule]),
        new(1, "Reinforced Vanguard", new BreachEnemyModifiers(1.12, 1.0, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, [Rule1]),
        new(2, "Hardened Ordnance", new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 0), new BreachStartModifiers(0, 0), 1.0, [Rule1, Rule2]),
        new(3, "Volatile Economy", new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 0), new BreachStartModifiers(-15, 0), 1.15, [Rule1, Rule2, Rule3]),
        new(4, "Accelerated Waves", new BreachEnemyModifiers(1.12, 1.12, 1.0, 1.0, 1), new BreachStartModifiers(-15, 0), 1.15, [Rule1, Rule2, Rule3, Rule4]),
        new(5, "Astral Singularity", new BreachEnemyModifiers(1.12, 1.12, 1.15, 0.85, 1), new BreachStartModifiers(-15, -10), 1.15, [Rule1, Rule2, Rule3, Rule4, Rule5]),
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
        Assert.Equal(expected.Enemies.HpMultiplier, actual.Enemies.HpMultiplier);
        Assert.Equal(expected.Enemies.DamageMultiplier, actual.Enemies.DamageMultiplier);
        Assert.Equal(expected.ShopPriceMultiplier, actual.ShopPriceMultiplier);
        Assert.Equal(expected.Start.SalvageDelta, actual.Start.SalvageDelta);
        Assert.Equal(expected.Enemies.WavePulseReduction, actual.Enemies.WavePulseReduction);
        Assert.Equal(expected.Enemies.EliteBossHpBonusMultiplier, actual.Enemies.EliteBossHpBonusMultiplier);
        Assert.Equal(expected.Enemies.EliteBossCooldownMultiplier, actual.Enemies.EliteBossCooldownMultiplier);
        Assert.Equal(expected.Start.CommanderMaxHpDelta, actual.Start.CommanderMaxHpDelta);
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
