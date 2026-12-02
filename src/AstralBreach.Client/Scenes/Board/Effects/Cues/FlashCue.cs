using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A brief point light that dims to nothing.</summary>
internal sealed record FlashCue(Vector3 Position, Color Color, float Energy, float Duration) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.PrimitiveVfx.Flash(this);
}
