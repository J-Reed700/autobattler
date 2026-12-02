using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Lighting;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>The parts of the board that cues play on.</summary>
/// <param name="ShaderVfx">Spawns the strike effects drawn as shader quads.</param>
/// <param name="PrimitiveVfx">Spawns rings, sparks, flashes and floating text.</param>
/// <param name="Standees">Animates the units' standees.</param>
/// <param name="Camera">The camera's shake and punch.</param>
/// <param name="Lighting">The lights' battle polarity.</param>
/// <param name="RequestHitstop">Asks the battle screen to freeze the action for a number of seconds.</param>
internal sealed record BoardCueStage(
    IShaderVfxStage ShaderVfx,
    IPrimitiveVfxStage PrimitiveVfx,
    IStandeeStage Standees,
    CameraMotion Camera,
    PolarityLighting Lighting,
    Action<float> RequestHitstop)
{
    /// <summary>Plays <paramref name="cues"/> in order, so a cue sees every change the cues before it made.</summary>
    public void Play(IEnumerable<IBoardCue> cues)
    {
        foreach (IBoardCue cue in cues)
        {
            cue.Play(this);
        }
    }
}
