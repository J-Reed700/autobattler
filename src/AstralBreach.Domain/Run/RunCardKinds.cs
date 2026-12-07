using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Which kinds of card a run lets carry gear, take an enchantment or a draft upgrade. The run's commands refuse or
/// skip every other card, and a saved run is checked against the same answers.
/// </summary>
public static class RunCardKinds
{
    /// <summary>Only Unit and Banner cards carry items.</summary>
    public static bool CanCarryItems(CardDefinition card) => IsFielded(card.Play.CardType);

    /// <summary>Only Unit and Banner cards take a forge enchantment.</summary>
    public static bool CanTakeEnchantment(CardDefinition card) => IsFielded(card.Play.CardType);

    /// <summary>Only Unit cards can permanently ascend their starting deployment tier.</summary>
    public static bool CanAscend(CardDefinition card) => card.Play.CardType == CardType.Unit;

    /// <summary>Only Unit and Banner cards are upgraded as they are drafted by a relic that upgrades drafted units.</summary>
    public static bool TakesDraftUpgrade(CardType cardType) => IsFielded(cardType);

    /// <summary>Unit and Banner cards put something on the field, which gear, enchantments and draft upgrades work through.</summary>
    private static bool IsFielded(CardType cardType) => cardType is CardType.Unit or CardType.Banner;
}
