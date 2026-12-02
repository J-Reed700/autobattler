using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Application.Tests.Playthrough;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// One run played from start to finish through every kind of room, for the tests of <see cref="FullRunTests"/> to
/// ask about. Finding the seed and playing the run costs many battles, and every test asks about the same run.
/// </summary>
public sealed class FullRunFixture : IDisposable
{
    private readonly RunSaveFile _save = new();

    public FullRunFixture()
    {
        try
        {
            var content = new RealContentFixture();
            Plan = new FullRunSeedSearch(content.Catalog, content.BattleFactory).Find();

            RunSession session = content.StartRun(_save.Repository, Plan.Seed);
            new RouteWalker(content.Catalog).WalkWholeRun(session, Plan.FirstActPath, Visits);
            FinalPhase = session.GetSnapshot().Phase;
            SaveStatus = _save.Repository.Load().Status;
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    internal FullRunPlan Plan { get; }

    internal RunVisits Visits { get; } = new();

    public RunPhase FinalPhase { get; }

    /// <summary>What the repository holds once the run has ended.</summary>
    public SaveLoadStatus SaveStatus { get; }

    public bool SaveFileExists => _save.Exists;

    public void Dispose() => _save.Dispose();
}
