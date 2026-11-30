using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Deterministic Slay-the-Spire-inspired 6-path random-walk Act Star-Chart generator producing a
/// rule-validated, crossing-free 12-floor x 6-lane DAG with organic jitter, mid-Act Reliquary Vaults,
/// Armory Relays, Overclocked Apex Elites, and FTL-style Sector Modifiers.
/// </summary>
public sealed class ActMapGenerator : IActMapGenerator
{
    public const int DefaultTotalFloors = 12;
    public const int DefaultLanesPerFloor = 6;
    public const int MidActVaultFloor = 6;
    public const int PreBossForgeFloor = 10;
    public const int BossFloor = 11;
    public const int LateActFloor = 7; // Combats lean toward Elites from here, and these late Elites are Overclocked first, for tense path choices.
    public const int RandomWalkPathCount = 6;
    public const int MaxGenerationAttempts = 96;

    private static readonly SectorModifier[] StandardHazards =
    [
        SectorModifier.IonStorm,
        SectorModifier.ReinforcedPerimeter,
        SectorModifier.FluxSurge,
        SectorModifier.BountySignal,
        SectorModifier.GravityWell
    ];

    private readonly ActMapRuleValidator _validator;

    /// <summary>Generates maps that pass <paramref name="validator"/>; the game's maps pass <see cref="ActMapRuleValidator.ForPlayableMaps"/>.</summary>
    public ActMapGenerator(ActMapRuleValidator validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _validator = validator;
    }

    private sealed class MutableNode
    {
        public MutableNode(MapNodeId id, int floor, int lane, float jitterX, float jitterY)
        {
            Id = id;
            Floor = floor;
            Lane = lane;
            JitterX = jitterX;
            JitterY = jitterY;
        }

        public MapNodeId Id { get; }
        public int Floor { get; }
        public int Lane { get; }
        public float JitterX { get; }
        public float JitterY { get; }
        public MapNodeType NodeType { get; set; }
        public SectorModifier Modifier { get; set; }
        public bool IsAssigned { get; set; }
        public int MinCombats { get; set; }
        public int MaxMarkets { get; set; }
        public int MaxShrines { get; set; }
        public EncounterDefId? EncounterId { get; set; }
        public AnomalyEventDefId? EventId { get; set; }
        public List<MutableNode> Parents { get; } = [];
        public List<MutableNode> Children { get; } = [];
    }

    private struct DensityCounts
    {
        public int Markets;
        public int Forges;
        public int Elites;
        public int Shrines;
        public int Armories;
    }

    private readonly record struct WeightedCandidate(MapNodeType NodeType, double Weight);

    public ActMap Generate(
        int actNumber,
        ulong seed,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actNumber);
        ArgumentNullException.ThrowIfNull(encounters);
        ArgumentNullException.ThrowIfNull(events);

        IReadOnlyList<ActMapRuleViolation>? lastViolations = null;

        for (int attempt = 0; attempt < MaxGenerationAttempts; attempt++)
        {
            ulong attemptSeed = seed
                ^ ((ulong)actNumber * 0x9E3779B97F4A7C15UL)
                ^ ((ulong)attempt * 0xBF58476D1CE4E5B9UL);
            var rng = new DeterministicRng(attemptSeed);

            ActMap candidate = GenerateCandidate(actNumber, encounters, events, rng);
            ActMapValidationResult result = _validator.Validate(candidate);
            if (result.IsValid)
            {
                return candidate;
            }

            lastViolations = result.Violations;
        }

        string violationSummary = lastViolations is null || lastViolations.Count == 0
            ? "No violation details recorded."
            : string.Join("; ", lastViolations.Select(static v => $"[{v.RuleName}] {v.Message}"));

        throw new InvalidOperationException(
            $"Failed to generate a valid Act {actNumber} map for seed {seed} after {MaxGenerationAttempts} attempts: {violationSummary}");
    }

    private static ActMap GenerateCandidate(
        int actNumber,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events,
        DeterministicRng rng)
    {
        MutableNode[][] floors = CarveRandomWalkGraph(rng);

        AssignNodeTypes(floors, rng);
        AssignSectorModifiers(actNumber, floors, rng);
        AssignEncountersAndEvents(actNumber, floors, encounters, events, rng);
        VerifyConnectivity(floors);

        var immutableNodes = new List<MapNode>(DefaultTotalFloors * DefaultLanesPerFloor);
        for (int f = 0; f < DefaultTotalFloors; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                MutableNode node = floors[f][i];
                node.Children.Sort(static (a, b) => a.Lane.CompareTo(b.Lane));
                var nextIds = new MapNodeId[node.Children.Count];
                for (int c = 0; c < node.Children.Count; c++)
                {
                    nextIds[c] = node.Children[c].Id;
                }

                immutableNodes.Add(new MapNode(
                    node.Id,
                    node.Floor,
                    node.Lane,
                    node.NodeType,
                    node.EncounterId,
                    node.EventId,
                    nextIds,
                    node.Modifier,
                    node.JitterX,
                    node.JitterY));
            }
        }

        MapNodeId bossNodeId = floors[BossFloor][0].Id;
        return new ActMap(actNumber, DefaultTotalFloors, DefaultLanesPerFloor, immutableNodes, bossNodeId);
    }

    /// <summary>
    /// Slay-the-Spire-style 6-path random-walk carver across Floors 0..10 and Lanes 0..5.
    /// Guarantees crossing-free edges, 3-4 distinct starting points, anti-convergence on Floor 0->1,
    /// organic branching/merging silhouettes, and full convergence into the Floor 11 Boss.
    /// </summary>
    private static MutableNode[][] CarveRandomWalkGraph(DeterministicRng rng)
    {
        var active = new bool[DefaultTotalFloors, DefaultLanesPerFloor];
        var floorEdges = new List<(int From, int To)>[PreBossForgeFloor];
        for (int f = 0; f < PreBossForgeFloor; f++)
        {
            floorEdges[f] = [];
        }

        // Choose 3-4 distinct starting lanes distributed across the 6 lanes.
        int distinctStarts = rng.NextInt(2) == 0 ? 3 : 4;
        var startLanePool = new int[DefaultLanesPerFloor];
        for (int l = 0; l < DefaultLanesPerFloor; l++)
        {
            startLanePool[l] = l;
        }

        rng.Shuffle(startLanePool);

        var walkStarts = new int[RandomWalkPathCount];
        for (int w = 0; w < distinctStarts; w++)
        {
            walkStarts[w] = startLanePool[w];
        }

        for (int w = distinctStarts; w < RandomWalkPathCount; w++)
        {
            walkStarts[w] = walkStarts[rng.NextInt(distinctStarts)];
        }

        // Track Floor 1 targets already claimed so Floor 0->1 doesn't collapse into a single bottleneck.
        var floor1TargetsClaimed = new HashSet<int>();

        for (int w = 0; w < RandomWalkPathCount; w++)
        {
            int lane = walkStarts[w];
            active[0, lane] = true;

            for (int f = 0; f < PreBossForgeFloor; f++)
            {
                List<int> candidates = CollectNonCrossingTargets(lane, floorEdges[f]);

                // On Floor 0 -> 1, prefer unclaimed Floor 1 lanes for early branch spread.
                if (f == 0 && floor1TargetsClaimed.Count < distinctStarts)
                {
                    var unclaimed = new List<int>(candidates.Count);
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        if (!floor1TargetsClaimed.Contains(candidates[i]))
                        {
                            unclaimed.Add(candidates[i]);
                        }
                    }

                    if (unclaimed.Count > 0)
                    {
                        candidates = unclaimed;
                    }
                }

                // Slightly prefer gentle diagonal drift so paths weave organically instead of rigid straight rails.
                int nextLane = ChooseWeightedStep(lane, candidates, rng);
                if (f == 0)
                {
                    floor1TargetsClaimed.Add(nextLane);
                }

                if (!floorEdges[f].Contains((lane, nextLane)))
                {
                    floorEdges[f].Add((lane, nextLane));
                }

                active[f + 1, nextLane] = true;
                lane = nextLane;
            }
        }

        // Materialize active nodes with deterministic organic jitter.
        var grid = new MutableNode?[DefaultTotalFloors, DefaultLanesPerFloor];
        var floors = new MutableNode[DefaultTotalFloors][];
        int nextId = 1;

        for (int f = 0; f <= PreBossForgeFloor; f++)
        {
            var list = new List<MutableNode>(DefaultLanesPerFloor);
            for (int l = 0; l < DefaultLanesPerFloor; l++)
            {
                if (!active[f, l])
                {
                    continue;
                }

                float jx = (float)((rng.NextDouble() * 2.0 - 1.0) * MapNodeJitter.MaxX);
                float jy = (float)((rng.NextDouble() * 2.0 - 1.0) * MapNodeJitter.MaxY);
                var node = new MutableNode(new MapNodeId(nextId++), f, l, jx, jy);
                grid[f, l] = node;
                list.Add(node);
            }

            floors[f] = [.. list];
        }

        // Boss node sits centered at Floor 11, Lane 2 with zero jitter.
        var bossNode = new MutableNode(new MapNodeId(nextId++), BossFloor, lane: 2, jitterX: 0.0f, jitterY: 0.0f);
        grid[BossFloor, 2] = bossNode;
        floors[BossFloor] = [bossNode];

        // Wire carved edges.
        for (int f = 0; f < PreBossForgeFloor; f++)
        {
            for (int i = 0; i < floorEdges[f].Count; i++)
            {
                (int from, int to) = floorEdges[f][i];
                MutableNode? parent = grid[f, from];
                MutableNode? child = grid[f + 1, to];
                if (parent is not null && child is not null)
                {
                    AddEdge(parent, child);
                }
            }
        }

        // Connect all Floor 10 ForgeCamps to the Boss.
        for (int i = 0; i < floors[PreBossForgeFloor].Length; i++)
        {
            AddEdge(floors[PreBossForgeFloor][i], bossNode);
        }

        return floors;
    }

    private static List<int> CollectNonCrossingTargets(int fromLane, List<(int From, int To)> existingEdges)
    {
        var candidates = new List<int>(3);
        int minCand = Math.Max(0, fromLane - 1);
        int maxCand = Math.Min(DefaultLanesPerFloor - 1, fromLane + 1);

        for (int cand = minCand; cand <= maxCand; cand++)
        {
            if (!CrossesAny(fromLane, cand, existingEdges))
            {
                candidates.Add(cand);
            }
        }

        if (candidates.Count == 0)
        {
            // Fallback: find any non-crossing lane across 0..5.
            for (int cand = 0; cand < DefaultLanesPerFloor; cand++)
            {
                if (!CrossesAny(fromLane, cand, existingEdges))
                {
                    candidates.Add(cand);
                }
            }
        }

        if (candidates.Count == 0)
        {
            candidates.Add(fromLane);
        }

        return candidates;
    }

    private static bool CrossesAny(int fromLane, int toLane, List<(int From, int To)> existingEdges)
    {
        for (int i = 0; i < existingEdges.Count; i++)
        {
            (int eFrom, int eTo) = existingEdges[i];
            if ((eFrom < fromLane && eTo > toLane) || (eFrom > fromLane && eTo < toLane))
            {
                return true;
            }
        }

        return false;
    }

    private static int ChooseWeightedStep(int currentLane, List<int> candidates, DeterministicRng rng)
    {
        if (candidates.Count == 1)
        {
            return candidates[0];
        }

        double total = 0.0;
        var weights = new double[candidates.Count];
        for (int i = 0; i < candidates.Count; i++)
        {
            weights[i] = candidates[i] == currentLane ? 1.0 : 1.25;
            total += weights[i];
        }

        double roll = rng.NextDouble() * total;
        for (int i = 0; i < candidates.Count; i++)
        {
            if (roll < weights[i])
            {
                return candidates[i];
            }

            roll -= weights[i];
        }

        return candidates[^1];
    }

    private static void AddEdge(MutableNode parent, MutableNode child)
    {
        if (!parent.Children.Contains(child))
        {
            parent.Children.Add(child);
        }

        if (!child.Parents.Contains(parent))
        {
            child.Parents.Add(parent);
        }
    }

    private static void AssignNodeTypes(MutableNode[][] floors, DeterministicRng rng)
    {
        var counts = new DensityCounts();

        // Floor 0: all Skirmish.
        for (int i = 0; i < floors[0].Length; i++)
        {
            MutableNode node = floors[0][i];
            node.NodeType = MapNodeType.Skirmish;
            node.IsAssigned = true;
            node.MinCombats = 1;
            node.MaxMarkets = 0;
            node.MaxShrines = 0;
        }

        // Floor 1: Skirmish (72%) or AnomalyShrine (28%, respecting budget and sibling diversity).
        int[] floor1Order = CreateShuffledIndices(floors[1].Length, rng);
        for (int k = 0; k < floor1Order.Length; k++)
        {
            MutableNode node = floors[1][floor1Order[k]];
            bool allowShrine = counts.Shrines < ActDensityBudgetRule.MaxAnomalyShrines
                && !ViolatesSiblingDiversity(node, MapNodeType.AnomalyShrine);

            MapNodeType chosen = allowShrine && rng.NextDouble() < 0.28
                ? MapNodeType.AnomalyShrine
                : MapNodeType.Skirmish;

            ApplyAssignment(node, chosen, ref counts);
        }

        // Floors 2..9: constraint-guided assignment with Floor 6 hardcoded to TreasureVault.
        for (int f = 2; f <= PreBossForgeFloor - 1; f++)
        {
            if (f == MidActVaultFloor)
            {
                for (int i = 0; i < floors[f].Length; i++)
                {
                    MutableNode vault = floors[f][i];
                    vault.NodeType = MapNodeType.TreasureVault;
                    vault.IsAssigned = true;
                    UpdateNodePacingFromParents(vault);
                }

                continue;
            }

            MutableNode[] floorNodes = floors[f];
            int[] order = CreateShuffledIndices(floorNodes.Length, rng);
            for (int k = 0; k < order.Length; k++)
            {
                MutableNode node = floorNodes[order[k]];
                MapNodeType chosen = RollConstrainedNodeType(node, counts, rng);
                ApplyAssignment(node, chosen, ref counts);
            }
        }

        // Floor 10: all Pre-Boss ForgeCamp.
        for (int i = 0; i < floors[PreBossForgeFloor].Length; i++)
        {
            MutableNode node = floors[PreBossForgeFloor][i];
            node.NodeType = MapNodeType.ForgeCamp;
            node.IsAssigned = true;
            UpdateNodePacingFromParents(node);
        }

        // Floor 11: single Boss.
        MutableNode boss = floors[BossFloor][0];
        boss.NodeType = MapNodeType.Boss;
        boss.IsAssigned = true;
        UpdateNodePacingFromParents(boss);

        // Deterministic repair pass if any minimum Act density budget is not yet met.
        RepairMinimumBudgets(floors, ref counts, rng);
    }

    private static MapNodeType RollConstrainedNodeType(
        MutableNode node,
        DensityCounts counts,
        DeterministicRng rng)
    {
        int floor = node.Floor;
        int minParentCombats = GetMinParentCombats(node);
        int maxParentMarkets = GetMaxParentMarkets(node);
        int maxParentShrines = GetMaxParentShrines(node);

        // Ensure every path reaches >= 4 combats by Floor 9.
        int remainingCombatFloorsAfterThis = floor switch
        {
            7 => 2,
            8 => 1,
            9 => 0,
            _ => 3
        };
        bool mustBeCombat = (minParentCombats + remainingCombatFloorsAfterThis) < PathPacingConstraintRule.MinCombatsPerPath;

        var candidates = new List<WeightedCandidate>(6)
        {
            new(MapNodeType.Skirmish, floor >= LateActFloor ? 34.0 : 40.0)
        };

        if (floor >= 3
            && counts.Elites < ActDensityBudgetRule.MaxElites
            && !HasParentOfType(node, MapNodeType.Elite)
            && !ViolatesSiblingDiversity(node, MapNodeType.Elite))
        {
            double eliteWeight = floor >= LateActFloor ? 24.0 : 18.0;
            candidates.Add(new WeightedCandidate(MapNodeType.Elite, eliteWeight));
        }

        if (!mustBeCombat)
        {
            if (counts.Shrines < ActDensityBudgetRule.MaxAnomalyShrines
                && maxParentShrines < PathPacingConstraintRule.MaxAnomalyShrinesPerPath
                && !HasParentOfType(node, MapNodeType.AnomalyShrine)
                && !ViolatesSiblingDiversity(node, MapNodeType.AnomalyShrine))
            {
                candidates.Add(new WeightedCandidate(MapNodeType.AnomalyShrine, 18.0));
            }

            if (counts.Markets < ActDensityBudgetRule.MaxVoidMarkets
                && maxParentMarkets < PathPacingConstraintRule.MaxVoidMarketsPerPath
                && !HasParentOfType(node, MapNodeType.VoidMarket)
                && !ViolatesSiblingDiversity(node, MapNodeType.VoidMarket))
            {
                candidates.Add(new WeightedCandidate(MapNodeType.VoidMarket, 11.0));
            }

            if (floor != PreBossForgeFloor - 1
                && counts.Forges < ActDensityBudgetRule.MaxForgeCamps
                && !HasParentOfType(node, MapNodeType.ForgeCamp)
                && !ViolatesSiblingDiversity(node, MapNodeType.ForgeCamp))
            {
                candidates.Add(new WeightedCandidate(MapNodeType.ForgeCamp, 11.0));
            }

            if (counts.Armories < ActDensityBudgetRule.MaxArmoryRelays
                && !HasParentOfType(node, MapNodeType.ArmoryRelay)
                && !ViolatesSiblingDiversity(node, MapNodeType.ArmoryRelay))
            {
                candidates.Add(new WeightedCandidate(MapNodeType.ArmoryRelay, 12.0));
            }
        }

        double totalWeight = 0.0;
        for (int i = 0; i < candidates.Count; i++)
        {
            totalWeight += candidates[i].Weight;
        }

        double roll = rng.NextDouble() * totalWeight;
        for (int i = 0; i < candidates.Count; i++)
        {
            if (roll < candidates[i].Weight)
            {
                return candidates[i].NodeType;
            }

            roll -= candidates[i].Weight;
        }

        return candidates[^1].NodeType;
    }

    private static void RepairMinimumBudgets(
        MutableNode[][] floors,
        ref DensityCounts counts,
        DeterministicRng rng)
    {
        while (counts.Elites < ActDensityBudgetRule.MinElites)
        {
            if (!TryPromoteSkirmishNode(floors, MapNodeType.Elite, minFloor: 3, maxFloor: 9, rng))
            {
                break;
            }

            counts.Elites++;
        }

        while (counts.Forges < ActDensityBudgetRule.MinForgeCamps)
        {
            if (!TryPromoteSkirmishNode(floors, MapNodeType.ForgeCamp, minFloor: 2, maxFloor: 8, rng))
            {
                break;
            }

            counts.Forges++;
        }

        while (counts.Markets < ActDensityBudgetRule.MinVoidMarkets)
        {
            if (!TryPromoteSkirmishNode(floors, MapNodeType.VoidMarket, minFloor: 2, maxFloor: 9, rng))
            {
                break;
            }

            counts.Markets++;
        }

        while (counts.Armories < ActDensityBudgetRule.MinArmoryRelays)
        {
            if (!TryPromoteSkirmishNode(floors, MapNodeType.ArmoryRelay, minFloor: 2, maxFloor: 9, rng))
            {
                break;
            }

            counts.Armories++;
        }

        while (counts.Shrines < ActDensityBudgetRule.MinAnomalyShrines)
        {
            if (!TryPromoteSkirmishNode(floors, MapNodeType.AnomalyShrine, minFloor: 2, maxFloor: 9, rng)
                && !TryPromoteSkirmishNode(floors, MapNodeType.AnomalyShrine, minFloor: 1, maxFloor: 1, rng))
            {
                break;
            }

            counts.Shrines++;
        }
    }

    private static bool TryPromoteSkirmishNode(
        MutableNode[][] floors,
        MapNodeType targetType,
        int minFloor,
        int maxFloor,
        DeterministicRng rng)
    {
        var candidates = new List<MutableNode>(24);
        for (int f = minFloor; f <= maxFloor; f++)
        {
            if (f == MidActVaultFloor)
            {
                continue;
            }

            for (int i = 0; i < floors[f].Length; i++)
            {
                MutableNode node = floors[f][i];
                if (node.NodeType != MapNodeType.Skirmish)
                {
                    continue;
                }

                if (f == 2 && targetType == MapNodeType.Elite)
                {
                    continue;
                }

                if (f == PreBossForgeFloor - 1 && targetType == MapNodeType.ForgeCamp)
                {
                    continue;
                }

                if (HasParentOfType(node, targetType)
                    || HasChildOfType(node, targetType)
                    || ViolatesSiblingDiversity(node, targetType))
                {
                    continue;
                }

                candidates.Add(node);
            }
        }

        if (candidates.Count == 0)
        {
            return false;
        }

        rng.Shuffle(candidates);

        for (int i = 0; i < candidates.Count; i++)
        {
            MutableNode candidate = candidates[i];
            candidate.NodeType = targetType;

            if (RecomputeAndCheckPathPacing(floors))
            {
                return true;
            }

            candidate.NodeType = MapNodeType.Skirmish;
        }

        RecomputeAndCheckPathPacing(floors);
        return false;
    }

    private static bool RecomputeAndCheckPathPacing(MutableNode[][] floors)
    {
        for (int i = 0; i < floors[0].Length; i++)
        {
            MutableNode f0 = floors[0][i];
            f0.MinCombats = ActMapNodeClassification.IsCombatEncounter(f0.NodeType) ? 1 : 0;
            f0.MaxMarkets = f0.NodeType == MapNodeType.VoidMarket ? 1 : 0;
            f0.MaxShrines = f0.NodeType == MapNodeType.AnomalyShrine ? 1 : 0;
        }

        for (int f = 1; f < DefaultTotalFloors; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                UpdateNodePacingFromParents(floors[f][i]);
            }
        }

        MutableNode boss = floors[BossFloor][0];
        return boss.MinCombats >= PathPacingConstraintRule.MinCombatsPerPath
            && boss.MaxMarkets <= PathPacingConstraintRule.MaxVoidMarketsPerPath
            && boss.MaxShrines <= PathPacingConstraintRule.MaxAnomalyShrinesPerPath;
    }

    private static void AssignSectorModifiers(int actNumber, MutableNode[][] floors, DeterministicRng rng)
    {
        // 1. Tag 1 Overclocked Apex Elite (2 in Act 3+) preferring late-act high-impact elites.
        var elites = new List<MutableNode>(8);
        for (int f = 3; f <= PreBossForgeFloor - 1; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                if (floors[f][i].NodeType == MapNodeType.Elite)
                {
                    elites.Add(floors[f][i]);
                }
            }
        }

        if (elites.Count > 0)
        {
            int targetApexCount = actNumber >= 3 && elites.Count >= 3 ? 2 : 1;
            var lateElites = elites.Where(static e => e.Floor >= LateActFloor).ToList();
            var earlyElites = elites.Where(static e => e.Floor < LateActFloor).ToList();
            rng.Shuffle(lateElites);
            rng.Shuffle(earlyElites);

            var prioritized = new List<MutableNode>(elites.Count);
            prioritized.AddRange(lateElites);
            prioritized.AddRange(earlyElites);

            for (int i = 0; i < Math.Min(targetApexCount, prioritized.Count); i++)
            {
                prioritized[i].Modifier = SectorModifier.Overclocked;
            }
        }

        // 2. Tag FTL-style Sector Hazards on Floors 2..9 combat nodes (escalating frequency per Act).
        double hazardChance = actNumber switch
        {
            1 => 0.34,
            2 => 0.46,
            _ => 0.56
        };

        for (int f = 2; f <= PreBossForgeFloor - 1; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                MutableNode node = floors[f][i];
                if (node.NodeType is not (MapNodeType.Skirmish or MapNodeType.Elite))
                {
                    continue;
                }

                if (node.Modifier != SectorModifier.None)
                {
                    continue;
                }

                if (rng.NextDouble() < hazardChance)
                {
                    node.Modifier = StandardHazards[rng.NextInt(StandardHazards.Length)];
                }
            }
        }
    }

    private static void ApplyAssignment(MutableNode node, MapNodeType nodeType, ref DensityCounts counts)
    {
        node.NodeType = nodeType;
        node.IsAssigned = true;

        switch (nodeType)
        {
            case MapNodeType.VoidMarket:
                counts.Markets++;
                break;
            case MapNodeType.ForgeCamp:
                counts.Forges++;
                break;
            case MapNodeType.Elite:
                counts.Elites++;
                break;
            case MapNodeType.AnomalyShrine:
                counts.Shrines++;
                break;
            case MapNodeType.ArmoryRelay:
                counts.Armories++;
                break;
        }

        UpdateNodePacingFromParents(node);
    }

    private static void UpdateNodePacingFromParents(MutableNode node)
    {
        int minParentCombats = GetMinParentCombats(node);
        int maxParentMarkets = GetMaxParentMarkets(node);
        int maxParentShrines = GetMaxParentShrines(node);

        node.MinCombats = minParentCombats + (ActMapNodeClassification.IsCombatEncounter(node.NodeType) ? 1 : 0);
        node.MaxMarkets = maxParentMarkets + (node.NodeType == MapNodeType.VoidMarket ? 1 : 0);
        node.MaxShrines = maxParentShrines + (node.NodeType == MapNodeType.AnomalyShrine ? 1 : 0);
    }

    private static int GetMinParentCombats(MutableNode node)
    {
        if (node.Parents.Count == 0)
        {
            return 0;
        }

        int min = int.MaxValue;
        for (int i = 0; i < node.Parents.Count; i++)
        {
            if (node.Parents[i].MinCombats < min)
            {
                min = node.Parents[i].MinCombats;
            }
        }

        return min;
    }

    private static int GetMaxParentMarkets(MutableNode node)
    {
        int max = 0;
        for (int i = 0; i < node.Parents.Count; i++)
        {
            if (node.Parents[i].MaxMarkets > max)
            {
                max = node.Parents[i].MaxMarkets;
            }
        }

        return max;
    }

    private static int GetMaxParentShrines(MutableNode node)
    {
        int max = 0;
        for (int i = 0; i < node.Parents.Count; i++)
        {
            if (node.Parents[i].MaxShrines > max)
            {
                max = node.Parents[i].MaxShrines;
            }
        }

        return max;
    }

    private static bool HasParentOfType(MutableNode node, MapNodeType type)
    {
        for (int i = 0; i < node.Parents.Count; i++)
        {
            if (node.Parents[i].IsAssigned && node.Parents[i].NodeType == type)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasChildOfType(MutableNode node, MapNodeType type)
    {
        for (int i = 0; i < node.Children.Count; i++)
        {
            if (node.Children[i].IsAssigned && node.Children[i].NodeType == type)
            {
                return true;
            }
        }

        return false;
    }

    private static bool ViolatesSiblingDiversity(MutableNode candidate, MapNodeType proposedType)
    {
        if (!ActMapNodeClassification.IsSpecial(proposedType))
        {
            return false;
        }

        for (int p = 0; p < candidate.Parents.Count; p++)
        {
            MutableNode parent = candidate.Parents[p];
            if (parent.Children.Count < 2 || parent.Floor >= PreBossForgeFloor - 1)
            {
                continue;
            }

            bool allOtherChildrenAssignedAsSame = true;
            for (int c = 0; c < parent.Children.Count; c++)
            {
                MutableNode sibling = parent.Children[c];
                if (ReferenceEquals(sibling, candidate))
                {
                    continue;
                }

                if (!sibling.IsAssigned || sibling.NodeType != proposedType)
                {
                    allOtherChildrenAssignedAsSame = false;
                    break;
                }
            }

            if (allOtherChildrenAssignedAsSame)
            {
                return true;
            }
        }

        return false;
    }

    private static int[] CreateShuffledIndices(int length, DeterministicRng rng)
    {
        int[] indices = new int[length];
        for (int i = 0; i < length; i++)
        {
            indices[i] = i;
        }

        rng.Shuffle(indices);
        return indices;
    }

    private static void AssignEncountersAndEvents(
        int actNumber,
        MutableNode[][] floors,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events,
        DeterministicRng rng)
    {
        List<EncounterDefinition> actScoped = FilterByActWithFallback(encounters, actNumber);

        List<EncounterDefId> skirmishPool = CollectEncounterPool(actScoped, EncounterTier.Skirmish);
        List<EncounterDefId> elitePool = CollectEncounterPool(actScoped, EncounterTier.Elite);
        List<EncounterDefId> bossPool = CollectEncounterPool(actScoped, EncounterTier.Boss);

        if (skirmishPool.Count == 0 && actScoped.Count > 0)
        {
            skirmishPool.Add(actScoped[0].Id);
        }

        if (elitePool.Count == 0)
        {
            elitePool.AddRange(skirmishPool);
        }

        if (bossPool.Count == 0 && actScoped.Count > 0)
        {
            bossPool.Add(actScoped[^1].Id);
        }

        var eventPool = new List<AnomalyEventDefId>(events.Count);
        for (int i = 0; i < events.Count; i++)
        {
            eventPool.Add(events[i].Id);
        }

        var skirmishBag = new ShuffledBag<EncounterDefId>(skirmishPool, rng);
        var eliteBag = new ShuffledBag<EncounterDefId>(elitePool, rng);
        var eventBag = new ShuffledBag<AnomalyEventDefId>(eventPool, rng);

        for (int f = 0; f < DefaultTotalFloors; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                MutableNode node = floors[f][i];
                switch (node.NodeType)
                {
                    case MapNodeType.Skirmish:
                        node.EncounterId = PickAvoidingParentEncounter(node, skirmishBag);
                        break;

                    case MapNodeType.Elite:
                        node.EncounterId = PickAvoidingParentEncounter(node, eliteBag);
                        break;

                    case MapNodeType.Boss:
                        node.EncounterId = bossPool.Count > 0 ? bossPool[rng.NextInt(bossPool.Count)] : null;
                        break;

                    case MapNodeType.AnomalyShrine:
                        node.EventId = eventBag.Count > 0 ? eventBag.Next() : null;
                        break;
                }
            }
        }
    }

    private static EncounterDefId? PickAvoidingParentEncounter(MutableNode node, ShuffledBag<EncounterDefId> bag)
    {
        if (bag.Count == 0)
        {
            return null;
        }

        EncounterDefId first = bag.Next();
        if (bag.Count <= 1 || !ParentHasEncounter(node, first))
        {
            return first;
        }

        // Try one extra draw to prevent back-to-back identical encounters along a path.
        EncounterDefId second = bag.Next();
        return second;
    }

    private static bool ParentHasEncounter(MutableNode node, EncounterDefId encounterId)
    {
        for (int i = 0; i < node.Parents.Count; i++)
        {
            if (node.Parents[i].EncounterId == encounterId)
            {
                return true;
            }
        }

        return false;
    }

    private static List<EncounterDefinition> FilterByActWithFallback(
        IReadOnlyList<EncounterDefinition> encounters,
        int actNumber)
    {
        var matching = new List<EncounterDefinition>(encounters.Count);
        for (int i = 0; i < encounters.Count; i++)
        {
            if (encounters[i].ActNumber == actNumber)
            {
                matching.Add(encounters[i]);
            }
        }

        return matching.Count > 0 ? matching : [.. encounters];
    }

    private static List<EncounterDefId> CollectEncounterPool(
        List<EncounterDefinition> encounters,
        EncounterTier tier)
    {
        var pool = new List<EncounterDefId>();
        for (int i = 0; i < encounters.Count; i++)
        {
            EncounterDefinition enc = encounters[i];
            if (enc.Tier == tier || (tier == EncounterTier.Boss && enc.IsBossEncounter))
            {
                pool.Add(enc.Id);
            }
        }

        return pool;
    }

    private static void VerifyConnectivity(MutableNode[][] floors)
    {
        for (int f = 0; f < DefaultTotalFloors; f++)
        {
            for (int i = 0; i < floors[f].Length; i++)
            {
                MutableNode node = floors[f][i];
                if (f > 0 && node.Parents.Count == 0)
                {
                    throw new InvalidOperationException($"Map node {node.Id} on floor {f} has no incoming edges.");
                }

                if (f < BossFloor && node.Children.Count == 0)
                {
                    throw new InvalidOperationException($"Map node {node.Id} on floor {f} has no outgoing edges.");
                }
            }
        }
    }

    private sealed class ShuffledBag<T>
    {
        private readonly List<T> _source;
        private readonly DeterministicRng _rng;
        private readonly List<T> _bag = [];
        private int _cursor;

        public ShuffledBag(IReadOnlyList<T> items, DeterministicRng rng)
        {
            _source = [.. items];
            _rng = rng;
            Refill();
        }

        public int Count => _source.Count;

        public T Next()
        {
            if (_source.Count == 0)
            {
                throw new InvalidOperationException("Cannot draw from an empty bag.");
            }

            if (_cursor >= _bag.Count)
            {
                Refill();
            }

            return _bag[_cursor++];
        }

        private void Refill()
        {
            _bag.Clear();
            _bag.AddRange(_source);
            _rng.Shuffle(_bag);
            _cursor = 0;
        }
    }
}
