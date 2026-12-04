namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>Where a node stands on the commander's route.</summary>
/// <param name="IsVisited">The commander has been there.</param>
/// <param name="IsCurrent">The commander stands there.</param>
/// <param name="IsReachable">The commander can enter it next.</param>
/// <param name="IsInLiveSubgraph">A path from the commander still reaches it.</param>
internal sealed record ChartNodeStanding(bool IsVisited, bool IsCurrent, bool IsReachable, bool IsInLiveSubgraph);
