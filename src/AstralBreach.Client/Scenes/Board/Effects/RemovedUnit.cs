using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>A unit whose standee the latest snapshot removed: where it stood, and whether it was a large unit or a hero.</summary>
internal readonly record struct RemovedUnit(bool IsHighValue, Vector3 Position);
