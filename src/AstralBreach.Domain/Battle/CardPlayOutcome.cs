using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

public readonly record struct CardPlayOutcome(bool Success, string? ErrorMessage = null, bool WasPromotion = false, UnitId? AffectedUnitId = null)
{
    public static CardPlayOutcome Ok(UnitId? affectedUnitId = null, bool wasPromotion = false) =>
        new(true, null, wasPromotion, affectedUnitId);

    public static CardPlayOutcome Fail(string error) => new(false, error);
}
