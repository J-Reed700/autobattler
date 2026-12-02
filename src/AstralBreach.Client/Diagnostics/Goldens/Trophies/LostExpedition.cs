using AstralBreach.Application.Services;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Trophies;

/// <summary>
/// Ends a golden run in defeat and records it in the player's history, as GameApp's run end does: the run takes the
/// next battle on its way, plays no card in it and lets its clash pulses run until the commander falls.
/// </summary>
internal static class LostExpedition
{
    // An idle commander falls within a few pulses; this many means the battle stopped ending.
    private const int MaxPulses = 60;
    private const int MaxNodes = 8;

    /// <summary>Loses the run's next battle and records the defeat as finished at <paramref name="finishedAt"/>.</summary>
    /// <exception cref="InvalidOperationException">The run met no battle, or its battle didn't end in defeat.</exception>
    public static void Record(RunSession run, MetaProgression meta, DateTimeOffset finishedAt)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(meta);
        BattleSession battle = EnterBattle(run, meta);
        for (int pulse = 0; battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress; pulse++)
        {
            if (pulse == MaxPulses)
            {
                throw new InvalidOperationException($"The idle battle lasted more than {MaxPulses} pulses.");
            }

            RoomBattle.RunPulse(battle);
        }

        BattleOutcome outcome = battle.GetSnapshot().Flow.Outcome;
        if (outcome != BattleOutcome.Defeat)
        {
            throw new InvalidOperationException($"The idle battle ended in {outcome}, not in defeat.");
        }

        RoomRequire.Succeeded(BattleCompleter.CompleteActiveBattle(run, meta), "completing the lost battle");
        meta.RecordFinishedRun(run, finishedAt);
    }

    // Walks on towards a skirmish, passing the rooms on the way, until a node opens a battle.
    private static BattleSession EnterBattle(RunSession run, MetaProgression meta)
    {
        for (int nodes = 0; nodes < MaxNodes; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.Skirmish);
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            if (run.ActiveBattle is { } battle)
            {
                return battle;
            }

            RoomPassage.Through(run, meta);
        }

        throw new InvalidOperationException($"The run met no battle in {MaxNodes} nodes.");
    }
}
