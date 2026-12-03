using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class RoomOutcomeTests
{
    [Theory]
    [InlineData(RoomOutcomeKind.VaultGear)]
    [InlineData(RoomOutcomeKind.VaultRelic)]
    [InlineData(RoomOutcomeKind.ArmoryGear)]
    [InlineData(RoomOutcomeKind.ArmoryDraft)]
    [InlineData(RoomOutcomeKind.ArmoryReplicate)]
    public void AnOutcomeWithNoAmountCarriesNone(RoomOutcomeKind kind)
    {
        RoomOutcome outcome = RoomOutcome.Of(kind);

        Assert.True(outcome.IsWellFormed);
        Assert.Equal((0, ""), (outcome.Salvage, outcome.ResultText));
    }

    [Theory]
    [InlineData(RoomOutcomeKind.VaultSalvageCache)]
    [InlineData(RoomOutcomeKind.ShrineChoice)]
    public void AnOutcomeWithAnAmountIsNotMadeWithoutIt(RoomOutcomeKind kind)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RoomOutcome.Of(kind));
    }

    [Fact]
    public void ACacheNeedsPositiveSalvageAndNoText()
    {
        Assert.True(RoomOutcome.SalvageCache(5).IsWellFormed);
        Assert.False(RoomOutcome.SalvageCache(0).IsWellFormed);
        Assert.False((RoomOutcome.SalvageCache(5) with { ResultText = "x" }).IsWellFormed);
    }

    [Fact]
    public void AShrineOutcomeCarriesItsTextAndNoSalvage()
    {
        Assert.True(RoomOutcome.ShrineChoice("It hums.").IsWellFormed);
        Assert.False((RoomOutcome.ShrineChoice("It hums.") with { Salvage = 3 }).IsWellFormed);
    }

    [Fact]
    public void AnOutcomeWithAnAmountItsKindDoesNotHaveIsMalformed()
    {
        Assert.False((RoomOutcome.Of(RoomOutcomeKind.VaultGear) with { Salvage = 1 }).IsWellFormed);
        Assert.False((RoomOutcome.Of(RoomOutcomeKind.ArmoryDraft) with { ResultText = "x" }).IsWellFormed);
    }
}
