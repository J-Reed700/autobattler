using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What a run was started with: its ID, seed, commander and breach depth, which never change, and the battle mode the
/// player can switch at any time.
/// </summary>
internal sealed record RunSetup(string RunId, ulong Seed, CommanderDefinition Commander, int BreachDepth, BattleModeKind Mode)
{
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is not a depth a run is played at.</exception>
    public static RunSetup Starting(CommanderDefinition commander, BattleModeKind mode, ulong seed, int breachDepth)
    {
        if (!BreachDepthModifiers.IsBreachDepth(breachDepth))
        {
            throw new ArgumentOutOfRangeException(
                nameof(breachDepth),
                breachDepth,
                $"A run is played at breach depth {BreachDepthModifiers.MinBreachDepth} to {BreachDepthModifiers.MaxBreachDepth}.");
        }

        return new RunSetup(RunIds.For(seed, commander.Id), seed, commander, breachDepth, mode);
    }

    public BreachDepthModifiers DepthModifiers => BreachDepthModifiers.ForDepth(BreachDepth);

    public CommanderFaction Faction => new(Commander.FactionTag);
}
