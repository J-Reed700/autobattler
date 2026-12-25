using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Equippable cybernetic gear definition (The Last Flame style) attachable to Units, Banners, or the Commander.
/// </summary>
/// <param name="Id">The item's ID.</param>
/// <param name="Name">The name the item is shown by.</param>
/// <param name="Description">What the item does, in words.</param>
/// <param name="Rarity">How rare the item is.</param>
/// <param name="StatBonuses">The stats the item adds to its bearer's.</param>
/// <param name="Opening">What the item gives its bearer as a battle opens.</param>
/// <param name="Passives">What the item gives its bearer for the rest of the battle besides stats.</param>
public sealed record ItemDefinition(
    ItemDefId Id,
    string Name,
    string Description,
    ItemRarity Rarity = ItemRarity.Common,
    StatModifier StatBonuses = default,
    LoadoutOpening Opening = default,
    ItemPassives Passives = default)
{
    /// <summary>The diorama art shown for this gear item; required in content JSON and validated at startup.</summary>
    public CardArtKind? ArtKind { get; init; }
}
