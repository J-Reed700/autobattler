using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// What an effect runs with: the battle, the unit and faction it acts for, and what it was aimed at.
/// SourceHex is the hex the caller says the effect comes from; without one, the source unit's own hex stands
/// in. XValue is the X spent on an X-cost card.
/// </summary>
public readonly record struct EffectContext(
    IBattleCombatContext Battle,
    Unit? SourceUnit,
    Faction SourceFaction,
    Unit? PrimaryTarget,
    HexCoord? TargetHex,
    HexCoord? SourceHex,
    int XValue)
{
    public int XValue { get; } = XValue >= 0
        ? XValue
        : throw new ArgumentOutOfRangeException(nameof(XValue), XValue, "XValue cannot be negative.");

    public UnitId? SourceId => SourceUnit?.Id;

    public Faction EnemyFaction => SourceFaction.Opposing();

    public Faction FactionOf(TargetSide side) => side switch
    {
        TargetSide.Allies => SourceFaction,
        TargetSide.Enemies => EnemyFaction,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "Unknown target side.")
    };

    public HexCoord? PositionOf(Unit? unit) => unit is null ? null : Battle.Grid.GetUnitPosition(unit.Id);

    /// <summary>The hex of the point's first anchor that has one, else its fallback.</summary>
    public HexCoord? Resolve(HexPoint point)
    {
        ArgumentNullException.ThrowIfNull(point);
        foreach (HexAnchor anchor in point.FirstOf)
        {
            if (HexOf(anchor) is HexCoord hex)
            {
                return hex;
            }
        }

        return point.Fallback;
    }

    private HexCoord? HexOf(HexAnchor anchor) => anchor switch
    {
        HexAnchor.TargetHex => TargetHex,
        HexAnchor.SourceHex => SourceHex ?? PositionOf(SourceUnit),
        HexAnchor.PrimaryTarget => PositionOf(PrimaryTarget),
        HexAnchor.Commander => PositionOf(Battle.GetCommander(SourceFaction)),
        HexAnchor.FrontlineAlly => UnitQueries.FrontlinePosition(Battle, SourceFaction),
        _ => throw new ArgumentOutOfRangeException(nameof(anchor), anchor, "Unknown hex anchor."),
    };
}
