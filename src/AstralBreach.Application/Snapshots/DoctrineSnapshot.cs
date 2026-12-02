using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The encounter's doctrine: its name and description, the unit bearing it once that unit has arrived, and whether it
/// is in force, which it is while its bearer lives.
/// </summary>
public sealed record DoctrineSnapshot(
    string Name,
    string Description,
    UnitId? BearerUnitId,
    bool IsInForce);
