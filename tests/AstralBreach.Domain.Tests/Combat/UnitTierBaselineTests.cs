using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class UnitTierBaselineTests
{
    public static TheoryData<MovementArchetype, int> ArchetypesAndTiers()
    {
        var data = new TheoryData<MovementArchetype, int>();
        foreach (MovementArchetype archetype in Enum.GetValues<MovementArchetype>())
        {
            for (int tier = 1; tier <= 5; tier++)
            {
                data.Add(archetype, tier);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ArchetypesAndTiers))]
    public void AUnitCarryingNothingHasExactlyItsTiersBaseline(MovementArchetype archetype, int tier)
    {
        Unit unit = PromotedTo(tier, ArchetypeDef(archetype));

        Assert.Equal(tier, unit.Tier);
        Assert.Equal(unit.Stats, unit.TierBaseline);
    }

    [Fact]
    public void ATier1UnitsBaselineIsItsDefinitionsBaseStats()
    {
        UnitDefinition definition = ArchetypeDef(MovementArchetype.Vanguard);

        Assert.Equal(definition.BaseStats, Fresh(definition).TierBaseline);
    }

    [Fact]
    public void AVeteranSkirmishersBaselineHasItsVeteranRange()
    {
        Unit skirmisher = PromotedTo(2, ArchetypeDef(MovementArchetype.Skirmisher, DefaultStats with { Range = 3 }));

        Assert.Equal(4, skirmisher.TierBaseline.Range); // 3 + 1 (Veteran Skirmisher)
    }

    [Fact]
    public void AVeteranSwarmsBaselineHasItsVeteranHaste()
    {
        Unit swarm = PromotedTo(2, ArchetypeDef(MovementArchetype.Swarm));

        Assert.Equal(1.25, swarm.TierBaseline.Offense.Haste, precision: 3); // 1.0 * 1.10 + 0.15 (Veteran Swarm)
    }

    [Fact]
    public void AnApexUnitsBaselineHasItsApexArmor()
    {
        Unit apex = PromotedTo(3, ArchetypeDef(MovementArchetype.Vanguard));

        Assert.Equal(6, apex.TierBaseline.Armor); // 0 + 2 + 2 (each promotion) + 2 (Apex)
    }

    [Fact]
    public void GearDoesNotMoveTheBaseline()
    {
        UnitDefinition definition = ArchetypeDef(MovementArchetype.Skirmisher);
        Unit geared = Fresh(definition);
        geared.ApplyItem(new ItemDefinition(
            new ItemDefId("item_test_scope"),
            "Test Scope",
            "+5 Attack, +1 Range and +0.2 Haste.",
            StatBonuses: new StatModifier { Attack = 5, Range = 1, Haste = 0.2 }));

        Promote(geared, toTier: 2);

        Assert.Equal(PromotedTo(2, definition).Stats, geared.TierBaseline);
        Assert.NotEqual(geared.Stats, geared.TierBaseline);
    }

    [Fact]
    public void ScaledStatsDoNotMoveTheBaseline()
    {
        UnitDefinition definition = ArchetypeDef(MovementArchetype.Swarm);
        UnitStats scaled = definition.BaseStats with { Offense = definition.BaseStats.Offense with { Attack = 30, Haste = 1.2 } };
        var enemy = new Unit(new UnitId(2), definition, Faction.Enemy, stats: scaled);

        Promote(enemy, toTier: 2);

        Assert.Equal(PromotedTo(2, definition).Stats, enemy.TierBaseline);
    }

    private static Unit Fresh(UnitDefinition definition) => new(new UnitId(1), definition, Faction.Player);

    private static Unit PromotedTo(int tier, UnitDefinition definition)
    {
        Unit unit = Fresh(definition);
        Promote(unit, tier);
        return unit;
    }

    private static void Promote(Unit unit, int toTier)
    {
        while (unit.Tier < toTier)
        {
            unit.Promote();
        }
    }
}
