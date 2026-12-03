using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Choosing the next node on the map. <see cref="LastOutcome"/> tells what the room just left did, when it did
/// something worth telling; selecting the next node clears it.
/// </summary>
internal sealed record MapRoom(RoomOutcome? LastOutcome) : RunRoom
{
    /// <summary>The map with nothing to tell: at the start of an act, and after a room that says nothing on leaving.</summary>
    public static MapRoom Quiet { get; } = new(LastOutcome: null);

    public override RunPhase Phase => RunPhase.MapNavigation;
}
