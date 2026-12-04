using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The real content, loaded and validated once for a test class, the battle factory over it, and the ways a test starts
/// or resumes a run on it. Loading the content costs more than most tests that need it, and no test changes it, so the
/// tests of a class share one load.
/// </summary>
public sealed class RealContentFixture
{
    public RealContentFixture()
    {
        Catalog = ShippedContent.Catalog;
        BattleFactory = new BattleFactory(Catalog);
    }

    public IContentCatalog Catalog { get; }

    public BattleFactory BattleFactory { get; }

    /// <summary>Starts a Tactical Clash run that saves through <paramref name="repository"/>.</summary>
    public RunSession StartRun(IRunRepository repository, ulong seed, string commanderId = "vaelis", int breachDepth = 0) =>
        TestHelpers.StartRun(
            new NewRunRequest(new CommanderDefId(commanderId), BattleModeKind.TacticalClash, seed, breachDepth),
            Catalog,
            BattleFactory,
            repository);

    /// <summary>The run <paramref name="repository"/> holds, picked up where it was saved.</summary>
    public RunSession Resume(IRunRepository repository)
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(Catalog, BattleFactory, repository, TestHelpers.NewPlayer(Catalog));
        Assert.True(resumed.IsLoaded, $"Expected the saved run to resume, but the repository reported {resumed.Status}.");
        return resumed.Value;
    }
}
