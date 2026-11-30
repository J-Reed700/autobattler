using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>
/// What one move of a standee does on a frame: how far it carries the standee, and how far it lifts, pitches, rolls
/// and squashes the card.
/// </summary>
internal readonly record struct CardMove(Vector3 Offset, float Hop, float PitchDegrees, float RollDegrees, Vector3 Scale)
{
    /// <summary>A move that does nothing, which a move gives on the frames it is not playing.</summary>
    public static CardMove None { get; } = new(Vector3.Zero, 0.0f, 0.0f, 0.0f, Vector3.One);
}
