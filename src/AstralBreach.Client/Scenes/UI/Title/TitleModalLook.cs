using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The shape and color of a <see cref="TitleModal"/>.</summary>
internal sealed record TitleModalLook(string Name, int ZIndex, float CardWidth, float CardHeight, Color Border, Color Accent, int Separation);
