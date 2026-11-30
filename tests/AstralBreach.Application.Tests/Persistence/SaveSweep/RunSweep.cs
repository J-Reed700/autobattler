using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// Plays a swept run to its end. After every action the run's save is restored and checked (<see cref="RunSaveCheck"/>),
/// and play goes on from the restored run, so each save also has to carry everything the rest of the run needs.
/// </summary>
internal sealed class RunSweep(JsonContentCatalog catalog, SweepReach reach)
{
    // A full three-act run takes a few hundred steps; the cap only stops a policy bug from looping forever.
    private const int MaxSteps = 4000;

    private readonly RunSaveCheck _saveCheck = new(catalog);

    /// <returns>The ended run.</returns>
    public RunSession Play(SweepRun run, MetaProgression meta, string savePath)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(meta);
        RunSession session = run.Start.Start(catalog, new JsonRunRepository(savePath));
        Func<RunSession, RunSnapshot, string> act = PolicyFor(run, meta);
        string lastAction = "start";
        for (int step = 0; step <= MaxSteps; step++)
        {
            RunSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                Assert.False(File.Exists(savePath), $"{run}: the run ended in {snapshot.Phase} but kept its save.");
                reach.RunEnded(snapshot);
                return session;
            }

            try
            {
                session = _saveCheck.Restore(session, snapshot, savePath);
            }
            catch (Exception failure)
            {
                throw new InvalidOperationException(
                    $"{run}: the save after step {step}, '{lastAction}', in {snapshot.Phase}, failed: {failure.Message}", failure);
            }

            reach.RunSaveRestored(snapshot);
            UnlockShownCosmetics(meta, snapshot);
            lastAction = act(session, snapshot);
        }

        throw new InvalidOperationException($"{run} did not end within {MaxSteps} steps.");
    }

    private static Func<RunSession, RunSnapshot, string> PolicyFor(SweepRun run, MetaProgression meta)
    {
        var golden = new RunPolicy(run.Start.RotationOffset);
        return run.Policy switch
        {
            SweepPolicy.Golden => (session, snapshot) =>
                (run.Start.SeeksApexElites ? ApexEliteSeeker.TryEnter(session, snapshot) : null) ?? golden.Act(session, snapshot),
            SweepPolicy.Random => new RandomRunPolicy(new DeterministicRng(run.Start.Seed), meta).Act,
            SweepPolicy.LoseFirstFight => (session, snapshot) => snapshot.Phase == RunPhase.InBattle
                ? PassiveBattle.Lose(session, meta.GetSnapshot().Cosmetics.UnlockedIds)
                : golden.Act(session, snapshot),
            _ => throw new ArgumentOutOfRangeException(nameof(run), run.Policy, "Unknown sweep policy."),
        };
    }

    /// <summary>The client unlocks a battle reward's cosmetic and a boss's cosmetic as soon as it shows them.</summary>
    private static void UnlockShownCosmetics(MetaProgression meta, RunSnapshot snapshot)
    {
        if (snapshot.PhaseState.PendingReward?.Cosmetic?.Id is CosmeticDefId rewardCosmetic)
        {
            meta.UnlockCosmetic(rewardCosmetic);
        }

        if (snapshot.PhaseState.PendingActTransition?.CosmeticReward is CosmeticDefId bossCosmetic)
        {
            meta.UnlockCosmetic(bossCosmetic);
        }
    }
}
