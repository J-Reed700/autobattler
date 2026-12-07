using System.Text.Json.Nodes;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// Plays runs step by step with the golden master's <see cref="RunPolicy"/> and keeps a save of every state
/// that covers something no earlier save did (see <see cref="SaveCoverage"/>). Saves are written by the session
/// through <see cref="JsonRunRepository"/>, so they are exactly what this build writes; an ended run has none.
/// </summary>
internal sealed class RunSaveRecorder(TempSaveDirectory scratch)
{
    // A full three-act run takes under 200 steps; the cap only stops a policy bug from looping forever.
    private const int MaxSteps = 1000;
    private const string CandidateFileName = "candidate.json";

    private readonly HashSet<string> _covered = new(StringComparer.Ordinal);
    private readonly List<GeneratedSave> _saves = [];

    public IReadOnlyList<GeneratedSave> Saves => _saves;

    public void Record(RecordedRun run, JsonContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(run);
        string candidate = scratch.PathFor(CandidateFileName);
        RunSession session = run.Start(catalog, new JsonRunRepository(candidate));
        var policy = new RunPolicy(run.RotationOffset);
        for (int step = 0; step <= MaxSteps; step++)
        {
            RunSnapshot snapshot = session.GetSnapshot();
            KeepIfNew(session, candidate);
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                return;
            }

            if (run.SeeksApexElites && snapshot.Map.GetNode(snapshot.Map.BossNodeId).CanAwaken)
            {
                session.AwakenActBoss();
                continue;
            }

            if (!run.SeeksApexElites || ApexEliteSeeker.TryEnter(session, snapshot) is null)
            {
                policy.Act(session, snapshot);
            }
        }

        throw new InvalidOperationException($"Run {run} did not end within {MaxSteps} steps.");
    }

    private void KeepIfNew(RunSession session, string candidate)
    {
        session.Save();
        if (!File.Exists(candidate))
        {
            return;
        }

        string json = File.ReadAllText(candidate);
        JsonObject root = JsonNode.Parse(json)!.AsObject();
        bool coversSomethingNew = false;
        foreach (string key in SaveCoverage.RunKeys(root))
        {
            coversSomethingNew |= _covered.Add(key);
        }

        if (coversSomethingNew)
        {
            string phase = root["run"]!["phase"]!.GetValue<string>();
            _saves.Add(new GeneratedSave($"run_{_saves.Count + 1:D2}_{phase}", SaveFileKind.Run, json));
        }
    }
}
