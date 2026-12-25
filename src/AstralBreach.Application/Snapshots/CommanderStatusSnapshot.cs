using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The player's commander: which unit it is, its health (which ends the battle at zero), whether its one step per
/// Command Phase is still unused, and its shown promotion stage (persisting after death).
/// </summary>
public sealed record CommanderStatusSnapshot(
    UnitId UnitId,
    int CurrentHp,
    int MaxHp,
    bool StepAvailable,
    PromotionStage Stage);
