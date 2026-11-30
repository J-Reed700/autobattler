using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class EnergyGrantingCardTests
{
    private const int DeckCopies = 8;
    private const int Precision = 6;

    [Theory]
    [InlineData("card_forge_stoke_bellows")]
    [InlineData("card_chrono_time_bank")]
    public void PlayingTheCardGrantsOneEnergyImmediately(string cardId)
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        IReadOnlyList<CardDefId> deck = Enumerable.Repeat(new CardDefId(cardId), DeckCopies).ToList();
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));

        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot card = before.Deck.Hand.First(c => c.DefId.Value == cardId);
        Assert.Equal(0, card.Cost.Energy.EffectiveCost);

        CommandResult result = session.Execute(new PlayCardCommand(card.InstanceId, null));

        Assert.True(result.Succeeded, result.Error.ToString());
        Assert.Equal(before.Resources.Energy + 1, session.GetSnapshot().Resources.Energy, Precision);
    }
}
