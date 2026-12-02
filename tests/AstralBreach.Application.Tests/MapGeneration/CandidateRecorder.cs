using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>
/// Judges each map the generator builds by the game's rules, <see cref="ActMapRuleValidator.ForPlayableMaps"/>, and
/// reports their violations as its own, so the generator accepts and rejects exactly what it would with those rules;
/// it keeps every candidate, so the golden shows the maps the generator threw away as well as the one it returned.
/// </summary>
internal sealed class CandidateRecorder : IActMapRule
{
    private readonly ActMapRuleValidator _rules = ActMapRuleValidator.ForPlayableMaps();
    private readonly List<MapCandidate> _candidates = [];

    /// <summary>Never reported: the violations passed on carry the name of the rule that found them.</summary>
    public string Name => nameof(CandidateRecorder);

    public IReadOnlyList<MapCandidate> Candidates => _candidates;

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(violations);
        ActMapValidationResult result = _rules.Validate(map);
        violations.AddRange(result.Violations);
        _candidates.Add(new MapCandidate(map, result.Violations));
    }
}
