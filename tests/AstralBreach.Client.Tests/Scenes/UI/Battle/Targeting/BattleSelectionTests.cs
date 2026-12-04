using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Targeting;

public sealed class BattleSelectionTests
{
    private static readonly UnitId Picked = new(3);

    private readonly BattleSelection _selection = new();
    private readonly CardSnapshot _card = TestBattle.Card(CardType.Order, CardTargetRule.AnyEnemy);

    [Fact]
    public void TogglingACardSelectsItAndTogglingItAgainPutsItDown()
    {
        _selection.ToggleCard(_card);
        Assert.True(_selection.IsSelected(_card));

        _selection.ToggleCard(_card);
        Assert.Null(_selection.SelectedCard);
    }

    [Fact]
    public void SelectingACardDropsTheStepAndThePickup()
    {
        _selection.ToggleCommanderStep();
        _selection.PickUp(Picked);

        _selection.ToggleCard(_card);

        Assert.False(_selection.CommanderStepMode);
        Assert.Null(_selection.PickedUpUnitId);
    }

    [Fact]
    public void AimingTheStepDropsTheCardAndThePickupAndAimingItAgainStopsIt()
    {
        _selection.ToggleCard(_card);
        _selection.PickUp(Picked);

        _selection.ToggleCommanderStep();
        Assert.True(_selection.CommanderStepMode);
        Assert.Null(_selection.SelectedCard);
        Assert.Null(_selection.PickedUpUnitId);

        _selection.ToggleCommanderStep();
        Assert.False(_selection.CommanderStepMode);
    }

    [Fact]
    public void AHoveredOrSelectedCardFocusesTheBattle()
    {
        Assert.False(_selection.IsCardFocused);

        _selection.Hover(_card);
        Assert.True(_selection.IsCardFocused);

        _selection.Hover(null);
        _selection.ToggleCard(_card);
        Assert.True(_selection.IsCardFocused);
    }

    [Fact]
    public void ClearingDropsTheAimButKeepsTheHoveredCard()
    {
        _selection.Hover(_card);
        _selection.ToggleCard(_card);
        _selection.PickUp(Picked);

        _selection.Clear();

        Assert.Null(_selection.SelectedCard);
        Assert.Null(_selection.PickedUpUnitId);
        Assert.Same(_card, _selection.HoveredCard);
    }

    [Fact]
    public void ResettingDropsTheHoveredCardToo()
    {
        _selection.Hover(_card);
        _selection.ToggleCommanderStep();

        _selection.Reset();

        Assert.False(_selection.CommanderStepMode);
        Assert.Null(_selection.HoveredCard);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ReconcilingKeepsTheSelectedCardOnlyWhileTheHandHoldsIt(bool inHand, bool kept)
    {
        _selection.ToggleCard(_card);
        BattleSnapshot battle = TestBattle.With() with { Deck = new DeckSnapshot(inHand ? [_card] : [], 0, 0, 0, 0, 0) };

        _selection.Reconcile(battle);

        Assert.Equal(kept, _selection.SelectedCard is not null);
    }

    [Fact]
    public void ReconcilingRefreshesTheSelectedAndHoveredCardSnapshotsAndDropsMissingHover()
    {
        CardSnapshot second = TestBattle.Card(CardType.Unit, CardTargetRule.DeployOrPromoteHex) with
        {
            InstanceId = new CardInstanceId(2)
        };
        _selection.ToggleCard(_card);
        _selection.Hover(second);

        CardSnapshot updatedSelected = _card with
        {
            Cost = _card.Cost with { Energy = _card.Cost.Energy with { EffectiveCost = _card.Cost.Energy.EffectiveCost + 1 } }
        };
        CardSnapshot updatedHovered = second with
        {
            Cost = second.Cost with { Energy = second.Cost.Energy with { EffectiveCost = second.Cost.Energy.EffectiveCost + 2 } }
        };

        _selection.Reconcile(TestBattle.With() with { Deck = new DeckSnapshot([updatedSelected, updatedHovered], 0, 0, 0, 0, 0) });

        Assert.Same(updatedSelected, _selection.SelectedCard);
        Assert.Same(updatedHovered, _selection.HoveredCard);

        _selection.Reconcile(TestBattle.With() with { Deck = new DeckSnapshot([updatedSelected], 0, 0, 0, 0, 0) });

        Assert.Same(updatedSelected, _selection.SelectedCard);
        Assert.Null(_selection.HoveredCard);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ReconcilingKeepsTheStepOnlyWhileTheCommanderCanStep(bool stepAvailable, bool kept)
    {
        _selection.ToggleCommanderStep();
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Commander = battle.Commander with { StepAvailable = stepAvailable } };

        _selection.Reconcile(battle);

        Assert.Equal(kept, _selection.CommanderStepMode);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, false, false)]
    public void ReconcilingKeepsThePickupOnlyWhileItsUnitCanMove(bool onField, bool canReposition, bool kept)
    {
        _selection.PickUp(Picked);
        UnitSnapshot unit = TestBattle.Unit(Picked.Value, Faction.Player, new HexCoord(1, 1));
        unit = unit with { Condition = unit.Condition with { CanReposition = canReposition } };

        _selection.Reconcile(onField ? TestBattle.With(unit) : TestBattle.With());

        Assert.Equal(kept, _selection.PickedUpUnitId is not null);
    }
}
