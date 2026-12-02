using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>Starting the runs the run tests play: in Tactical Clash, at breach depth 0.</summary>
internal static class TestRuns
{
    /// <summary>The cosmetics a player owns before their first trophy.</summary>
    public static IReadOnlySet<CosmeticDefId> NoCosmetics { get; } = FrozenSet<CosmeticDefId>.Empty;

    /// <summary>The stamp every test run's ID carries: no test plays two runs it must tell apart.</summary>
    public static Guid Stamp { get; } = new("5eed0000-0000-4000-8000-00000000c0de");

    public static RunAggregate Start(CommanderDefinition commander, ActMap map, ulong seed, IContentDefinitions content) =>
        RunAggregate.StartNew(commander, BattleModeKind.TacticalClash, seed, breachDepth: 0, map, content, Stamp);
}
