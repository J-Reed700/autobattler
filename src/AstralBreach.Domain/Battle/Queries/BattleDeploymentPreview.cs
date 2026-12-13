using System.Collections.Immutable;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>
/// Pure read-only tactical lookahead for deploying or promoting a unit card onto a hex. Evaluates the real targeting,
/// movement, Bulwark guard radius, and trait synergy rules without mutating battle state or consuming RNG.
/// </summary>
public static class BattleDeploymentPreview
{
    private static readonly UnitId PreviewUnitId = new(int.MaxValue);

    /// <summary>
    /// Forecasts playing <paramref name="card"/> on <paramref name="targetHex"/>; returns null when the card does not
    /// deploy a unit or <paramref name="targetHex"/> is refused by <see cref="CardTargetJudge"/>.
    /// </summary>
    public static DeploymentPreview? Compute(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        IMovementPolicy movement,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> unitCatalog,
        CardInstance card,
        HexCoord targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        ArgumentNullException.ThrowIfNull(targeting);
        ArgumentNullException.ThrowIfNull(movement);
        ArgumentNullException.ThrowIfNull(unitCatalog);
        ArgumentNullException.ThrowIfNull(card);

        if (card.Definition.Play.DeployUnitDefId is not { } unitDefId)
        {
            return null;
        }

        CardTargetVerdict verdict = CardTargetJudge.Judge(battle, card.Definition.Play.Targeting(), targetHex);
        if (!verdict.IsAllowed)
        {
            return null;
        }

        PositionedUnit previewActor = BuildPreviewActor(battle, unitCatalog, card, unitDefId, targetHex, verdict.Promotes);
        return BuildPreview(battle, targeting, movement, previewActor, verdict.Promotes);
    }

    private static DeploymentPreview BuildPreview(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        IMovementPolicy movement,
        PositionedUnit previewActor,
        bool promotes)
    {
        List<PositionedUnit> playerUnits = BattleUnitReadouts.PositionedLiving(battle, Faction.Player);
        List<PositionedUnit> enemyUnits = BattleUnitReadouts.PositionedLiving(battle, Faction.Enemy);
        List<PositionedUnit> allies = playerUnits.Where(a => a.Unit.Id != previewActor.Unit.Id).ToList();

        ProjectedActionPreview action = BuildProjectedAction(battle, targeting, movement, previewActor, allies, enemyUnits, promotes);
        ImmutableArray<HexCoord> reachHexes = ComputeReachHexes(battle, action.BlinkLandingHex ?? previewActor.Pos, previewActor.Unit.Stats.Range);
        ImmutableArray<RedirectedIntentPreview> redirected = promotes ? [] : FindRedirectedEnemies(battle, targeting, previewActor, playerUnits, enemyUnits);
        ImmutableArray<SynergyPreviewDelta> synergyDeltas = promotes ? [] : ComputeSynergyDeltas(battle, previewActor.Unit);
        return new DeploymentPreview(previewActor.Pos, promotes, reachHexes, action, redirected, synergyDeltas);
    }

    private static PositionedUnit BuildPreviewActor(
        BattleAggregate battle,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> unitCatalog,
        CardInstance card,
        UnitDefId unitDefId,
        HexCoord targetHex,
        bool promotes)
    {
        if (promotes && battle.Grid.GetOccupant(targetHex) is UnitId existingId)
        {
            return new PositionedUnit(battle.GetUnit(existingId), targetHex);
        }

        UnitDefinition def = unitCatalog[unitDefId];
        UnitStats stats = UnitTierBonus.BaselineAt(card.StartingTier, def);
        var virtualUnit = new Unit(PreviewUnitId, def, Faction.Player, card.Id, stats: stats);
        return new PositionedUnit(virtualUnit, targetHex);
    }

    private static ProjectedActionPreview BuildProjectedAction(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        IMovementPolicy movement,
        PositionedUnit actor,
        List<PositionedUnit> allies,
        List<PositionedUnit> enemies,
        bool promotes)
    {
        TargetSelection? selection = enemies.Count > 0
            ? targeting.SelectTarget(new TargetingContext(actor, enemies, allies, battle.Threat))
            : null;
        HexCoord? blinkLanding = ResolveOpeningBlink(battle, movement, actor, selection, allies, enemies, promotes);
        PositionedUnit effectiveActor = blinkLanding is { } dest ? new PositionedUnit(actor.Unit, dest) : actor;
        UnitTargetReadout? targetReadout = selection is { } picked
            ? new UnitTargetReadout(
                picked.Target.Unit.Id,
                picked.Target.Pos,
                picked.Reason,
                IsLocked: false,
                IsInRange: effectiveActor.CanReach(picked.Target),
                WillCastAbilitySoon: BattleUnitReadouts.IsAbilityImminent(actor.Unit))
            : null;

        return new ProjectedActionPreview(blinkLanding, targetReadout, GuardedCommanderHexOf(battle, actor));
    }

    private static HexCoord? ResolveOpeningBlink(
        BattleAggregate battle,
        IMovementPolicy movement,
        PositionedUnit actor,
        TargetSelection? selection,
        List<PositionedUnit> allies,
        List<PositionedUnit> enemies,
        bool promotes)
    {
        if (promotes || actor.Unit.MovementArchetype != MovementArchetype.PhaseStalker || selection is not { } picked)
        {
            return null;
        }

        MovementDecision decision = movement.DecideMove(
            new MovementSituation(actor, picked.Target, enemies, allies, battle.Grid, battle.Threat));
        return decision.Action == MovementActionType.Blink ? decision.Destination : null;
    }

    private static HexCoord? GuardedCommanderHexOf(BattleAggregate battle, PositionedUnit actor)
    {
        if (actor.Unit.MovementArchetype != MovementArchetype.Bulwark ||
            battle.GetCommander(Faction.Player) is not { } commander ||
            battle.Grid.GetUnitPosition(commander.Id) is not { } cmdHex)
        {
            return null;
        }

        return actor.Pos.DistanceTo(cmdHex) <= BulwarkMovementPolicy.VipThreatRadius ? cmdHex : null;
    }

    private static ImmutableArray<HexCoord> ComputeReachHexes(BattleAggregate battle, HexCoord origin, int range)
    {
        if (range <= 0)
        {
            return [];
        }

        return
        [
            .. battle.Grid.AllHexes.Where(h => origin.DistanceTo(h) is > 0 && origin.DistanceTo(h) <= range)
        ];
    }

    private static ImmutableArray<RedirectedIntentPreview> FindRedirectedEnemies(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        PositionedUnit addedAlly,
        List<PositionedUnit> existingPlayers,
        List<PositionedUnit> enemies)
    {
        List<PositionedUnit> playersAfter = [.. existingPlayers, addedAlly];
        var redirected = new List<RedirectedIntentPreview>();

        foreach (PositionedUnit enemy in enemies)
        {
            List<PositionedUnit> enemyAllies = enemies.Where(a => a.Unit.Id != enemy.Unit.Id).ToList();
            TargetSelection? before = existingPlayers.Count > 0
                ? targeting.SelectTarget(new TargetingContext(enemy, existingPlayers, enemyAllies, battle.Threat))
                : null;
            TargetSelection? after = targeting.SelectTarget(new TargetingContext(enemy, playersAfter, enemyAllies, battle.Threat));
            if (after is { } picked && picked.Target.Unit.Id == addedAlly.Unit.Id)
            {
                redirected.Add(new RedirectedIntentPreview(enemy.Unit.Id, enemy.Pos, before?.Target.Unit.Id, picked.Reason));
            }
        }

        return [.. redirected];
    }

    private static ImmutableArray<SynergyPreviewDelta> ComputeSynergyDeltas(BattleAggregate battle, Unit addedUnit)
    {
        IReadOnlyList<ActiveTraitSynergy> before = battle.SynergiesOf(Faction.Player).Active;
        List<Unit> afterUnits = [.. battle.GetAliveUnits(Faction.Player), addedUnit];
        IReadOnlyList<ActiveTraitSynergy> after = TraitSynergyService.ComputeActiveTraits(Faction.Player, afterUnits);

        var deltas = new List<SynergyPreviewDelta>();
        foreach (ActiveTraitSynergy next in after)
        {
            ActiveTraitSynergy? prev = before.FirstOrDefault(t => t.Trait == next.Trait);
            int prevCount = prev?.UniqueUnitCount ?? 0;
            int prevTier = prev?.ActiveTier ?? 0;
            if (next.UniqueUnitCount > prevCount)
            {
                deltas.Add(new SynergyPreviewDelta(next.Trait, prevCount, next.UniqueUnitCount, prevTier, next.ActiveTier));
            }
        }

        return [.. deltas];
    }
}
