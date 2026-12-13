using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Standees;

/// <summary>
/// Plays standee cues on the roster's standees. A cue names a unit with a standee, so one naming a unit without throws
/// a <see cref="KeyNotFoundException"/>.
/// </summary>
internal sealed class StandeeAnimator : IStandeeStage
{
    // How far, squared, a shockwave reaches the standees around it.
    private const float ShockwaveReachSquared = 22.0f;

    private readonly StandeeRoster _roster;

    public StandeeAnimator(StandeeRoster roster)
    {
        _roster = roster;
    }

    public void SpawnDrop(UnitId unit) => _roster.StandeeOf(unit).TriggerSpawnDrop();

    public void MeleeAttack(MeleeAttackCue cue) => _roster.StandeeOf(cue.Unit).TriggerMeleeAttack(cue.Target, cue.IsCritical);

    public void RangedRecoil(RangedRecoilCue cue) => _roster.StandeeOf(cue.Unit).TriggerRangedRecoil(cue.Target);

    public void AbilityCast(AbilityCastCue cue) => _roster.StandeeOf(cue.Unit).TriggerAbilityCast(cue.Target);

    public void HitFlash(HitFlashCue cue) => _roster.StandeeOf(cue.Unit).TriggerHitFlash(cue.IsCritical);

    public void HitRecoil(HitRecoilCue cue) => _roster.StandeeOf(cue.Unit).TriggerHitRecoil(cue.Source, cue.Strength, cue.IsCritical);

    public void BlinkTo(BlinkCue cue) => _roster.StandeeOf(cue.Unit).TriggerBlinkTo(cue.Floor);

    public void PromoteBurst(UnitId unit) => _roster.StandeeOf(unit).TriggerPromoteBurst();

    public void Shockwave(ShockwaveCue cue)
    {
        foreach (UnitStandee3D standee in _roster.Around(cue.Epicenter, ShockwaveReachSquared, cue.Excluded))
        {
            standee.TriggerHitRecoil(cue.Epicenter, cue.Strength, isCritical: false);
        }
    }
}
