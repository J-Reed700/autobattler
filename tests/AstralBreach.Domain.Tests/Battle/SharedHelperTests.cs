using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class SharedHelperTests
{
    [Fact]
    public void BattlefieldGridFrontlineMatchesMiddleColumns()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);

        for (int col = 0; col < grid.Columns; col++)
        {
            bool expected = col is >= 2 and <= 4;
            Assert.Equal(expected, grid.IsOnFrontline(HexCoord.FromOffset(col, 2)));
        }

        Assert.False(grid.IsOnFrontline(HexCoord.FromOffset(-1, 2)));
    }

    [Fact]
    public void DashPathLandingWalksAndStopsWithinDistance()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        HexCoord origin = HexCoord.FromOffset(0, 2);
        HexCoord goal = HexCoord.FromOffset(3, 1);
        HexCoord detourBlocker = HexCoord.FromOffset(0, 1);

        HexCoord adjacentLanding = DashPath.Landing(
            origin,
            goal,
            maxSteps: 6,
            grid.IsInBounds,
            hex => hex == detourBlocker,
            stopWithinDistance: 1);
        Assert.Equal(1, adjacentLanding.DistanceTo(goal));
        Assert.NotEqual(detourBlocker, adjacentLanding);

        HexCoord straightGoal = HexCoord.FromOffset(4, 2);
        HexCoord exactLanding = DashPath.Landing(origin, straightGoal, maxSteps: 6, grid.IsInBounds, _ => false);
        Assert.Equal(straightGoal, exactLanding);

        HexCoord blockedLanding = DashPath.Landing(
            origin,
            straightGoal,
            maxSteps: 6,
            grid.IsInBounds,
            hex => hex == HexCoord.FromOffset(2, 2));
        Assert.Equal(HexCoord.FromOffset(1, 2), blockedLanding);
    }

    [Fact]
    public void DetonatePlasmaBurnDamagePerStackScalesWithConduit()
    {
        var action = new DetonatePlasmaBurnAction(DamagePerStack: 4, ConduitPerBonusDamage: 3, DamageType.Flux, SplashRadius: 1);

        Assert.Equal(4, action.DamagePerStackFor(0));
        Assert.Equal(4, action.DamagePerStackFor(2));
        Assert.Equal(5, action.DamagePerStackFor(3));
        Assert.Equal(6, action.DamagePerStackFor(8));
    }

    [Fact]
    public void DamageOriginsIsStatusDamageCoversAllOrigins()
    {
        Assert.True(DamageOrigin.BlightBurn.IsStatusDamage());
        Assert.True(DamageOrigin.PlasmaBurn.IsStatusDamage());
        Assert.True(DamageOrigin.RiftBleed.IsStatusDamage());
        Assert.True(DamageOrigin.OverloadArc.IsStatusDamage());

        Assert.False(DamageOrigin.Attack.IsStatusDamage());
        Assert.False(DamageOrigin.Ability.IsStatusDamage());
        Assert.False(DamageOrigin.Reflected.IsStatusDamage());
        Assert.False(DamageOrigin.Lethal.IsStatusDamage());
        Assert.False(DamageOrigin.Collision.IsStatusDamage());
        Assert.False(DamageOrigin.BlightDetonation.IsStatusDamage());
        Assert.False(DamageOrigin.HealthCost.IsStatusDamage());
        Assert.Throws<ArgumentOutOfRangeException>(() => ((DamageOrigin)999).IsStatusDamage());
    }
}
