using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Grid coordinates and layout jitter for a star-chart node.</summary>
internal sealed record StarChartNodePlacement(MapNodeId Id, int Floor, int Lane, float JitterX, float JitterY);
