using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What a run was started with: its ID, seed, commander and breach depth, which never change, and the battle mode the
/// player can switch at any time.
/// </summary>
internal sealed record RunSetup(RunId RunId, ulong Seed, CommanderDefinition Commander, int BreachDepth, BattleModeKind Mode)
{
    /// <summary>A run setup named by <paramref name="runStamp"/>, the stamp that tells its ID from every other run's.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is not a depth a run is played at, or <paramref name="mode"/> is undefined.</exception>
    public static RunSetup Starting(CommanderDefinition commander, BattleModeKind mode, ulong seed, int breachDepth, Guid runStamp)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Undefined battle mode.");
        }

        if (!BreachDepthModifiers.IsBreachDepth(breachDepth))
        {
            throw new ArgumentOutOfRangeException(
                nameof(breachDepth), breachDepth, $"{breachDepth} is not a breach depth; {BreachDepthModifiers.PlayedRange}.");
        }

        return new RunSetup(RunIds.For(seed, commander.Id, runStamp), seed, commander, breachDepth, mode);
    }

    public BreachDepthModifiers DepthModifiers => BreachDepthModifiers.ForDepth(BreachDepth);

    public CommanderFaction Faction => new(Commander.FactionTag);
}
