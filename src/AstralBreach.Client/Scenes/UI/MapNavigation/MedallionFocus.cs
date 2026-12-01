namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>How a node's medallion stands out while a node is hovered or the legend filters the chart.</summary>
/// <param name="Dimmed">The medallion fades back: it is off the hovered node's paths, or the legend's filter passes it over.</param>
/// <param name="Spotlighted">The legend's filter picks the medallion out.</param>
internal readonly record struct MedallionFocus(bool Dimmed, bool Spotlighted);
