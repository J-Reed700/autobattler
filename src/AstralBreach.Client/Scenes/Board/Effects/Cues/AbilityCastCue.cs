using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A standee rears up to cast its ability, turned to face its target at <c>Target</c> when it casts at one.</summary>
internal sealed record AbilityCastCue(UnitId Unit, Vector3? Target) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.AbilityCast(this);
}
