using AstralBreach.Application.Ports;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Builds a fresh battle per effect execution, so every execution starts from the same known state and no
/// effect can leak into the next one. It builds the aggregate itself, through <see cref="EffectSeam"/>, because
/// effects act on the aggregate and a battle session keeps it private.
/// </summary>
internal sealed class EffectArena
{
    private const int CommanderHp = 70;
    private const ulong Seed = 20261129UL;
    private static readonly RelicDefId FirstKillRelic = new("execution_dynamo");
    private static readonly RelicDefId PromotionRelic = new("celestial_crucible");
    private static readonly ItemDefId ExecuteItem = new("item_executioners_edge");

    private readonly EditableContentCatalog _catalog;
    private readonly IReadOnlyList<CardDefId> _starterDeck = TestHelpers.BuildVaelisStarterDeck();

    public EffectArena(IContentCatalog content)
    {
        _catalog = EditableContentCatalog.CopyOf(content);
        ArenaUnits.AddTo(_catalog);
        HandCardId = new CardInstanceId(_starterDeck.Count + 1);
    }

    /// <summary>The instance id an extra hand card gets: the next id after the starter deck's.</summary>
    public CardInstanceId HandCardId { get; }

    public ArenaRoster Build(ArenaLayout layout) => Build(layout, handCard: null, extraRelic: null);

    /// <summary>
    /// Builds the layout with an extra card shuffled into the deck and drawn into the hand, and an extra relic
    /// carried into the battle, as a run brings its deck and relics.
    /// </summary>
    public ArenaRoster Build(ArenaLayout layout, CardDefId? handCard, RelicDefId? extraRelic)
    {
        BattleAggregate battle = CreateBattle(layout, handCard, extraRelic, out DeckAggregate deck);
        ArenaRoster arena = layout switch
        {
            ArenaLayout.Crowded => ArenaSetups.Crowded(battle),
            ArenaLayout.Eclipse => ArenaSetups.Eclipse(battle),
            ArenaLayout.Leaderless => ArenaSetups.Leaderless(battle),
            ArenaLayout.Barren => ArenaSetups.Barren(battle),
            ArenaLayout.Dusk => ArenaSetups.Dusk(battle),
            ArenaLayout.Contest => ArenaEdgeSetups.Contest(battle),
            ArenaLayout.Vigil => ArenaEdgeSetups.Vigil(battle),
            ArenaLayout.Synergy => ArenaEdgeSetups.Synergy(battle),
            ArenaLayout.Surge => ArenaEdgeSetups.Surge(battle),
            ArenaLayout.Brink => ArenaEdgeSetups.Brink(battle, deck),
            _ => throw new HarnessFaultException($"The harness has no arena layout {layout}.")
        };

        // Setup events are not part of any effect's behavior; dispatch them now so a recording starts empty.
        battle.EventBus.Flush();
        return arena;
    }

    private BattleAggregate CreateBattle(ArenaLayout layout, CardDefId? handCard, RelicDefId? extraRelic, out DeckAggregate deck)
    {
        var rng = new DeterministicRng(Seed);
        IEnumerable<CardDefId> cardIds = handCard.HasValue ? [.. _starterDeck, handCard.Value] : _starterDeck;
        List<CardInstance> cards = cardIds
            .Select((cardId, index) => CardInstance.Unmodified(new CardInstanceId(index + 1), _catalog.GetCard(cardId)))
            .ToList();
        deck = new DeckAggregate(cards, rng);
        BattleAggregate battle = EffectSeam.NewBattle(
            _catalog,
            deck,
            rng,
            CommanderHp,
            Relics(layout, extraRelic),
            layout is ArenaLayout.Contest or ArenaLayout.Brink ? [_catalog.GetItem(ExecuteItem)] : []);

        // What a Tactical Clash battle does as it opens: the opening command phase grants energy and deals the hand.
        battle.BeginCommandPhase();
        DrawIntoHand(deck, rng, handCard.HasValue ? HandCardId : null);
        return battle;
    }

    private List<RelicDefinition> Relics(ArenaLayout layout, RelicDefId? extraRelic)
    {
        var relics = new List<RelicDefinition>();
        if (layout is ArenaLayout.Contest or ArenaLayout.Synergy or ArenaLayout.Surge)
        {
            relics.Add(_catalog.GetRelic(FirstKillRelic));
        }

        if (layout == ArenaLayout.Brink)
        {
            relics.Add(_catalog.GetRelic(PromotionRelic));
        }

        if (extraRelic.HasValue)
        {
            relics.Add(_catalog.GetRelic(extraRelic.Value));
        }

        return relics;
    }

    // Draws on until the extra card is in hand; the draw pile is never empty before it is, so this takes no RNG.
    private static void DrawIntoHand(DeckAggregate deck, DeterministicRng rng, CardInstanceId? card)
    {
        while (card.HasValue && deck.FindInHand(card.Value) is null)
        {
            deck.Draw(1, rng);
        }
    }
}
