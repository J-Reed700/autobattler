using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// A run the drop tests autopilot with the run golden master's <see cref="RunPolicy"/>. It travels to every apex elite it
/// can reach (<see cref="ApexEliteSeeker"/>), which the policy alone rarely does.
/// </summary>
internal sealed record DropRun(CommanderDefId Commander, BattleModeKind Mode, ulong Seed, int RotationOffset)
{
    // A full three-act run takes under 200 steps; the cap only stops a policy bug from looping forever.
    private const int MaxSteps = 1000;

    /// <summary>
    /// Plays the run, saving it to <paramref name="repository"/>, until it ends or <paramref name="stop"/> holds, and
    /// returns it there. Each battle the policy fights is completed by <paramref name="completeBattle"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run neither ended nor stopped within the step cap.</exception>
    public RunSession Play(
        IContentCatalog catalog,
        IRunRepository repository,
        Func<RunSession, RunOperationResult> completeBattle,
        Func<RunSnapshot, bool> stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        var request = new NewRunRequest(Commander, Mode, Seed, BreachDepth: 0);
        RunSession session = TestHelpers.StartRun(request, catalog, new BattleFactory(catalog), repository);
        var policy = new RunPolicy(RotationOffset, completeBattle);
        for (int step = 0; step < MaxSteps; step++)
        {
            RunSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat || stop(snapshot))
            {
                return session;
            }

            if (ApexEliteSeeker.TryEnter(session, snapshot) is null)
            {
                policy.Act(session, snapshot);
            }
        }

        throw new InvalidOperationException($"{this} neither ended nor stopped within {MaxSteps} steps.");
    }
}
