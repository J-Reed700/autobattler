using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// A run played up to the act transition that follows Act 1's boss, with its save as it stood there. Reaching the
/// transition costs a whole act of battles, so the tests of <see cref="ActTransitionResumeTests"/> each start from a
/// copy of this save instead of replaying the act.
/// </summary>
public sealed class ActTransitionSaveFixture : IDisposable
{
    private readonly RunSaveFile _save = new();

    public ActTransitionSaveFixture()
    {
        try
        {
            Content = new RealContentFixture();

            // The golden master's run from this start beats every act's boss; play it until it beats Act 1's.
            RunSession session = Content.StartRun(_save.Repository, seed: 0x5EED1001UL);
            var policy = new RunPolicy(rotationOffset: 6);
            for (RunSnapshot snapshot = session.GetSnapshot(); snapshot.Phase != RunPhase.ActTransition; snapshot = session.GetSnapshot())
            {
                Assert.NotEqual(RunPhase.Defeat, snapshot.Phase);
                policy.Act(session, snapshot);
            }

            Snapshot = session.GetSnapshot();
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    /// <summary>
    /// The content the run was played on. A snapshot only equals one of a run resumed on the same content, whose
    /// definitions are compared by reference, so the tests resume on this content too.
    /// </summary>
    public RealContentFixture Content { get; }

    /// <summary>The run as it stood when the act transition opened.</summary>
    public RunSnapshot Snapshot { get; }

    /// <summary>Copies the save, as it stood when the act transition opened, to <paramref name="destinationPath"/>.</summary>
    public void CopySaveTo(string destinationPath) => File.Copy(_save.FilePath, destinationPath);

    public void Dispose() => _save.Dispose();
}
