using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Deterministic random-walk generator of an act's star-chart: a rule-validated, crossing-free map on the
/// <see cref="ActMapLayout"/> grid with organic jitter, mid-act Reliquary Vaults, Armory Relays, apex Elites and sector
/// modifiers.
/// </summary>
/// <remarks>
/// Each attempt carves the walks, places the nodes, types them, marks their sector modifiers, fills their content and
/// assembles the map, all from one generator seeded for the act and the attempt. The first map the validator passes is
/// returned.
/// </remarks>
public sealed class ActMapGenerator : IActMapGenerator
{
    public const int MaxGenerationAttempts = 96;

    /// <summary>
    /// Odd 64-bit constant (SplitMix64's) that spreads the attempt across the seed's bits, so neighbouring attempts draw
    /// unrelated maps; <see cref="RunSeeds.ActSpread"/> does the same for acts.
    /// </summary>
    private const ulong AttemptSeedSpread = 0xBF58476D1CE4E5B9UL;

    private readonly ActMapRuleValidator _validator;

    /// <summary>Generates maps that pass <paramref name="validator"/>; the game's maps pass <see cref="ActMapRuleValidator.ForPlayableMaps"/>.</summary>
    public ActMapGenerator(ActMapRuleValidator validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _validator = validator;
    }

    public ActMap Generate(
        int actNumber,
        ulong seed,
        IReadOnlyList<EncounterDefinition> encounters,
        IReadOnlyList<AnomalyEventDefinition> events,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        if (!RunActs.IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {RunActs.PlayedRange}.");
        }

        ArgumentNullException.ThrowIfNull(encounters);
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(units);

        ActMapShape shape = ActMapLayout.ForAct(actNumber).Shape;
        if (events.Count == 0 && shape is ActMapShape.RolledStarChart or ActMapShape.VoidAscent)
        {
            throw new ArgumentException($"Act {actNumber} ({shape}) requires at least one anomaly event.", nameof(events));
        }

        EncounterPools pools = EncounterPools.For(actNumber, encounters, units);
        IReadOnlyList<ActMapRuleViolation> lastViolations = [];
        for (int attempt = 0; attempt < MaxGenerationAttempts; attempt++)
        {
            var rng = new DeterministicRng(seed ^ ((ulong)actNumber * RunSeeds.ActSpread) ^ ((ulong)attempt * AttemptSeedSpread));
            ActMap candidate = GenerateCandidate(actNumber, pools, events, rng);
            ActMapValidationResult result = _validator.Validate(candidate);
            if (result.IsValid)
            {
                return candidate;
            }

            lastViolations = result.Violations;
        }

        string violationSummary = string.Join("; ", lastViolations.Select(static v => $"[{v.RuleName}] {v.Message}"));
        throw new InvalidOperationException(
            $"Failed to generate a valid Act {actNumber} map for seed {seed} after {MaxGenerationAttempts} attempts: {violationSummary}");
    }

    private static ActMap GenerateCandidate(
        int actNumber,
        EncounterPools pools,
        IReadOnlyList<AnomalyEventDefinition> events,
        DeterministicRng rng)
    {
        ActMapShape shape = ActMapLayout.ForAct(actNumber).Shape;
        return shape switch
        {
            ActMapShape.RolledStarChart => RollStarChart(actNumber, pools, events, rng),
            ActMapShape.MythicGauntlet => MythicBreachMapBuilder.Build(actNumber, pools, rng),
            ActMapShape.VoidAscent => VoidDimensionMapBuilder.Build(actNumber, pools, events, rng),
            _ => throw new InvalidOperationException($"Undefined act map shape {shape}.")
        };
    }

    private static ActMap RollStarChart(
        int actNumber,
        EncounterPools pools,
        IReadOnlyList<AnomalyEventDefinition> events,
        DeterministicRng rng)
    {
        MapDraft draft = DraftPlacement.Place(RandomWalkCarver.Carve(rng), rng);
        NodeTypeAssigner.Assign(draft, rng);
        SectorModifierAssigner.Assign(actNumber, draft, rng);
        ContentAssigner.Assign(draft, pools, events, rng);
        draft.VerifyLinked();
        return MapAssembler.Assemble(actNumber, draft);
    }
}
