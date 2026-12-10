using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BoardOverlayTextTests
{
    [Fact]
    public void AStrikeBadgeNamesItsDamage() => Assert.Equal("12 DMG", BoardOverlayText.ForStrike(12));

    [Fact]
    public void AnAbilityBadgeLeadsWithCastAndItsDamage() => Assert.Equal("CAST 12", BoardOverlayText.ForAbility(12));

    [Theory]
    [InlineData(TargetReason.Role, false, 12, "12 DMG")]
    [InlineData(TargetReason.Role, true, 12, "CAST 12")]
    [InlineData(TargetReason.Guarded, false, 12, "GUARD 12")]
    [InlineData(TargetReason.Guarded, true, 12, "CAST · GUARD 12")]
    [InlineData(TargetReason.Taunted, false, 12, "TAUNT 12")]
    [InlineData(TargetReason.Taunted, true, 12, "CAST · TAUNT 12")]
    [InlineData(TargetReason.Threat, false, 12, "AGGRO 12")]
    [InlineData(TargetReason.Threat, true, 12, "CAST · AGGRO 12")]
    [InlineData(TargetReason.CommanderHunt, false, 12, "HUNT 12")]
    [InlineData(TargetReason.CommanderHunt, true, 12, "CAST · HUNT 12")]
    [InlineData(TargetReason.CommanderDefense, false, 12, "DEFEND 12")]
    [InlineData(TargetReason.CommanderDefense, true, 12, "CAST · DEFEND 12")]
    public void AnIntentBadgeFormatsEveryTargetReason(
        TargetReason reason,
        bool willCastAbilitySoon,
        int damage,
        string expected) =>
        Assert.Equal(expected, BoardOverlayText.ForIntent(reason, damage, willCastAbilitySoon));

    [Fact]
    public void AnIntentBadgeRejectsAnUnknownReason() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BoardOverlayText.ForIntent((TargetReason)99, 12, false));

    [Fact]
    public void ABreachBadgeNamesItsPulse() => Assert.Equal("BREACH P3", BoardOverlayText.ForBreach(3));

    [Fact]
    public void TheLethalBadgeIsCapitalized() => Assert.Equal("LETHAL", BoardOverlayText.Lethal);
}
