using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>Capturing a finished run as a history entry: what its performance counts, and that only a finished run is captured.</summary>
public sealed class RunHistoryEntryTests
{
    private static readonly DateTimeOffset CompletedAt = new(2026, 12, 6, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void AWonRunCountsItsUpgradedAndEnchantedCardsAndTheGearOnTheCommanderAndOnItsCard()
    {
        RunAggregate won = RestoreFixture.WonGeared();

        RunHistoryEntry entry = RunHistoryEntry.FromRun(won, CompletedAt);

        // The fixture enchants one card at the forge and fills both the commander's and that card's item slots.
        Assert.True(entry.Outcome.Victory);
        Assert.Equal(1, entry.Performance.EnchantedCards);
        Assert.Equal(2 * RunLoadout.MaxItemsPerUnit, entry.Performance.EquippedGearCount);

        // The run upgraded some of its deck on the way but not all of it, so counting the wrong cards would differ.
        int upgraded = won.Deck.Count(static card => card.UpgradeLevel == CardUpgradeLevel.Upgraded);
        Assert.InRange(upgraded, 1, won.Deck.Count - 1);
        Assert.NotEqual(won.Deck.Count - upgraded, upgraded);
        Assert.Equal(upgraded, entry.Performance.UpgradedCards);
    }

    [Fact]
    public void ARunStillInProgressIsNotCaptured()
    {
        RunAggregate started = RestoreFixture.Restore(RestoreFixture.Started(), RestoreFixture.Map);

        Assert.Throws<ArgumentException>(() => RunHistoryEntry.FromRun(started, CompletedAt));
    }
}
