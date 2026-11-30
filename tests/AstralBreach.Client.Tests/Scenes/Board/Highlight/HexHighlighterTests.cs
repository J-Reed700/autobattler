using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Highlight;

public sealed class HexHighlighterTests
{
    private static readonly HexCoord Target = new(2, 3);
    private static readonly HexCoord Elsewhere = new(4, 1);

    private readonly FakeBoardRules _rules = new();
    private readonly BoardSelection _selection = new();

    [Fact]
    public void LightsNothingUntilABattleIsBound()
    {
        _selection.Select(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex), false, null, null);

        Assert.Equal(HexHighlightKind.None, new HexHighlighter(null, null, _selection).Classify(Target));
    }

    [Fact]
    public void LightsNothingWithoutASelection()
    {
        _rules.DeployHexes.Add(Target);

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
        _selection.Select(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex), true, null, picked.Id);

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
        _selection.Select(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex), true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0)).AsClass(UnitClass.Commander));

        BattleSnapshot spent = battle with { Commander = battle.Commander with { StepAvailable = false } };

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(spent, Elsewhere));
    }

    [Fact]
    public void WithNoCommanderOnTheBoardTheSelectedCardLights()
    {
        _rules.CommanderSteps.Add(Target);
        _selection.Select(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex), true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(0, 0)));

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(battle, Target));
    }

    [Fact]
    public void AnEnemyCommanderIsNotTheOneThatSteps()
    {
        _rules.CommanderSteps.Add(Target);
        _selection.Select(TestBattle.Card(CardType.Order, CardTargetRule.AnyHex), true, null, null);
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(1, Faction.Enemy, new HexCoord(0, 0)).AsClass(UnitClass.Commander));

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(battle, Target));
    }

    [Theory]
    [InlineData(CardTargetRule.AnyHex, null, true)]
    [InlineData(CardTargetRule.None, Faction.Enemy, true)]
    [InlineData(CardTargetRule.AnyAlly, Faction.Player, true)]
    [InlineData(CardTargetRule.AnyAlly, Faction.Enemy, false)]
    [InlineData(CardTargetRule.AnyAlly, null, false)]
    [InlineData(CardTargetRule.AnyEnemy, Faction.Enemy, true)]
    [InlineData(CardTargetRule.AnyEnemy, Faction.Player, false)]
    [InlineData(CardTargetRule.AnyUnit, Faction.Player, true)]
    [InlineData(CardTargetRule.AnyUnit, null, false)]
    [InlineData(CardTargetRule.OpenHexForCommander, null, true)]
    [InlineData(CardTargetRule.OpenHexForCommander, Faction.Player, false)]
    public void ACardLightsTheHexesItsRuleTargets(CardTargetRule rule, Faction? occupant, bool isLit)
    {
        _selection.Select(TestBattle.Card(CardType.Order, rule), false, null, null);
        BattleSnapshot battle = occupant is { } faction ? TestBattle.With(TestBattle.Unit(7, faction, Target)) : TestBattle.With();

        Assert.Equal(isLit ? HexHighlightKind.ValidTarget : HexHighlightKind.None, Classify(battle, Target));
    }

    [Fact]
    public void ADeployCardLightsOnlyTheDeployHexesTheBattleAllows()
    {
        _rules.DeployHexes.Add(Target);
        _selection.Select(TestBattle.Card(CardType.Unit, CardTargetRule.EmptyDeployHex), false, null, null);

        Assert.Equal(HexHighlightKind.ValidTarget, Classify(TestBattle.With(), Target));
        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(), Elsewhere));
    }

    [Fact]
    public void DeployingOntoACopyOfTheSameUnitPromotesIt()
    {
        CardSnapshot card = TestBattle.Card(CardType.Unit, CardTargetRule.DeployOrPromoteHex);
        CardSnapshot railgunnerCard = card with { Payload = card.Payload with { DeployUnitDefId = new UnitDefId("railgunner") } };
        _rules.DeployHexes.Add(Elsewhere);
        _selection.Select(railgunnerCard, false, null, null);
        UnitSnapshot ally = TestBattle.Unit(1, Faction.Player, Target);

        Assert.Equal(HexHighlightKind.Promote, Classify(TestBattle.With(ally), Target));
        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(ally.AsDefinition("flux_battery")), Target));
        Assert.Equal(HexHighlightKind.None, Classify(TestBattle.With(TestBattle.Unit(2, Faction.Enemy, Target)), Target));
        Assert.Equal(HexHighlightKind.ValidTarget, Classify(TestBattle.With(ally), Elsewhere));
    }

    private HexHighlightKind Classify(BattleSnapshot battle, HexCoord hex) =>
        new HexHighlighter(_rules, battle, _selection).Classify(hex);
}
