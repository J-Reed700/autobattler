namespace AstralBreach.Application.Snapshots;

/// <summary>Where a node sits on the map: its floor and lane, and the jitter that offsets where it is drawn.</summary>
public sealed record MapNodePlacementSnapshot(int Floor, int Lane, float JitterX, float JitterY);
