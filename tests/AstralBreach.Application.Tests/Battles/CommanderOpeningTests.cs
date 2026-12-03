using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Playthrough;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Battles;

/// <summary>
/// Each of the six commanders starts a run, enters its first battle, plays its opening Command Phase and runs the
/// first Clash Pulse without a fault.
/// </summary>
public sealed class CommanderOpeningTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261129UL;

    private readonly RealContentFixture _content;

    public CommanderOpeningTests(RealContentFixture content) => _content = content;

    public static TheoryData<string> Commanders => new() { "vaelis", "kaelen", "vexia", "solarius", "selene", "varek" };

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheRunStartsWithTheChosenCommander(string commanderId)
    {
        Assert.Equal(new CommanderDefId(commanderId), StartRun(commanderId).GetSnapshot().Commander.Definition.Id);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheStarterDeckHasTwelveCards(string commanderId)
    {
        Assert.Equal(12, StartRun(commanderId).GetSnapshot().Inventory.Deck.Count);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheCommandersStartingRelicIsHeld(string commanderId)
    {
        CommanderDefinition commander = _content.Catalog.GetCommander(new CommanderDefId(commanderId));

        Assert.Single(StartRun(commanderId).GetSnapshot().Inventory.Relics, r => r.Id == commander.StartingKit.RelicId);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheMapOffersAFirstNode(string commanderId)
    {
        Assert.NotEmpty(StartRun(commanderId).GetSnapshot().Map.Route.ReachableNodeIds);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void EnteringTheFirstNodeStartsABattle(string commanderId)
    {
        RunSession session = StartRun(commanderId);

        RunOperationResult entered = session.SelectMapNode(session.GetSnapshot().Map.Route.ReachableNodeIds[0]);

        Assert.Equal(RunOperationError.None, entered.Error);
        Assert.NotNull(session.ActiveBattle);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheBattleOpensInTheCommandPhaseWithCardsInHand(string commanderId)
    {
        BattleSnapshot opening = EnterFirstBattle(commanderId).GetSnapshot();

        Assert.Equal(BattlePhase.Command, opening.Flow.Phase);
        Assert.Equal(BattleOutcome.InProgress, opening.Flow.Outcome);
        Assert.NotEmpty(opening.Deck.Hand);
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheOpeningCommandPhasePlaysAtLeastOneCard(string commanderId)
    {
        int cardsPlayed = OpeningCommandPhase.PlayAffordableCards(EnterFirstBattle(commanderId));

        Assert.True(cardsPlayed >= 1, $"Expected commander '{commanderId}' to play at least 1 card in opening Command Phase.");
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheFirstClashPulseStartsAndRunsItsTicks(string commanderId)
    {
        BattleSession battle = EnterFirstBattle(commanderId);
        OpeningCommandPhase.PlayAffordableCards(battle);
        if (battle.GetSnapshot().Flow.Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        CommandResult pulseRes = battle.Execute(new StartClashPulseCommand());
        Assert.True(pulseRes.Succeeded, pulseRes.Error.ToString());
        Assert.Equal(BattlePhase.ClashPulse, battle.GetSnapshot().Flow.Phase);

        CommandResult tickRes = battle.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
        Assert.True(tickRes.Succeeded, tickRes.Error.ToString());
    }

    [Theory]
    [MemberData(nameof(Commanders))]
    public void TheFirstClashPulseEndsTheBattleOrReturnsToTheCommandPhase(string commanderId)
    {
        BattleSession battle = EnterFirstBattle(commanderId);
        OpeningCommandPhase.PlayAffordableCards(battle);
        if (battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress)
        {
            battle.Execute(new StartClashPulseCommand());
            battle.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
        }

        BattleSnapshot afterPulse = battle.GetSnapshot();
        Assert.True(
            afterPulse.Flow.Outcome != BattleOutcome.InProgress ||
            (afterPulse.Flow.Phase == BattlePhase.Command && afterPulse.Flow.Pulse.Number >= 1),
            $"Expected clean completion of Pulse 1 for '{commanderId}', got Outcome={afterPulse.Flow.Outcome}, Phase={afterPulse.Flow.Phase}, Pulse={afterPulse.Flow.Pulse.Number}.");
    }

    private RunSession StartRun(string commanderId) => _content.StartRun(new InMemoryRunRepository(), Seed, commanderId);

    private BattleSession EnterFirstBattle(string commanderId)
    {
        RunSession session = StartRun(commanderId);
        Assert.Equal(RunOperationError.None, session.SelectMapNode(session.GetSnapshot().Map.Route.ReachableNodeIds[0]).Error);
        Assert.NotNull(session.ActiveBattle);
        return session.ActiveBattle;
    }
}
