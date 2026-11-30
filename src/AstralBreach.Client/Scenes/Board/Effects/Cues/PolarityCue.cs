using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>The battle's polarity, now active, which the lights ease toward.</summary>
internal sealed record PolarityCue(BattlePolarity Polarity) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Lighting.SetPolarity(Polarity, active: true);
}
