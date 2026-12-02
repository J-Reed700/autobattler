using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How much of a unit's shield a strip takes.</summary>
public sealed class ShieldStripTests
{
    /// <summary>A strip of a given size takes that much and leaves the rest of the shield.</summary>
    [Fact]
    public void AStripOfAGivenSizeLeavesTheRestOfTheShield()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        Assert.Equal(10, battle.GrantShield(null, enemy.Id, 10));

        Assert.Equal(4, battle.StripShield(enemy.Id, 4));

        Assert.Equal(6, enemy.Shield);
    }
}
