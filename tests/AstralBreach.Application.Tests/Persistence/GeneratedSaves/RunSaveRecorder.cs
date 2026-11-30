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
/// that covers something no earlier save did (see <see cref="SaveCoverage"/>). Saves are written by
/// <see cref="JsonRunRepository"/>, so they are exactly what this build writes.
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
        RunSession session = run.Start(catalog);
        var policy = new RunPolicy(run.RotationOffset);
        for (int step = 0; step <= MaxSteps; step++)
        {
            RunSnapshot snapshot = session.GetSnapshot();
            KeepIfNew(session);
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                return;
            }

            if (!(run.SeeksApexElites && TryEnterApexElite(session, snapshot)))
            {
                policy.Act(session, snapshot);
            }
        }

        throw new InvalidOperationException($"Run {run} did not end within {MaxSteps} steps.");
    }

    /// <summary>
    /// Only Overclocked (apex) elites grant a reward that allows both major spoils, and the policy's node choice
    /// rarely reaches one, so the recorder travels to any it can reach once the policy has nothing to equip.
    /// </summary>
    private static bool TryEnterApexElite(RunSession session, RunSnapshot snapshot)
    {
        if (snapshot.Phase != RunPhase.MapNavigation || snapshot.Inventory.ItemStash.Count > 0)
        {
            return false;
        }

        MapNodeSnapshot? apex = snapshot.Map.Route.ReachableNodeIds
            .Select(snapshot.Map.GetNode)
            .FirstOrDefault(static node => node.Threat.Modifier == SectorModifier.Overclocked);
        if (apex is null)
        {
            return false;
        }

        RunPolicy.Do(session.SelectMapNode(apex.Id), "travel to apex elite");
        return true;
    }

    private void KeepIfNew(RunSession session)
    {
        string candidate = scratch.PathFor(CandidateFileName);
        Save(session, candidate);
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

    /// <summary>
    /// Saves the session's run through the repository directly rather than through <see cref="RunSession.Save"/>,
    /// because the session deletes the save once a run ends and the ended phases need saves too.
    /// </summary>
    private static void Save(RunSession session, string path) => new JsonRunRepository(path).Save(session.ToSavedRun());
}
