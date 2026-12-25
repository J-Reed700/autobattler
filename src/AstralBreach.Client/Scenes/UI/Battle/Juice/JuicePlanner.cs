using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Scenes.UI.CommanderBarkOverlay;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>Turns a noted batch of battle events into what it plays.</summary>
internal static class JuicePlanner
{
    /// <summary>
    /// The plan for <paramref name="batch"/>, with the kill streak tier the batch reached, if any: its camera punch
    /// plays whichever callout outranks it, and it is marked called either way.
    /// </summary>
    public static JuicePlan PlanFor(JuiceBatch batch)
    {
        StreakCallout? streak = batch.Streak.Due;
        return new JuicePlan(
            [.. batch.Toasts],
            streak?.CameraPunch,
            CalloutFor(batch, streak),
            batch.Boss,
            BarkFor(batch),
            SoundsFor(batch),
            batch.Streak.Called());
    }

    // Dramatic center-screen callouts, prioritized so overlapping events stay crisp: a boss's arrival, a boss's phase
    // shift, an apex or veteran promotion, a kill streak, then a polarity shift.
    private static MomentCue? CalloutFor(JuiceBatch batch, StreakCallout? streak)
    {
        if (batch.Boss is { PhaseNumber: null })
        {
            return MomentCue.BossContact;
        }

        if (batch.BossPhase is { } shift)
        {
            return new MomentCue($"PHASE {shift.PhaseNumber} · {shift.PhaseName.ToUpperInvariant()}", BattleTone.EnemyAccent);
        }

        if (PromotionCue(batch.MaxPromotedStage) is { } promotion)
        {
            return promotion;
        }

        if (streak is not null)
        {
            return new MomentCue(streak.Headline, streak.Tone);
        }

        if (batch.ShiftedPolarity is not { } polarity)
        {
            return null;
        }

        return polarity == BattlePolarity.Solar
            ? new MomentCue("☀ SOLAR POLARITY", BattleTone.SolarAmber)
            : new MomentCue("☾ UMBRAL POLARITY", BattleTone.UmbralViolet);
    }

    // Commander personality barks (cooldown-gated by CommanderBarkOverlay): the commander's own wounds first, then a
    // promotion, then a big hit by the player's side.
    private static MomentCue? PromotionCue(PromotionStage stage) => stage switch
    {
        PromotionStage.Apex or PromotionStage.PastApex => new MomentCue(PromotionCueText.ApexOverdrive, BattleTone.TierApexGold),
        PromotionStage.Veteran => new MomentCue(UnitDossierText.VeteranAscension, BattleTone.ForgeMoltenGold),
        PromotionStage.Base => null,
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Undefined promotion stage.")
    };

    private static BarkTrigger? BarkFor(JuiceBatch batch)
    {
        if (batch.Has(BatchMoment.CommanderDamaged))
        {
            return BarkTrigger.CommanderDamaged;
        }

        if (batch.Has(BatchMoment.Promote))
        {
            return BarkTrigger.UnitPromoted;
        }

        return batch.Has(BatchMoment.BigPlayerHit) ? BarkTrigger.BigHit : null;
    }

    // High-impact priority cues (throttled to 1 per cue category per batch). A crit drowns out a plain attack, and a
    // broken shield the plain damage and shield gain it also made.
    private static List<SfxCueId> SoundsFor(JuiceBatch batch)
    {
        var sounds = new List<SfxCueId>();
        AddIf(sounds, batch.Has(BatchMoment.HeroDeploy), SfxCueId.HeroDeploy);
        AddIf(sounds, batch.Has(BatchMoment.EnemyWave), SfxCueId.WaveHorn);
        AddIf(sounds, batch.Has(BatchMoment.Promote), SfxCueId.Promote);
        AddIf(sounds, batch.Has(BatchMoment.Death), SfxCueId.UnitDeath);
        AddIf(sounds, batch.Has(BatchMoment.ShieldBreak), SfxCueId.ShieldBreak);
        if (HitCue(batch) is { } hit)
        {
            sounds.Add(hit);
        }

        AddIf(sounds, batch.Has(BatchMoment.Damage) && !batch.Has(BatchMoment.Crit) && !batch.Has(BatchMoment.ShieldBreak), SfxCueId.Damage);
        AddIf(sounds, batch.Has(BatchMoment.KnockbackCollision), SfxCueId.KnockbackCollision);
        AddIf(sounds, batch.Has(BatchMoment.StatusProc), SfxCueId.StatusProc);
        AddIf(sounds, batch.ShiftedPolarity is not null || batch.Has(BatchMoment.BossPhaseShift), SfxCueId.PolarityShift);
        AddIf(sounds, batch.Has(BatchMoment.Cast), SfxCueId.AbilityCast);
        AddIf(sounds, batch.Has(BatchMoment.ShieldGain) && !batch.Has(BatchMoment.ShieldBreak), SfxCueId.Shield);
        return sounds;
    }

    private static SfxCueId? HitCue(JuiceBatch batch)
    {
        if (batch.Has(BatchMoment.Crit))
        {
            return SfxCueId.CriticalHit;
        }

        return batch.Has(BatchMoment.Attack) ? SfxCueId.Attack : null;
    }

    private static void AddIf(List<SfxCueId> sounds, bool when, SfxCueId cue)
    {
        if (when)
        {
            sounds.Add(cue);
        }
    }
}
