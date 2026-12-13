using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Damage;

public sealed class BasicAttackCadenceTests
{
    [Fact]
    public void EffectiveHasteMultipliesStatusAdjustedHasteByChronoSynergy()
    {
        UnitDefinition chronoA = new UnitDefinitionBuilder().Named(new UnitDefId("chrono_a"), "Chrono A").WithTraits(UnitTrait.Chrono).WithHaste(1.2).Build();
        UnitDefinition chronoB = new UnitDefinitionBuilder().Named(new UnitDefId("chrono_b"), "Chrono B").WithTraits(UnitTrait.Chrono).Build();
        var unit = new Unit(new UnitId(1), chronoA, Faction.Player);
        unit.AddStatusStacks(StatusType.Stasis, 2);
        TraitSynergies synergies = TraitSynergies.Count(Faction.Player, [unit, new Unit(new UnitId(2), chronoB, Faction.Player)]);

        double expectedHaste = unit.EffectiveHaste * TraitBonusTable.For(Faction.Player).Chrono.Haste.At(1);

        Assert.Equal(expectedHaste, BasicAttackCadence.EffectiveHaste(unit, synergies), precision: 10);
        Assert.Equal(BattleTempo.TicksPerSecond / expectedHaste, BasicAttackCadence.TicksPerAttack(unit, synergies), precision: 10);
    }

    [Fact]
    public void TicksPerAttackFloorsAtMinimumHasteWhenFrozen()
    {
        UnitDefinition unitDef = new UnitDefinitionBuilder().Named(new UnitDefId("frozen_unit"), "Frozen Unit").WithHaste(1.0).Build();
        var unit = new Unit(new UnitId(1), unitDef, Faction.Player);
        unit.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold);
        TraitSynergies none = TraitSynergies.Of(Faction.Player, []);

        Assert.Equal(0.0, BasicAttackCadence.EffectiveHaste(unit, none));
        Assert.Equal(
            BattleTempo.TicksPerSecond / UnitOffense.MinimumHaste,
            BasicAttackCadence.TicksPerAttack(unit, none),
            precision: 10);
    }
}
