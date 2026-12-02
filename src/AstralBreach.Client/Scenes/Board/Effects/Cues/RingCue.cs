using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A flat ring that spreads over the floor from <c>StartScale</c> to <c>EndScale</c> and fades.</summary>
internal sealed record RingCue(Vector3 Center, Color Color, float StartScale, float EndScale, float Duration) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.PrimitiveVfx.Ring(this);
}
