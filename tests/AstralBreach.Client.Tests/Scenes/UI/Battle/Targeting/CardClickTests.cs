using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Targeting;

public sealed class CardClickTests
{
    private readonly BattleSelection _selection = new();

    [Fact]
    public void ACardThatLeftTheHandDoesNothing()
    {
        CardSnapshot card = Targeted();

        Assert.Null(CardClick.For(Holding(), card, _selection));
    }

    [Fact]
    public void AnEndedBattleTakesNoCards()
    {
        CardSnapshot card = Targeted();
        BattleSnapshot battle = Holding(card);
        battle = battle with { Flow = battle.Flow with { Outcome = BattleOutcome.Victory } };

        Assert.Null(CardClick.For(battle, card, _selection));
    }

    [Fact]
    public void ATacticalClashTakesCardsOnlyInItsCommandPhase()
    {
        CardSnapshot card = Targeted();
        BattleSnapshot battle = Holding(card);
        battle = battle with { Flow = battle.Flow with { Phase = BattlePhase.ClashPulse, CanPlayCards = false } };

        Assert.Equal(
            new CardClick(CardClickKind.Refused, card, "Cards can only be played during Command Phase in Tactical Clash mode."),
            CardClick.For(battle, card, _selection));
    }

    [Fact]
    public void ABlitzTakesCardsMidClash()
    {
        CardSnapshot card = Targeted();
        BattleSnapshot battle = Holding(card);
        battle = battle with { Flow = battle.Flow with { Mode = BattleModeKind.RealtimeBlitz, Phase = BattlePhase.ClashPulse } };

        Assert.Equal(CardClickKind.Selected, CardClick.For(battle, card, _selection)?.Kind);
    }

    [Fact]
    public void ACardShortOfStarsSaysHowManyItNeeds()
    {
        CardSnapshot card = Costing(new EnergyCostSnapshot(1, false, 0), starCost: 2, hasEnergy: true, hasStars: false);
        BattleSnapshot battle = Holding(card);
        battle = battle with { Resources = battle.Resources with { Stars = 1 } };

        Assert.Equal(
            new CardClick(CardClickKind.Refused, card, "Not enough Stars (need 2, have 1)."),
            CardClick.For(battle, card, _selection));
    }

    [Fact]
    public void ACardShortOfEnergySaysHowMuchItNeedsBeforeAnyStars()
    {
        CardSnapshot card = Costing(new EnergyCostSnapshot(3, false, 0), starCost: 2, hasEnergy: false, hasStars: false);

        Assert.Equal("Not enough Energy (need 3, have 0.0).", CardClick.For(Holding(card), card, _selection)?.Toast);
    }

    [Fact]
    public void AnXCostCardShortOfEnergyAsksForOne()
    {
        CardSnapshot card = Costing(new EnergyCostSnapshot(0, true, 0), starCost: 0, hasEnergy: false, hasStars: true);

        Assert.Equal("X-Cost card requires at least 1 Energy.", CardClick.For(Holding(card), card, _selection)?.Toast);
    }

    [Fact]
    public void ACardWhoseHealthCostExceedsCommanderHpRefusesWithLowHp()
    {
        CardSnapshot card = Targeted() with
        {
            Cost = new CardCostSnapshot(new EnergyCostSnapshot(0, false, 0), 0, HasEnoughEnergy: true, HasEnoughStars: true, CanPayHealthCost: false)
        };

        Assert.Equal("Commander HP too low to pay self-damage cost.", CardClick.For(Holding(card), card, _selection)?.Toast);
    }

    [Fact]
    public void AFreshCardIsSelectedWithHowToAimIt()
    {
        CardSnapshot card = Targeted();

        Assert.Equal(
            new CardClick(CardClickKind.Selected, card, "Select target hex for Test Card."),
            CardClick.For(Holding(card), card, _selection));
    }

    [Fact]
    public void AFreshUntargetedCardIsSelectedWithHowToCastIt()
    {
        CardSnapshot card = Untargeted();

        Assert.Equal(
            new CardClick(CardClickKind.Selected, card, "Click any hex (or click Test Card again) to cast."),
            CardClick.For(Holding(card), card, _selection));
    }

    [Fact]
    public void TheSelectedUntargetedCardClickedAgainIsCast()
    {
        CardSnapshot card = Untargeted();
        _selection.ToggleCard(card);

        Assert.Equal(new CardClick(CardClickKind.Cast, card, string.Empty), CardClick.For(Holding(card), card, _selection));
    }

    [Fact]
    public void TheSelectedTargetedCardClickedAgainIsPutDown()
    {
        CardSnapshot card = Targeted();
        _selection.ToggleCard(card);

        Assert.Equal(new CardClick(CardClickKind.Deselected, card, string.Empty), CardClick.For(Holding(card), card, _selection));
    }

    [Fact]
    public void TheClickReadsTheCardAsTheHandHoldsIt()
    {
        CardSnapshot held = Targeted();
        CardSnapshot stale = held with { Cost = held.Cost with { HasEnoughEnergy = false } };

        CardClick? click = CardClick.For(Holding(held), stale, _selection);

        Assert.Equal(CardClickKind.Selected, click?.Kind);
        Assert.Same(held, click?.Card);
    }

    private static CardSnapshot Targeted() => TestBattle.Card(CardType.Order, CardTargetRule.AnyEnemy);

    private static CardSnapshot Untargeted() => TestBattle.Card(CardType.Order, CardTargetRule.None);

    private static CardSnapshot Costing(EnergyCostSnapshot energy, int starCost, bool hasEnergy, bool hasStars) =>
        Targeted() with { Cost = new CardCostSnapshot(energy, starCost, hasEnergy, hasStars, CanPayHealthCost: true) };

    private static BattleSnapshot Holding(params CardSnapshot[] hand) =>
        TestBattle.With() with { Deck = new DeckSnapshot(hand, 0, 0, 0, 0, 0) };
}
