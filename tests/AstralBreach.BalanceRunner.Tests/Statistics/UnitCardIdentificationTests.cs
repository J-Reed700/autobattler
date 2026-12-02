using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Statistics;

public sealed class UnitCardIdentificationTests
{
    private static ImmutableArray<CardDefinition> ShippedUnitCards =>
    [
        .. ShippedCatalog.Instance.Cards.Values
            .Where(c => c.Play.CardType is CardType.Unit or CardType.Banner)
            .OrderBy(c => c.Id.Value, StringComparer.Ordinal)
    ];

    [Fact]
    public void EachCardNamesTheUnitItDeploysInCardOrder()
    {
        CardDefinition[] cards = [.. ShippedUnitCards.Take(3)];

        var units = UnitCardIdentification.Identify(ShippedCatalog.Instance, cards);

        Assert.Equal(cards.Select(c => c.Play.DeployUnitDefId), units.Keys.Select(id => (UnitDefId?)id));
        foreach (CardDefinition card in cards)
        {
            UnitIdentity identity = units[card.Play.DeployUnitDefId!.Value];
            Assert.Equal(card.Play.DeployUnitDefId.Value.Value, identity.UnitDefId);
            Assert.Equal(card.FactionTag, identity.Faction);
            Assert.Equal(card.Cost.Energy, identity.Cost);
            Assert.Equal(ShippedCatalog.Instance.GetUnit(card.Play.DeployUnitDefId.Value).Profile.UnitClass, identity.Class);
        }
    }

    [Fact]
    public void TwoCardsDeployingOneUnitAreRefusedWithBothCardsAndTheUnitNamed()
    {
        CardDefinition first = ShippedUnitCards[0];
        CardDefinition second = first with { Id = new CardDefId("a_second_card_for_one_unit") };

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => UnitCardIdentification.Identify(ShippedCatalog.Instance, [first, second]));

        Assert.Contains($"'{first.Id}'", error.Message, StringComparison.Ordinal);
        Assert.Contains("'a_second_card_for_one_unit'", error.Message, StringComparison.Ordinal);
        Assert.Contains($"'{first.Play.DeployUnitDefId}'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AUnitOrBannerCardDeployingNoUnitIsRefusedWithTheCardNamed()
    {
        CardDefinition unitCard = ShippedUnitCards[0];
        CardDefinition deploysNothing = unitCard with { Play = unitCard.Play with { DeployUnitDefId = null } };

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => UnitCardIdentification.Identify(ShippedCatalog.Instance, [deploysNothing]));

        Assert.Contains($"'{deploysNothing.Id}'", error.Message, StringComparison.Ordinal);
        Assert.Contains("deploys no unit", error.Message, StringComparison.Ordinal);
    }
}
