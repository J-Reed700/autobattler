using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Positions Bulwarks to peel back when targeting a close attacker of their allied Commander or Boss, intercept threats
/// close to their allied leader or wounded backline allies when unengaged, and otherwise advance toward their combat
/// target.
/// </summary>
public sealed class BulwarkMovementPolicy(IHexPathfinder pathfinder, IMovementPolicy approach) : IMovementPolicy
{
    public const int VipThreatRadius = 2;
    public const double ProtectedAllyHpRatio = 0.60;

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        if (BulwarkCommanderDefense.FindCloseDefendedCommander(situation.Target, situation.Allies, situation.Threat) is { } commander)
        {
            return PeelToDefendCommander(situation, commander, situation.Target);
        }

        if (!BulwarkCommanderDefense.IsEngaged(actor, situation.Enemies) &&
            FindThreatenedVip(situation) is (PositionedUnit vip, PositionedUnit threat) &&
            TryInterceptStep(actor, vip, threat, situation.Grid) is { } interceptMove)
        {
            return interceptMove;
        }

        return approach.DecideMove(situation);
    }

    private MovementDecision PeelToDefendCommander(MovementSituation situation, PositionedUnit commander, PositionedUnit attacker)
    {
        PositionedUnit actor = situation.Actor;
        if (actor.DistanceTo(attacker) <= actor.Unit.Stats.Range)
        {
            return MovementDecision.Stay;
        }

        return TryInterceptStep(actor, commander, attacker, situation.Grid) ?? approach.DecideMove(situation);
    }

    private MovementDecision? TryInterceptStep(
        PositionedUnit actor,
        PositionedUnit vip,
        PositionedUnit threat,
        IHexGridReadOnly grid)
    {
        if (actor.DistanceTo(vip) <= ThreatTuning.BulwarkGuardRadius ||
            actor.DistanceTo(threat) <= ThreatTuning.BulwarkTauntRadius)
        {
            return null;
        }

        HexCoord? intercept = ChooseInterceptHex(actor.Pos, vip, threat, grid);
        return intercept.HasValue && pathfinder.FindNextStep(grid, actor.Pos, intercept.Value, 0) is { } next
            ? MovementDecision.StepTo(next)
            : null;
    }

    private static (PositionedUnit Vip, PositionedUnit Threat)? FindThreatenedVip(MovementSituation situation)
    {
        IEnumerable<PositionedUnit> vips = situation.Allies
            .Where(a => a.Unit.IsLeader || IsWoundedProtectee(a.Unit))
            .OrderBy(a => a.Unit.IsLeader ? 0 : 1)
            .ThenBy(a => a.Unit.CurrentHp / (double)a.Unit.Stats.MaxHp)
            .ThenBy(a => a.Unit.Id);

        foreach (PositionedUnit vip in vips)
        {
            PositionedUnit? threat = situation.Enemies
                .Where(e => vip.DistanceTo(e) <= VipThreatRadius)
                .OrderBy(e => vip.DistanceTo(e))
                .ThenBy(e => e.Unit.Id)
                .Cast<PositionedUnit?>()
                .FirstOrDefault();

            if (threat.HasValue)
            {
                return (vip, threat.Value);
            }
        }

        return null;
    }

    private static bool IsWoundedProtectee(Unit unit) =>
        unit.MovementArchetype != MovementArchetype.Bulwark &&
        unit.CurrentHp / (double)unit.Stats.MaxHp < ProtectedAllyHpRatio;

    private static HexCoord? ChooseInterceptHex(HexCoord actorPos, PositionedUnit vip, PositionedUnit threat, IHexGridReadOnly grid)
    {
        IEnumerable<HexCoord> neighbors = grid.GetUnitPosition(vip.Unit.Id).HasValue
            ? grid.NeighborsOf(vip.Unit.Id)
            : grid.GetValidNeighbors(vip.Pos);
        return neighbors
            .Where(h => !grid.IsOccupied(h))
            .OrderBy(h => threat.DistanceTo(h))
            .ThenBy(h => actorPos.DistanceTo(h))
            .ThenBy(h => h)
            .Cast<HexCoord?>()
            .FirstOrDefault();
    }
}
