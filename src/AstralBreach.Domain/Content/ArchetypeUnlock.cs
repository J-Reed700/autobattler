using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The tier 2 unlock of the units of one movement archetype whose definitions name none of their own.</summary>
/// <param name="Archetype">The movement archetype.</param>
public sealed record ArchetypeUnlock(MovementArchetype Archetype) : TierUnlock;
