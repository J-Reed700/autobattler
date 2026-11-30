using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A hit standee is knocked away from <c>Source</c>.</summary>
internal sealed record HitRecoilCue(UnitId Unit, Vector3 Source, float Strength, bool IsCritical) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.HitRecoil(this);
}
