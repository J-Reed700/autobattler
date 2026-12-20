using System.Collections.Immutable;

namespace AstralBreach.Domain.Primitives;

/// <summary>Single owner of the facts about <see cref="StatusType"/> as a whole.</summary>
public static class StatusTypes
{
    /// <summary>Every status, in the order the enum declares them, built once so a loop over them allocates nothing.</summary>
    public static readonly ImmutableArray<StatusType> All = [.. Enum.GetValues<StatusType>()];
}
