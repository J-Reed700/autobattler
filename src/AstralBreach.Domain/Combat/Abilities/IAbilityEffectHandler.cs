using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities;

public interface IAbilityEffectHandler
{
    string EffectKey { get; }
    void Execute(EffectSpec spec, EffectExecutionContext ctx);
}
