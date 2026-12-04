using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class RoomOutcomeTextTests
{
    [Theory]
    [InlineData(RoomOutcomeKind.VaultGear, "Recovered Cybernetic Gear from the Reliquary Vault.")]
    [InlineData(RoomOutcomeKind.VaultRelic, "Secured an ancient Relic from the Reliquary Vault.")]
    [InlineData(RoomOutcomeKind.ArmoryGear, "Requisitioned Cybernetic Gear module from Armory Relay.")]
    [InlineData(RoomOutcomeKind.ArmoryDraft, "Drafted high-tier tactical schematic at Armory Relay.")]
    [InlineData(RoomOutcomeKind.ArmoryReplicate, "Replicated a combat schematic at the Armory Relay.")]
    public void EachOutcomeWithNoAmountIsToldInItsOwnWords(RoomOutcomeKind kind, string words)
    {
        Assert.Equal(words, RoomOutcomeText.Of(new RoomOutcomeSnapshot(kind, Salvage: 0, ResultText: "")));
    }

    [Fact]
    public void ASalvageCacheTellsItsSalvage()
    {
        var outcome = new RoomOutcomeSnapshot(RoomOutcomeKind.VaultSalvageCache, Salvage: 17, ResultText: "");

        Assert.Equal("Extracted +17 Salvage & calibrated a random deck schematic.", RoomOutcomeText.Of(outcome));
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
