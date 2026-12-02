using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Battle;
using AstralBreach.TestSupport;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Characterization golden for every effect in content. Each effect runs alone in every
/// <see cref="EffectScenario"/>; then each owner's whole effect list runs through its own production call in
/// every play layout (see <see cref="OwnerPlayLines"/>). A golden line holds an address, the number of events
/// each run raised, and one hash over the full text of every run. Only <see cref="EffectSeam"/> and
/// <see cref="TriggerSeam"/> read the effect and trigger model, so the golden pins the behavior across a rewrite
/// of that model. Set <c>ASTRAL_EFFECT_TRACE_FILE</c> to a path to also write the full text of every run, and
/// <c>ASTRAL_EFFECT_TRACE_FILTER</c> to the start of a line's key, such as <c>card:card_solar_flare</c> or
/// <c>play:card:card_solar_flare</c>, to write only the runs behind the lines it starts; write it at two commits
/// and diff the files to see why a line changed.
/// </summary>
public sealed class EffectCharacterizationTests
{
    private const string TestProject = "AstralBreach.Application.Tests";
    private const string GoldenName = "effects";

    [Fact]
    public void EveryContentEffectBehavesAsRecorded()
    {
        // Event records format their doubles with the current culture.
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            using TraceFile traces = TraceFile.FromEnvironment();
            GoldenFile.AssertMatches(TestProject, GoldenName, Record(traces));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    private static List<string> Record(TraceFile traces)
    {
        IContentCatalog content = TestHelpers.LoadRealCatalog();
        var arena = new EffectArena(content);
        IReadOnlyList<EffectAddress> addresses = EffectSeam.AllEffects(content);
        List<string> lines = RecordEffects(content, arena, addresses, traces);
        ICombatTickService ticks = EffectSeam.NewTickService();
        var plays = new OwnerPlayLines(new OwnerPlays(arena, content, ticks), ticks, traces);
        lines.Add("# play:owner | events per run, then per drive | hash. Layouts: " + string.Join(" ", OwnerPlayLines.Layouts));
        lines.AddRange(addresses.Where(a => a.Index == 0).Select(plays.Line));
        return lines;
    }

    private static List<string> RecordEffects(IContentCatalog content, EffectArena arena, IReadOnlyList<EffectAddress> addresses, TraceFile traces)
    {
        IReadOnlyList<EffectScenario> scenarios = EffectScenarios.All();
        var lines = new List<string> { "# address | events per scenario | hash. Scenarios: " + string.Join(" ", scenarios.Select(s => s.Name)) };
        foreach (EffectAddress address in addresses)
        {
            var eventCounts = new List<int>(scenarios.Count);
            var hash = new Fnv1aHash();
            foreach (EffectScenario scenario in scenarios)
            {
                ArenaRoster roster = arena.Build(scenario.Layout);
                EffectInvocation invocation = scenario.Invoke(roster);
                EffectTrace trace = EffectRecorder.Record(roster.Battle, () => EffectSeam.Execute(content, address, invocation));
                eventCounts.Add(trace.EventCount);
                hash.Add(scenario.Name);
                hash.Add(trace.Text);
                traces.Write(address.ToString(), scenario.Name, trace.Text);
            }

            lines.Add(Invariant($"{address} | {string.Join(",", eventCounts)} | {hash.Value:x16}"));
        }

        return lines;
    }
}
