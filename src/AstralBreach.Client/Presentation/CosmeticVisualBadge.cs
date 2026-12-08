using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Dual-tone shader medallion badge rendering a cosmetic's Primary + Secondary colors, slot/style geometric motif,
/// and Rare/Mythic sheen. Replaces flat ColorRect strips and Unicode slot glyphs.
/// </summary>
public static class CosmeticVisualBadge
{
    public static ColorRect Build(
        HeroCosmeticDefinition cosmetic,
        bool unlocked,
        bool worn,
        float size = 40.0f) =>
        Build(CosmeticBadgeSpec.From(cosmetic, unlocked, worn), size);

    public static ColorRect Build(CosmeticBadgeSpec spec, float size = 40.0f)
    {
        ArgumentNullException.ThrowIfNull(spec);
        var rect = new ColorRect
        {
            CustomMinimumSize = new Vector2(size, size),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Color = Colors.White
        };

        var mat = new ShaderMaterial { Shader = ClientShaders.CosmeticBadge };
        mat.SetShaderParameter("primary_color", spec.Primary);
        mat.SetShaderParameter("secondary_color", spec.Secondary);
        mat.SetShaderParameter("slot_kind", CosmeticShaderCodes.SlotKind(spec.Slot));
        mat.SetShaderParameter("style_variant", CosmeticShaderCodes.StyleVariant(spec.Style));
        mat.SetShaderParameter("rarity_boost", CosmeticSheen.BadgeBoost(spec.Rarity));
        mat.SetShaderParameter("is_locked", spec.Unlocked ? 0.0f : 1.0f);
        mat.SetShaderParameter("is_worn", spec.Worn ? 1.0f : 0.0f);
        rect.Material = mat;
        return rect;
    }
}
