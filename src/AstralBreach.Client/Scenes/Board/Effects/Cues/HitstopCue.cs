namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A request that the battle screen freeze the action for a heavy moment.</summary>
internal sealed record HitstopCue(float Seconds) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.RequestHitstop(Seconds);
}
