using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// The order a card play's refusals come in: whether its Energy and then its Stars are paid, then where it is aimed,
/// then, for an order, whether the commander survives its health cost. Also the refusal a card of each type gets when
/// it is played at no hex, which the board's query, always asked about a hex, never gives. And a known bug left as it
/// is: a unit, banner or augment card whose deploy or attach fails after its costs are spent keeps them.
/// </summary>
public sealed class CardPlayRefusalTests
{
    private const int Energy = 3;
    private const string UnitInTheCatalog = "unit_test_commander";
    private const string UnitNotInTheCatalog = "unit_test_not_in_the_catalog";
    private static readonly CardInstanceId CardId = new(1);
    private static readonly HexCoord PlayerZoneHex = HexCoord.FromOffset(1, 1);

    [Fact]
    public void ACardTheEnergyDoesNotCoverIsRefusedForItsCostBeforeItsTarget()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { EnergyCost = Energy + 1 });

        Assert.Equal(BattleCommandError.NotEnoughEnergy, Play(battle, EnemyHex(battle)).Error);
    }

    [Fact]
    public void ACardTheStarsDoNotCoverIsRefusedForThemBeforeItsTarget()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { StarCost = 1 });

        Assert.Equal(BattleCommandError.NotEnoughStars, Play(battle, EnemyHex(battle)).Error);
    }

    [Fact]
    public void ACardShortOfBothItsEnergyAndItsStarsIsRefusedForItsEnergy()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { EnergyCost = Energy + 1, StarCost = 1 });

        Assert.Equal(BattleCommandError.NotEnoughEnergy, Play(battle, PlayerZoneHex).Error);
    }

    [Fact]
    public void AnOrderIsRefusedForItsTargetBeforeTheCommandersHealthCost()
    {
        const int CommanderHp = 5;
        CardDefinition order = Card(CardType.Order, CardTargetRule.AnyEnemy) with { OrderEffects = [new PayCommanderHealthStep(CommanderHp)] };
        BattleAggregate battle = BattleHolding(order, CommanderHp);

        Assert.Equal(BattleCommandError.OrderNeedsLivingEnemy, Play(battle, PlayerZoneHex).Error);
        Assert.Equal(BattleCommandError.CommanderHpTooLow, Play(battle, EnemyHex(battle)).Error);
        Assert.Equal(Energy, battle.Energy);
    }

    [Theory]
    [InlineData(CardType.Unit, BattleCommandError.UnitCardNeedsTargetHex)]
    [InlineData(CardType.Banner, BattleCommandError.BannerNeedsTargetHex)]
    [InlineData(CardType.Augment, BattleCommandError.AugmentNeedsTarget)]
    [InlineData(CardType.Order, BattleCommandError.OrderNeedsBoardHex)]
    public void ACardPlayedAtNoHexIsRefusedForTheHexItNeeds(CardType cardType, BattleCommandError refusal)
    {
        BattleAggregate battle = BattleHolding(CardOf(cardType, UnitInTheCatalog));

        Assert.Equal(refusal, Play(battle, hex: null).Error);
        Assert.Equal(Energy, battle.Energy);
    }

    [Theory]
    [InlineData(CardType.Unit, BattleCommandError.UnitDeployFailed)]
    [InlineData(CardType.Banner, BattleCommandError.BannerDeployFailed)]
    public void PinsKnownBugAUnitOrBannerCardWhoseDeployFailsKeepsTheEnergySpentOnIt(CardType cardType, BattleCommandError failure)
    {
        BattleAggregate battle = BattleHolding(CardOf(cardType, UnitNotInTheCatalog));
        Assert.True(battle.IsValidPlayerDeployHex(PlayerZoneHex));

        CardPlayOutcome outcome = Play(battle, PlayerZoneHex);

        Assert.Equal(failure, outcome.Error);
        Assert.Equal(Energy - 1, battle.Energy);
        Assert.Contains(battle.Deck.Hand, c => c.Id == CardId);
    }

    [Fact]
    public void PinsKnownBugAnAugmentCardWhoseAttachFailsKeepsTheEnergySpentOnIt()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Augment, UnitInTheCatalog));
        HexCoord commander = battle.Grid.GetUnitPosition(battle.PlayerCommanderId) ?? throw new InvalidOperationException("The commander is off the board.");

        CardPlayOutcome outcome = Play(battle, commander);

        Assert.Equal(BattleCommandError.AugmentAttachFailed, outcome.Error);
        Assert.Equal(Energy - 1, battle.Energy);
        Assert.Contains(battle.Deck.Hand, c => c.Id == CardId);
    }

    /// <summary>
    /// A one-Energy card of <paramref name="cardType"/> that names what it needs to be played: a unit or banner card
    /// deploys <paramref name="unitDefId"/>, an augment card carries an augment the catalog doesn't hold, and an order
    /// may be aimed at any hex.
    /// </summary>
    private static CardDefinition CardOf(CardType cardType, string unitDefId) => cardType switch
    {
        CardType.Unit => Card(cardType, CardTargetRule.DeployOrPromoteHex) with { DeployUnitDefId = new UnitDefId(unitDefId) },
        CardType.Banner => Card(cardType, CardTargetRule.EmptyDeployHex) with { DeployUnitDefId = new UnitDefId(unitDefId) },
        CardType.Augment => Card(cardType, CardTargetRule.AnyAlly) with { AugmentDefId = new AugmentDefId("aug_test_not_in_the_catalog") },
        CardType.Order => Card(cardType, CardTargetRule.AnyHex),
        _ => throw new ArgumentOutOfRangeException(nameof(cardType), cardType, "The test makes no card of that type."),
    };

    private static CardDefinition Card(CardType cardType, CardTargetRule targetRule) =>
        new(new CardDefId("card_test"), "Test Card", "Test card", cardType, EnergyCost: 1, targetRule, FactionTag: FactionTags.Neutral);

    private static BattleAggregate BattleHolding(CardDefinition card, int commanderHp = 100)
    {
        BattleAggregate battle = TestBattles.AgainstOneEnemy(
            EncounterTier.Skirmish, [new CardInstance(CardId, card)], breachDepth: 0, commanderStartingHp: commanderHp);
        battle.EnterRealtimeMode(Energy);
        return battle;
    }

    private static HexCoord EnemyHex(BattleAggregate battle)
    {
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        return battle.Grid.GetUnitPosition(enemy.Id) ?? throw new InvalidOperationException("The enemy is off the board.");
    }

    private static CardPlayOutcome Play(BattleAggregate battle, HexCoord? hex) =>
        new CardPlayService(new EffectExecutor()).PlayCard(battle, CardId, hex);
}
