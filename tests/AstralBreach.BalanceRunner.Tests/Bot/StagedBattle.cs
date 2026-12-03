using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// A real battle with the shipped content, opened with a deck the test picks, for the tests of the bot's rules: they
/// read the board as the bot does, deploy units into it through the battle, and set the few figures a rule turns on
/// (health, shields, positions, stars, energy) on a copy of its snapshot.
/// </summary>
internal sealed class StagedBattle
{
    private const string Commander = "vaelis";

    // On the opening board the commander stands on column 0; two breach troopers stand on column 4 (rows 1 and 4)
    // and a plasma marksman on the last column (row 2).
    private const string Skirmish = "enc_01_skirmish";

    private const ulong Seed = 1;

    private StagedBattle(BattleSession session) => Session = session;

    public BattleSession Session { get; }

    /// <summary>A battle against the skirmish encounter whose deck is <paramref name="cards"/>, each one as printed.</summary>
    public static StagedBattle With(params string[] cards) => Against(Skirmish, cards);

    /// <summary>A battle against <paramref name="encounterId"/> whose deck is <paramref name="cards"/>, each one as printed.</summary>
    public static StagedBattle Against(string encounterId, params string[] cards)
    {
        CommanderDefinition commander = ShippedContent.Catalog.GetCommander(new CommanderDefId(Commander));
        EncounterDefinition encounter = ShippedContent.Catalog.GetEncounter(new EncounterDefId(encounterId));
        BattleRunRequest request = (RealBattle.ProfileBuilder.Build(commander, actNumber: 1) with
        {
            Deck = [.. cards.Select(id => BattleDeckCard.Unmodified(new CardDefId(id)))],
        }).RequestFor(TrialEncounters.AtTierFloor(encounter, RealBattle.Depth), commander.UnitDefId, RealBattle.Mode, Seed);
        return new StagedBattle(new BattleFactory(ShippedContent.Catalog).CreateBattle(request.ToBattleSetup()));
    }

    /// <summary>The unit on the hex at <paramref name="col"/> and <paramref name="row"/> of the board.</summary>
    public static UnitSnapshot UnitAt(BoardView view, int col, int row) =>
        view.Snapshot.Battlefield.UnitAt(HexCoord.FromOffset(col, row))
        ?? throw new InvalidOperationException($"No unit stands at column {col}, row {row}.");

    /// <summary>The board as the bot reads it now.</summary>
    public BoardView View() => new(Session.GetSnapshot(), Session.Board);

    /// <summary>The board as the bot would read it with the figures <paramref name="edit"/> sets.</summary>
    public BoardView View(Func<BattleSnapshot, BattleSnapshot> edit) => new(edit(Session.GetSnapshot()), Session.Board);

    /// <summary>The copy of <paramref name="cardId"/> in hand with the lowest instance id.</summary>
    public CardSnapshot InHand(string cardId) =>
        Session.GetSnapshot().Deck.Hand.Where(c => c.DefId.Value == cardId).MinBy(c => c.InstanceId.Value)
        ?? throw new InvalidOperationException($"{cardId} is not in hand.");

    /// <summary>Plays <paramref name="cardId"/> from hand onto the hex at <paramref name="col"/> and <paramref name="row"/>.</summary>
    public void Deploy(string cardId, int col, int row) => Play(cardId, HexCoord.FromOffset(col, row));

    /// <summary>Plays <paramref name="cardId"/>, an order that takes no target, from hand.</summary>
    public void Play(string cardId) => Play(cardId, null);

    private void Play(string cardId, HexCoord? hex)
    {
        CommandResult result = Session.Execute(new PlayCardCommand(InHand(cardId).InstanceId, hex));
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The battle refused {cardId}: {result.Error}.");
        }
    }
}
