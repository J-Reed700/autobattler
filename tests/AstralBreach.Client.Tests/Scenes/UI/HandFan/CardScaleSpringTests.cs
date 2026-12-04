using AstralBreach.Client.Scenes.UI.HandFan;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.UI.HandFan;

public sealed class CardScaleSpringTests
{
    private const float Frame = 1 / 60f;
    private static readonly HandFanCard Resting = new(IsSelected: false, IsHovered: false);
    private static readonly HandFanCard Hovered = new(IsSelected: false, IsHovered: true);
    private static readonly HandFanCard Selected = new(IsSelected: true, IsHovered: false);
    private static readonly HandFanCard HoveredAndSelected = new(IsSelected: true, IsHovered: true);

    [Fact]
    public void ADrawnCardStartsShrunkAndSpringing()
    {
        CardScaleSpring spring = CardScaleSpring.Drawn();

        Assert.Equal(0.88f, spring.Scale);
        Assert.True(spring.IsMoving);
    }

    [Fact]
    public void TheSpringComesToRestExactlyOnItsTarget()
    {
        CardScaleSpring spring = CardScaleSpring.Drawn();
        spring.Aim(1.06f, Resting);

        Settle(spring);

        Assert.Equal(1.06f, spring.Scale);
        Assert.False(spring.IsMoving);
    }

    [Fact]
    public void ANewlyHoveredCardPopsFartherPastItsTargetThanTheSpringAloneSwings() =>
        Assert.True(PeakAfter(Hovered) > PeakAfter(Resting));

    [Fact]
    public void ANewlySelectedCardIsKickedHarderThanANewlyHoveredOne() =>
        Assert.True(PeakAfter(Selected) > PeakAfter(Hovered));

    [Fact]
    public void ACardBothHoveredAndSelectedGetsOnlyTheSelectionKick() =>
        Assert.Equal(PeakAfter(Selected), PeakAfter(HoveredAndSelected));

    [Fact]
    public void ACardIsKickedWhenItBecomesHoveredOrSelectedButNotWhileItStaysSo()
    {
        Assert.Equal(PeakAfter(Hovered), PeakAfter(Hovered, Hovered));
        Assert.Equal(PeakAfter(Selected), PeakAfter(Selected, Selected));
        Assert.True(PeakAfter(Hovered, Resting, Hovered) > PeakAfter(Hovered));
    }

    [Fact]
    public void AHoveredCardIsKickedAgainWhenItIsSelected() =>
        Assert.True(PeakAfter(Hovered, HoveredAndSelected) > PeakAfter(Hovered));

    [Fact]
    public void TheScaleNeverSwellsPast1Point22OrShrinksBelow0Point78()
    {
        CardScaleSpring swelling = CardScaleSpring.Drawn();
        swelling.Aim(1.09f, Selected);
        CardScaleSpring shrinking = Settled();
        shrinking.Aim(0.5f, Resting);

        swelling.Advance(0.2f);
        shrinking.Advance(0.2f);

        Assert.Equal(1.22f, swelling.Scale);
        Assert.Equal(0.78f, shrinking.Scale);
    }

    private static CardScaleSpring Settled()
    {
        CardScaleSpring spring = CardScaleSpring.Drawn();
        spring.Aim(HandFanPose.RestScale, Resting);
        Settle(spring);
        return spring;
    }

    private static void Settle(CardScaleSpring spring)
    {
        for (int frame = 0; frame < 600 && spring.IsMoving; frame++)
        {
            spring.Advance(Frame);
        }
    }

    // The largest scale a settled card reaches in the two seconds after it is aimed at 1.06 as each of the cards in turn.
    private static float PeakAfter(params HandFanCard[] aims)
    {
        CardScaleSpring spring = Settled();
        foreach (HandFanCard card in aims)
        {
            spring.Aim(1.06f, card);
        }

        float peak = spring.Scale;
        for (int frame = 0; frame < 120; frame++)
        {
            spring.Advance(Frame);
            peak = Mathf.Max(peak, spring.Scale);
        }

        return peak;
    }
}
