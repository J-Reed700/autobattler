using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// An arc's place and sweep for <see cref="ICanvas.DrawArc"/>: the circle it lies on, the angles it runs between, in
/// radians, and how many points draw it, as <see cref="CanvasItem.DrawArc"/> takes them.
/// </summary>
internal readonly record struct CanvasArc(Vector2 Center, float Radius, float StartAngle, float EndAngle, int PointCount);
