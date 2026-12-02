namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's readouts.</summary>
/// <param name="Hull">The commander's hull.</param>
/// <param name="Salvage">The Salvage, e.g. "80 ◈".</param>
/// <param name="Floor">The floor the commander stands on out of the act's floors, e.g. "FLOOR 3 / 12".</param>
/// <param name="Depth">The breach depth; null off a breach run, when the readout hides.</param>
internal sealed record TelemetryModel(HullReadout Hull, string Salvage, string Floor, DepthReadout? Depth);
