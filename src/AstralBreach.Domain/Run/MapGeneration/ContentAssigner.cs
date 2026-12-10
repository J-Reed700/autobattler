using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Fills the draft's battles and shrines, floor by floor: skirmishes, elites and shrine events are dealt from shuffled
/// bags, made in that order, and the boss is drawn from its pool. Rooms with neither keep nothing.
/// </summary>
internal sealed class ContentAssigner
{
    /// <summary>Opening floors that draw from the early skirmish pool when the act splits one out.</summary>
    internal const int EarlySkirmishLastFloor = FloorRoleConstraintRule.FirstEliteFloor - 1;

    private readonly ShuffledBag<EncounterDefId> _skirmishes;
    private readonly ShuffledBag<EncounterDefId>? _earlySkirmishes;
    private readonly ShuffledBag<EncounterDefId> _elites;
    private readonly ShuffledBag<AnomalyEventDefId> _events;
    private readonly ImmutableArray<EncounterDefId> _bosses;
    private readonly DeterministicRng _rng;

    private ContentAssigner(EncounterPools pools, IReadOnlyList<AnomalyEventDefinition> events, DeterministicRng rng)
    {
        _skirmishes = new ShuffledBag<EncounterDefId>(pools.Skirmishes, rng);
        _elites = new ShuffledBag<EncounterDefId>(pools.Elites, rng);
        _events = new ShuffledBag<AnomalyEventDefId>(events.Select(static anomaly => anomaly.Id), rng);
        _earlySkirmishes = pools.EarlySkirmishes.IsEmpty ? null : new ShuffledBag<EncounterDefId>(pools.EarlySkirmishes, rng);
        _bosses = pools.Bosses;
        _rng = rng;
    }

    public static void Assign(MapDraft draft, EncounterPools pools, IReadOnlyList<AnomalyEventDefinition> events, DeterministicRng rng)
    {
        var assigner = new ContentAssigner(pools, events, rng);
        foreach (MapDraftNode node in draft.Nodes)
        {
            assigner.Fill(node);
        }
    }

    /// <summary>A battle with no encounter to draw, or a shrine with no event, is left empty for the map rules to refuse.</summary>
    private void Fill(MapDraftNode node)
    {
        switch (node.AssignedType)
        {
            case MapNodeType.Skirmish:
                ShuffledBag<EncounterDefId> bag = _earlySkirmishes is not null && node.Floor <= EarlySkirmishLastFloor
                    ? _earlySkirmishes
                    : _skirmishes;
                node.AssignEncounter(PickAvoidingParents(node, bag));
                break;
            case MapNodeType.Elite:
                node.AssignEncounter(PickAvoidingParents(node, _elites));
                break;
            case MapNodeType.Boss:
                node.AssignEncounter(_bosses.IsEmpty ? null : _bosses[_rng.NextInt(_bosses.Length)]);
                break;
            case MapNodeType.AnomalyShrine:
                node.AssignEvent(_events.Count > 0 ? _events.Next() : null);
                break;
            case MapNodeType.ForgeCamp or MapNodeType.VoidMarket or MapNodeType.ArmoryRelay or MapNodeType.TreasureVault:
                break;
            default:
                throw new InvalidOperationException($"Map node {node.Id} has type {node.AssignedType}, which the generator does not fill.");
        }
    }

    /// <summary>
    /// A second draw replaces an encounter a parent already holds, so a path rarely meets the same encounter twice in a
    /// row; a bag of one has no other to give.
    /// </summary>
    private static EncounterDefId? PickAvoidingParents(MapDraftNode node, ShuffledBag<EncounterDefId> bag)
    {
        if (bag.Count == 0)
        {
            return null;
        }

        EncounterDefId first = bag.Next();
        return bag.Count <= 1 || !node.Parents.Any(parent => parent.EncounterId == first) ? first : bag.Next();
    }
}
