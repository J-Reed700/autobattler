using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A newly deployed unit's standee drops onto the board.</summary>
internal sealed record SpawnDropCue(UnitId Unit) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.SpawnDrop(Unit);
}
