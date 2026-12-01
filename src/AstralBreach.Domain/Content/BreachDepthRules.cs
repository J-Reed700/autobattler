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
        Enemies: new BreachEnemyModifiers(
            HpMultiplier: 1.0,
            DamageMultiplier: 1.0,
            EliteBossHpBonusMultiplier: 1.0,
            EliteBossCooldownMultiplier: 1.0,
            WavePulseReduction: 0),
        Start: new BreachStartModifiers(SalvageDelta: 0, CommanderMaxHpDelta: 0),
        ShopPriceMultiplier: 1.0,
        // "Acts 1–3" restates the run's act count, which the Run module owns and Content cannot reference.
        ActiveRuleSummaries: ["Standard campaign rules across Acts 1–3."]);

    /// <summary>The rule each depth after the standard breach adds, in depth order.</summary>
    public static ImmutableArray<BreachDepthRule> Deeper { get; } =
    [
        new(
            Title: "Reinforced Vanguard",
            Summary: $"Enemies gain +{PercentOver(ReinforcedVanguardEnemyHp)}% Max HP.",
            Change: depth => depth with { Enemies = depth.Enemies with { HpMultiplier = ReinforcedVanguardEnemyHp } }),
        new(
            Title: "Hardened Ordnance",
            Summary: $"Enemies gain +{PercentOver(HardenedOrdnanceEnemyDamage)}% Attack & Flux.",
            Change: depth => depth with { Enemies = depth.Enemies with { DamageMultiplier = HardenedOrdnanceEnemyDamage } }),
        new(
            Title: "Volatile Economy",
            Summary: $"Void Market prices +{PercentOver(VolatileEconomyShopPrice)}%; " +
                     $"start with {Amount(VolatileEconomyStartingSalvage)} Salvage.",
            Change: depth => depth with
            {
                ShopPriceMultiplier = VolatileEconomyShopPrice,
                Start = depth.Start with { SalvageDelta = VolatileEconomyStartingSalvage }
            }),
        // "Pulse 3+" restates the first spawn pulse ReinforcementWaves brings forward, which is not a value of this rule.
        new(
            Title: "Accelerated Waves",
            Summary: $"Reinforcement waves (Pulse 3+) arrive {Amount(AcceleratedWavesPulseReduction)} Pulse sooner.",
            Change: depth => depth with { Enemies = depth.Enemies with { WavePulseReduction = AcceleratedWavesPulseReduction } }),
        new(
            Title: "Astral Singularity",
            Summary: $"Elites & Bosses gain +{PercentOver(AstralSingularityEliteBossHp)}% HP & " +
                     $"{PercentUnder(AstralSingularityEliteBossCooldown)}% shorter attack cooldowns; " +
                     $"Commander {Amount(AstralSingularityCommanderMaxHp)} Max HP.",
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
