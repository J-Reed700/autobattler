using System.Collections.Immutable;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Telemetry;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Telemetry;

public sealed class RecountMapperTests
{
    [Fact]
    public void MapsRankedRowsAcrossAllFourMetricsUsingDomainTotalsAndAdditiveTooltipBreakdown()
    {
        BattleTelemetrySnapshot snapshot = SampleTelemetry();

        ImmutableArray<RecountRowModel> damage = RecountMapper.MapRows(snapshot, Faction.Player, RecountMetric.Damage);
        Assert.Equal(2, damage.Length);
        Assert.Equal(("Striker", "MVP", "200 (+40 OK)"), (damage[0].UnitName, damage[0].AwardBadge, damage[0].ValueCaption));
        Assert.Equal(200f / 240f, damage[0].PrimaryShare, precision: 4);
        Assert.Equal(40f / 240f, damage[0].SecondaryShare, precision: 4);

        // Tooltip parts sum directly to TotalEnabled (+135 = 50 + 40 + 20 + 0 + 25).
        Assert.Contains("Causal Enabled (+135): Overload +50 · Shield +40 · Blight +20 · Peel +0 · Freeze +25 (1x)", damage[1].DetailTooltip);

        ImmutableArray<RecountRowModel> causal = RecountMapper.MapRows(snapshot, Faction.Player, RecountMetric.Causal);
        Assert.Equal(("Weaver", "ENABLER", "+135"), (causal[0].UnitName, causal[0].AwardBadge, causal[0].ValueCaption));

        ImmutableArray<RecountRowModel> tanked = RecountMapper.MapRows(snapshot, Faction.Player, RecountMetric.Tanked);
        Assert.Equal(("Bulwark", "IRON WALL", "80 (60 PEEL)"), (tanked[0].UnitName, tanked[0].AwardBadge, tanked[0].ValueCaption));

        ImmutableArray<RecountRowModel> healing = RecountMapper.MapRows(snapshot, Faction.Player, RecountMetric.Healing);
        Assert.Equal(("Weaver", "90 (+15 OH)"), (healing[0].UnitName, healing[0].ValueCaption));
    }

    [Fact]
    public void MapsSparklineNormalizationAndDebriefHeadlines()
    {
        BattleTelemetrySnapshot snapshot = SampleTelemetry();

        ImmutableArray<PulseSparklinePoint> points = RecountMapper.MapSparkline(snapshot);
        Assert.Equal(2, points.Length);
        Assert.Equal((1, 0.5f, 0.25f), (points[0].PulseNumber, points[0].PlayerDamageShare, points[0].CausalShare));
        Assert.Equal((2, 0.75f, 0.25f, 0.5f), (points[1].PulseNumber, points[1].PlayerDamageShare, points[1].CausalShare, points[1].EnemyDamageShare));

        BattleDebriefModel debrief = RecountMapper.MapDebrief(snapshot);
        Assert.Contains("MVP · Striker", debrief.MvpHeadline);
        Assert.Contains("ENABLER · Weaver", debrief.TopEnablerHeadline);
        Assert.Contains("Overload enabled +50 burst", debrief.TurningPointCaption);
        Assert.Contains("EFF DMG 250", debrief.TotalsCaption);
        Assert.Contains("OVERKILL 40", debrief.TotalsCaption);
    }

    [Theory]
    [InlineData(UnitAwardKind.Mvp, "MVP")]
    [InlineData(UnitAwardKind.TopEnabler, "ENABLER")]
    [InlineData(UnitAwardKind.IronWall, "IRON WALL")]
    [InlineData(UnitAwardKind.ClutchFinisher, "FINISHER")]
    public void AwardLabelHandlesEveryAwardKind(UnitAwardKind award, string expected)
    {
        Assert.Equal(expected, RecountText.AwardLabel(award));
    }

    [Theory]
    [InlineData(TurningPointKind.KillingBlow, "finished")]
    [InlineData(TurningPointKind.BossPhaseBreak, "Phase 2")]
    [InlineData(TurningPointKind.OverloadBurst, "Overload enabled +2")]
    [InlineData(TurningPointKind.BulwarkPeel, "peeled 2 damage for Commander")]
    [InlineData(TurningPointKind.FreezeSwing, "froze")]
    public void TurningPointTextHandlesEveryKind(TurningPointKind kind, string expectedSubstring)
    {
        var tp = new TurningPointSnapshot(kind, PulseNumber: 2, Tick: 40, "Actor", "Boss", Magnitude: 2);
        string text = RecountText.TurningPoint(tp);
        Assert.Contains("P2 · 2.0s", text);
        Assert.Contains(expectedSubstring, text);
    }

    [Fact]
    public void InvalidEnumValuesThrowLoudly()
    {
        BattleTelemetrySnapshot snapshot = SampleTelemetry();
        Assert.Throws<ArgumentOutOfRangeException>(() => RecountMapper.MapRows(snapshot, Faction.Player, (RecountMetric)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => RecountText.AwardLabel((UnitAwardKind)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => RecountText.MetricTabLabel((RecountMetric)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => RecountText.FactionTabLabel((Faction)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => RecountText.TurningPoint(new TurningPointSnapshot((TurningPointKind)99, 1, 0, null, null, 0)));
    }

    private static BattleTelemetrySnapshot SampleTelemetry()
    {
        int freezeVal = TelemetryTuning.FreezeSwingValue;
        var striker = new UnitTelemetrySnapshot(
            new UnitTelemetryIdentitySnapshot(new UnitId(1), "Striker", Faction.Player),
            new UnitDamageSnapshot(200, 40, 120, 80, 0, 30, 2),
            new UnitCausalSnapshot(0, 0, 0, 0, 0, 0, 0),
            new UnitDefenseSnapshot(0, 0, 0, 0, 0, 0, 0),
            TankedScore: 0,
            Award: UnitAwardKind.Mvp);
        var weaver = new UnitTelemetrySnapshot(
            new UnitTelemetryIdentitySnapshot(new UnitId(2), "Weaver", Faction.Player),
            new UnitDamageSnapshot(50, 0, 20, 30, 0, 0, 0),
            new UnitCausalSnapshot(50, 40, 20, 0, 1, freezeVal, 110 + freezeVal),
            new UnitDefenseSnapshot(0, 0, 0, 40, 15, 50, 90),
            TankedScore: 0,
            Award: UnitAwardKind.TopEnabler);
        var bulwark = new UnitTelemetrySnapshot(
            new UnitTelemetryIdentitySnapshot(new UnitId(3), "Bulwark", Faction.Player),
            new UnitDamageSnapshot(0, 0, 0, 0, 0, 0, 0),
            new UnitCausalSnapshot(0, 0, 0, 60, 0, 0, 60),
            new UnitDefenseSnapshot(30, 50, 80, 0, 0, 0, 0),
            TankedScore: 140,
            Award: UnitAwardKind.IronWall);

        return new BattleTelemetrySnapshot(
            Units: [striker, weaver, bulwark],
            Pulses:
            [
                new PulseTelemetrySnapshot(1, 100, 50, 50),
                new PulseTelemetrySnapshot(2, 150, 100, 50)
            ],
            TurningPoint: new TurningPointSnapshot(TurningPointKind.OverloadBurst, 2, 84, "Weaver", "Striker", 50),
            PlayerTotals: new TeamTelemetrySnapshot(250, 40, 170 + freezeVal, 80));
    }
}
