using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

public sealed class HexHighlighterTests
{
    private static readonly HexCoord Target = new(2, 3);
    private static readonly HexCoord Elsewhere = new(4, 1);

    private static readonly CardSnapshot AnyHexOrder = TestBattle.Card(CardType.Order, CardTargetRule.AnyHex);

    private readonly FakeBoardRules _rules = new();
    private readonly BoardSelection _selection = new();

    [Fact]
    public void LightsNothingUntilABattleIsBound()
    {
        _selection.Select(AnyHexOrder, false, null, null);

        Assert.Equal(HexHighlightKind.None, new HexHighlighter(null, null, _selection).Classify(Target));
    }

    [Fact]
    public void LightsNothingWithoutASelection()
    {
        _rules.Allow(AnyHexOrder, Target);

        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(), Target));
    }

    [Fact]
    public void APickedUpUnitMovesOntoAnOpenDestinationAndSwapsOntoAnOccupiedOne()
    {
        UnitSnapshot picked = TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0));
        UnitSnapshot occupant = TestBattle.Unit(2, Faction.Player, Elsewhere);
        _rules.RepositionDestinations.UnionWith([(picked.Id, Target), (picked.Id, Elsewhere)]);
        _selection.Select(null, false, null, picked.Id);
        BattleSnapshot battle = TestBattle.With(picked, occupant);

        Assert.Equal(HexHighlightKind.Reposition, Classify(battle, Target));
        Assert.Equal(HexHighlightKind.RepositionSwap, Classify(battle, Elsewhere));
        Assert.Equal(HexHighlightKind.None, Classify(battle, new HexCoord(5, 5)));
    }

    [Fact]
    public void APickedUpUnitOutranksTheSelectedCard()
    {
        UnitSnapshot picked = TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0));
        _rules.Allow(AnyHexOrder, Target);
        _selection.Select(AnyHexOrder, true, null, picked.Id);

        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(picked), Target));
    }

    [Fact]
    public void TheCommanderStepsOnlyWhereItMayMove()
    {
        _rules.CommanderSteps.Add(Target);
        _selection.Select(null, true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0)).AsClass(UnitClass.Commander));

        Assert.Equal(HexHighlightKind.CommanderStep, Classify(battle, Target));
        Assert.Equal(HexHighlightKind.None, Classify(battle, Elsewhere));
    }

    [Fact]
    public void ASpentCommanderStepLeavesTheSelectedCardToLight()
    {
        _rules.CommanderSteps.Add(Target);
        _rules.Allow(AnyHexOrder, Elsewhere);
        _selection.Select(AnyHexOrder, true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0)).AsClass(UnitClass.Commander));

        BattleSnapshot spent = battle with { Commander = battle.Commander with { StepAvailable = false } };

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(spent, Elsewhere));
    }

    [Fact]
    public void WithNoCommanderOnTheBoardTheSelectedCardLights()
    {
        _rules.CommanderSteps.Add(Target);
        _rules.Allow(AnyHexOrder, Target);
        _selection.Select(AnyHexOrder, true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0)));

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(battle, Target));
    }

    [Fact]
    public void AnEnemyCommanderIsNotTheOneThatSteps()
    {
        _rules.CommanderSteps.Add(Target);
        _rules.Allow(AnyHexOrder, Target);
        _selection.Select(AnyHexOrder, true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Enemy, new HexCoord(0, 0)).AsClass(UnitClass.Commander));

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(battle, Target));
    }

    [Fact]
    public void ACardLightsOnlyTheHexesTheBattleLetsItBePlayedAt()
    {
        _rules.Allow(AnyHexOrder, Target);
        _selection.Select(AnyHexOrder, false, null, null);

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(TestBattle.With(), Target));
        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(), Elsewhere));
    }

    [Theory]
    [InlineData(BattleCommandError.CannotSacrificeCommander)]
    [InlineData(BattleCommandError.OrderNeedsLivingAlly)]
    [InlineData(BattleCommandError.HexOutsideDeployZone)]
    [InlineData(BattleCommandError.HexHeldByOtherUnit)]
    public void AHexTheBattleRefusesStaysUnlitWhateverTheReason(BattleCommandError refusal)
    {
        CardSnapshot card = TestBattle.Card(CardType.Order, CardTargetRule.AnyAlly);
        _rules.CardTargets[(card.Profile.Targeting, Target)] = CardTargetSnapshot.Refused(refusal);
        _selection.Select(card, false, null, null);

        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(TestBattle.Unit(1, Faction.Player, Target)), Target));
    }

    [Fact]
    public void TheBoardAsksAboutTheSelectedCardAsItIsAimed()
    {
        CardSnapshot order = TestBattle.Card(CardType.Order, CardTargetRule.AnyAlly);
        CardSnapshot sacrifice = order with { Profile = order.Profile with { Targeting = order.Profile.Targeting with { SacrificesTarget = true } } };
        _rules.Allow(order, Target);
        _selection.Select(sacrifice, false, null, null);

        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(TestBattle.Unit(1, Faction.Player, Target)), Target));
    }

    [Fact]
    public void DeployingOntoACopyOfTheSameUnitPromotesIt()
    {
        CardSnapshot card = TestBattle.Card(CardType.Unit, CardTargetRule.DeployOrPromoteHex);
        _rules.Allow(card, Target, promotes: true);
        _rules.Allow(card, Elsewhere);
        _selection.Select(card, false, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, Target));

        Assert.Equal(HexHighlightKind.Promote, Classify(battle, Target));
        Assert.Equal(HexHighlightKind.ValidTarget, Classify(battle, Elsewhere));
    }

    private HexHighlightKind Classify(BattleSnapshot battle, HexCoord hex) =>
        new HexHighlighter(_rules, battle, _selection).Classify(hex);
}
