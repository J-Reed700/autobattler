using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>What a unit's statuses are, for everything that only reads them; the unit alone changes them.</summary>
public interface IStatusReadout
{
    /// <summary>The ticks the unit stays frozen for; 0 when it is not.</summary>
    int FreezeRemainingTicks { get; }

    /// <summary>Whether the unit is frozen: it cannot move, attack or cast.</summary>
    bool IsFrozen { get; }

    /// <summary>Whether the unit bears any negative status or is frozen.</summary>
    bool HasNegativeStatus { get; }

    /// <summary>Every status the unit bears, with its stacks.</summary>
    IReadOnlyDictionary<StatusType, int> AllStacks { get; }

    /// <summary>The stacks of <paramref name="status"/> the unit bears; 0 when it bears none.</summary>
    int GetStacks(StatusType status);

    /// <summary>What Stasis leaves of the unit's haste and mana regeneration, from 1 for none down to its deepest slow.</summary>
    double StasisSlowFactor { get; }

    /// <summary>Whether adding <paramref name="stacks"/> of <paramref name="status"/> now would freeze the unit.</summary>
    bool WouldFreeze(StatusType status, int stacks);
}
