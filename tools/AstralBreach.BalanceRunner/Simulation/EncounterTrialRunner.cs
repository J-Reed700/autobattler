using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Fights one encounter with one commander's profile once per seed, with <paramref name="fight"/> or the bot's battle.</summary>
internal sealed class EncounterTrialRunner(IContentCatalog catalog, BattleFight? fight = null)
{
    private readonly BattleFight _fight = fight ?? BotBattleRunner.Run;

    /// <summary>The sums over the trials of <paramref name="conditions"/>, added in seed order.</summary>
    public EncounterTally Run(
        CommanderDefinition commander,
        ProgressionProfile profile,
        EncounterDefinition encounter,
        TrialConditions conditions)
    {
        // Each trial shrinks to its tally inside the parallel loop, so no battle's telemetry outlives its trial.
        var trials = ParallelTrials.Run(
            conditions.Trials,
            seed => EncounterTally.Of(
                _fight(
                    catalog,
                    profile.RequestFor(
                        TrialEncounters.AtTierFloor(encounter, conditions.Depth),
                        commander.UnitDefId,
                        conditions.Mode,
                        seed))));

        return EncounterTally.Sum(trials);
    }
}
