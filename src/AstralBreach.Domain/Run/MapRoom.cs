using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Choosing the next node on the map. <see cref="LastEventSummary"/> tells what the room just left did, when it did
/// something worth telling; selecting the next node clears it.
/// </summary>
internal sealed record MapRoom(string? LastEventSummary) : RunRoom
{
    /// <summary>The map with nothing to tell: at the start of an act, and after a room that says nothing on leaving.</summary>
    public static MapRoom Quiet { get; } = new(LastEventSummary: null);

    public override RunPhase Phase => RunPhase.MapNavigation;
}
