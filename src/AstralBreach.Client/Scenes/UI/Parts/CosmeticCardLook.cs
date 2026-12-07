using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Visual attributes of a cosmetic card: its slot, style, dual-tone colors, rarity, and set.</summary>
internal sealed record CosmeticCardLook(
    CosmeticSlot Slot,
    CosmeticStyle Style,
    Color PrimaryColor,
    Color SecondaryColor,
    CosmeticRarity Rarity,
    CosmeticSetId SetId);
