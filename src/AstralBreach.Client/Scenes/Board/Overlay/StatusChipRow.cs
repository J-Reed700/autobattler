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

    /// <summary>Paints <paramref name="unit"/>'s chips in a row centred on <paramref name="center"/> using <paramref name="buffer"/>.</summary>
    public static void Paint(OverlayFrame frame, UnitSnapshot unit, Vector2 center, List<(string Text, Color Color)> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        FillChips(unit.Condition, buffer);
        if (buffer.Count == 0)
        {
            return;
        }

        float totalW = (buffer.Count * ChipWidth) + ((buffer.Count - 1) * Gap);
        float x = center.X - (totalW * 0.5f);
        float y = center.Y;

        foreach ((string text, Color col) in buffer)
        {
            var rect = new Rect2(new Vector2(x, y - 13.0f), new Vector2(ChipWidth, 15.0f));
            frame.Canvas.DrawRect(rect, AstralPalette.ScaleRgb(col, 0.22f, 0.92f));
            frame.Canvas.DrawRect(rect, AstralPalette.WithAlpha(col, 0.7f), false, 1.0f);
            frame.Canvas.DrawString(frame.Font, new Vector2(x, y - 2.0f), text, HorizontalAlignment.Center, ChipWidth, 10, col);
            x += ChipWidth + Gap;
        }
    }

    private static void FillChips(UnitConditionSnapshot condition, List<(string Text, Color Color)> chips)
    {
        chips.Clear();
        if (condition.IsFrozen)
        {
            chips.Add((BoardOverlayText.FrozenChip, AstralPalette.ShieldCyan));
        }

        foreach ((StatusType status, int stacks) in condition.Statuses)
        {
            if (stacks > 0)
            {
                chips.Add(($"{StatusLabelText.Abbreviation(status)}{stacks}", AstralPalette.ForStatus(status)));
            }
        }
    }
}
