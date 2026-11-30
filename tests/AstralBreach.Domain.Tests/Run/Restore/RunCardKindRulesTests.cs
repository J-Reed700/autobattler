using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// One case per clause in RunCardKindRules: only cards that take gear carry it, and spoils never offer starter cards.
/// The geared unit card on <see cref="RestoreFixture.OnTheBoss"/> is the accepted side of the gear clauses, and
/// <see cref="StarterSpoilsFromContentOfferingNoOtherCardRestore"/> the accepted side of the spoils clause.
/// </summary>
public sealed class RunCardKindRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("Order card carrying items", $"Saved deck card {FirstOrderCard} carries items, but Order cards can't.",
            static () => WithFirstOrderCard(static card => card with { EquippedItemIds = [RestoreContent.Item] })),
        RestoreCase.OnMap("Order card enchanted", $"Saved deck card {FirstOrderCard} is enchanted, but Order cards can't be.",
            static () => WithFirstOrderCard(static card => card with { EnchantmentId = RestoreContent.Enchantment })),
        RestoreCase.OnMap("starter card as a reward choice", $"Saved reward card choice {RestoreContent.StarterUnit} is a starter card, which spoils never offer.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardChoices = [RestoreContent.StarterUnit, .. reward.CardChoices.Skip(1)] })),
        RestoreCase.OnMap("starter card as an armory requisition", $"Saved armory requisition card {RestoreContent.StarterUnit} is a starter card, which spoils never offer.",
            static () => RestoreFixture.AtArmory() with
            {
                ActiveArmory = RestoreFixture.Armory with { RequisitionCards = [RestoreContent.StarterUnit, .. RestoreFixture.Armory.RequisitionCards.Skip(1)] }
            })
    ];

    /// <summary>The run-card ID of the first Order card in the started run's deck.</summary>
    private static int FirstOrderCard => RestoreFixture.Started().Deck.First(static card => card.CardDefId == RestoreContent.StarterOrder).RunCardId;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    /// <summary>
    /// The accepted side of the spoils clause: content offering no spoil makes the picker fall back on starter cards,
    /// and the restore, asking the same question of the same cards, accepts them.
    /// </summary>
    [Fact]
    public void StarterSpoilsFromContentOfferingNoOtherCardRestore()
    {
        CardDefinition[] starters = [.. RestoreContent.Cards.Where(static card => card.Rarity == CardRarity.Starter)];
        RunPlayer player = RunPlayer.Start(RestoreFixture.Seed, RestoreContent.CommanderUnit, breachDepth: 0)
            .SelectVia(RestoreFixture.NodeOf(MapNodeType.Skirmish));
        player.Do(player.Run.CompleteBattle(
            BattleOutcome.Victory, player.Run.CurrentHp, starters, RestoreContent.Relics, RestoreContent.Items, RestoreContent.Cosmetics));
        RunMemento memento = player.Memento();

        RunAggregate restored = RunAggregate.FromMemento(memento, RestoreFixture.Map, RestoreContent.Holding(starters, RestoreFixture.Map));

        Assert.NotEmpty(memento.PendingReward!.CardChoices);
        Assert.Equal(memento.PendingReward.CardChoices, restored.ToMemento().PendingReward!.CardChoices);
    }

    private static RunMemento WithFirstOrderCard(Func<RunCardEntry, RunCardEntry> change)
    {
        RunMemento started = RestoreFixture.Started();
        return started with { Deck = [.. started.Deck.Select(card => card.RunCardId == FirstOrderCard ? change(card) : card)] };
    }
}
