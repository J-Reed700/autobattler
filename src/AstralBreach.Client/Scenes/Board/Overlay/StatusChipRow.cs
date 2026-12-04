using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A row of chips over a unit naming each status on it and its stacks, with frozen units marked first.</summary>
internal static class StatusChipRow
{
    private const float ChipWidth = 36.0f;
    private const float Gap = 2.0f;

    /// <summary>Paints <paramref name="unit"/>'s chips in a row centred on <paramref name="center"/>.</summary>
    public static void Paint(OverlayFrame frame, UnitSnapshot unit, Vector2 center)
    {
        List<(string Text, Color Color)> chips = ChipsOf(unit.Condition);
        if (chips.Count == 0)
        {
            return;
        }

        float totalW = (chips.Count * ChipWidth) + ((chips.Count - 1) * Gap);
        float x = center.X - (totalW * 0.5f);
        float y = center.Y;

        foreach ((string text, Color col) in chips)
        {
            var rect = new Rect2(new Vector2(x, y - 13.0f), new Vector2(ChipWidth, 15.0f));
            frame.Canvas.DrawRect(rect, new Color(col.R * 0.22f, col.G * 0.22f, col.B * 0.22f, 0.92f));
            frame.Canvas.DrawRect(rect, new Color(col.R, col.G, col.B, 0.7f), false, 1.0f);
            frame.Canvas.DrawString(frame.Font, new Vector2(x, y - 2.0f), text, HorizontalAlignment.Center, ChipWidth, 10, col);
            x += ChipWidth + Gap;
        }
    }

    private static List<(string Text, Color Color)> ChipsOf(UnitConditionSnapshot condition)
    {
        var chips = new List<(string Text, Color Color)>();
        if (condition.IsFrozen)
        {
            chips.Add(("FRZ", AstralPalette.ShieldCyan));
        }

        foreach ((StatusType status, int stacks) in condition.Statuses)
        {
            if (stacks > 0)
            {
                chips.Add(($"{AstralPalette.ShortStatusLabel(status)}{stacks}", AstralPalette.ForStatus(status)));
            }
        }

        return chips;
    }
}
