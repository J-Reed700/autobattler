using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The economy orders that bank Energy, played in a Command Phase: Borrow Tomorrow costs 1 Energy, gives it back at
/// once, banks 1 for the next Command Phase and draws nothing; Stoke the Bellows gives its Stars at once and banks its
/// Energy for the next Command Phase.
/// </summary>
public sealed class EnergyGrantingCardTests
{
    private const int DeckCopies = 8;
    private const int Precision = 6;

    [Fact]
    public void BorrowTomorrowGivesBackTheEnergyItCostsAndBanksOneForTheNextCommandPhase()
    {
        BattleSession session = BattleWithAHandOf("card_chrono_time_bank");
        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot card = before.Deck.Hand[0];
        Assert.Equal(1, card.Cost.Energy.EffectiveCost);

        BattleSnapshot after = Play(session, card);

        Assert.Equal(before.Resources.Energy, after.Resources.Energy, Precision);
        Assert.Equal(before.Resources.BankedEnergy + 1, after.Resources.BankedEnergy);
        Assert.Equal(before.Deck.Hand.Count - 1, after.Deck.Hand.Count);
    }

    [Fact]
    public void StokeTheBellowsGivesItsStarsAndBanksItsEnergyForTheNextCommandPhase()
    {
        BattleSession session = BattleWithAHandOf("card_forge_stoke_bellows");
        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot card = before.Deck.Hand[0];
        Assert.Equal(0, card.Cost.Energy.EffectiveCost);

        BattleSnapshot after = Play(session, card);

        Assert.Equal(before.Resources.Energy, after.Resources.Energy, Precision);
        Assert.Equal(before.Resources.BankedEnergy + 1, after.Resources.BankedEnergy);
        Assert.Equal(before.Resources.Stars + 2, after.Resources.Stars);
    }

    /// <summary>A Tactical battle in its opening Command Phase whose deck, and so whose hand, holds only <paramref name="cardId"/>.</summary>
    private static BattleSession BattleWithAHandOf(string cardId)
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        return TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(Enumerable.Repeat(new CardDefId(cardId), DeckCopies)));
    }

    private static BattleSnapshot Play(BattleSession session, CardSnapshot card)
    {
        CommandResult result = session.Execute(new PlayCardCommand(card.InstanceId, null));

        Assert.True(result.Succeeded, result.Error.ToString());
        return session.GetSnapshot();
    }
}
