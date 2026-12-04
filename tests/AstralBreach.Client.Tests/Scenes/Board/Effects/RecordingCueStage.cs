using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

/// <summary>
/// A stage that spawns nothing and animates nothing, but records each effect and standee cue played on it, in order,
/// and each hitstop asked for.
/// </summary>
internal sealed class RecordingCueStage : IShaderVfxStage, IPrimitiveVfxStage, IStandeeStage
{
    public RecordingCueStage()
    {
        Stage = new BoardCueStage(this, this, this, Camera, Lighting, Hitstops.Add);
    }

    public BoardCueStage Stage { get; }

    public List<IBoardCue> Played { get; } = [];

    public List<float> Hitstops { get; } = [];

    public CameraMotion Camera { get; } = new();

    public PolarityLighting Lighting { get; } = new(ActTheme.AstralPerimeter);

    public void SlashArc(SlashArcCue cue) => Played.Add(cue);

    public void Beam(BeamCue cue) => Played.Add(cue);

    public void Bolt(BoltCue cue) => Played.Add(cue);

    public void ImpactBurst(ImpactBurstCue cue) => Played.Add(cue);

    public void Ring(RingCue cue) => Played.Add(cue);

    public void Sparks(SparkBurstCue cue) => Played.Add(cue);

    public void Flash(FlashCue cue) => Played.Add(cue);

    public void FloatingText(FloatingTextCue cue) => Played.Add(cue);

    public void SpawnDrop(UnitId unit) => Played.Add(new SpawnDropCue(unit));

    public void MeleeAttack(MeleeAttackCue cue) => Played.Add(cue);

    public void RangedRecoil(RangedRecoilCue cue) => Played.Add(cue);

    public void AbilityCast(UnitId unit) => Played.Add(new AbilityCastCue(unit));

    public void HitFlash(HitFlashCue cue) => Played.Add(cue);

    public void HitRecoil(HitRecoilCue cue) => Played.Add(cue);

    public void BlinkTo(BlinkCue cue) => Played.Add(cue);

    public void PromoteBurst(UnitId unit) => Played.Add(new PromoteBurstCue(unit));

    public void Shockwave(ShockwaveCue cue) => Played.Add(cue);
}
