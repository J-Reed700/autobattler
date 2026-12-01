using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// A seeded Tactical Clash battle, set up the way a run starts one, with the commander, encounter and deck a widget
/// golden picks, and the hand plays that golden makes in it.
/// </summary>
internal sealed class WidgetBattle
{
    private WidgetBattle(BattleSession session)
    {
        Session = session;
    }

    public BattleSession Session { get; }

    public BattleSnapshot Snapshot => Session.GetSnapshot();

    public IReadOnlyList<CardSnapshot> Hand => Snapshot.Deck.Hand;

    public static WidgetBattle Create(IContentCatalog catalog, string commanderId, string encounterId, IReadOnlyList<BattleDeckCard> deck, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        EncounterDefinition encounter = catalog.Encounters[new EncounterDefId(encounterId)];
        CommanderDefinition commander = catalog.Commanders[new CommanderDefId(commanderId)];
        var setup = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(encounter.Id, encounter.ActNumber, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
            Commander: new BattleCommanderSetup(
                commander.UnitDefId,
                catalog.Units[commander.UnitDefId].BaseStats.MaxHp,
                RunMaxHp: null,
                EquippedItemIds: []),
            Deck: deck,
            RelicIds: [commander.StartingKit.RelicId],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: seed);
        return new WidgetBattle(new BattleFactory(catalog).CreateBattle(setup));
    }

    /// <summary>A battle with <paramref name="commanderId"/>'s own starter deck.</summary>
    public static WidgetBattle WithStarterDeck(IContentCatalog catalog, string commanderId, string encounterId, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        CommanderDefinition commander = catalog.Commanders[new CommanderDefId(commanderId)];
        return Create(catalog, commanderId, encounterId, commander.StartingKit.DeckCardIds.Select(BattleDeckCard.Unmodified).ToList(), seed);
    }

    /// <summary>The hand card for <paramref name="cardId"/>.</summary>
    /// <exception cref="InvalidOperationException">The hand doesn't hold it, so the scenario lost its way.</exception>
    public CardSnapshot Card(string cardId) =>
        Hand.FirstOrDefault(c => c.DefId.Value == cardId)
            ?? throw new InvalidOperationException($"The hand holds no {cardId}.");

    /// <summary>Plays the hand card <paramref name="cardId"/>, a unit on the first open deploy hex and anything else untargeted.</summary>
    /// <exception cref="InvalidOperationException">The battle refused the play, so the scenario lost its way.</exception>
    public void Play(string cardId)
    {
        CardSnapshot card = Card(cardId);
        HexCoord? target = card.Profile.TargetRule == CardTargetRule.None ? null : OpenDeployHex();
        CommandResult result = Session.Execute(new PlayCardCommand(card.InstanceId, target));
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The battle refused to play {cardId}: {result.Error}.");
        }
    }

    private HexCoord OpenDeployHex()
    {
        BattleSnapshot snapshot = Snapshot;
        return BattleFactory.Board.Hexes
            .Where(hex => snapshot.Battlefield.UnitAt(hex) is null && Session.IsValidPlayerDeployHex(hex))
            .Cast<HexCoord?>()
            .FirstOrDefault()
            ?? throw new InvalidOperationException("The battle has no open deploy hex.");
    }
}
