using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// The unit picks that effects share: the least health, the smallest share of Max HP and the frontline hex, with their
/// tie-breaks. Each battle lists the higher ID first, so a tie that fell to list order instead of ID would show.
/// </summary>
public sealed class UnitQueriesTests
{
    private static Unit Hurt(Unit unit, int damage)
    {
        unit.ApplyDamage(damage, DamageType.True);
        return unit;
    }

    [Fact]
    public void TheLeastHealthCountsShield()
    {
        var battle = new MiniCombatContext();
        Unit shielded = Hurt(battle.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(4, 0)), 60);
        _ = shielded.AddShield(30);
        Unit plain = Hurt(battle.AddUnit(2, Faction.Enemy, HexCoord.FromOffset(4, 1)), 50);
        Assert.True(shielded.CurrentHp < plain.CurrentHp);

        Assert.Same(plain, UnitQueries.LowestHealth(battle, Faction.Enemy));
    }

    [Fact]
    public void OfEqualHealthPlusShieldTheLowerIdHasTheLeastHealth()
    {
        var battle = new MiniCombatContext();
        Unit higherId = Hurt(battle.AddUnit(3, Faction.Enemy, HexCoord.FromOffset(4, 0)), 50);
        Unit lowerId = Hurt(battle.AddUnit(2, Faction.Enemy, HexCoord.FromOffset(4, 1)), 60);
        _ = lowerId.AddShield(10);
        Assert.Equal(higherId.CurrentHp + higherId.Shield, lowerId.CurrentHp + lowerId.Shield);

        Assert.Same(lowerId, UnitQueries.LowestHealth(battle, Faction.Enemy));
    }

    [Fact]
    public void OfAnEqualShareOfMaxHpTheLowerIdHasTheSmallestShare()
    {
        var battle = new MiniCombatContext();
        _ = Hurt(battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(0, 0)), 50);
        Unit lowerId = Hurt(battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1), maxHp: 200), 100);

        Assert.Same(lowerId, UnitQueries.LowestHealthRatio(battle, Faction.Player));
    }

    [Fact]
    public void TheFrontlineIsTheForwardMostUnitOnTheBoard()
    {
        var battle = new MiniCombatContext();
        Unit offBoard = battle.AddUnit(1, Faction.Enemy, HexCoord.FromOffset(0, 0));
        _ = battle.AddUnit(2, Faction.Enemy, HexCoord.FromOffset(5, 2));
        _ = battle.AddUnit(3, Faction.Enemy, HexCoord.FromOffset(4, 4));
        battle.RemoveFromGrid(offBoard.Id);

        Assert.Equal(HexCoord.FromOffset(4, 4), UnitQueries.FrontlinePosition(battle, Faction.Enemy));
    }

    [Fact]
    public void OfEquallyForwardUnitsTheFrontlineIsTheOneWithMoreAlliesBesideIt()
    {
        var battle = new MiniCombatContext();
        _ = battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(3, 0));
        _ = battle.AddUnit(5, Faction.Player, HexCoord.FromOffset(3, 4));
        _ = battle.AddUnit(6, Faction.Player, HexCoord.FromOffset(2, 4));

        Assert.Equal(HexCoord.FromOffset(3, 4), UnitQueries.FrontlinePosition(battle, Faction.Player));
    }

    [Fact]
    public void OfEquallyForwardUnitsWithEqualAlliesBesideThemTheFrontlineIsTheLowerIds()
    {
        var battle = new MiniCombatContext();
        _ = battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(3, 0));
        _ = battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(3, 4));

        Assert.Equal(HexCoord.FromOffset(3, 4), UnitQueries.FrontlinePosition(battle, Faction.Player));
    }
}
