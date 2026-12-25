using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Player-facing headline, detail, and status readout for a star-chart node.</summary>
internal sealed record StarChartNodeCopy(string Headline, string Detail, string StatusText, Color StatusColor);
