using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A camera-facing dart that flies from <c>From</c> to <c>To</c>.</summary>
internal sealed record BoltCue(Vector3 From, Vector3 To, Color Color, float Duration, float Length, float Width) : IBoardCue
{
    /// <summary>The length of an ordinary attack's dart, which a short flight shortens further.</summary>
    public const float DefaultLength = 1.35f;

    public const float DefaultWidth = 0.42f;

    public void Play(BoardCueStage stage) => stage.ShaderVfx.Bolt(this);
}
