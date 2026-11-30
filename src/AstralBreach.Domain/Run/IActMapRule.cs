namespace AstralBreach.Domain.Run;

public interface IActMapRule
{
    string Name { get; }
    void Validate(ActMap map, List<ActMapRuleViolation> violations);
}
