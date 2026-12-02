using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Where on its act's map a saved run is, the phase it is in, and the room it is in, for a save.</summary>
/// <param name="ActNumber">The act the run is in.</param>
/// <param name="CurrentNodeId">The node the run is at; null before it has entered one.</param>
/// <param name="VisitedNodeIds">The nodes of the act the run has entered.</param>
/// <param name="Phase">The phase the run is in, which the room's state must agree with.</param>
/// <param name="Room">The state of the room the run is in.</param>
public sealed record RunPositionMemento(
    int ActNumber,
    MapNodeId? CurrentNodeId,
    IReadOnlyList<MapNodeId> VisitedNodeIds,
    RunPhase Phase,
    RunRoomMemento Room);
