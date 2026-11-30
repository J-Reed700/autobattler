using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>One property as a dump writes it: its name, its value, and the value's canonical text.</summary>
internal readonly record struct PropertyText(string Name, Variant Value, string Text);
