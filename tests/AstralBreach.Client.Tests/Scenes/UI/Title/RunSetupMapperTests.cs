using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class RunSetupMapperTests
{
    [Fact]
    public void TheSurfaceCanOnlyGoDeeper()
    {
        BreachDepthModel depth = RunSetupMapper.Depth(0);

        Assert.Equal("DEPTH 0 — STANDARD BREACH", depth.Badge);
        Assert.Equal(BreachDepthTier.Surface, depth.Tier);
        Assert.False(depth.CanGoShallower);
        Assert.True(depth.CanGoDeeper);
    }

    [Fact]
    public void AMiddleDepthIsBreachedAndGoesEitherWay()
    {
        BreachDepthModel depth = RunSetupMapper.Depth(3);

        Assert.Equal("DEPTH 3 — VOLATILE ECONOMY", depth.Badge);
        Assert.Equal(BreachDepthTier.Breached, depth.Tier);
        Assert.True(depth.CanGoShallower);
        Assert.True(depth.CanGoDeeper);
    }

    [Fact]
    public void TheDeepestCanOnlyGoShallower()
    {
        BreachDepthModel depth = RunSetupMapper.Depth(5);

        Assert.Equal("DEPTH 5 — ASTRAL SINGULARITY", depth.Badge);
        Assert.Equal(BreachDepthTier.Deepest, depth.Tier);
        Assert.True(depth.CanGoShallower);
        Assert.False(depth.CanGoDeeper);
    }

    [Fact]
    public void TheSummaryListsTheRulesInForceAtTheDepth()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(3);

        Assert.NotEmpty(depth.ActiveRules);
        Assert.Equal(BreachDepthText.SetupRules(depth), RunSetupMapper.Depth(3).Summary);
    }

    [Fact]
    public void ADepthARunIsNotPlayedAtIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunSetupMapper.Depth(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunSetupMapper.Depth(6));
    }

    /// <summary>The numbers a Tactical Clash is described by are the battle's own, so they follow its balance.</summary>
    [Fact]
    public void TacticalClashIsDescribedByItsPausedCommandPhaseInTheBattlesOwnEnergyAndPulseLength()
    {
        double pulseSeconds = BattlePacing.StandardPulseDurationTicks / (double)BattlePacing.TicksPerSecond;

        Assert.Equal(
            new CombatProtocolModel(
                true,
                $"Paused Command Phase ({CommandPhaseEnergy.Opening} Energy opening / {CommandPhaseEnergy.AfterPulse} Energy pulses, "
                    + $"1-hex Commander step) + {pulseSeconds:0.0}s Clash Pulses."),
            RunSetupMapper.Protocol(BattleModeKind.TacticalClash));
    }

    [Fact]
    public void RealtimeBlitzIsDescribedByItsContinuousCombat()
    {
        Assert.Equal(
            new CombatProtocolModel(
                false,
                "Continuous combat with regenerating Energy, instant deployment, and card-hover Bullet-Time."),
            RunSetupMapper.Protocol(BattleModeKind.RealtimeBlitz));
    }
}
