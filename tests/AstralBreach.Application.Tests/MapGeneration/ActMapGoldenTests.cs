using System.Globalization;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>
/// Golden master for act maps: for every act of every <see cref="MapScenarios"/> scenario, the map the generator
/// returned, or the error it gave up with and the last map it rejected, written out in full with what the rules found
/// wrong in it; and each map it rejected before that. Regenerate with ASTRAL_UPDATE_GOLDEN=1 only when a change to the
/// maps is intended.
/// </summary>
public sealed class ActMapGoldenTests
{
    [Fact]
    public void EveryActMapGeneratesAsRecorded()
    {
        var lines = new List<string>();
        foreach (MapScenario scenario in MapScenarios.All())
        {
            for (int act = RunActs.First; act <= RunActs.Total; act++)
            {
                foreach (ulong seed in scenario.Seeds)
                {
                    lines.Add(string.Create(CultureInfo.InvariantCulture, $"=== {scenario.Name} act={act} seed={seed:X16}"));
                    lines.AddRange(Generation(scenario, act, seed));
                }
            }
        }

        GoldenFile.AssertMatches("AstralBreach.Application.Tests", "act-maps", lines);
    }

    private static List<string> Generation(MapScenario scenario, int act, ulong seed)
    {
        var recorder = new CandidateRecorder();
        var generator = new ActMapGenerator(new ActMapRuleValidator([recorder]));
        var lines = new List<string>();
        try
        {
            ActMap map = generator.Generate(act, seed, scenario.Encounters, scenario.Events);
            Assert.Same(map, recorder.Candidates[^1].Map);
        }
        catch (InvalidOperationException failure)
        {
            lines.Add($"gives up: {failure.Message}");
        }

        for (int i = 0; i < recorder.Candidates.Count - 1; i++)
        {
            lines.Add(DigestLine(i + 1, recorder.Candidates[i]));
        }

        lines.Add(string.Create(CultureInfo.InvariantCulture, $"candidate {recorder.Candidates.Count} {Verdict(recorder.Candidates[^1])}"));
        lines.AddRange(CandidateLines(recorder.Candidates[^1]));
        return lines;
    }

    /// <summary>
    /// A map the generator went on from is shown by a hash of its lines: a generation that gives up rejects
    /// <see cref="ActMapGenerator.MaxGenerationAttempts"/> maps, too many to write out.
    /// </summary>
    private static string DigestLine(int number, MapCandidate candidate)
    {
        var hash = new Fnv1aHash();
        foreach (string line in CandidateLines(candidate))
        {
            hash.Add(line);
        }

        return string.Create(CultureInfo.InvariantCulture,
            $"candidate {number} {Verdict(candidate)}, {candidate.Violations.Count} violations, lines hash {hash.Value:X16}");
    }

    private static string Verdict(MapCandidate candidate) => candidate.Violations.Count == 0 ? "returned" : "rejected";

    private static IEnumerable<string> CandidateLines(MapCandidate candidate)
    {
        foreach (ActMapRuleViolation violation in candidate.Violations)
        {
            yield return $"  ! [{violation.RuleName}] {violation.Message}";
        }

        foreach (string line in ActMapLines.Of(candidate.Map))
        {
            yield return line;
        }
    }
}
