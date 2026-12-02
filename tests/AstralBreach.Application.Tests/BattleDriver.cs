using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Plays a <see cref="BattleSession"/> the way a player would, for tests that tell a battle as a story: play a card,
/// start a pulse, advance ticks, then look at the board.
/// <para>
/// Assert policy: a method that returns a <see cref="CommandResult"/> (<see cref="Play"/>, <see cref="MoveCommander"/>,
/// <see cref="Reposition"/>) hands it back unasserted, so a test can assert that a command is refused. Every other
/// method that sends a command asserts that it succeeded.
/// </para>
/// </summary>
internal sealed class BattleDriver
{
    public BattleDriver(BattleSession session)
    {
        Session = session;
    }

    public BattleSession Session { get; }

    public BattleSnapshot Snapshot() => Session.GetSnapshot();

    public IReadOnlyList<IDomainEvent> DrainVisualEvents() => Session.DrainVisualEvents();

    public UnitSnapshot Unit(UnitId unitId) => BattleSnapshotLookup.Unit(Snapshot(), unitId);

    /// <summary>Plays <paramref name="card"/> on <paramref name="hex"/> and returns the result, whether it succeeded or not.</summary>
    public CommandResult Play(CardSnapshot card, HexCoord hex) =>
        Session.Execute(new PlayCardCommand(card.InstanceId, hex));

    /// <summary>Plays <paramref name="card"/> on <paramref name="hex"/>, asserts it succeeded and returns the unit it affected.</summary>
    public UnitId PlayForUnit(CardSnapshot card, HexCoord hex)
    {
        CommandResult result = Play(card, hex);
        Assert.True(result.Succeeded);
        return result.AffectedUnitId!.Value;
    }

    public void PlayAndAssertSucceeded(CardSnapshot card, HexCoord hex) => Assert.True(Play(card, hex).Succeeded);

    public CommandResult MoveCommander(HexCoord hex) => Session.Execute(new MoveCommanderCommand(hex));

    public CommandResult Reposition(UnitId unitId, HexCoord hex) =>
        Session.Execute(new RepositionUnitCommand(unitId, hex));

    public void StartClashPulse() => Assert.True(Session.Execute(new StartClashPulseCommand()).Succeeded);

    public void Advance(int ticks) => Assert.True(Session.Execute(new AdvanceTicksCommand(ticks)).Succeeded);

    /// <summary>
    /// Advances the clash one tick at a time, for at most <paramref name="maxPulses"/> pulses of
    /// <paramref name="ticksPerPulse"/> ticks, and stops as soon as <paramref name="reached"/> holds after a tick.
    /// A pulse that ends in the Command phase is followed by starting the next one. Returns whether it was reached.
    /// </summary>
    public bool AdvanceClashUntil(int maxPulses, int ticksPerPulse, Func<bool> reached)
    {
        for (int pulse = 0; pulse < maxPulses; pulse++)
        {
            if (Snapshot().Flow.Phase == BattlePhase.Command)
            {
                StartClashPulse();
            }

            if (AdvanceTicksUntil(ticksPerPulse, reached))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Like <see cref="AdvanceClashUntil"/>, but <paramref name="isWanted"/> looks at the events each tick produced.
    /// Returns the events of the first tick it accepted, or null when no tick did.
    /// </summary>
    public IReadOnlyList<IDomainEvent>? AdvanceClashUntilEvents(
        int maxPulses,
        int ticksPerPulse,
        Func<IReadOnlyList<IDomainEvent>, bool> isWanted)
    {
        IReadOnlyList<IDomainEvent>? wanted = null;
        AdvanceClashUntil(maxPulses, ticksPerPulse, () =>
        {
            IReadOnlyList<IDomainEvent> tickEvents = DrainVisualEvents();
            if (!isWanted(tickEvents))
            {
                return false;
            }

            wanted = tickEvents;
            return true;
        });
        return wanted;
    }

    /// <summary>
    /// Advances one tick at a time for at most <paramref name="ticks"/> ticks, stopping when <paramref name="reached"/>
    /// holds or the clash pulse is over.
    /// </summary>
    public bool AdvanceTicksUntil(int ticks, Func<bool> reached)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            Advance(1);
            if (reached())
            {
                return true;
            }

            if (Snapshot().Flow.Phase != BattlePhase.ClashPulse)
            {
                return false;
            }
        }

        return false;
    }
}
