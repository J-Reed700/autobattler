using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Inputs needed by an <see cref="ITargetingPolicy"/> to score and pick a target.</summary>
public sealed record TargetingContext(
    PositionedUnit Actor,
    IReadOnlyList<PositionedUnit> Enemies,
    IReadOnlyThreatTable Threat)
{
    public IReadOnlyList<PositionedUnit> Enemies { get; } = Enemies ?? throw new ArgumentNullException(nameof(Enemies));

    public IReadOnlyThreatTable Threat { get; } = Threat ?? throw new ArgumentNullException(nameof(Threat));

    public static TargetingContext WithoutThreat(PositionedUnit actor, IReadOnlyList<PositionedUnit> enemies) =>
        new(actor, enemies, EmptyThreatTable.Instance);
}
