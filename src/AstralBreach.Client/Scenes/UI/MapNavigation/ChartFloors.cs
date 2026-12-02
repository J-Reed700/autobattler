namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The floors the chart marks.</summary>
/// <param name="Current">The floor the commander stands on; -1 before the first jump.</param>
/// <param name="Reachable">The floors of the nodes the commander can enter next.</param>
internal sealed record ChartFloors(int Current, HashSet<int> Reachable);
