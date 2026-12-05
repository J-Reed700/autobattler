namespace AstralBreach.Domain.Combat.Policies;

/// <summary>Selects a target from opposing units using tactical rules and combat threat.</summary>
public interface ITargetingPolicy
{
    TargetSelection? SelectTarget(TargetingContext context);
}
