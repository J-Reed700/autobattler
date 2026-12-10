using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// Plays a run of <see cref="RestoreContent"/> through the run's own commands, on maps the generator makes, so every
/// state it reaches is one a player reaches. Battles are won at the HP the run has, a battle's first card and its item
/// are claimed so the run drafts cards and has gear to wear, and every other room is left as it allows.
/// </summary>
internal sealed class RunPlayer
{
    private RunPlayer(RunAggregate run) => Run = run;

    public RunAggregate Run { get; }

    /// <summary>The map the game generates for <paramref name="actNumber"/> of the run with <paramref name="seed"/>.</summary>
    public static ActMap MapFor(int actNumber, ulong seed) =>
        new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps()).Generate(
            actNumber, seed, RestoreContent.Encounters, RestoreContent.Events, ImmutableDictionary<UnitDefId, UnitDefinition>.Empty);

    /// <summary>Plays on from <paramref name="run"/>, a run started or restored elsewhere.</summary>
    public static RunPlayer Playing(RunAggregate run) => new(run);

    public static RunPlayer Start(ulong seed, UnitDefinition commanderUnit, int breachDepth) =>
        Start(seed, commanderUnit, breachDepth, RestoreContent.Cards);

    /// <summary>A run of <see cref="RestoreContent"/> with only <paramref name="cards"/> for its cards.</summary>
    public static RunPlayer Start(ulong seed, UnitDefinition commanderUnit, int breachDepth, IEnumerable<CardDefinition> cards)
    {
        ActMap map = MapFor(1, seed);
        return new(RunAggregate.StartNew(
            RestoreContent.Commander,
            BattleModeKind.TacticalClash,
            seed,
            breachDepth,
            map,
            RestoreContent.Holding(cards, map).WithUnit(commanderUnit),
            TestRuns.Stamp));
    }

    /// <summary>Plays from where the run is to <paramref name="target"/>, passing each node on the way, and selects it.</summary>
    public RunPlayer SelectVia(MapNode target)
    {
        List<MapNode> path = PathTo(Run.Map, Run.CurrentNodeId, target);
        foreach (MapNode node in path.Take(path.Count - 1))
        {
            Select(node);
            Pass();
        }

        Select(target);
        return this;
    }

    public RunPlayer WinBattle() => Do(Run.CompleteBattle(BattleOutcome.Victory, Run.CurrentHp, TestRuns.NoCosmetics));

    /// <summary>Applies a command of the run, which must succeed.</summary>
    public RunPlayer Do(RunOperationError result)
    {
        Assert.Equal(RunOperationError.None, result);
        return this;
    }

    /// <summary>Claims the act transition's first relic and moves on to the next act's map.</summary>
    public RunPlayer AdvanceAct(ulong seed)
    {
        Do(Run.ClaimActTransitionRelic(Run.PendingActTransition!.RelicChoices[0]));
        return Do(Run.AdvanceToNextAct(MapFor(Run.ActNumber + 1, seed)));
    }

    public RunMemento Memento() => Run.ToMemento();

    /// <summary>The first path, in node order, from where the run is to <paramref name="target"/>.</summary>
    private static List<MapNode> PathTo(ActMap map, MapNodeId? from, MapNode target)
    {
        var deadEnds = new HashSet<MapNodeId>();
        foreach (MapNode start in map.GetReachableNodes(from))
        {
            if (Search(map, start, target, deadEnds) is { } path)
            {
                return path;
            }
        }

        throw new InvalidOperationException($"No path leads to {target.Id}.");
    }

    private static List<MapNode>? Search(ActMap map, MapNode node, MapNode target, HashSet<MapNodeId> deadEnds)
    {
        if (node.Id == target.Id)
        {
            return [node];
        }

        if (node.Placement.Floor < target.Placement.Floor && !deadEnds.Contains(node.Id))
        {
            foreach (MapNodeId nextId in node.NextNodeIds)
            {
                if (Search(map, map.GetNode(nextId), target, deadEnds) is { } rest)
                {
                    return [node, .. rest];
                }
            }
        }

        deadEnds.Add(node.Id);
        return null;
    }

    private void Select(MapNode node) => Do(Run.SelectNode(node.Id));

    /// <summary>Finishes the room the run is in, back to the map.</summary>
    private void Pass()
    {
        switch (Run.Phase)
        {
            case RunPhase.InBattle:
                WinBattle();
                Do(Run.ClaimRewardCard(Run.PendingReward!.CardDraft.Choices[0]));
                if (Run.PendingReward.MajorSpoils.Item is not null)
                {
                    Do(Run.ClaimRewardItem());
                }

                Do(Run.FinishRewardAndReturnToMap());
                break;
            case RunPhase.ForgeCamp:
                Do(Run.UseForgeRest());
                break;
            case RunPhase.VoidMarket:
                Do(Run.LeaveShop());
                break;
            case RunPhase.AnomalyShrine:
                Do(Run.ResolveAnomalyChoice(0));
                break;
            case RunPhase.TreasureVault:
                Do(Run.ClaimVaultSalvageCache());
                break;
            default:
                Do(Run.LeaveArmoryRelay());
                break;
        }
    }
}
