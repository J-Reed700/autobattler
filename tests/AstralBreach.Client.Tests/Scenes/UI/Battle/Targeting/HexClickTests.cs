using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Targeting;

public sealed class HexClickTests
{
    private static readonly HexCoord Hex = new(2, 3);
    private static readonly HexCoord Elsewhere = new(4, 1);

    private readonly BattleSelection _selection = new();

    [Fact]
    public void AnEndedBattleIgnoresClicks()
    {
        BattleSnapshot battle = TestBattle.With(Movable(1, Hex));
        battle = battle with { Flow = battle.Flow with { Outcome = BattleOutcome.Defeat } };

        Assert.Equal(new HexClick(HexClickKind.Ignored, null), HexClick.For(battle, Hex, _selection));
    }

    [Fact]
    public void APickedUpUnitMovesToTheClickedHex()
    {
        UnitSnapshot unit = Movable(1, Hex);
        _selection.PickUp(unit.Id);

        Assert.Equal(new HexClick(HexClickKind.Reposition, unit), HexClick.For(TestBattle.With(unit), Elsewhere, _selection));
    }

    [Fact]
    public void APickedUpUnitClickedWhereItStandsIsPutBack()
    {
        UnitSnapshot unit = Movable(1, Hex);
        _selection.PickUp(unit.Id);

        Assert.Equal(new HexClick(HexClickKind.PutBack, null), HexClick.For(TestBattle.With(unit), Hex, _selection));
    }

    [Fact]
    public void APickedUpUnitThatIsGoneIsPutBack()
    {
        _selection.PickUp(new UnitId(9));

        Assert.Equal(new HexClick(HexClickKind.PutBack, null), HexClick.For(TestBattle.With(), Elsewhere, _selection));
    }

    [Fact]
    public void AnAimedStepTakesTheCommanderToTheHex()
    {
        _selection.ToggleCommanderStep();

        Assert.Equal(new HexClick(HexClickKind.StepCommander, null), HexClick.For(TestBattle.With(), Elsewhere, _selection));
    }

    [Fact]
    public void TheSelectedCardIsPlayedOnTheHex()
    {
        _selection.ToggleCard(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex));

        Assert.Equal(new HexClick(HexClickKind.PlayCard, null), HexClick.For(TestBattle.With(), Elsewhere, _selection));
    }

    [Fact]
    public void APickedUpUnitGoesBeforeTheSelectedCard()
    {
        UnitSnapshot unit = Movable(1, Hex);
        _selection.ToggleCard(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex));
        _selection.PickUp(unit.Id);

        Assert.Equal(HexClickKind.Reposition, HexClick.For(TestBattle.With(unit), Elsewhere, _selection).Kind);
    }

    [Fact]
    public void APickedUpUnitGoesBeforeTheCommandersStep()
    {
        UnitSnapshot unit = Movable(1, Hex);
        _selection.ToggleCommanderStep();
        _selection.PickUp(unit.Id);

        Assert.Equal(HexClickKind.Reposition, HexClick.For(TestBattle.With(unit), Elsewhere, _selection).Kind);
    }

    [Fact]
    public void WithNothingAimedAMovableUnitIsPickedUp()
    {
        UnitSnapshot unit = Movable(1, Hex);

        Assert.Equal(new HexClick(HexClickKind.PickUp, unit), HexClick.For(TestBattle.With(unit), Hex, _selection));
    }

    [Fact]
    public void WithNothingAimedTheCommanderStartsAimingItsStep()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);

        Assert.Equal(new HexClick(HexClickKind.ToggleStep, null), HexClick.For(TestBattle.With(commander), Hex, _selection));
    }

    [Fact]
    public void ACommanderThatHasSteppedIgnoresClicks()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);
        BattleSnapshot battle = TestBattle.With(commander);
        battle = battle with { Commander = battle.Commander with { StepAvailable = false } };

        Assert.Equal(HexClickKind.Ignored, HexClick.For(battle, Hex, _selection).Kind);
    }

    [Fact]
    public void AUnitThatCantMoveIgnoresClicks()
    {
        UnitSnapshot unit = TestBattle.Unit(1, Faction.Player, Hex);

        Assert.Equal(new HexClick(HexClickKind.Ignored, null), HexClick.For(TestBattle.With(unit), Hex, _selection));
    }

    [Fact]
    public void AnEmptyHexIgnoresClicks()
    {
        Assert.Equal(new HexClick(HexClickKind.Ignored, null), HexClick.For(TestBattle.With(Movable(1, Hex)), Elsewhere, _selection));
    }

    private static UnitSnapshot Movable(int id, HexCoord hex)
    {
        UnitSnapshot unit = TestBattle.Unit(id, Faction.Player, hex);
        return unit with { Condition = unit.Condition with { CanReposition = true } };
    }
}
