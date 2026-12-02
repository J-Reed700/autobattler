using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>Text drawn over the board that rises from <c>Position</c> and fades.</summary>
internal sealed record FloatingTextCue(Vector3 Position, string Text, Color Color, int FontSize, float Duration) : IBoardCue
{
    /// <summary>How long a short callout such as a heal or a damage number stays up.</summary>
    public const float CalloutDuration = 0.90f;

    public void Play(BoardCueStage stage) => stage.PrimitiveVfx.FloatingText(this);
}
