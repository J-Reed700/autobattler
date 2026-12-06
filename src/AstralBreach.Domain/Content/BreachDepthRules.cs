using System.Collections.Immutable;

namespace AstralBreach.Domain.Content;

/// <summary>
/// The standard breach and the rule each deeper depth adds, each stated once: depth <c>d</c> is the standard breach
/// with the first <c>d</c> rules applied. A rule's figures are the values it sets in the modifiers; the Client words
/// them.
/// </summary>
internal static class BreachDepthRules
{
    private const double ReinforcedVanguardEnemyHp = 1.12;
    private const double HardenedOrdnanceEnemyDamage = 1.12;
    private const double VolatileEconomyShopPrice = 1.15;
    private const int VolatileEconomyStartingSalvage = -15;
    private const int AcceleratedWavesPulseReduction = 1;
    private const double AstralSingularityEliteBossHp = 1.15;
    private const double AstralSingularityEliteBossCooldown = 0.85;
    private const int AstralSingularityCommanderMaxHp = -10;
    private const int ReinforcedVanguardScorePercent = 115;
    private const int HardenedOrdnanceScorePercent = 130;
    private const int VolatileEconomyScorePercent = 150;
    private const int AcceleratedWavesScorePercent = 175;
    private const int AstralSingularityScorePercent = 200;

    /// <summary>Depth 0: no modifier changes anything.</summary>
    public static BreachDepthModifiers Standard { get; } = new(
        Depth: BreachDepthModifiers.MinBreachDepth,
        Enemies: new BreachEnemyModifiers(
            HpMultiplier: 1.0,
            DamageMultiplier: 1.0,
            EliteBossHpBonusMultiplier: 1.0,
            EliteBossCooldownMultiplier: 1.0,
            WavePulseReduction: 0),
        Start: new BreachStartModifiers(SalvageDelta: 0, CommanderMaxHpDelta: 0),
        ShopPriceMultiplier: 1.0,
        ScoreMultiplierPercent: 100,
        ActiveRules: []);

    /// <summary>The rule each depth after the standard breach adds, in depth order.</summary>
    public static ImmutableArray<BreachDepthRule> Deeper { get; } =
    [
        new(
            Kind: BreachDepthRuleKind.ReinforcedVanguard,
            ScoreMultiplierPercent: ReinforcedVanguardScorePercent,
            Change: depth => depth with { Enemies = depth.Enemies with { HpMultiplier = ReinforcedVanguardEnemyHp } }),
        new(
            Kind: BreachDepthRuleKind.HardenedOrdnance,
            ScoreMultiplierPercent: HardenedOrdnanceScorePercent,
            Change: depth => depth with { Enemies = depth.Enemies with { DamageMultiplier = HardenedOrdnanceEnemyDamage } }),
        new(
            Kind: BreachDepthRuleKind.VolatileEconomy,
            ScoreMultiplierPercent: VolatileEconomyScorePercent,
            Change: depth => depth with
            {
                ShopPriceMultiplier = VolatileEconomyShopPrice,
                Start = depth.Start with { SalvageDelta = VolatileEconomyStartingSalvage }
            }),
        new(
            Kind: BreachDepthRuleKind.AcceleratedWaves,
            ScoreMultiplierPercent: AcceleratedWavesScorePercent,
            Change: depth => depth with { Enemies = depth.Enemies with { WavePulseReduction = AcceleratedWavesPulseReduction } }),
        new(
            Kind: BreachDepthRuleKind.AstralSingularity,
            ScoreMultiplierPercent: AstralSingularityScorePercent,
            Change: depth => depth with
            {
                Enemies = depth.Enemies with
                {
                    EliteBossHpBonusMultiplier = AstralSingularityEliteBossHp,
                    EliteBossCooldownMultiplier = AstralSingularityEliteBossCooldown
                },
                Start = depth.Start with { CommanderMaxHpDelta = AstralSingularityCommanderMaxHp }
            })
    ];
}
