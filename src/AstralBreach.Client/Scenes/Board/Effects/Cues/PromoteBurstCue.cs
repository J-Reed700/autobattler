using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A promoted standee bursts with light.</summary>
internal sealed record PromoteBurstCue(UnitId Unit) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.PromoteBurst(Unit);
}
