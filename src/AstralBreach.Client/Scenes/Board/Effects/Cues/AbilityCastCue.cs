using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A standee rears up to cast its ability.</summary>
internal sealed record AbilityCastCue(UnitId Unit) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.AbilityCast(Unit);
}
