using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>An impact quad that bursts in <paramref name="Style"/>.</summary>
internal sealed record ImpactBurstCue(Vector3 Position, Color Color, ImpactBurstStyle Style, float Scale, float Duration) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.ShaderVfx.ImpactBurst(this);
}
