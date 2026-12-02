namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>
/// One thing a battle event shows on the board: a visual effect, a standee animation, a camera kick or a hitstop. An
/// effect handler says what to show as cues, and each cue plays itself on the part of the board that shows it.
/// </summary>
internal interface IBoardCue
{
    void Play(BoardCueStage stage);
}
