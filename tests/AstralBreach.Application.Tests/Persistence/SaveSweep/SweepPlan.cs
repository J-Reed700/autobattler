using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// The swept runs, one list per player. Each commander in each mode is a player, who plays a run at every Breach
/// Depth, the policies taking turns. The runs the generated saves are recorded from, and one run lost in its first
/// fight, join the player with their commander and mode.
/// </summary>
internal static class SweepPlan
{
    private const ulong SeedBase = 0x5EED5000UL;
    private const ulong SeedStride = 7919UL;
    private const int RotationOffsets = 12;

    /// <summary>One golden run, to be played through <see cref="PushoverContent"/>, which wins it.</summary>
    public static IReadOnlyList<SweepRun> WonRun() =>
    [
        new(new RecordedRun(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, SeedBase, BreachDepth: 0, RotationOffset: 0, SeeksApexFights: false), SweepPolicy.Golden)
    ];

    public static IReadOnlyList<IReadOnlyList<SweepRun>> ByPlayer(IContentDefinitions content)
    {
        ArgumentNullException.ThrowIfNull(content);
        IEnumerable<SweepRun> extras = GeneratedSaveSet.Runs
            .Select(static run => new SweepRun(run, SweepPolicy.Golden))
            .Append(new SweepRun(
                new RecordedRun(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, SeedBase, BreachDepth: 0, RotationOffset: 0, SeeksApexFights: false),
                SweepPolicy.LoseFirstFight))
            .ToList();
        var players = new List<IReadOnlyList<SweepRun>>();
        foreach (CommanderDefId commander in content.Commanders.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal))
        {
            foreach (BattleModeKind mode in new[] { BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz })
            {
                IEnumerable<SweepRun> grid = Enumerable
                    .Range(BreachDepthModifiers.MinBreachDepth, BreachDepthModifiers.MaxBreachDepth - BreachDepthModifiers.MinBreachDepth + 1)
                    .Select(depth => GridRun(commander, mode, depth, players.Count));
                players.Add([.. grid, .. extras.Where(run => run.Start.Commander == commander && run.Start.Mode == mode)]);
            }
        }

        return players;
    }

    /// <summary>
    /// The golden and random policies take turns by depth, starting with the other one in the other mode, so each plays
    /// every commander at every depth. Two of each player's three golden runs seek apex fights.
    /// </summary>
    private static SweepRun GridRun(CommanderDefId commander, BattleModeKind mode, int depth, int player)
    {
        int index = (player * (BreachDepthModifiers.MaxBreachDepth + 1)) + depth;
        bool golden = (player + depth) % 2 == 0;
        bool seeksApexFights = golden && depth / 2 % 2 == 0;
        var start = new RecordedRun(
            commander, mode, SeedBase + ((ulong)index * SeedStride), depth, index % RotationOffsets, seeksApexFights);
        return new SweepRun(start, golden ? SweepPolicy.Golden : SweepPolicy.Random);
    }
}
