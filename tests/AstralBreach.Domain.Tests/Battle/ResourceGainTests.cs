using AstralBreach.Domain.Battle;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Stars and Conduit gained in battle: a negative gain takes nothing away.</summary>
public sealed class ResourceGainTests
{
    [Fact]
    public void ANegativeGainOfStarsTakesNone()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.AddStars(2);
        int stars = battle.Stars;

        battle.AddStars(-1);

        Assert.Equal(stars, battle.Stars);
    }

    [Fact]
    public void ANegativeGainOfConduitTakesNone()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.AddConduit(2);
        int conduit = battle.Conduit;

        battle.AddConduit(-1);

        Assert.Equal(conduit, battle.Conduit);
    }
}
