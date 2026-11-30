using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// Where a standee stands on a frame and how big, and where its card sits on it, how it is turned in degrees and how
/// it is scaled.
/// </summary>
internal readonly record struct StandeePose(Vector3 Position, Vector3 Scale, Vector3 CardPosition, Vector3 CardRotationDegrees, Vector3 CardScale);
