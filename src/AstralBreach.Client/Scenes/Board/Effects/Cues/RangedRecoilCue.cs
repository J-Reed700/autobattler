using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A standee recoils from firing at <c>Target</c>.</summary>
internal sealed record RangedRecoilCue(UnitId Unit, Vector3 Target) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.RangedRecoil(this);
}
