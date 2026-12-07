using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>Builds the deck, relics, Max HP and items a commander is assumed to have reached by a given act.</summary>
internal sealed class ProgressionProfileBuilder(IContentCatalog catalog, ProgressionScenario scenario, StarterKit starterKit)
{
    private const int SecondAct = 2;
    private const int ThirdAct = 3;
    private const int FourthAct = 4;
    private const int FifthAct = 5;
    private const int UpgradedCardsInSecondAct = 3;
    private const int UpgradedCardsInThirdAct = 6;
    private const int UpgradedCardsInFourthAct = 8;
    private const int UpgradedCardsInFifthAct = 10;
    private const int MaxHpBonusInSecondAct = 10;
    private const int MaxHpBonusInThirdAct = 20;
    private const int MaxHpBonusInFourthAct = 30;
    private const int MaxHpBonusInFifthAct = 40;

    /// <summary>The commander's profile when it enters <paramref name="actNumber"/>.</summary>
    public ProgressionProfile Build(CommanderDefinition commander, int actNumber)
    {
        CommanderProgressionAdditions additions = ProgressionScenario.AdditionsFor(commander.Id);
        int maxHp = catalog.GetUnit(commander.UnitDefId).BaseStats.MaxHp + MaxHpBonus(actNumber);

        return new ProgressionProfile(
            Deck: BuildDeck(commander, additions, actNumber),
            RelicIds: BuildRelics(commander, additions, actNumber),
            CommanderMaxHp: maxHp,
            CommanderEquippedItemIds: BuildItems(actNumber));
    }

    private static int MaxHpBonus(int actNumber) => actNumber switch
    {
        1 => 0,
        SecondAct => MaxHpBonusInSecondAct,
        ThirdAct => MaxHpBonusInThirdAct,
        FourthAct => MaxHpBonusInFourthAct,
        FifthAct => MaxHpBonusInFifthAct,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no progression profile.")
    };

    private static int UpgradedCardCount(int actNumber) => actNumber switch
    {
        1 => 0,
        SecondAct => UpgradedCardsInSecondAct,
        ThirdAct => UpgradedCardsInThirdAct,
        FourthAct => UpgradedCardsInFourthAct,
        FifthAct => UpgradedCardsInFifthAct,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no progression profile.")
    };

    private List<BattleDeckCard> BuildDeck(CommanderDefinition commander, CommanderProgressionAdditions additions, int actNumber)
    {
        List<CardDefId> cardIds = [.. starterKit.CardIds(commander)];

        if (actNumber >= SecondAct)
        {
            cardIds.AddRange(additions.Act2Cards);
        }

        if (actNumber >= ThirdAct)
        {
            cardIds.AddRange(additions.Act3Cards);
        }

        int upgradeCount = UpgradedCardCount(actNumber);
        List<BattleDeckCard> deck = new(cardIds.Count);
        for (int i = 0; i < cardIds.Count; i++)
        {
            int upgradeLevel = i < upgradeCount ? CardUpgradeLevel.Upgraded : 0;
            deck.Add(new BattleDeckCard(cardIds[i], upgradeLevel, EnchantmentId: null, EquippedItemIds: []));
        }

        return deck;
    }

    private List<RelicDefId> BuildRelics(CommanderDefinition commander, CommanderProgressionAdditions additions, int actNumber)
    {
        List<RelicDefId> relics = [.. starterKit.RelicIds(commander)];

        if (actNumber >= SecondAct)
        {
            relics.Add(additions.Act2RareRelic);
            relics.Add(scenario.Act2BossRelicId);
        }

        if (actNumber >= ThirdAct)
        {
            relics.Add(scenario.Act3BossRelicId);
        }

        return relics;
    }

    private List<ItemDefId> BuildItems(int actNumber)
    {
        List<ItemDefId> items = [];

        if (actNumber >= SecondAct)
        {
            items.Add(scenario.Act2ItemId);
        }

        if (actNumber >= ThirdAct)
        {
            items.Add(scenario.Act3SecondItemId);
        }

        return items;
    }
}
