using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>Drives a run with <see cref="RunPolicy"/> until it ends, recording one line per step.</summary>
internal static class RunAutopilot
{
    // A full three-act run takes under 200 steps. The cap stops a game or policy bug from looping forever;
    // a run that hits it ends with a "step cap reached" line, so the golden diff shows where it stalled.
    private const int MaxSteps = 1000;

    public static IReadOnlyList<string> Play(RunSession session, int rotationOffset) => Play(session, new RunPolicy(rotationOffset));

    public static IReadOnlyList<string> Play(RunSession session, RunPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(policy);
        var lines = new List<string>();

        for (int step = 0; ; step++)
        {
            RunSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                lines.Add(RunStepFormatter.Format(step, snapshot, "end"));
                return lines;
            }

            if (step == MaxSteps)
            {
                lines.Add(RunStepFormatter.Format(step, snapshot, "step cap reached"));
                return lines;
            }

            lines.Add(RunStepFormatter.Format(step, snapshot, policy.Act(session, snapshot)));
        }
    }
}
