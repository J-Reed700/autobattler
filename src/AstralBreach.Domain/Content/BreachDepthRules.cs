using System.Collections.Immutable;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Content;

/// <summary>
/// The standard breach and the rule each deeper depth adds, each stated once: depth <c>d</c> is the standard breach
/// with the first <c>d</c> rules applied. A summary's figures are written from its rule's values, except where an
/// inline comment names a figure it restates from elsewhere.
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

    /// <summary>Depth 0: no modifier changes anything.</summary>
    public static BreachDepthModifiers Standard { get; } = new(
        Depth: BreachDepthModifiers.MinBreachDepth,
        Title: "Standard Breach",
        EnemyHpMultiplier: 1.0,
        EnemyDamageMultiplier: 1.0,
        ShopPriceMultiplier: 1.0,
        StartingSalvageDelta: 0,
        WavePulseReduction: 0,
        EliteBossHpBonusMultiplier: 1.0,
        EliteBossCooldownMultiplier: 1.0,
        StartingCommanderMaxHpDelta: 0,
        // "Acts 1–3" restates the run's act count, which the Run module owns and Content cannot reference.
        ActiveRuleSummaries: ["Standard campaign rules across Acts 1–3."]);

    /// <summary>The rule each depth after the standard breach adds, in depth order.</summary>
    public static ImmutableArray<BreachDepthRule> Deeper { get; } =
    [
        new(
            Title: "Reinforced Vanguard",
            Summary: $"Enemies gain +{PercentOver(ReinforcedVanguardEnemyHp)}% Max HP.",
            Change: depth => depth with { EnemyHpMultiplier = ReinforcedVanguardEnemyHp }),
        new(
            Title: "Hardened Ordnance",
            Summary: $"Enemies gain +{PercentOver(HardenedOrdnanceEnemyDamage)}% Attack Damage.",
            Change: depth => depth with { EnemyDamageMultiplier = HardenedOrdnanceEnemyDamage }),
        new(
            Title: "Volatile Economy",
            Summary: $"Void Market prices +{PercentOver(VolatileEconomyShopPrice)}%; " +
                     $"start with {Amount(VolatileEconomyStartingSalvage)} Salvage.",
            Change: depth => depth with
            {
                ShopPriceMultiplier = VolatileEconomyShopPrice,
                StartingSalvageDelta = VolatileEconomyStartingSalvage
            }),
        // "Pulse 3+" restates the first spawn pulse BattleAggregate brings forward, which is not a value of this rule.
        new(
            Title: "Accelerated Waves",
            Summary: $"Reinforcement waves (Pulse 3+) arrive {Amount(AcceleratedWavesPulseReduction)} Pulse sooner.",
            Change: depth => depth with { WavePulseReduction = AcceleratedWavesPulseReduction }),
        // "& Attack Speed" gives attack speed the HP bonus's percentage, but attack speed comes from
        // EliteBossCooldownMultiplier, whose speed-up is a different percentage. The text is kept as it is shown.
        new(
            Title: "Astral Singularity",
            Summary: $"Elites & Bosses gain +{PercentOver(AstralSingularityEliteBossHp)}% HP & Attack Speed; " +
                     $"Commander {Amount(AstralSingularityCommanderMaxHp)} Max HP.",
            Change: depth => depth with
            {
                EliteBossHpBonusMultiplier = AstralSingularityEliteBossHp,
                EliteBossCooldownMultiplier = AstralSingularityEliteBossCooldown,
                StartingCommanderMaxHpDelta = AstralSingularityCommanderMaxHp
            })
    ];
}
