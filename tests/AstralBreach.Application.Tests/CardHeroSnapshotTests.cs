using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>A hand card's snapshot says whether the card is a hero, as the Domain judges it, so no screen judges it again.</summary>
public sealed class CardHeroSnapshotTests
{
    [Fact]
    public void TheHandShowsAHeroicOrderAndALegendaryHerosCardAsHeroesAndNoOtherCard()
    {
        string[] deck = ["card_seraphina_solar_vanguard", "card_orbital_barrage", "card_railgunner", "card_aegis_bulwark", "card_phase_step", "card_solar_flare"];
        BattleSession battle = TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId) with { Deck = [.. deck.Select(id => BattleDeckCard.Unmodified(new CardDefId(id)))] });

        IReadOnlyList<CardSnapshot> hand = battle.GetSnapshot().Deck.Hand;

        Assert.Equal(deck.Order(StringComparer.Ordinal), hand.Select(c => c.DefId.Value).Order(StringComparer.Ordinal));
        Assert.Equal(
            ["card_orbital_barrage", "card_seraphina_solar_vanguard"],
            hand.Where(c => c.Profile.IsHero).Select(c => c.DefId.Value).Order(StringComparer.Ordinal));
    }
}
