using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Commands;

/// <summary>How a battle command went: the unit it deployed, promoted or moved, or why it was rejected.</summary>
/// <remarks>
/// Built only by its factories, so a rejection never carries a unit or a promotion, and there is no unset value
/// that could read as a success.
/// </remarks>
public sealed class CommandResult
{
    private CommandResult(BattleCommandError error, bool wasPromotion, UnitId? affectedUnitId)
    {
        Error = error;
        WasPromotion = wasPromotion;
        AffectedUnitId = affectedUnitId;
    }

    public BattleCommandError Error { get; }

    public bool WasPromotion { get; }

    internal UnitId? AffectedUnitId { get; }

    public bool Succeeded => Error == BattleCommandError.None;

    /// <summary>A command that was carried out without acting on a particular unit.</summary>
    public static CommandResult Ok() => new(BattleCommandError.None, wasPromotion: false, affectedUnitId: null);

    /// <summary>A command that was carried out on <paramref name="affectedUnitId"/>.</summary>
    public static CommandResult Ok(UnitId affectedUnitId) => new(BattleCommandError.None, wasPromotion: false, affectedUnitId);

    public static CommandResult Fail(BattleCommandError error) => error == BattleCommandError.None
        ? throw new ArgumentOutOfRangeException(nameof(error), "A rejected command needs a reason.")
        : new(error, wasPromotion: false, affectedUnitId: null);

    /// <summary>The card play's outcome, which is already consistent, as the session reports it.</summary>
    internal static CommandResult From(CardPlayOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        return new(outcome.Error, outcome.WasPromotion, outcome.AffectedUnitId);
    }
}
