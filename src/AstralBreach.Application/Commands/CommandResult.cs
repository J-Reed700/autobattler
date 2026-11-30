using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Commands;

public readonly record struct CommandResult(
    bool Succeeded,
    string? Error = null,
    bool WasPromotion = false,
    UnitId? AffectedUnitId = null)
{
    public static CommandResult Ok(UnitId? affectedUnitId = null, bool wasPromotion = false) =>
        new(true, null, wasPromotion, affectedUnitId);

    public static CommandResult Fail(string error) => new(false, error);
}
