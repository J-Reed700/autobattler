using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>
/// The arc a hand's cards rest on: where its middle card stands, how wide it spreads and how far its end cards tilt.
/// </summary>
/// <param name="Count">How many cards the hand holds.</param>
/// <param name="CenterX">The left edge of a card standing in the middle of the hand.</param>
/// <param name="BaseY">The top edge of a card resting at the bottom of the arc.</param>
/// <param name="TotalSpan">How far apart the end cards stand.</param>
/// <param name="MaxAngleDeg">How far the end cards tilt, in degrees.</param>
internal readonly record struct HandFanArc(int Count, float CenterX, float BaseY, float TotalSpan, float MaxAngleDeg)
{
    private const float MaxSpread = 860.0f;
    private const float CardSlotSpacing = 152.0f;
    private const float MaxFanAngleDeg = 4.8f;
    private const float ArcDropPx = 12.0f;
    private const float BottomPadding = 12.0f;

    /// <summary>
    /// The arc for <paramref name="count"/> cards of <paramref name="cardSize"/> along the bottom of a hand area of
    /// <paramref name="handSize"/>. An area with no size yet gets the arc of one 1280 pixels wide, along its top.
    /// </summary>
    public static HandFanArc For(Vector2 handSize, Vector2 cardSize, int count)
    {
        float availableWidth = handSize.X > cardSize.X + 40.0f
            ? handSize.X - cardSize.X - 40.0f
            : MaxSpread;
        float maxSpread = Mathf.Min(MaxSpread, availableWidth);
        float totalSpan = count <= 1 ? 0.0f : Mathf.Min(maxSpread, (count - 1) * CardSlotSpacing);

        float centerX = (handSize.X > 0.0f ? handSize.X * 0.5f : 640.0f) - (cardSize.X * 0.5f);
        float baseY = handSize.Y > 0.0f ? handSize.Y - cardSize.Y - BottomPadding : 0.0f;

        float activeMaxAngleDeg = count <= 1
            ? 0.0f
            : Mathf.Min(MaxFanAngleDeg, (count - 1) * 2.0f);
        return new HandFanArc(count, centerX, baseY, totalSpan, activeMaxAngleDeg);
    }

    /// <summary>Where card <paramref name="index"/> rests on the arc, upright at the middle and tilting toward the ends.</summary>
    public HandFanPose RestPose(int index)
    {
        float normalized = Count <= 1 ? 0.0f : ((float)index / (Count - 1)) * 2.0f - 1.0f;

        float x = CenterX + (normalized * TotalSpan * 0.5f);
        float y = BaseY + (normalized * normalized * ArcDropPx);
        float rot = Mathf.DegToRad(normalized * MaxAngleDeg);
        return new HandFanPose(new Vector2(x, y), rot, index, HandFanPose.RestScale);
    }
}
