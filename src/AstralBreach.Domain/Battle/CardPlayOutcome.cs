using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>How a card play went: the unit it deployed, promoted or acted on, or why it was rejected.</summary>
/// <remarks>
/// Built only by its factories, so a rejection never carries a unit or a promotion, and there is no unset value
/// that could read as a success.
/// </remarks>
public sealed class CardPlayOutcome
{
    private CardPlayOutcome(BattleCommandError error, bool wasPromotion, UnitId? affectedUnitId)
    {
        Error = error;
        WasPromotion = wasPromotion;
        AffectedUnitId = affectedUnitId;
    }

    public BattleCommandError Error { get; }

    public bool WasPromotion { get; }

    public UnitId? AffectedUnitId { get; }

    public bool Succeeded => Error == BattleCommandError.None;

    /// <summary>A play that resolved; an order with no target unit affects none.</summary>
    public static CardPlayOutcome Ok(UnitId? affectedUnitId) => new(BattleCommandError.None, wasPromotion: false, affectedUnitId);

    /// <summary>A unit card played onto a matching ally, which promoted it.</summary>
    public static CardPlayOutcome Promoted(UnitId unitId) => new(BattleCommandError.None, wasPromotion: true, unitId);

    public static CardPlayOutcome Fail(BattleCommandError error) => error == BattleCommandError.None
        ? throw new ArgumentOutOfRangeException(nameof(error), "A rejected play needs a reason.")
        : new(error, wasPromotion: false, affectedUnitId: null);
}
