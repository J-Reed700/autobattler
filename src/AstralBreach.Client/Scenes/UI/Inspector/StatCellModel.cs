using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>One cell of the stat grid: a stat's key over its value.</summary>
/// <param name="Key">The stat's key, e.g. "ATK".</param>
/// <param name="Value">The stat's value.</param>
/// <param name="Ink">The value's color, which marks a stat raised above the unit's tier.</param>
internal sealed record StatCellModel(string Key, string Value, Color Ink);
