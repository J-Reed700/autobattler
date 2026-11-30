using Godot;

namespace AstralBreach.Client.Scenes.Board.Camera;

/// <summary>Where the board camera stands this frame, still looking at the board's centre, and how wide it sees.</summary>
internal readonly record struct CameraPose(Vector3 Position, float Fov);
