using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Application.Tests.Persistence.SaveSweep;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// The user's rule for cosmetic drops: a won fight drops one cosmetic at most, so the game collects it for the player
/// without asking; a fight that dropped two or more would need a step where the player chooses. Every battle here is
/// completed as the game completes it, through <see cref="BattleCompleter"/>, on the real content.
/// </summary>
public sealed class CosmeticDropTests(DropRunFixture runs) : IClassFixture<DropRunFixture>
{
    /// <summary>The kinds of fight that drop a cosmetic, each its own way.</summary>
    private static readonly ImmutableArray<FightKind> DropPaths =
        [FightKind.Elite, FightKind.ApexElite, FightKind.ActOneBoss, FightKind.ActTwoBoss, FightKind.FinalBoss];

    private IEnumerable<FightDrop> WonFights => runs.Fights.Where(static fight => fight.Won);

    [Fact]
    public void AWonFightDropsOneCosmeticAtMostSoThePlayerNeedsNoChoice()
    {
        AssertEveryDropPathFired();
        foreach (FightDrop fight in WonFights)
        {
            Assert.True(
                fight.Shown.Count <= 1,
                $"A fight dropped {fight.Shown.Count} cosmetics ({fight}). The game collects a fight's drop without asking only "
                + "because a fight drops one at most: a fight that drops two or more needs a step where the player chooses one.");
        }
    }

    [Fact]
    public void CompletingAWonFightUnlocksExactlyTheCosmeticItDropped()
    {
        AssertEveryDropPathFired();
        Assert.All(WonFights, static fight => Assert.Equal(Sorted(fight.Shown), Sorted(fight.Unlocked)));
    }

    /// <summary>
    /// Losing leaves the player's collection as it was. The act 1 boss is lost on purpose: beaten, it always drops a
    /// cosmetic the player doesn't own yet.
    /// </summary>
    [Fact]
    public void ALostBattleUnlocksNothing()
    {
        Assert.All(runs.Fights.Where(static fight => !fight.Won), static fight => Assert.Empty(fight.Shown.Concat(fight.Unlocked)));
        var repository = new InMemoryMetaRepository();
        MetaProgression meta = MetaProgression.Load(repository, runs.Catalog).Progression;
        RunSession session = DropRunFixture.CampaignVictory.Play(
            runs.Catalog,
            new InMemoryRunRepository(),
            run => BattleCompleter.CompleteActiveBattle(run, meta),
            static snapshot => snapshot.Phase == RunPhase.InBattle && FightKinds.Of(snapshot) == FightKind.ActOneBoss);
        Assert.Equal(RunPhase.InBattle, session.GetSnapshot().Phase);
        IReadOnlySet<CosmeticDefId> owned = meta.GetSnapshot().Cosmetics.UnlockedIds;
        int saves = repository.SaveCount;

        PassiveBattle.Lose(session, meta);

        RunSnapshot lost = session.GetSnapshot();
        Assert.Equal(RunPhase.Defeat, lost.Phase);
        Assert.Empty(ShownCosmetics.In(lost));
        Assert.Equal(Sorted(owned), Sorted(meta.GetSnapshot().Cosmetics.UnlockedIds));
        Assert.Equal(saves, repository.SaveCount);
    }

    /// <summary>
    /// The run is saved before the profile, so a crash between the two saves leaves a run save showing a drop the
    /// profile doesn't own. Here the run alone completes the fight, as such a crash leaves it; continuing the run then
    /// collects the drop.
    /// </summary>
    [Fact]
    public void ContinuingARunSavedWithADropTheProfileLacksCollectsIt()
    {
        var profile = new InMemoryMetaRepository();
        MetaProgression meta = MetaProgression.Load(profile, runs.Catalog).Progression;
        using var directory = new TempSaveDirectory();
        var runSave = new JsonRunRepository(directory.PathFor("run.json"));
        CosmeticDefId drop = PlayToFirstDrop(runSave, run => run.CompleteActiveBattle(meta.GetSnapshot().Cosmetics.UnlockedIds));
        Assert.DoesNotContain(drop, meta.GetSnapshot().Cosmetics.UnlockedIds);

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(runs.Catalog, new BattleFactory(runs.Catalog), runSave, meta);

        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        Assert.Equal([drop], ShownCosmetics.In(resumed.Value.GetSnapshot()));
        Assert.Contains(drop, meta.GetSnapshot().Cosmetics.UnlockedIds);
        Assert.Contains(drop, profile.Saved!.UnlockedCosmeticIds);
    }

    /// <summary>Continuing a run whose drop the player collected as its battle completed changes and saves nothing.</summary>
    [Fact]
    public void ContinuingARunWhoseDropIsOwnedSavesNothing()
    {
        var profile = new InMemoryMetaRepository();
        MetaProgression meta = MetaProgression.Load(profile, runs.Catalog).Progression;
        using var directory = new TempSaveDirectory();
        var runSave = new JsonRunRepository(directory.PathFor("run.json"));
        CosmeticDefId drop = PlayToFirstDrop(runSave, run => BattleCompleter.CompleteActiveBattle(run, meta));
        Assert.Contains(drop, meta.GetSnapshot().Cosmetics.UnlockedIds);
        MetaSnapshot owned = meta.GetSnapshot();
        int saves = profile.SaveCount;

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(runs.Catalog, new BattleFactory(runs.Catalog), runSave, meta);

        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        Assert.Equal([drop], ShownCosmetics.In(resumed.Value.GetSnapshot()));
        Assert.Same(owned, meta.GetSnapshot());
        Assert.Equal(saves, profile.SaveCount);
    }

    private static IEnumerable<string> Sorted(IEnumerable<CosmeticDefId> cosmetics) =>
        cosmetics.Select(static cosmetic => cosmetic.Value).Order(StringComparer.Ordinal);

    /// <summary>
    /// Plays the run that wins every kind of fight, saving it to <paramref name="runSave"/>, until a fight's drop shows,
    /// and returns the drop.
    /// </summary>
    private CosmeticDefId PlayToFirstDrop(IRunRepository runSave, Func<RunSession, RunOperationResult> completeBattle)
    {
        RunSession session = DropRunFixture.CampaignVictory.Play(
            runs.Catalog, runSave, completeBattle, static snapshot => ShownCosmetics.In(snapshot).Count > 0);
        return Assert.Single(ShownCosmetics.In(session.GetSnapshot()));
    }

    /// <summary>Fails when the runs miss a kind of fight or a drop path, so the rule can't pass by never being checked.</summary>
    private void AssertEveryDropPathFired()
    {
        FightKind[] neverWon = [.. Enum.GetValues<FightKind>().Except(WonFights.Select(static fight => fight.Kind))];
        Assert.True(neverWon.Length == 0, $"The runs won no {string.Join(", ", neverWon)}: add a run that does, so every kind of fight is checked.");
        FightKind[] neverDropped = [.. DropPaths.Except(WonFights.Where(static fight => fight.Shown.Count > 0).Select(static fight => fight.Kind))];
        Assert.True(neverDropped.Length == 0, $"No won {string.Join(", ", neverDropped)} dropped a cosmetic: add a run where one does, so every drop path is checked.");
    }
}
