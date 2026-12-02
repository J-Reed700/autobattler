namespace AstralBreach.Domain.Run;

/// <summary>Where a node sits on its act's map: its floor and lane, and how far it is drawn off the grid.</summary>
/// <param name="Floor">The floor the node is on, counted from the act's first.</param>
/// <param name="Lane">The lane the node is in.</param>
/// <param name="JitterX">How far across the node is drawn off its grid point.</param>
/// <param name="JitterY">How far up or down the node is drawn off its grid point.</param>
public sealed record MapNodePlacement(int Floor, int Lane, float JitterX = 0.0f, float JitterY = 0.0f);
