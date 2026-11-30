namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// The rule for one kind of effect part. The executor finds it by the part's runtime type, which is Kind.
/// </summary>
internal interface IKindRule
{
    Type Kind { get; }
}
