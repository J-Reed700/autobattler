using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>The commander's hull and the run's Salvage, as every run screen's header reads them.</summary>
/// <param name="Hull">The hull out of its max, e.g. "62/88".</param>
/// <param name="HullColor">The hull's color, by how much of it is left.</param>
/// <param name="HullFill">How full the hull's bar is, 0 to 1.</param>
/// <param name="Salvage">The Salvage, e.g. "80 ◈".</param>
public sealed record HullSalvageModel(string Hull, Color HullColor, float HullFill, string Salvage);
