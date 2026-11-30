using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Deterministic Slay-the-Spire-inspired 6-path random-walk Act Star-Chart generator producing a
/// rule-validated, crossing-free 12-floor x 6-lane DAG with organic jitter, mid-Act Reliquary Vaults,
/// Armory Relays, Overclocked Apex Elites, and FTL-style Sector Modifiers.
/// </summary>
/// <remarks>
/// Each attempt carves the walks, places the nodes, types them, marks their sector modifiers, fills their content and
/// assembles the map, all from one generator seeded for the act and the attempt. The first map the validator passes is
/// returned.
/// </remarks>
public sealed class ActMapGenerator : IActMapGenerator
{
    public const int DefaultTotalFloors = ActMapLayout.TotalFloors;
    public const int DefaultLanesPerFloor = ActMapLayout.LanesPerFloor;
    public const int MidActVaultFloor = ActMapLayout.MidActVaultFloor;
    public const int PreBossForgeFloor = ActMapLayout.PreBossForgeFloor;
    public const int BossFloor = ActMapLayout.BossFloor;
    public const int MaxGenerationAttempts = 96;

    /// <summary>
    /// Odd 64-bit constants (the golden ratio's and SplitMix64's) that spread the act and the attempt across the seed's
    /// bits, so neighbouring acts and attempts draw unrelated maps.
    /// </summary>
    private const ulong ActSeedSpread = 0x9E3779B97F4A7C15UL;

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
        IReadOnlyList<AnomalyEventDefinition> events)
    {
        if (!RunActs.IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {RunActs.PlayedRange}.");
        }

        ArgumentNullException.ThrowIfNull(encounters);
        ArgumentNullException.ThrowIfNull(events);

        EncounterPools pools = EncounterPools.For(actNumber, encounters);
        IReadOnlyList<ActMapRuleViolation> lastViolations = [];
        for (int attempt = 0; attempt < MaxGenerationAttempts; attempt++)
        {
            var rng = new DeterministicRng(seed ^ ((ulong)actNumber * ActSeedSpread) ^ ((ulong)attempt * AttemptSeedSpread));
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
        MapDraft draft = DraftPlacement.Place(RandomWalkCarver.Carve(rng), rng);
        NodeTypeAssigner.Assign(draft, rng);
        SectorModifierAssigner.Assign(actNumber, draft, rng);
        ContentAssigner.Assign(draft, pools, events, rng);
        draft.VerifyLinked();
        return MapAssembler.Assemble(actNumber, draft);
    }
}
