using AstralBreach.Domain.Battle;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Stars and Conduit gained in battle: negative gains throw, zero is a no-op.</summary>
public sealed class ResourceGainTests
{
    [Fact]
    public void ANegativeGainOfStarsThrows()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.AddEmbers(2);
        int stars = battle.Embers;

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.AddEmbers(-1));
        Assert.Equal(stars, battle.Embers);
    }

    [Fact]
    public void ANegativeGainOfConduitThrows()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.AddConduit(2);
        int conduit = battle.Conduit;

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.AddConduit(-1));
        Assert.Equal(conduit, battle.Conduit);
    }
}
