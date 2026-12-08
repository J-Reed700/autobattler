using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>The shader style and dual-tone colors of a frame cosmetic worn on a commander's standee.</summary>
internal readonly record struct FrameCosmeticLook(int StyleCode, Color Primary, Color Secondary)
{
    /// <summary>Builds the frame look for <paramref name="style"/> in <paramref name="paint"/>.</summary>
    public static FrameCosmeticLook Of(CosmeticStyle style, CosmeticPaint paint)
    {
        CosmeticStyles.RequireSlot(style, CosmeticSlot.Frame);
        return new(CosmeticShaderCodes.StyleCode(style), paint.Primary, paint.Secondary);
    }
}
