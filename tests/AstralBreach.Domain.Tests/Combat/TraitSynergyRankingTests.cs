using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// The synergies a team's living allies reach: each trait counts distinct unit definitions, reaches its tiers at the
/// thresholds, and the list is ordered by tier, then unit count, then trait.
/// </summary>
public sealed class TraitSynergyRankingTests
{
    private int _nextUnitId = 1;

    [Fact]
    public void SynergiesAreRankedByTierThenUniqueUnitsThenTrait()
    {
        IReadOnlyList<ActiveTraitSynergy> synergies = TraitSynergyService.ComputeActiveTraits(Faction.Player,
        [
            .. Carrying(5, UnitTrait.Flux),
            .. Carrying(4, UnitTrait.Aegis),
            .. Carrying(2, UnitTrait.Swarm),
            .. Carrying(3, UnitTrait.Chrono),
            .. Carrying(3, UnitTrait.Blight),
            .. Carrying(1, UnitTrait.Kinetic),
            .. Carrying(1, UnitTrait.Reaper),
        ]);

        Assert.Equal(
            [
                (UnitTrait.Flux, 5, 2, 4),
                (UnitTrait.Aegis, 4, 2, 4),
                (UnitTrait.Blight, 3, 1, 4),
                (UnitTrait.Chrono, 3, 1, 4),
                (UnitTrait.Swarm, 2, 1, 4),
                (UnitTrait.Reaper, 1, 0, 2),
                (UnitTrait.Kinetic, 1, 0, 2),
            ],
            synergies.Select(s => (s.Trait, s.UniqueUnitCount, s.ActiveTier, s.NextThreshold)));
    }

    [Fact]
    public void EachSynergyCarriesTheBonusTextOfItsTier()
    {
        IReadOnlyList<ActiveTraitSynergy> synergies = TraitSynergyService.ComputeActiveTraits(Faction.Player,
            [.. Carrying(4, UnitTrait.Flux), .. Carrying(2, UnitTrait.Aegis), .. Carrying(1, UnitTrait.Reaper)]);

        Assert.Equal(
            [
                "+65% Mana Regen & +35% Flux Power",
                "+25% Allied Shielding",
                "(2) +20% Crit/+25% DMG  (4) +40%/+50%",
            ],
            synergies.Select(s => s.ActiveBonusSummary));
    }

    [Fact]
    public void RepeatedDefinitionsAndFallenAlliesAddNoUnits()
    {
        UnitDefinition aegis = Definition(UnitTrait.Aegis);
        var fallen = new Unit(new UnitId(_nextUnitId++), Definition(UnitTrait.Aegis), Faction.Player);
        fallen.ApplyDamage(fallen.CurrentHp * 10, DamageType.True);

        IReadOnlyList<ActiveTraitSynergy> synergies = TraitSynergyService.ComputeActiveTraits(Faction.Player,
        [
            new Unit(new UnitId(_nextUnitId++), aegis, Faction.Player),
            new Unit(new UnitId(_nextUnitId++), aegis, Faction.Player),
            fallen,
        ]);

        ActiveTraitSynergy synergy = Assert.Single(synergies);
        Assert.Equal((UnitTrait.Aegis, 1, 0), (synergy.Trait, synergy.UniqueUnitCount, synergy.ActiveTier));
    }

    /// <summary><paramref name="count"/> living allies, each its own definition, carrying <paramref name="trait"/>.</summary>
    private List<Unit> Carrying(int count, UnitTrait trait) =>
        [.. Enumerable.Range(0, count).Select(_ => new Unit(new UnitId(_nextUnitId++), Definition(trait), Faction.Player))];

    private UnitDefinition Definition(UnitTrait trait) =>
        new UnitDefinitionBuilder().Named(new UnitDefId($"unit_{_nextUnitId++}"), "Unit").Build() with { Traits = [trait] };
}
