using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice;

public sealed class JuicePlannerTests
{
    private static readonly BossArrival Warden = new(new UnitDefId("obsidian_warden"), "Obsidian Warden", PromotionStage.Base);

    private readonly JuiceBatch _batch = new Juices().Batch(TestBattle.With());

    [Fact]
    public void AnUneventfulBatchPlaysNothing()
    {
        JuicePlan plan = JuicePlanner.PlanFor(_batch);

        Assert.Empty(plan.Toasts);
        Assert.Null(plan.CameraPunch);
        Assert.Null(plan.Callout);
        Assert.Null(plan.BossTaunt);
        Assert.Null(plan.Bark);
        Assert.Empty(plan.Sounds);
        Assert.Equal(KillStreak.None, plan.Streak);
    }

    [Fact]
    public void EachSoundPlaysOnceInItsOrderACritDrowningTheAttackAndABreakTheDamageAndShield()
    {
        foreach (BatchMoment moment in Enum.GetValues<BatchMoment>())
        {
            _batch.Mark(moment);
        }

        Assert.Equal<SfxCueId>(
            [SfxCueId.HeroDeploy, SfxCueId.WaveHorn, SfxCueId.Promote, SfxCueId.UnitDeath, SfxCueId.ShieldBreak, SfxCueId.CriticalHit, SfxCueId.KnockbackCollision, SfxCueId.StatusProc, SfxCueId.PolarityShift, SfxCueId.AbilityCast],
            JuicePlanner.PlanFor(_batch).Sounds);
    }

    [Fact]
    public void APlainExchangeSoundsItsAttackDamageAndShield()
    {
        _batch.Mark(BatchMoment.Attack);
        _batch.Mark(BatchMoment.Damage);
        _batch.Mark(BatchMoment.ShieldGain);

        Assert.Equal<SfxCueId>([SfxCueId.Attack, SfxCueId.Damage, SfxCueId.Shield], JuicePlanner.PlanFor(_batch).Sounds);
    }

    [Fact]
    public void ACritDrownsThePlainDamage()
    {
        _batch.Mark(BatchMoment.Crit);
        _batch.Mark(BatchMoment.Damage);

        Assert.Equal<SfxCueId>([SfxCueId.CriticalHit], JuicePlanner.PlanFor(_batch).Sounds);
    }

    [Fact]
    public void ABossArrivalOutranksEveryOtherCalloutWhileTheStreakStillPunches()
    {
        _batch.BossArrived(Warden);
        _batch.Promoted(PromotionStage.Apex);
        _batch.PolarityShifted(BattlePolarity.Umbral);
        KillThree();

        JuicePlan plan = JuicePlanner.PlanFor(_batch);

        Assert.Equal(new MomentCue("BOSS CONTACT", BattleTone.EnemyAccent), plan.Callout);
        Assert.Equal(Warden, plan.BossTaunt);
        Assert.Equal(0.40f, plan.CameraPunch);
    }

    [Fact]
    public void AStreakAnotherCalloutOutranksIsStillMarkedCalled()
    {
        _batch.BossArrived(Warden);
        KillThree();

        Assert.Equal(new KillStreak(Kills: 3, CalledTier: 3), JuicePlanner.PlanFor(_batch).Streak);
    }

    [Fact]
    public void AnApexPromotionOutranksAStreak()
    {
        _batch.Promoted(PromotionStage.Apex);
        KillThree();

        Assert.Equal(new MomentCue("★★★ APEX OVERDRIVE", BattleTone.TierApexGold), JuicePlanner.PlanFor(_batch).Callout);
    }

    [Fact]
    public void AVeteranPromotionOutranksAStreak()
    {
        _batch.Promoted(PromotionStage.Veteran);
        KillThree();

        Assert.Equal(new MomentCue("★★ VETERAN TIER", BattleTone.ForgeMoltenGold), JuicePlanner.PlanFor(_batch).Callout);
    }

    [Fact]
    public void AStreakOutranksAFirstTierPromotionAndAPolarityShift()
    {
        _batch.Promoted(PromotionStage.Base);
        _batch.PolarityShifted(BattlePolarity.Solar);
        KillThree();

        Assert.Equal(new MomentCue("3× KILL STREAK!", BattleTone.KineticCrimson), JuicePlanner.PlanFor(_batch).Callout);
    }

    [Theory]
    [InlineData(BattlePolarity.Solar, "☀ SOLAR POLARITY")]
    [InlineData(BattlePolarity.Umbral, "☾ UMBRAL POLARITY")]
    public void APolarityShiftIsCalledOutInItsColor(BattlePolarity polarity, string headline)
    {
        _batch.PolarityShifted(polarity);

        MomentCue? callout = JuicePlanner.PlanFor(_batch).Callout;

        Assert.Equal(headline, callout?.Headline);
        Assert.Equal(polarity == BattlePolarity.Solar ? BattleTone.SolarAmber : BattleTone.UmbralViolet, callout?.Tone);
        Assert.Contains(SfxCueId.PolarityShift, JuicePlanner.PlanFor(_batch).Sounds);
    }

    [Fact]
    public void TheCommandersWoundsOutrankEveryOtherBark()
    {
        _batch.Mark(BatchMoment.BigPlayerHit);
        _batch.Mark(BatchMoment.Promote);
        Assert.Equal(BarkTrigger.UnitPromoted, JuicePlanner.PlanFor(_batch).Bark);

        _batch.Mark(BatchMoment.CommanderDamaged);
        Assert.Equal(BarkTrigger.CommanderDamaged, JuicePlanner.PlanFor(_batch).Bark);
    }

    [Fact]
    public void ABigHitByThePlayersSideIsBarkedAbout()
    {
        _batch.Mark(BatchMoment.BigPlayerHit);

        Assert.Equal(BarkTrigger.BigHit, JuicePlanner.PlanFor(_batch).Bark);
    }

    [Fact]
    public void TheToastsAreTheHeroesDeployedInTurn()
    {
        _batch.Toast("HERO DEPLOYED: A");
        _batch.Toast("HERO DEPLOYED: B");

        Assert.Equal<string>(["HERO DEPLOYED: A", "HERO DEPLOYED: B"], JuicePlanner.PlanFor(_batch).Toasts);
    }

    [Fact]
    public void ThePlansToastsStayAsTheyWereWhenTheBatchToastsAgain()
    {
        _batch.Toast("HERO DEPLOYED: A");
        JuicePlan plan = JuicePlanner.PlanFor(_batch);

        _batch.Toast("HERO DEPLOYED: B");

        Assert.Equal<string>(["HERO DEPLOYED: A"], plan.Toasts);
    }

    private void KillThree()
    {
        _batch.CountKill();
        _batch.CountKill();
        _batch.CountKill();
    }
}
