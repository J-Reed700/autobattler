using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Mutant-killing tests for PhaseStalker defender-screened opening blink.
/// </summary>
public sealed class PhaseStalkerBlinkTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    [Fact]
    public void CommanderHunterBlinksToCommanderOnlyWhenNoNonCommanderDefendersSurvive()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();

        HexCoord cmdPos = HexCoord.FromOffset(1, 2);
        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);

        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmd, cmdPos),
            [new(cmd, cmdPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, cmdPos.DistanceTo(blink.Destination!.Value));
    }

    [Fact]
    public void CommanderHunterAnchorBreaksEqualCommanderDistanceTiesByAscendingUnitId()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmd = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit lowId = NewUnit(3, Faction.Player).Build();
        Unit highId = NewUnit(4, Faction.Player).Build();

        HexCoord cmdPos = HexCoord.FromOffset(0, 2);
        HexCoord highPos = HexCoord.FromOffset(2, 0);
        HexCoord lowPos = HexCoord.FromOffset(2, 4);
        Assert.Equal(cmdPos.DistanceTo(highPos), cmdPos.DistanceTo(lowPos));
        Assert.True(highPos.DistanceTo(lowPos) > 2);

        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmd.Id, cmdPos, UnitFootprint.Single);
        grid.TryPlace(highId.Id, highPos, UnitFootprint.Single);
        grid.TryPlace(lowId.Id, lowPos, UnitFootprint.Single);

        // Pass highId before lowId so dropping .ThenBy(e => e.Unit.Id) picks highId instead.
        MovementDecision blink = policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmd, cmdPos),
            [new(cmd, cmdPos), new(highId, highPos), new(lowId, lowPos)],
            [],
            grid,
            EmptyThreatTable.Instance));

        Assert.Equal(MovementActionType.Blink, blink.Action);
        Assert.Equal(1, lowPos.DistanceTo(blink.Destination!.Value));
        Assert.True(highPos.DistanceTo(blink.Destination.Value) > 1);
    }

    [Fact]
    public void CommanderHunterBlinkThrowsWhenMultipleEnemyCommandersExist()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var policy = new PhaseStalkerMovementPolicy(new ApproachTargetMovementPolicy(new AStarHexPathfinder()));
        Unit hunter = NewUnit(1, Faction.Enemy).Moving(MovementArchetype.PhaseStalker).Targeting(TargetingPriority.CommanderHunter).Build();
        Unit cmdA = NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build();
        Unit cmdB = NewUnit(3, Faction.Player).OfClass(UnitClass.Commander).Build();

        HexCoord cmdAPos = HexCoord.FromOffset(0, 1);
        HexCoord cmdBPos = HexCoord.FromOffset(0, 3);
        grid.TryPlace(hunter.Id, HexCoord.FromOffset(6, 2), UnitFootprint.Single);
        grid.TryPlace(cmdA.Id, cmdAPos, UnitFootprint.Single);
        grid.TryPlace(cmdB.Id, cmdBPos, UnitFootprint.Single);

        Assert.Throws<InvalidOperationException>(() => policy.DecideMove(new MovementSituation(
            new(hunter, HexCoord.FromOffset(6, 2)),
            new(cmdA, cmdAPos),
            [new(cmdA, cmdAPos), new(cmdB, cmdBPos)],
            [],
            grid,
            EmptyThreatTable.Instance)));
    }
}
