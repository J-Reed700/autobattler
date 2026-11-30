using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run.Restore;
using static AstralBreach.Domain.Tests.Run.EdgeCaseRun;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// Cases of the run's rules that the game's own play never or seldom reaches. The session checks a command's room and
/// a card's content before the run does, so the run's own guards for them are pinned here; the vault's upgrade with no
/// card left to upgrade and the card reward's type diversity on a thin pool are reached only by long or unlucky runs.
/// </summary>
public sealed class RunAggregateEdgeCaseTests
{
    [Fact]
    public void CommandsOutsideTheirRoomAreTheWrongPhaseBeforeAnyOtherCheck()
    {
        RunAggregate run = Start(MapOf(1, MapNodeType.Skirmish));
        var otherEvent = new AnomalyEventDefinition(new AnomalyEventDefId("evt_other"), "Other", "Other", Choices: []);

        Assert.Equal(RunOperationError.WrongPhase, run.CompleteBattle(BattleOutcome.Victory, 50, Cards, Relics));
        Assert.Equal(RunOperationError.WrongPhase, run.CompleteBattle(BattleOutcome.InProgress, 50, Cards, Relics));
        Assert.Equal(RunOperationError.WrongPhase, run.AdvanceToNextAct(MapOf(2, MapNodeType.Skirmish)));
        Assert.Equal(RunOperationError.WrongPhase, run.AdvanceToNextAct(MapOf(3, MapNodeType.Skirmish)));
        Assert.Equal(RunOperationError.WrongPhase, run.ResolveAnomalyChoice(0, otherEvent, Cards, Relics));

        Assert.Equal(RunPhase.MapNavigation, run.Phase);
        Assert.Equal(1, run.ActNumber);
        Assert.Equal(0, run.BattlesWon);
        Assert.Equal(run.MaxHp, run.CurrentHp);
    }

    [Fact]
    public void EquippingOrEnchantingADeckCardTheCardsDoNotDefineIsAnUnknownCard()
    {
        RunAggregate run = Start(MapOf(1, MapNodeType.ForgeCamp));
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId, Cards, Relics, []));
        Dictionary<CardDefId, CardDefinition> withoutUnits = Cards.Where(static card => card.Id != UnitCardId).ToDictionary(static card => card.Id);
        int unitCard = run.Deck.First(static card => card.CardDefId == UnitCardId).RunCardId;

        Assert.Equal(RunOperationError.UnknownCard, run.EquipItemOnCard(unitCard, new ItemDefId("item_any"), withoutUnits));
        Assert.Equal(RunOperationError.UnknownCard, run.UseForgeEnchant(unitCard, new EnchantmentDefId("ench_any"), withoutUnits));

        Assert.Equal(RunPhase.ForgeCamp, run.Phase);
        Assert.All(run.Deck, static card => Assert.Null(card.EnchantmentId));
    }

    [Fact]
    public void VaultSalvageWithEveryCardUpgradedPaysAndUpgradesNothing()
    {
        RunMemento memento = RestoreFixture.AtVault();
        RunMemento upgraded = memento with
        {
            Deck = [.. memento.Deck.Select(static card => card with { UpgradeLevel = CardInstance.UpgradedLevel })],
        };
        RunAggregate run = RestoreFixture.Restore(upgraded, RestoreFixture.Map);
        int salvage = run.Salvage;
        int offer = run.ActiveVault!.SalvageOffer;

        Assert.Equal(RunOperationError.None, run.ClaimVaultSalvageCache());

        Assert.Equal(salvage + offer, run.Salvage);
        Assert.All(run.Deck, static card => Assert.Equal(CardInstance.UpgradedLevel, card.UpgradeLevel));
        Assert.Equal(RunPhase.MapNavigation, run.Phase);
    }

    [Theory]
    [InlineData(0x1UL)]
    [InlineData(0x2UL)]
    [InlineData(0x3UL)]
    [InlineData(0x4UL)]
    [InlineData(0x5UL)]
    [InlineData(0x6UL)]
    public void ACardRewardNeverOffersThreeUnitsWhileAnOrderIsLeftInAnyRarity(ulong seed)
    {
        // Three common units and one rare order: whenever the first two picks are units, the third rarity's bucket
        // holds only a unit, so the order must come from the diverse pool's fallback.
        CardDefinition[] pool =
        [
            .. Cards,
            UnitCard("card_unit_a"),
            UnitCard("card_unit_b"),
            UnitCard("card_unit_c"),
            OrderCard("card_order_rare", CardRarity.Rare),
        ];
        RunAggregate run = Start(MapOf(1, MapNodeType.Skirmish), seed);
        Assert.Equal(RunOperationError.None, run.SelectNode(FirstRoomId, pool, Relics, []));

        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 50, pool, Relics));

        IReadOnlyList<CardDefId> offered = run.PendingReward!.CardChoices;
        Assert.Equal(3, offered.Count);
        Assert.Contains(offered, id => pool.Single(card => card.Id == id).CardType != CardType.Unit);
    }
}
