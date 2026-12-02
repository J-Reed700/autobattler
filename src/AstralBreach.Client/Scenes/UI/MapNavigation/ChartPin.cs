using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The commander's pin on the chart.</summary>
/// <param name="Commander">The unit whose portrait the pin shows.</param>
/// <param name="Node">The node the commander stands on; null before the first jump, when the pin marks the embarkation point.</param>
internal sealed record ChartPin(UnitDefId Commander, MapNodeId? Node);
