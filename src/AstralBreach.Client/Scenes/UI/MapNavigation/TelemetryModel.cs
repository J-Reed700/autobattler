using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's readouts.</summary>
/// <param name="HullSalvage">The commander's hull and the Salvage.</param>
/// <param name="Floor">The floor the commander stands on out of the act's floors, e.g. "FLOOR 3 / 12".</param>
/// <param name="Depth">The breach depth; null off a breach run, when the readout hides.</param>
internal sealed record TelemetryModel(HullSalvageModel HullSalvage, string Floor, RunDepthReading? Depth);
