using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Combat.Abilities;

public interface IAbilityEffectRegistry
{
    /// <summary>
    /// Every effect key this registry can execute, so content can be checked when it loads
    /// instead of failing the first time a card or trigger fires.
    /// </summary>
    IReadOnlySet<string> RegisteredEffectKeys { get; }

    void ExecuteEffects(IReadOnlyList<EffectSpec> effects, EffectExecutionContext ctx);
}
