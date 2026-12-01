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
        IReadOnlyList<string> rules = BreachDepthModifiers.ForDepth(3).ActiveRuleSummaries;

        Assert.NotEmpty(rules);
        Assert.Equal("Breach Depth 3: " + string.Join(" ", rules), RunSetupMapper.Depth(3).Summary);
    }

    [Fact]
    public void ADepthARunIsNotPlayedAtIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RunSetupMapper.Depth(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunSetupMapper.Depth(6));
    }

    [Fact]
    public void TacticalClashIsDescribedByItsPausedCommandPhase()
    {
        Assert.Equal(
            new CombatProtocolModel(
                true,
                "Paused Command Phase (5 Energy opening / 4 Energy pulses, 1-hex Commander step) + 5.0s Clash Pulses."),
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
