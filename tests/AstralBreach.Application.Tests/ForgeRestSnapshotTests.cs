using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>The forge shows the rest's repair from the run snapshot, so a screen never works it out itself.</summary>
public sealed class ForgeRestSnapshotTests
{
    private const ulong Seed = 0x5EED1001UL;

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;
    private readonly InMemoryRunRepository _repository = new();

    [Theory]
    [InlineData(10)]
    [InlineData(1000)]
    public void TheSnapshotShowsTheRepairTheRestMakes(int missingHp)
    {
        StartRun();
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.ForgeCamp, (m, _) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.ForgeCamp,
                Room = m.Position.Room with { Stops = m.Position.Room.Stops with { Forge = new ForgeCampState([ForgeAscensionTributeKind.AstralBullion]) } },
            },
            Resources = m.Resources with { CurrentHp = Math.Max(1, m.Resources.MaxHp - missingHp) },
        });
        RunSession forge = Resume();
        RunCommanderSnapshot before = forge.GetSnapshot().Commander;

        Assert.Equal(ForgeRest.MaxHpPercent, before.ForgeRest.MaxHpPercent);
        Assert.Equal(ForgeRest.Heal(before.MaxHp), before.ForgeRest.Heal);
        Assert.Equal(Math.Min(before.MaxHp, before.CurrentHp + before.ForgeRest.Heal), before.ForgeRest.HpAfter);
        Assert.Equal(RunOperationError.None, forge.UseForgeRest().Error);
        Assert.Equal(before.ForgeRest.HpAfter, forge.GetSnapshot().Commander.CurrentHp);
    }

    private void StartRun() => TestHelpers.StartRun(
        new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepth: 0),
        _catalog,
        new BattleFactory(_catalog),
        _repository);

    private RunSession Resume()
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _repository, TestHelpers.NewPlayer(_catalog));
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        return resumed.Value;
    }
}
