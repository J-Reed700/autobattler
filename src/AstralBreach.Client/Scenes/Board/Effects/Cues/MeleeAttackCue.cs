using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A standee lunges at <c>Target</c>.</summary>
internal sealed record MeleeAttackCue(UnitId Unit, Vector3 Target, bool IsCritical) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.MeleeAttack(this);
}
