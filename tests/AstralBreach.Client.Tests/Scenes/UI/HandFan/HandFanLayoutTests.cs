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

    private readonly HandFanLayout _layout = new(new Vector2(160, 226));

    [Fact]
    public void AnEmptyHandHasNoPoses() => Assert.Empty(_layout.Arrange(HandArea, []));

    [Fact]
    public void ALoneCardStandsUprightInTheMiddle12PixelsAboveTheBottom() =>
        AssertPoses([new HandFanPose(new Vector2(560, 62), 0, 0, 1)], _layout.Arrange(HandArea, [Resting]));

    [Fact]
    public void CardsStand152PixelsApartWithTheEndCardsDroppedAndTiltedOutward() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(408, 74), -Tilt, 0, 1),
                new HandFanPose(new Vector2(560, 62), 0, 1, 1),
                new HandFanPose(new Vector2(712, 74), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Resting, Resting, Resting]));

    [Fact]
    public void ABigHandSpreadsNoWiderThan860PixelsAndTiltsNoMoreThan4Point8Degrees()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(HandArea, Hand(8));

        AssertPose(new HandFanPose(new Vector2(130, 74), -WidestTilt, 0, 1), poses[0]);
        AssertPose(new HandFanPose(new Vector2(990, 74), WidestTilt, 7, 1), poses[7]);
    }

    [Fact]
    public void ANarrowHandAreaSpreadsTheCardsOnlyAsFarAsItHasRoomFor()
    {
        // 900 pixels leave 900 - 160 - 40 = 700 between the end cards.
        ImmutableArray<HandFanPose> poses = _layout.Arrange(new Vector2(900, 300), Hand(8));

        Assert.Equal(20, poses[0].Position.X, 3);
        Assert.Equal(720, poses[7].Position.X, 3);
    }

    [Fact]
    public void AHandAreaWithNoSizeYetFansOutAsIf1280PixelsWideAlongItsTop()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(Vector2.Zero, Hand(8));

        AssertPose(new HandFanPose(new Vector2(130, 12), -WidestTilt, 0, 1), poses[0]);
        AssertPose(new HandFanPose(new Vector2(990, 12), WidestTilt, 7, 1), poses[7]);
    }

    [Fact]
    public void TheSelectedCardRises46PixelsUprightInFrontOfTheRestAndItsNeighborsPartAroundIt() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(408 - PartedOneStep, 74), -Tilt, 0, 1),
                new HandFanPose(new Vector2(560, 16), 0, 60, 1.09f),
                new HandFanPose(new Vector2(712 + PartedOneStep, 74), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Resting, Selected, Resting]));

    [Fact]
    public void AHoveredCardRises36PixelsUprightInFrontOfTheRestAndTheFartherCardsPartLess() =>
        AssertPoses(
            [
                new HandFanPose(new Vector2(408, 26), 0, 50, 1.06f),
                new HandFanPose(new Vector2(560 + PartedOneStep, 62), 0, 1, 1),
                new HandFanPose(new Vector2(712 + PartedTwoSteps, 74), Tilt, 2, 1)
            ],
            _layout.Arrange(HandArea, [Hovered, Resting, Resting]));

    [Fact]
    public void ACardBothSelectedAndHoveredTakesTheSelectedPose() =>
        AssertPoses(
            [new HandFanPose(new Vector2(560, 16), 0, 60, 1.09f)],
            _layout.Arrange(HandArea, [new HandFanCard(IsSelected: true, IsHovered: true)]));

    [Fact]
    public void TheFanPartsAroundTheHoveredCardEvenWhileAnotherIsSelected()
    {
        ImmutableArray<HandFanPose> poses = _layout.Arrange(HandArea, [Selected, Resting, Hovered]);

        // The selected card stays lifted in front but steps aside, two steps from the hovered card.
        AssertPose(new HandFanPose(new Vector2(408 - PartedTwoSteps, 16), 0, 60, 1.09f), poses[0]);
        AssertPose(new HandFanPose(new Vector2(712, 26), 0, 50, 1.06f), poses[2]);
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
        Assert.Equal(new Vector2(560, 122), _layout.SpawnPoint(HandArea));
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
