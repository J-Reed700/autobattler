using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A camera-facing energy ribbon stretched from <c>From</c> to <c>To</c>.</summary>
internal sealed record BeamCue(Vector3 From, Vector3 To, Color Color, float Width, float Duration) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.ShaderVfx.Beam(this);
}
