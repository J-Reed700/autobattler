using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The session's board snapshot and its placement queries. Each query must answer exactly what the matching
/// command would do, so every hex of the board is checked against a fresh session that issues the command, in each
/// state a battle can be in.
/// </summary>
public sealed class BattleBoardQueryTests
{
    private const string TacticalCommandPhase = "Tactical, Command Phase";
    private const string TacticalClashPulse = "Tactical, Clash Pulse";
    private const string Blitz = "Blitz";
    private const string Ended = "Ended";

    private static readonly CardDefId FluxBatteryId = new("card_flux_battery");
    private static readonly HexCoord DeployHex = HexCoord.FromOffset(1, 1);

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void BoardIsTheStandardSevenBySixGridWithThreeColumnStartingZones()
    {
        BattleBoardSnapshot board = CreateSession(BattleModeKind.TacticalClash).Board;

        Assert.Equal(7, board.Columns);
        Assert.Equal(6, board.Rows);
        Assert.Equal(42, board.Hexes.Count);
        Assert.Equal(board.Hexes.Order(), board.Hexes);
        Assert.Equal(BattleFactory.Board.Hexes, board.Hexes);
        Assert.All(board.Hexes, h => Assert.Equal(h.ToOffset().Col <= 2, board.IsInStartingZone(Faction.Player, h)));
        Assert.All(board.Hexes, h => Assert.Equal(h.ToOffset().Col >= 4, board.IsInStartingZone(Faction.Enemy, h)));
        Assert.All(board.Hexes, h => Assert.True(board.IsInBounds(h)));
        Assert.False(board.IsInBounds(HexCoord.FromOffset(7, 0)));
        Assert.False(board.IsInStartingZone(Faction.Player, HexCoord.FromOffset(-1, 0)));
    }

    [Fact]
    public void BoardHexesCannotBeChangedThroughTheSnapshot()
    {
        IReadOnlyList<HexCoord> hexes = BattleFactory.Board.Hexes;

        Assert.False(hexes is IList<HexCoord> { IsReadOnly: false });
    }

    [Fact]
    public void UnitAtFindsTheUnitStandingOnAHexAndNothingOnAnOpenOne()
    {
        BattlefieldSnapshot field = CreateSession(BattleModeKind.TacticalClash).GetSnapshot().Battlefield;
        UnitSnapshot commander = Assert.Single(field.Units, u => u.Profile.UnitClass == UnitClass.Commander);

        Assert.Same(commander, field.UnitAt(commander.Position));
        Assert.Null(field.UnitAt(DeployHex));
    }

    [Theory]
    [InlineData(TacticalCommandPhase)]
    [InlineData(TacticalClashPulse)]
    [InlineData(Blitz)]
    [InlineData(Ended)]
    public void CanMoveCommanderToAnswersWhatTheMoveCommandDoes(string state)
    {
        int allowed = 0;
        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            BattleSession session = CreateSessionIn(state).Session;
            bool canMove = session.CanMoveCommanderTo(hex);
            Assert.Equal(canMove, session.Execute(new MoveCommanderCommand(hex)).Succeeded);
            allowed += canMove ? 1 : 0;
        }

        // Only a Tactical battle's Command Phase lets the commander step, and only onto a neighbouring hex.
        Assert.InRange(allowed, state == TacticalCommandPhase ? 1 : 0, state == TacticalCommandPhase ? 6 : 0);
    }

    [Fact]
    public void CommanderCannotStepAnywhereOnceItsStepIsUsed()
    {
        BattleSession session = CreateSession(BattleModeKind.TacticalClash);
        HexCoord step = session.Board.Hexes.First(session.CanMoveCommanderTo);

        Assert.True(session.Execute(new MoveCommanderCommand(step)).Succeeded);

        Assert.DoesNotContain(session.Board.Hexes, session.CanMoveCommanderTo);
    }

    [Fact]
    public void IsValidPlayerDeployHexAnswersWhetherAUnitCardCanBePlayedThere()
    {
        int valid = 0;
        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            BattleSession session = CreateSession(BattleModeKind.TacticalClash);
            bool canDeploy = session.IsValidPlayerDeployHex(hex);
            Assert.Equal(canDeploy, session.Execute(new PlayCardCommand(FluxBatteryInHand(session), hex)).Succeeded);
            valid += canDeploy ? 1 : 0;
        }

        Assert.InRange(valid, 1, BattleFactory.Board.Hexes.Count - 1);
    }

    [Theory]
    [InlineData(TacticalCommandPhase)]
    [InlineData(TacticalClashPulse)]
    [InlineData(Blitz)]
    [InlineData(Ended)]
    public void IsValidRepositionDestinationAnswersWhatTheRepositionCommandDoes(string state)
    {
        int valid = 0;
        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            (BattleSession session, UnitId unitId) = CreateSessionIn(state);
            bool canReposition = session.IsValidRepositionDestination(unitId, hex);
            Assert.Equal(canReposition, session.Execute(new RepositionUnitCommand(unitId, hex)).Succeeded);
            valid += canReposition ? 1 : 0;
        }

        // Only a Tactical battle's Command Phase lets a placed unit move.
        int mostValid = state == TacticalCommandPhase ? BattleFactory.Board.Hexes.Count - 1 : 0;
        Assert.InRange(valid, Math.Min(1, mostValid), mostValid);
    }

    /// <summary>A fresh battle in <paramref name="state"/>, with a unit the player deployed at the start.</summary>
    private (BattleSession Session, UnitId DeployedUnit) CreateSessionIn(string state)
    {
        BattleSession session = CreateSession(state == Blitz ? BattleModeKind.RealtimeBlitz : BattleModeKind.TacticalClash);
        CommandResult deploy = session.Execute(new PlayCardCommand(FluxBatteryInHand(session), DeployHex));
        UnitId unitId = deploy.AffectedUnitId ?? throw new InvalidOperationException("Deploy reported no unit.");

        if (state == TacticalClashPulse)
        {
            Assert.True(session.Execute(new StartClashPulseCommand()).Succeeded);
        }
        else if (state == Ended)
        {
            PlayUntilEnded(session);
        }

        return (session, unitId);
    }

    private static void PlayUntilEnded(BattleSession session)
    {
        for (int pulse = 0; pulse < 50 && session.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress; pulse++)
        {
            session.Execute(new StartClashPulseCommand());
            session.Execute(new AdvanceTicksCommand(BattlePacing.StandardPulseDurationTicks));
        }

        Assert.Equal(BattlePhase.Ended, session.GetSnapshot().Flow.Phase);
    }

    private static CardInstanceId FluxBatteryInHand(BattleSession session) =>
        session.GetSnapshot().Deck.Hand.First(c => c.DefId == FluxBatteryId).InstanceId;

    private BattleSession CreateSession(BattleModeKind mode) =>
        TestHelpers.CreateBattle(
            _catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(Enumerable.Repeat(FluxBatteryId, 6).ToList())
                with { Seed = 101UL, Mode = mode });
}
