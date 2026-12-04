using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice.Handlers;

// The juice of the events that each mark one moment of their batch: promotions, polarity shifts, the commander's
// wounds, status procs, ability casts and shields.
public sealed class MomentJuiceTests
{
    private static readonly UnitId Unit = new(4);
    private static readonly HexCoord Hex = new(2, 5);

    private readonly Juices _juices = new();
    private readonly BattleSnapshot _battle = TestBattle.With();

    [Fact]
    public void APromotionSoundsAndIsBarkedAbout()
    {
        JuicePlan plan = _juices.Plan(_battle, new UnitPromotedEvent(9, Unit, 2, Hex));

        Assert.Equal<SfxCueId>([SfxCueId.Promote], plan.Sounds);
        Assert.Equal(BarkTrigger.UnitPromoted, plan.Bark);
        Assert.Equal("★★ VETERAN ASCENSION", plan.Callout?.Headline);
    }

    [Fact]
    public void TheHighestPromotionOfABatchIsCalledOut()
    {
        JuicePlan plan = _juices.Plan(_battle, new UnitPromotedEvent(9, Unit, 3, Hex), new UnitPromotedEvent(9, new UnitId(5), 2, Hex));

        Assert.Equal("★★★ APEX OVERDRIVE", plan.Callout?.Headline);
    }

    [Fact]
    public void TheLastPolarityShiftOfABatchIsCalledOut()
    {
        JuicePlan plan = _juices.Plan(_battle, new PolarityShiftedEvent(9, BattlePolarity.Solar, 1), new PolarityShiftedEvent(12, BattlePolarity.Umbral, 2));

        Assert.Equal("☾ UMBRAL PHASE", plan.Callout?.Headline);
        Assert.Equal<SfxCueId>([SfxCueId.PolarityShift], plan.Sounds);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(6, true)]
    public void OnlyAWoundOnTheCommanderIsBarkedAbout(int hpDamage, bool barked)
    {
        JuicePlan plan = _juices.Plan(_battle, new CommanderDamagedEvent(9, new UnitId(1), hpDamage, 74));

        Assert.Equal(barked ? BarkTrigger.CommanderDamaged : (BarkTrigger?)null, plan.Bark);
    }

    [Theory]
    [InlineData(3, false, true)]
    [InlineData(1, true, true)]
    [InlineData(2, false, false)]
    public void AStatusProcsAtThreeStacksOrAFreeze(int stacks, bool froze, bool procs)
    {
        JuicePlan plan = _juices.Plan(_battle, new StatusAppliedEvent(9, null, Unit, StatusType.Stasis, stacks, froze));

        Assert.Equal(procs, plan.Sounds.Contains(SfxCueId.StatusProc));
    }

    [Fact]
    public void ACastAndAShieldEachSound()
    {
        JuicePlan plan = _juices.Plan(_battle, new AbilityCastEvent(9, Unit, new AbilityDefId("solar_lance"), null), new ShieldGainedEvent(9, Unit, Unit, 12));

        Assert.Equal<SfxCueId>([SfxCueId.AbilityCast, SfxCueId.Shield], plan.Sounds);
    }
}
