using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>An enchantment a card's unit carries into battle.</summary>
/// <param name="Id">The enchantment's ID.</param>
/// <param name="Name">The name the enchantment is shown by.</param>
/// <param name="Description">What the enchantment does, in words.</param>
/// <param name="StatBonuses">The stats the enchantment adds to its unit's.</param>
/// <param name="Opening">What the enchantment gives its unit as a battle opens.</param>
public sealed record CardEnchantmentDefinition(
    EnchantmentDefId Id,
    string Name,
    string Description,
    StatModifier StatBonuses = default,
    LoadoutOpening Opening = default);
