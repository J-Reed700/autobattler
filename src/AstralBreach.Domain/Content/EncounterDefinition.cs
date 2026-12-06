using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// A fight the player can meet: its enemies and when each arrives, its tier and act, and the doctrine its squad
/// fights by, if any, which the one spawn marked its bearer carries.
/// </summary>
public sealed record EncounterDefinition(
    EncounterDefId Id,
    string Name,
    IReadOnlyList<EnemySpawnSpec> Spawns,
    EncounterTier Tier = EncounterTier.Skirmish,
    int ActNumber = 1,
    DoctrineDefId? DoctrineId = null,
    BattlefieldLayout BoardLayout = BattlefieldLayout.Standard7x6)
{
    /// <summary>Whether the encounter is a boss fight: the one tier whose battle ends on the boss and escalates sooner.</summary>
    public bool IsBoss => Tier == EncounterTier.Boss;

    /// <summary>
    /// Whether the encounter is an elite or boss fight, which the sector scales harder. The battle and the map's threat
    /// preview both scale by this, never by the node the encounter is met on.
    /// </summary>
    public bool IsEliteOrBoss => Tier is EncounterTier.Elite or EncounterTier.Boss;
}
