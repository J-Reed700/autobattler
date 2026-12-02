namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A camera punch: a brief dolly-in, FOV kick and shake.</summary>
internal sealed record CameraPunchCue(float Intensity) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Camera.Punch(Intensity);
}
