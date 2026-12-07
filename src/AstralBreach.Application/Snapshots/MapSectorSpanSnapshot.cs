namespace AstralBreach.Application.Snapshots;

/// <summary>An inclusive floor range making up one named sector span on an act's star-chart.</summary>
public sealed record MapSectorSpanSnapshot(int StartFloor, int EndFloor);
