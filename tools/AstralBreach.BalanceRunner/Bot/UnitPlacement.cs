using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Where the bot plays a Unit card: onto a copy of the unit already on the board to promote it once the board is
/// filling up (or always, for a construct forged by an order), else onto an open deploy hex (frontliners in front),
/// else onto any copy to promote.
/// </summary>
internal sealed class UnitPlacement(IContentCatalog catalog, DeployHexChoice deployHexes)
{
    /// <summary>The number of allies on the board from which the bot promotes a copy before deploying another.</summary>
    public const int AlliesBeforePromoting = 3;

    /// <summary>The range below which a Bulwark, Vanguard or Swarm unit deploys in front.</summary>
    public const int FrontlinerRangeLimit = 3;

    private readonly FrozenSet<UnitDefId> _forgedConstructs = catalog.Cards.Values
        .SelectMany(c => c.Play.OrderEffectParts().OfType<ForgeConstructStep>())
        .Select(s => s.Construct)
        .ToFrozenSet();

    /// <exception cref="InvalidOperationException">The card deploys no unit.</exception>
    public TargetChoice Choose(CardSnapshot card, BoardView view)
    {
        UnitDefId unitId = card.Payload.DeployUnitDefId
            ?? throw new InvalidOperationException($"Unit card {card.DefId} deploys no unit.");
        UnitDefinition unit = catalog.GetUnit(unitId);

        if ((view.Allies.Length >= AlliesBeforePromoting || _forgedConstructs.Contains(unitId)) &&
            PromotionTarget(view.Allies, unitId) is { } copy)
        {
            return TargetChoice.At(copy.Position);
        }

        if (deployHexes.FirstOpen(IsFrontliner(unit) ? deployHexes.FrontlineColumns : deployHexes.BacklineColumns) is { } open)
        {
            return TargetChoice.At(open);
        }

        return PromotionTarget(view.Allies, unitId) is { } fallback ? TargetChoice.At(fallback.Position) : TargetChoice.Skip;
    }

    private static bool IsFrontliner(UnitDefinition unit) =>
        unit.Profile.MovementArchetype is MovementArchetype.Bulwark or MovementArchetype.Vanguard or MovementArchetype.Swarm &&
        unit.BaseStats.Range < FrontlinerRangeLimit;

    // The copy of the highest tier, the healthiest of those.
    private static UnitSnapshot? PromotionTarget(ImmutableArray<UnitSnapshot> allies, UnitDefId unitId) =>
        allies
            .Where(u => u.Profile.DefId == unitId)
            .OrderByDescending(u => u.Loadout.Tier)
            .ThenByDescending(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault();
}
