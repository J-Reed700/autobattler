using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Overlay;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board;

public sealed class EnemyIntentLayerTests
{
    [Theory]
    [InlineData(TargetReason.Role, false, 12, "12 DMG")]
    [InlineData(TargetReason.Role, true, 12, "★ 12")]
    [InlineData(TargetReason.Taunted, false, 12, "TAUNT 12")]
    [InlineData(TargetReason.Taunted, true, 12, "★ TAUNT 12")]
    [InlineData(TargetReason.Guarded, true, 12, "★ GUARD 12")]
    [InlineData(TargetReason.Threat, true, 12, "★ AGGRO 12")]
    [InlineData(TargetReason.CommanderHunt, true, 12, "★ HUNT 12")]
    [InlineData(TargetReason.CommanderDefense, true, 12, "★ DEFEND 12")]
    public void BadgeTextPreservesImminentAbilityStarAcrossEveryTargetReason(
        TargetReason reason,
        bool willCastSoon,
        int damage,
        string expected)
    {
        var snapshot = new EnemyIntentSnapshot(
            new UnitId(1),
            HexCoord.FromOffset(5, 2),
            new UnitId(2),
            HexCoord.FromOffset(1, 2),
            damage,
            willCastSoon,
            reason);

        Assert.Equal(expected, EnemyIntentLayer.BadgeText(snapshot));
    }

    [Fact]
    public void BadgeTextReturnsEmptyWhenReasonIsNull()
    {
        var snapshot = new EnemyIntentSnapshot(
            new UnitId(1),
            HexCoord.FromOffset(5, 2),
            null,
            null,
            10,
            false,
            null);

        Assert.Equal(string.Empty, EnemyIntentLayer.BadgeText(snapshot));
    }
}
