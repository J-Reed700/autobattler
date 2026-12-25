using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The one table of what each sector modifier does, read by the scaling, the Salvage, the spoils and the map.</summary>
public static class SectorModifierRules
{
    /// <summary>The non-apex sector hazards that can be rolled onto standard combat encounters, in deterministic draw order.</summary>
    public static ImmutableArray<SectorModifier> Hazards { get; } =
    [
        SectorModifier.IonStorm,
        SectorModifier.ReinforcedPerimeter,
        SectorModifier.FluxSurge,
        SectorModifier.BountySignal,
        SectorModifier.GravityWell
    ];

    /// <summary>The rule of <paramref name="modifier"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="modifier"/> is not a <see cref="SectorModifier"/> member.</exception>
    public static SectorModifierRule For(SectorModifier modifier) => modifier switch
    {
        SectorModifier.None => Plain(modifier),
        SectorModifier.Overclocked => Overclocked(),
        SectorModifier.IonStorm => IonStorm(),
        SectorModifier.ReinforcedPerimeter => ReinforcedPerimeter(),
        SectorModifier.FluxSurge => FluxSurge(),
        SectorModifier.BountySignal => BountySignal(),
        SectorModifier.GravityWell => GravityWell(),
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Undefined sector modifier.")
    };

    private static SectorModifierRule Overclocked() => Plain(SectorModifier.Overclocked) with
    {
        Combat = SectorCombatEffect.Unchanged with
        {
            HpMultiplier = 1.20,
            DamageMultiplier = 1.15,
            EnemyShield = new EnemyShieldRule(Flat: 15, PerAct: 5, MaxHpFraction: 0.0),
        },
        Salvage = new SalvageBonus(Multiplier: 1.50, Flat: 0),
        IsApex = true,
    };

    private static SectorModifierRule IonStorm() => Plain(SectorModifier.IonStorm) with
    {
        Combat = SectorCombatEffect.Unchanged with { PulseManaBonus = 20 },
        Salvage = new SalvageBonus(Multiplier: 1.15, Flat: 0),
    };

    private static SectorModifierRule ReinforcedPerimeter() => Plain(SectorModifier.ReinforcedPerimeter) with
    {
        Combat = SectorCombatEffect.Unchanged with { EnemyShield = new EnemyShieldRule(Flat: 0, PerAct: 0, MaxHpFraction: 0.18) },
        Salvage = new SalvageBonus(Multiplier: 1.25, Flat: 0),
    };

    private static SectorModifierRule FluxSurge() => Plain(SectorModifier.FluxSurge) with
    {
        Combat = SectorCombatEffect.Unchanged with { DamageMultiplier = 1.15, PlayerOffenseMultiplier = 1.15 },
        UpgradesEveryRewardCard = true,
    };

    private static SectorModifierRule BountySignal() => Plain(SectorModifier.BountySignal) with
    {
        Combat = SectorCombatEffect.Unchanged with { HpMultiplier = 1.12 },
        Salvage = new SalvageBonus(Multiplier: 1.0, Flat: 45),
        GuaranteesItem = true,
    };

    private static SectorModifierRule GravityWell() => Plain(SectorModifier.GravityWell) with
    {
        Combat = SectorCombatEffect.Unchanged with { OpeningStasis = 2 },
        Salvage = new SalvageBonus(Multiplier: 1.20, Flat: 0),
    };

    private static SectorModifierRule Plain(SectorModifier modifier) =>
        new(modifier, SectorCombatEffect.Unchanged, SalvageBonus.None, UpgradesEveryRewardCard: false, GuaranteesItem: false, IsApex: false);
}
