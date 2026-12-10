using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Combat.Policies;

/// <summary>
/// The board facts a movement policy sees at the moment it decides one unit's move, and nothing else: services
/// such as the pathfinder go into a policy's constructor. <paramref name="Target"/> is one of
/// <paramref name="Enemies"/>. <paramref name="Allies"/> is the other units on the actor's side that are on the
/// board, the actor not among them; it is empty, never null, when there are none. The constructor throws
/// <see cref="ArgumentException"/> when either promise is broken, and copies both lists so the promises hold for
/// the situation's whole life. Every property is get-only, so <c>with</c> cannot break them.
/// </summary>
public sealed record MovementSituation(
    PositionedUnit Actor,
    PositionedUnit Target,
    IReadOnlyList<PositionedUnit> Enemies,
    IReadOnlyList<PositionedUnit> Allies,
    IHexGridReadOnly Grid,
    IReadOnlyThreatTable Threat)
{
    public PositionedUnit Actor { get; } = Actor;

    public PositionedUnit Target { get; } = Enemies is not null && !Enemies.Contains(Target)
        ? throw new ArgumentException("The target must be one of the enemies.", nameof(Target))
        : Target;

    public IReadOnlyList<PositionedUnit> Enemies { get; } = [.. Enemies ?? throw new ArgumentNullException(nameof(Enemies))];

    public IReadOnlyList<PositionedUnit> Allies { get; } = Allies is not null && Allies.Any(a => a.Unit.Id == Actor.Unit.Id)
        ? throw new ArgumentException("The allies must not include the actor.", nameof(Allies))
        : [.. Allies ?? throw new ArgumentNullException(nameof(Allies))];

    public IHexGridReadOnly Grid { get; } = Grid ?? throw new ArgumentNullException(nameof(Grid));

    public IReadOnlyThreatTable Threat { get; } = Threat ?? throw new ArgumentNullException(nameof(Threat));
}
