using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Queries;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// Pure read-only Application collaborator that projects <see cref="BattleDeploymentPreview"/> into a
/// <see cref="CardPlayPreviewSnapshot"/> for the Client's drag-to-hex and click-to-aim sightlines.
/// </summary>
internal sealed class BattlePreviewer
{
    private readonly BattleAggregate _battle;
    private readonly ITargetingPolicy _targeting;
    private readonly IMovementPolicy _movement;
    private readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> _unitCatalog;

    public BattlePreviewer(
        BattleAggregate battle,
        ITargetingPolicy targeting,
        IMovementPolicy movement,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> unitCatalog)
    {
        _battle = battle ?? throw new ArgumentNullException(nameof(battle));
        _targeting = targeting ?? throw new ArgumentNullException(nameof(targeting));
        _movement = movement ?? throw new ArgumentNullException(nameof(movement));
        _unitCatalog = unitCatalog ?? throw new ArgumentNullException(nameof(unitCatalog));
    }

    /// <summary>Forecasts playing <paramref name="cardId"/> from hand on <paramref name="targetHex"/>, or null if not previewable.</summary>
    public CardPlayPreviewSnapshot? PreviewCardPlay(CardInstanceId cardId, HexCoord targetHex)
    {
        CardInstance? card = _battle.Deck.Hand.FirstOrDefault(c => c.Id == cardId);
        if (card is null)
        {
            return null;
        }

        DeploymentPreview? preview = BattleDeploymentPreview.Compute(_battle, _targeting, _movement, _unitCatalog, card, targetHex);
        return preview is null ? null : Map(preview);
    }

    private static CardPlayPreviewSnapshot Map(DeploymentPreview preview) =>
        new(
            TargetHex: preview.TargetHex,
            IsPromotion: preview.IsPromotion,
            ReachHexes: preview.ReachHexes,
            Action: new ProjectedActionSnapshot(
                BlinkLandingHex: preview.Action.BlinkLandingHex,
                ProjectedTarget: preview.Action.Target is { } t
                    ? new UnitTargetSnapshot(t.TargetUnitId, t.TargetPosition, t.Reason, t.IsLocked, t.IsInRange, t.WillCastAbilitySoon)
                    : null,
                GuardedCommanderHex: preview.Action.GuardedCommanderHex),
            RedirectedEnemies: [.. preview.RedirectedEnemies.Select(static r => new RedirectedIntentSnapshot(r.EnemyUnitId, r.EnemyPosition, r.PreviousTargetId, r.NewReason))],
            SynergyDeltas: [.. preview.SynergyDeltas.Select(static s => new SynergyDeltaSnapshot(s.Trait, s.PreviousCount, s.NewCount, s.PreviousTier, s.NewTier))]);
}
