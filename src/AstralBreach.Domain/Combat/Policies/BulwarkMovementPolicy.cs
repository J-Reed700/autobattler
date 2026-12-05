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
        bool alreadyEngaged = situation.Enemies.Any(e => actor.Pos.DistanceTo(e.Pos) <= actor.Unit.Stats.Range);
        if (!alreadyEngaged &&
            FindThreatenedVip(situation) is (PositionedUnit vip, PositionedUnit threat) &&
            actor.Pos.DistanceTo(vip.Pos) > ThreatTuning.BulwarkGuardRadius &&
            actor.Pos.DistanceTo(threat.Pos) > ThreatTuning.BulwarkTauntRadius)
        {
            HexCoord? intercept = ChooseInterceptHex(actor.Pos, vip.Pos, threat.Pos, situation.Grid);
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
                .Where(e => vip.Pos.DistanceTo(e.Pos) <= VipThreatRadius)
                .OrderBy(e => vip.Pos.DistanceTo(e.Pos))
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
        unit.Definition.Profile.MovementArchetype != MovementArchetype.Bulwark &&
        unit.CurrentHp / (double)unit.Stats.MaxHp < ProtectedAllyHpRatio;

    private static HexCoord? ChooseInterceptHex(HexCoord actorPos, HexCoord vipPos, HexCoord threatPos, IHexGridReadOnly grid) =>
        grid.GetValidNeighbors(vipPos)
            .Where(h => !grid.IsOccupied(h))
            .OrderBy(h => h.DistanceTo(threatPos))
            .ThenBy(h => actorPos.DistanceTo(h))
            .ThenBy(h => h)
            .Cast<HexCoord?>()
            .FirstOrDefault();
}
