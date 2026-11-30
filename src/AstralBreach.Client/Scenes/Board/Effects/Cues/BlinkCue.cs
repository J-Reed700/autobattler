using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A standee blinks to <c>Floor</c>.</summary>
internal sealed record BlinkCue(UnitId Unit, Vector3 Floor) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.BlinkTo(this);
}
