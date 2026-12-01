using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>
/// Lays a hand out as a fan along the bottom of its area, with the hovered or selected card lifted upright in front of
/// the rest and its neighbors parted to make room.
/// </summary>
internal sealed class HandFanLayout
{
    private const float HoverLiftPx = 36.0f;
    private const float SelectedLiftPx = 46.0f;
    private const float NeighborPartPx = 24.0f;
    private const float HoverScale = 1.06f;
    private const float SelectedScale = 1.09f;
    private const int HoverZIndex = 50;
    private const int SelectedZIndex = 60;
    private const float DrawnCardDropPx = 48.0f;

    private readonly Vector2 _cardSize;

    /// <summary>A layout for cards of <paramref name="cardSize"/>.</summary>
    public HandFanLayout(Vector2 cardSize)
    {
        _cardSize = cardSize;
    }

    /// <summary>
    /// The card the fan parts around: the first hovered card, or failing that the first selected one; -1 when there is
    /// neither.
    /// </summary>
    public static int FocusIndex(IReadOnlyList<HandFanCard> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        int focusIndex = -1;
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].IsHovered)
            {
                return i;
            }

            if (focusIndex < 0 && cards[i].IsSelected)
            {
                focusIndex = i;
            }
        }

        return focusIndex;
    }

    /// <summary>The pose of each of <paramref name="cards"/>, in hand order, in a hand area of <paramref name="handSize"/>.</summary>
    public ImmutableArray<HandFanPose> Arrange(Vector2 handSize, IReadOnlyList<HandFanCard> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        HandFanArc arc = HandFanArc.For(handSize, _cardSize, cards.Count);
        int focusIndex = FocusIndex(cards);
        ImmutableArray<HandFanPose>.Builder poses = ImmutableArray.CreateBuilder<HandFanPose>(cards.Count);
        for (int i = 0; i < cards.Count; i++)
        {
            HandFanPose rest = arc.RestPose(i);

            // Subtle fan parting so neighboring cards make room for the hovered/selected card.
            float x = focusIndex >= 0 && i != focusIndex
                ? rest.Position.X + Parting(i - focusIndex)
                : rest.Position.X;
            poses.Add(Lifted(rest with { Position = new Vector2(x, rest.Position.Y) }, cards[i], arc.BaseY));
        }

        return poses.MoveToImmutable();
    }

    /// <summary>
    /// Where a card just drawn into a hand area of <paramref name="handSize"/> starts: centered, a little below where
    /// the hand rests, so it glides up into the arc.
    /// </summary>
    public Vector2 SpawnPoint(Vector2 handSize) => new(
        handSize.X > 0 ? (handSize.X - _cardSize.X) * 0.5f : 0.0f,
        handSize.Y > 0 ? handSize.Y - _cardSize.Y + DrawnCardDropPx : DrawnCardDropPx);

    // How far a card steps aside from the focus card, less the farther away it stands.
    private static float Parting(int stepsFromFocus)
    {
        float falloff = 1.0f / (Mathf.Abs(stepsFromFocus) + 0.35f);
        return Mathf.Sign(stepsFromFocus) * NeighborPartPx * falloff;
    }

    private static HandFanPose Lifted(HandFanPose pose, HandFanCard card, float baseY)
    {
        if (card.IsSelected)
        {
            return new HandFanPose(new Vector2(pose.Position.X, baseY - SelectedLiftPx), 0.0f, SelectedZIndex, SelectedScale);
        }

        return card.IsHovered
            ? new HandFanPose(new Vector2(pose.Position.X, baseY - HoverLiftPx), 0.0f, HoverZIndex, HoverScale)
            : pose;
    }
}
