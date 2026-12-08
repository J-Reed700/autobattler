using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// The one owner of which worn cosmetic colors what the commander lights up beyond its own standee. Two things differ
/// in what they follow, so each has its own slot priority: combat effects take the cosmetic that is most visibly the
/// commander's identity, and the hex the commander stands on is painted by the aura, which is drawn on the ground.
/// </summary>
internal static class CommanderCosmeticAccents
{
    /// <summary>
    /// Selects combat VFX accent colors from <paramref name="cosmetics"/> in slot priority (Frame, Aura, Crown,
    /// Mantle), or null when none are worn.
    /// </summary>
    public static CommanderVfxAccent? VfxAccentOf(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        HeroCosmeticDefinition? chosen = cosmetics
            .OrderBy(c => VfxPriority(c.Slot))
            .FirstOrDefault();
        if (chosen is null)
        {
            return null;
        }

        CosmeticPaint paint = CosmeticPaint.Of(chosen);
        return new CommanderVfxAccent(paint.Primary, paint.Secondary);
    }

    /// <summary>
    /// The color the commander's hex is consecrated in: the primary of the worn aura, which paints the ground, else of
    /// the worn frame, or null when neither is worn. A crown or mantle never tints the floor.
    /// </summary>
    public static Color? ConsecrationColorOf(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        HeroCosmeticDefinition? ground =
            cosmetics.FirstOrDefault(c => c.Slot == CosmeticSlot.Aura) ?? cosmetics.FirstOrDefault(c => c.Slot == CosmeticSlot.Frame);
        return ground is null ? null : CosmeticPaint.Of(ground).Primary;
    }

    private static int VfxPriority(CosmeticSlot slot) => slot switch
    {
        CosmeticSlot.Frame => 0,
        CosmeticSlot.Aura => 1,
        CosmeticSlot.Crown => 2,
        CosmeticSlot.Mantle => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Not a cosmetic slot."),
    };
}
