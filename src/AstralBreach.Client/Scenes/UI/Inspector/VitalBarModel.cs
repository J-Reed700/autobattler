using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A vital bar: its caption and readout over a bar filled to its value.</summary>
/// <param name="Caption">The bar's caption, e.g. "HP".</param>
/// <param name="Readout">The figures at the bar's right, e.g. "12 / 20".</param>
/// <param name="Value">How far the bar fills, from 0 to <paramref name="Max"/>.</param>
/// <param name="Max">The value that fills the bar, at least 1.</param>
/// <param name="Fill">The bar's fill color.</param>
internal sealed record VitalBarModel(string Caption, string Readout, double Value, double Max, Color Fill);
