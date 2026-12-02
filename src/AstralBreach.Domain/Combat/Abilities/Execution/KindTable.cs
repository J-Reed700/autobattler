using System.Collections.Frozen;
using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Combat.Abilities.Execution;

/// <summary>
/// The rules of one category (steps, selectors, actions, amounts or riders), one per kind of part.
/// </summary>
internal sealed class KindTable<TRule>
    where TRule : class, IKindRule
{
    private readonly FrozenDictionary<Type, TRule> _rules;

    public KindTable(IEnumerable<TRule> rules)
    {
        _rules = rules.ToFrozenDictionary(rule => rule.Kind);
    }

    public IEnumerable<Type> Kinds => _rules.Keys;

    public TRule For(EffectPart part) =>
        _rules.TryGetValue(part.GetType(), out TRule? rule)
            ? rule
            : throw new InvalidOperationException($"No rule runs effect parts of kind {part.GetType().Name}.");
}
