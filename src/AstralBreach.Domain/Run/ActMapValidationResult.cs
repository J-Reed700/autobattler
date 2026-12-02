namespace AstralBreach.Domain.Run;

public sealed record ActMapValidationResult(bool IsValid, IReadOnlyList<ActMapRuleViolation> Violations);
