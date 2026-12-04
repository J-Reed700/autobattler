using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>A side's swarm summon is the one unit its data names, and anything else is a fault in the content.</summary>
public sealed class SwarmSummonUnitsTests
{
    private static UnitDefinition Unit(string id, Faction? summonFor = null)
    {
        UnitDefinitionBuilder builder = new UnitDefinitionBuilder().Named(new UnitDefId(id), id);
        return (summonFor is Faction side ? builder.SummonedBySwarmOf(side) : builder).Build();
    }

    [Fact]
    public void TheUnitNamedForASideIsItsSummon()
    {
        UnitDefinition player = Unit("drone", Faction.Player);
        UnitDefinition enemy = Unit("mite", Faction.Enemy);

        UnitDefinition[] units = [Unit("plain"), player, enemy];

        Assert.Same(player, SwarmSummonUnits.Of(units, Faction.Player));
        Assert.Same(enemy, SwarmSummonUnits.Of(units, Faction.Enemy));
    }

    [Fact]
    public void ASideWithNoUnitNamedForItIsAFault()
    {
        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => SwarmSummonUnits.Of([Unit("plain"), Unit("mite", Faction.Enemy)], Faction.Player));

        Assert.Equal("The units name no swarm summon for the Player side.", fault.Message);
    }

    [Fact]
    public void ASideWithTwoUnitsNamedForItIsAFaultThatNamesThem()
    {
        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => SwarmSummonUnits.Of([Unit("b", Faction.Enemy), Unit("a", Faction.Enemy)], Faction.Enemy));

        Assert.Equal("The units name 2 swarm summons for the Enemy side: a, b.", fault.Message);
    }
}
