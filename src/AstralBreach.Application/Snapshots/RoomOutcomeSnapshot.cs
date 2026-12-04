using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What the room the run last left did: its kind and the amounts that go with it, for the screen to word.</summary>
/// <param name="Kind">What the room did.</param>
/// <param name="Salvage">The Salvage a vault's cache paid out; zero for any other outcome.</param>
/// <param name="ResultText">What a shrine's choice did, in its content's words; empty for any other outcome.</param>
public sealed record RoomOutcomeSnapshot(RoomOutcomeKind Kind, int Salvage, string ResultText);
