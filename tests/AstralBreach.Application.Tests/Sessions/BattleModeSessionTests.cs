using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

public sealed class BattleModeSessionTests(RealContentFixture content) : IClassFixture<RealContentFixture>
{
    [Fact]
    public void SettingTheSameModeInBattleDoesNotRestartTheBattleOrSave()
    {
        var repository = new CountingRunRepository();
        RunSession session = content.StartRun(repository, seed: 7);
        MapNodeId startBattleNode = session.GetSnapshot().Map.Route.ReachableNodeIds[0];
        Assert.True(session.SelectMapNode(startBattleNode).Succeeded);
        BattleSession initialBattle = Assert.IsType<BattleSession>(session.ActiveBattle);
        int savesBefore = repository.SaveCount;

        RunOperationResult noOp = session.SetMode(BattleModeKind.TacticalClash);

        Assert.True(noOp.Succeeded);
        Assert.Same(initialBattle, session.ActiveBattle);
        Assert.Equal(savesBefore, repository.SaveCount);

        RunOperationResult changed = session.SetMode(BattleModeKind.RealtimeBlitz);

        Assert.True(changed.Succeeded);
        Assert.NotNull(session.ActiveBattle);
        Assert.NotSame(initialBattle, session.ActiveBattle);
        Assert.Equal(savesBefore + 1, repository.SaveCount);
    }

    private sealed class CountingRunRepository : IRunRepository
    {
        private SavedRun? _saved;

        public int SaveCount { get; private set; }

        public void Save(SavedRun savedRun)
        {
            _saved = savedRun;
            SaveCount++;
        }

        public SaveLoadResult<SavedRun> Load() =>
            _saved is null ? SaveLoadResult.NotFound<SavedRun>() : SaveLoadResult.Loaded(_saved);

        public void DeleteSave() => _saved = null;
    }
}
