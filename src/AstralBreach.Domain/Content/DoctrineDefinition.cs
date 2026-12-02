using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// An encounter's doctrine: a named, described rule of how its enemy squad fights. One enemy of the encounter, its
/// bearer, carries the doctrine's triggers as it carries its innate ones, so the doctrine holds while the bearer
/// lives: killing the bearer breaks it. Each trigger is a <see cref="TriggerPriority.Doctrine"/> trigger, which no
/// card, item, enchantment or unit offers the player.
/// </summary>
public sealed record DoctrineDefinition(
    DoctrineDefId Id,
    string Name,
    string Description,
    IReadOnlyList<TriggerDefinition> Triggers);
