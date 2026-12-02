using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A hit standee flashes.</summary>
internal sealed record HitFlashCue(UnitId Unit, bool IsCritical) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.HitFlash(this);
}
