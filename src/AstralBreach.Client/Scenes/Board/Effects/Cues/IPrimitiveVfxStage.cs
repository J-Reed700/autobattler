namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>
/// Spawns the effects built from plain meshes, lights and overlay text, each of which then lives out its own lifetime.
/// </summary>
internal interface IPrimitiveVfxStage
{
    void Ring(RingCue cue);

    void Sparks(SparkBurstCue cue);

    void Flash(FlashCue cue);

    void FloatingText(FloatingTextCue cue);
}
