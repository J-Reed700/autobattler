using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// Positions Bulwarks to intercept threats close to the allied Commander or wounded backline allies before
/// advancing normally toward their own combat target.
/// </summary>
public sealed class BulwarkMovementPolicy(IHexPathfinder pathfinder, IMovementPolicy approach) : IMovementPolicy
{
    public const int VipThreatRadius = 2;
    public const double ProtectedAllyHpRatio = 0.60;

    public MovementDecision DecideMove(MovementSituation situation)
    {
        PositionedUnit actor = situation.Actor;
        bool alreadyEngaged = situation.Enemies.Any(e => actor.DistanceTo(e) <= actor.Unit.Stats.Range);
        if (!alreadyEngaged &&
            FindThreatenedVip(situation) is (PositionedUnit vip, PositionedUnit threat) &&
            actor.DistanceTo(vip) > ThreatTuning.BulwarkGuardRadius &&
            actor.DistanceTo(threat) > ThreatTuning.BulwarkTauntRadius)
        {
            HexCoord? intercept = ChooseInterceptHex(actor.Pos, vip.Pos, threat, situation.Grid);
            if (intercept.HasValue && pathfinder.FindNextStep(situation.Grid, actor.Pos, intercept.Value, 0) is { } next)
            {
                return MovementDecision.StepTo(next);
            }
        }

        return approach.DecideMove(situation);
    }

    private static (PositionedUnit Vip, PositionedUnit Threat)? FindThreatenedVip(MovementSituation situation)
    {
        IEnumerable<PositionedUnit> vips = situation.Allies
            .Where(a => a.Unit.IsCommander || IsWoundedProtectee(a.Unit))
            .OrderBy(a => a.Unit.IsCommander ? 0 : 1)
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

    private static HexCoord? ChooseInterceptHex(HexCoord actorPos, HexCoord vipPos, PositionedUnit threat, IHexGridReadOnly grid) =>
        grid.GetValidNeighbors(vipPos)
            .Where(h => !grid.IsOccupied(h))
            .OrderBy(h => threat.DistanceTo(h))
            .ThenBy(h => actorPos.DistanceTo(h))
            .ThenBy(h => h)
            .Cast<HexCoord?>()
            .FirstOrDefault();
}
