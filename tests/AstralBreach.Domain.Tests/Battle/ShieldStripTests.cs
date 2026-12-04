using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How much of a unit's shield a strip takes.</summary>
public sealed class ShieldStripTests
{
    /// <summary>A strip takes all of a unit's shield.</summary>
    [Fact]
    public void AStripTakesAllOfTheShield()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        Assert.Equal(10, battle.GrantedShield(null, enemy.Id, 10));

        battle.StripAllShield(enemy.Id);

        Assert.Equal(0, enemy.Shield);
    }
}
