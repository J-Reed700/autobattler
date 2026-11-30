namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>Spawns the strike effects drawn as shader quads, each of which then lives out its own lifetime.</summary>
internal interface IShaderVfxStage
{
    void SlashArc(SlashArcCue cue);

    void Beam(BeamCue cue);

    void Bolt(BoltCue cue);

    void ImpactBurst(ImpactBurstCue cue);
}
