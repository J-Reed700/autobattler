using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// One freshly built arena battle and handles to the units placed in it. A layout leaves out the units it does
/// not place; the fallen units are dead and off the grid, so their last hexes are kept here.
/// </summary>
internal sealed class ArenaRoster
{
    public required BattleAggregate Battle { get; init; }
    public Unit Commander => Battle.PlayerCommander;
    public Unit? Caster { get; init; }
    public Unit? Smith { get; init; }
    public Unit? Banner { get; init; }
    public Unit? FrailAlly { get; init; }
    public Unit? Construct { get; init; }
    public Unit? FallenAlly { get; init; }
    public HexCoord? FallenAllyHex { get; init; }
    public Unit? FrontEnemy { get; init; }
    public Unit? FrailEnemy { get; init; }
    public Unit? CasterEnemy { get; init; }
    public Unit? FlankEnemy { get; init; }
    public Unit? Boss { get; init; }
    public Unit? FallenEnemy { get; init; }

    /// <summary>The unit's hex, or none for a unit the layout leaves out or one off the board.</summary>
    public HexCoord? HexOf(Unit? unit) => unit is null ? null : Battle.Grid.GetUnitPosition(unit.Id);

    /// <summary>The hex of a unit that must be on the board, failing loudly when it is not.</summary>
    public HexCoord PositionOf(Unit unit)
    {
        HarnessFaultException.ThrowIfNull(unit);
        return Battle.Grid.GetUnitPosition(unit.Id)
            ?? throw new HarnessFaultException($"{unit.Id} ({unit.Definition.Id}) is not on the board.");
    }
}
