using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class RoomOutcomeTextTests
{
    [Theory]
    [InlineData(RoomOutcomeKind.VaultGear, "Claimed gear from the Vault.")]
    [InlineData(RoomOutcomeKind.VaultRelic, "Claimed a Relic from the Vault.")]
    [InlineData(RoomOutcomeKind.ArmoryGear, "Claimed gear at the Armory.")]
    [InlineData(RoomOutcomeKind.ArmoryDraft, "Drafted a card at the Armory.")]
    [InlineData(RoomOutcomeKind.ArmoryReplicate, "Duplicated a card at the Armory.")]
    public void EachOutcomeWithNoAmountIsToldInItsOwnWords(RoomOutcomeKind kind, string words)
    {
        Assert.Equal(words, RoomOutcomeText.Of(new RoomOutcomeSnapshot(kind, Salvage: 0, ResultText: "")));
    }

    [Fact]
    public void ASalvageCacheTellsItsSalvage()
    {
        var outcome = new RoomOutcomeSnapshot(RoomOutcomeKind.VaultSalvageCache, Salvage: 17, ResultText: "");

        Assert.Equal("+17 Salvage & upgraded a random card.", RoomOutcomeText.Of(outcome));
    }

    [Fact]
    public void AShrinesOutcomeIsItsContentsOwnText()
    {
        var outcome = new RoomOutcomeSnapshot(RoomOutcomeKind.ShrineChoice, Salvage: 0, ResultText: "The shrine hums.");

        Assert.Equal("The shrine hums.", RoomOutcomeText.Of(outcome));
    }

    [Fact]
    public void EveryKindHasWords()
    {
        foreach (RoomOutcomeKind kind in Enum.GetValues<RoomOutcomeKind>())
        {
            Assert.NotNull(RoomOutcomeText.Of(new RoomOutcomeSnapshot(kind, Salvage: 1, ResultText: "x")));
        }
    }
}
