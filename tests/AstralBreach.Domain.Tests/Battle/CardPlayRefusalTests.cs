using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// The order a card play's refusals come in: whether the battle is on and the card in hand, whether its Energy and
/// then its Stars are paid, then where it is aimed, then, for an order, whether the commander survives its health
/// cost. Also the refusal a card of each type gets when it is played at no hex, which the board's query, always asked
/// about a hex, never gives. A play either happens whole or changes nothing: a refused play, and a card naming a unit
/// or augment the battle's catalogs lack, which is a fault, leave the Energy, the Stars, the hand and the deck as
/// they were.
/// </summary>
public sealed class CardPlayRefusalTests
{
    private const int Energy = 3;
    private const int Stars = 2;
    private const string UnitNotInTheCatalog = "unit_test_not_in_the_catalog";
    private const string AugmentNotInTheCatalog = "aug_test_not_in_the_catalog";
    private static readonly string UnitInTheCatalog = BattleBuilder.CommanderId.Value;
    private static readonly AugmentDefId AugmentInTheCatalog = new("aug_test_in_the_catalog");
    private static readonly CardInstanceId CardId = new(1);
    private static readonly HexCoord PlayerZoneHex = HexCoord.FromOffset(1, 1);

    [Fact]
    public void ACardPlayedOnceTheBattleHasEndedIsRefusedForThat()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog));
        battle.DealDamage(null, battle.GetAliveUnits(Faction.Enemy)[0].Id, 10_000, DamageType.True);
        battle.EvaluateOutcome();

        Assert.Equal(BattleCommandError.BattleEnded, PlayChangingNothing(battle, PlayerZoneHex).Error);
    }

    [Fact]
    public void ACardNotInTheHandIsRefusedForThat()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog));
        string before = Ledger(battle);

        CardPlayOutcome outcome = new CardPlayService(new EffectExecutor()).PlayCard(battle, new CardInstanceId(CardId.Value + 1), PlayerZoneHex);

        Assert.Equal(BattleCommandError.CardNotInHand, outcome.Error);
        Assert.Equal(before, Ledger(battle));
    }

    [Fact]
    public void ACardTheEnergyDoesNotCoverIsRefusedForItsCostBeforeItsTarget()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { EnergyCost = Energy + 1 });

        Assert.Equal(BattleCommandError.NotEnoughEnergy, PlayChangingNothing(battle, EnemyHex(battle)).Error);
    }

    [Fact]
    public void ACardTheStarsDoNotCoverIsRefusedForThemBeforeItsTarget()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { StarCost = Stars + 1 });

        Assert.Equal(BattleCommandError.NotEnoughStars, PlayChangingNothing(battle, EnemyHex(battle)).Error);
    }

    [Fact]
    public void ACardShortOfBothItsEnergyAndItsStarsIsRefusedForItsEnergy()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Unit, UnitInTheCatalog) with { EnergyCost = Energy + 1, StarCost = Stars + 1 });

        Assert.Equal(BattleCommandError.NotEnoughEnergy, PlayChangingNothing(battle, PlayerZoneHex).Error);
    }

    [Fact]
    public void AnOrderIsRefusedForItsTargetBeforeTheCommandersHealthCost()
    {
        const int CommanderHp = 5;
        CardDefinition order = Card(CardType.Order, CardTargetRule.AnyEnemy) with { OrderEffects = [new PayCommanderHealthStep(CommanderHp)] };
        BattleAggregate battle = BattleHolding(order, CommanderHp);

        Assert.Equal(BattleCommandError.OrderNeedsLivingEnemy, PlayChangingNothing(battle, PlayerZoneHex).Error);
        Assert.Equal(BattleCommandError.CommanderHpTooLow, PlayChangingNothing(battle, EnemyHex(battle)).Error);
    }

    [Theory]
    [InlineData(CardType.Unit, BattleCommandError.UnitCardNeedsTargetHex)]
    [InlineData(CardType.Banner, BattleCommandError.BannerNeedsTargetHex)]
    [InlineData(CardType.Augment, BattleCommandError.AugmentNeedsTarget)]
    [InlineData(CardType.Order, BattleCommandError.OrderNeedsBoardHex)]
    public void ACardPlayedAtNoHexIsRefusedForTheHexItNeeds(CardType cardType, BattleCommandError refusal)
    {
        BattleAggregate battle = BattleHolding(CardOf(cardType, UnitInTheCatalog));

        Assert.Equal(refusal, PlayChangingNothing(battle, hex: null).Error);
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    public void AUnitOrBannerCardNamingAUnitTheCatalogLacksFaultsBeforeItSpendsAnything(CardType cardType)
    {
        BattleAggregate battle = BattleHolding(CardOf(cardType, UnitNotInTheCatalog) with { StarCost = 1 });
        Assert.True(battle.IsValidPlayerDeployHex(PlayerZoneHex));
        string before = Ledger(battle);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => Play(battle, PlayerZoneHex));

        Assert.Contains($"'{UnitNotInTheCatalog}'", fault.Message, StringComparison.Ordinal);
        Assert.Equal(before, Ledger(battle));
    }

    [Fact]
    public void AnAugmentCardCarryingAnAugmentTheCatalogLacksFaultsBeforeItSpendsAnything()
    {
        BattleAggregate battle = BattleHolding(CardOf(CardType.Augment, UnitInTheCatalog) with
        {
            AugmentDefId = new AugmentDefId(AugmentNotInTheCatalog),
            StarCost = 1,
        });
        HexCoord commander = battle.Grid.GetUnitPosition(battle.PlayerCommanderId) ?? throw new InvalidOperationException("The commander is off the board.");
        string before = Ledger(battle);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => Play(battle, commander));

        Assert.Contains($"'{AugmentNotInTheCatalog}'", fault.Message, StringComparison.Ordinal);
        Assert.Equal(before, Ledger(battle));
    }

    /// <summary>
    /// A one-Energy card of <paramref name="cardType"/> that names what it needs to be played: a unit or banner card
    /// deploys <paramref name="unitDefId"/>, an augment card carries an augment the catalog holds, and an order may be
    /// aimed at any hex.
    /// </summary>
    private static CardDefinition CardOf(CardType cardType, string unitDefId) => cardType switch
    {
        CardType.Unit => Card(cardType, CardTargetRule.DeployOrPromoteHex) with { DeployUnitDefId = new UnitDefId(unitDefId) },
        CardType.Banner => Card(cardType, CardTargetRule.EmptyDeployHex) with { DeployUnitDefId = new UnitDefId(unitDefId) },
        CardType.Augment => Card(cardType, CardTargetRule.AnyAlly) with { AugmentDefId = AugmentInTheCatalog },
        CardType.Order => Card(cardType, CardTargetRule.AnyHex),
        _ => throw new ArgumentOutOfRangeException(nameof(cardType), cardType, "The test makes no card of that type."),
    };

    private static CardDefinition Card(CardType cardType, CardTargetRule targetRule) =>
        new(new CardDefId("card_test"), "Test Card", "Test card", cardType, EnergyCost: 1, targetRule, FactionTag: FactionTags.Neutral);

    /// <summary>
    /// A real-time battle against one enemy, with <see cref="Energy"/> Energy, <see cref="Stars"/> Stars and
    /// <paramref name="card"/> in hand.
    /// </summary>
    private static BattleAggregate BattleHolding(CardDefinition card, int commanderHp = 100)
    {
        BattleAggregate battle = new BattleBuilder()
            .WithAugment(AugmentInTheCatalog, new TriggerDefinition(
                AugmentInTheCatalog, "Test Augment", string.Empty, "UnitDied", TriggerPriority.Augment, OwnerOnly: true, AlliedOnly: false, []))
            .WithCards(new CardInstance(CardId, card))
            .WithCommanderHp(commanderHp, maxHpOverride: null)
            .Build();
        battle.EnterRealtimeMode(Energy);
        battle.AddStars(Stars);
        Assert.Contains(battle.Deck.Hand, c => c.Id == CardId);
        return battle;
    }

    private static HexCoord EnemyHex(BattleAggregate battle)
    {
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        return battle.Grid.GetUnitPosition(enemy.Id) ?? throw new InvalidOperationException("The enemy is off the board.");
    }

    private static CardPlayOutcome Play(BattleAggregate battle, HexCoord? hex) =>
        new CardPlayService(new EffectExecutor()).PlayCard(battle, CardId, hex);

    /// <summary>Plays the card and asserts the play left the Energy, the Stars, the hand and the deck as they were.</summary>
    private static CardPlayOutcome PlayChangingNothing(BattleAggregate battle, HexCoord? hex)
    {
        string before = Ledger(battle);
        CardPlayOutcome outcome = Play(battle, hex);
        Assert.Equal(before, Ledger(battle));
        return outcome;
    }

    /// <summary>What a play spends or moves: the Energy, the Stars and every card's pile.</summary>
    private static string Ledger(BattleAggregate battle)
    {
        DeckAggregate deck = battle.Deck;
        return $"energy {battle.Energy} stars {battle.Stars} hand {Ids(deck.Hand)} draw {Ids(deck.DrawPile)} " +
               $"discard {Ids(deck.DiscardPile)} deployed {Ids(deck.DeployedPile)} exhausted {Ids(deck.ExhaustedPile)} " +
               $"fractured {Ids(deck.FracturedPile)}";
    }

    private static string Ids(IReadOnlyList<CardInstance> cards) => $"[{string.Join(',', cards.Select(card => card.Id.Value))}]";
}
