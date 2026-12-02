using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// The synergies that raise a hit as it is dealt, each read from the table of the side the hit comes from: Flux and
/// Forge raise ability Flux damage, Reaper lets a hit crit. A hit from the other side is dealt as it is.
/// </summary>
public sealed class SideDamageSynergyTests
{
    private const int Hit = 10;

    [Theory]
    [InlineData(Faction.Player, 12)] // 10 x 1.15 = 11.5, rounded to even
    [InlineData(Faction.Enemy, 11)] // 10 x 1.12 = 11.2
    public void FluxRaisesTheAbilityFluxDamageOfItsOwnSideOnly(Faction side, int raised)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Flux, 2).Build();
        Unit flux = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());

        Assert.Equal(raised, AbilityFluxHit(squads, flux, foe));
        Assert.Equal(raised, AbilityFluxHit(squads, squads.Plain(side), foe));
        Assert.Equal(Hit, AbilityFluxHit(squads, foe, flux));
        Assert.Equal(Hit, squads.Battle.DealDamage(flux.Id, foe.Id, Hit, DamageType.Flux, isAbilityDamage: false).FinalAmount);
    }

    /// <summary>
    /// The enemy's Forge offense reaches every enemy unit from tier 1, the player's only a unit promoted to tier 2;
    /// neither reaches the other side's units.
    /// </summary>
    [Theory]
    [InlineData(Faction.Enemy, 11)] // 10 x 1.12 = 11.2
    [InlineData(Faction.Player, Hit)]
    public void ForgeAtTierTwoRaisesTheAbilityFluxDamageOfItsSidesUnitsFromTheSidesUnitTier(Faction side, int raised)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Forge, 4).Build();
        Unit forge = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());
        Assert.Equal(1, forge.Tier);

        Assert.Equal(raised, AbilityFluxHit(squads, forge, foe));
        Assert.Equal(Hit, AbilityFluxHit(squads, foe, forge));
    }

    [Fact]
    public void ThePlayersForgeOffenseRaisesAPromotedUnitsAbilityFluxDamage()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Player, UnitTrait.Forge, 4).Build();
        Unit forge = squads.PlayerSquad[0];

        Assert.True(squads.Battle.PromoteUnit(forge.Id));

        Assert.Equal(2, forge.Tier);
        Assert.Equal(12, AbilityFluxHit(squads, forge, squads.PlainEnemy)); // 10 x 1.15 = 11.5, rounded to even
    }

    /// <summary>
    /// Every roll is 0.10. A unit with no crit chance of its own crits only with its side's Reaper synergy, at the
    /// unit's x1.5 raised by the synergy's multiplier.
    /// </summary>
    [Theory]
    [InlineData(Faction.Player, 18)] // chance 0.20; 10 x (1.5 + 0.25) = 17.5, rounded to even
    [InlineData(Faction.Enemy, 17)] // chance 0.15; 10 x (1.5 + 0.20)
    public void ReaperLetsTheHitsOfItsOwnSideOnlyCrit(Faction side, int critical)
    {
        var squad = new SquadBattle().WithSquad(side, UnitTrait.Reaper, 2);
        squad.Builder.WithRng(new FixedRoll(0.10));
        FieldedSquads squads = squad.Build();
        Unit reaper = squads.Squad(side)[0];
        Unit foe = squads.Plain(side.Opposing());

        DamageResult hit = squads.Battle.DealDamage(reaper.Id, foe.Id, Hit, DamageType.True, isAbilityDamage: false, allowCrit: true);
        DamageResult reply = squads.Battle.DealDamage(foe.Id, reaper.Id, Hit, DamageType.True, isAbilityDamage: false, allowCrit: true);

        Assert.True(hit.WasCritical);
        Assert.Equal(critical, hit.FinalAmount);
        Assert.False(reply.WasCritical);
        Assert.Equal(Hit, reply.FinalAmount);
    }

    private static int AbilityFluxHit(FieldedSquads squads, Unit source, Unit target) =>
        squads.Battle.DealDamage(source.Id, target.Id, Hit, DamageType.Flux, isAbilityDamage: true).FinalAmount;

    /// <summary>Rolls the same number every time, and leaves a shuffle as it is.</summary>
    private sealed class FixedRoll(double roll) : IRandomNumberGenerator
    {
        public ulong State => 0UL;

        public int NextInt(int maxExclusive) => 0;

        public int NextInt(int minInclusive, int maxExclusive) => minInclusive;

        public double NextDouble() => roll;

        public void Shuffle<T>(IList<T> items)
        {
        }
    }
}
