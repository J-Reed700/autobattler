namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>More camera shake.</summary>
internal sealed record CameraShakeCue(float Amount) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Camera.AddShake(Amount);
}
