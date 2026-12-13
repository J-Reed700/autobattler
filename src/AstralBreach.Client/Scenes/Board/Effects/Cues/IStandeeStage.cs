using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>
/// Animates the standees of the units on the board. Each cue names a unit with a standee, as the effects cue only the
/// standees they found, and a cue naming a unit without one fails.
/// </summary>
internal interface IStandeeStage
{
    void SpawnDrop(UnitId unit);

    void MeleeAttack(MeleeAttackCue cue);

    void RangedRecoil(RangedRecoilCue cue);

    void AbilityCast(AbilityCastCue cue);

    void HitFlash(HitFlashCue cue);

    void HitRecoil(HitRecoilCue cue);

    void BlinkTo(BlinkCue cue);

    void PromoteBurst(UnitId unit);

    void Shockwave(ShockwaveCue cue);
}
