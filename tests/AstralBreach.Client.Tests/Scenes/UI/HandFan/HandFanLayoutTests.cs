using System.Collections.Immutable;
using AstralBreach.Client.Scenes.UI.HandFan;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.HandFan;

public sealed class HandFanLayoutTests
{
    private static readonly Vector2 HandArea = new(1280, 300);
    private static readonly HandFanCard Resting = new(IsSelected: false, IsHovered: false);
    private static readonly HandFanCard Hovered = new(IsSelected: false, IsHovered: true);
    private static readonly HandFanCard Selected = new(IsSelected: true, IsHovered: false);
    private static readonly float Tilt = Mathf.DegToRad(4.0f);
    private static readonly float WidestTilt = Mathf.DegToRad(4.8f);

    // A card one step from the focus card moves 24 / 1.35 pixels aside, and one two steps away 24 / 2.35.
    private static readonly float PartedOneStep = 24.0f / 1.35f;
    private static readonly float PartedTwoSteps = 24.0f / 2.35f;

    private readonly HandFanLayout _layout = new(new Vector2(152, 212));

    [Fact]
    public void AnEmptyHandHasNoPoses() => Assert.Empty(_layout.Arrange(HandArea, []));

    [Fact]
    public void ALoneCardStandsUprightInTheMiddle22PixelsAboveTheBottom() =>
        AssertPoses([new HandFanPose(new Vector2(564, 66), 0, 0, 1)], _layout.Arrange(HandArea, [Resting]));

    [Fact]
    public void CardsStand144PixelsApartWithTheEndCardsDroppedAndTiltedOutward() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(420, 78), -Tilt, 0, 1),
                new HandFanPose(new Vector2(564, 66), 0, 1, 1),
                new HandFanPose(new Vector2(708, 78), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Resting, Resting, Resting]));

    [Fact]
    public void ABigHandSpreadsNoWiderThan860PixelsAndTiltsNoMoreThan4Point8Degrees()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(HandArea, Hand(8));

        AssertPose(new HandFanPose(new Vector2(134, 78), -WidestTilt, 0, 1), poses[0]);
        AssertPose(new HandFanPose(new Vector2(994, 78), WidestTilt, 7, 1), poses[7]);
    }

    [Fact]
    public void ANarrowHandAreaSpreadsTheCardsOnlyAsFarAsItHasRoomFor()
    {
        // 900 pixels leave 900 - 152 - 40 = 708 between the end cards.
        ImmutableArray<HandFanPose> poses = _layout.Arrange(new Vector2(900, 300), Hand(8));

        Assert.Equal(20, poses[0].Position.X, 3);
        Assert.Equal(728, poses[7].Position.X, 3);
    }

    [Fact]
    public void AHandAreaWithNoSizeYetFansOutAsIf1280PixelsWideAlongItsTop()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(Vector2.Zero, Hand(8));

        AssertPose(new HandFanPose(new Vector2(134, 12), -WidestTilt, 0, 1), poses[0]);
        AssertPose(new HandFanPose(new Vector2(994, 12), WidestTilt, 7, 1), poses[7]);
    }

    [Fact]
    public void TheSelectedCardRises46PixelsUprightInFrontOfTheRestAndItsNeighborsPartAroundIt() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(420 - PartedOneStep, 78), -Tilt, 0, 1),
                new HandFanPose(new Vector2(564, 20), 0, 60, 1.09f),
                new HandFanPose(new Vector2(708 + PartedOneStep, 78), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Resting, Selected, Resting]));

    [Fact]
    public void AHoveredCardRises36PixelsUprightInFrontOfTheRestAndTheFartherCardsPartLess() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(420, 30), 0, 50, 1.06f),
                new HandFanPose(new Vector2(564 + PartedOneStep, 66), 0, 1, 1),
                new HandFanPose(new Vector2(708 + PartedTwoSteps, 78), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Hovered, Resting, Resting]));

    [Fact]
    public void ACardBothSelectedAndHoveredTakesTheSelectedPose() =>
        AssertPoses(
            [new HandFanPose(new Vector2(564, 20), 0, 60, 1.09f)],
            _layout.Arrange(HandArea, [new HandFanCard(IsSelected: true, IsHovered: true)]));

    [Fact]
    public void TheFanPartsAroundTheHoveredCardEvenWhileAnotherIsSelected()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(HandArea, [Selected, Resting, Hovered]);

        // The selected card stays lifted in front but steps aside, two steps from the hovered card.
        AssertPose(new HandFanPose(new Vector2(420 - PartedTwoSteps, 20), 0, 60, 1.09f), poses[0]);
        AssertPose(new HandFanPose(new Vector2(708, 30), 0, 50, 1.06f), poses[2]);
    }

    [Fact]
    public void TheFocusIsTheFirstHoveredCardOrElseTheFirstSelectedOne()
    {
        Assert.Equal(-1, HandFanLayout.FocusIndex([Resting, Resting]));
        Assert.Equal(1, HandFanLayout.FocusIndex([Resting, Selected, Selected]));
        Assert.Equal(2, HandFanLayout.FocusIndex([Selected, Resting, Hovered, Hovered]));
    }

    [Fact]
    public void ADrawnCardStartsCenteredJustBelowWhereTheHandRests()
    {
        Assert.Equal(new Vector2(564, 136), _layout.SpawnPoint(HandArea));
        Assert.Equal(new Vector2(0, 48), _layout.SpawnPoint(Vector2.Zero));
    }

    private static HandFanCard[] Hand(int count) => [.. Enumerable.Repeat(Resting, count)];

    private static void AssertPoses(IReadOnlyList<HandFanPose> expected, ImmutableArray<HandFanPose> actual)
    {
        Assert.Equal(expected.Count, actual.Length);
        for (int i = 0; i < expected.Count; i++)
        {
            AssertPose(expected[i], actual[i]);
        }
    }

    private static void AssertPose(HandFanPose expected, HandFanPose actual)
    {
        Assert.Equal(expected.Position.X, actual.Position.X, 3);
        Assert.Equal(expected.Position.Y, actual.Position.Y, 3);
        Assert.Equal(expected.Rotation, actual.Rotation, 5);
        Assert.Equal(expected.ZIndex, actual.ZIndex);
        Assert.Equal(expected.Scale, actual.Scale);
    }
}
