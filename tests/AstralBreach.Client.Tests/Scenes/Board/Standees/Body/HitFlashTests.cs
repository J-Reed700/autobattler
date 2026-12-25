using AstralBreach.Client.Scenes.Board.Standees.Body;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Body;

public sealed class HitFlashTests
{
    [Fact]
    public void NoFlashHasNothingToFade()
    {
        var flash = new HitFlash();

        Assert.False(flash.IsActive);
        flash.Fade(0.1f);
        Assert.False(flash.IsActive);
        Assert.Equal(0.0f, flash.Amount);
    }

    [Fact]
    public void AHitFlashesWhiteAndFadesQuickly()
    {
        var flash = new HitFlash();
        flash.Start(critical: false);

        Assert.Equal(Colors.White, flash.Color);
        Assert.True(flash.IsActive);
        flash.Fade(0.1f);
        Assert.True(flash.IsActive);
        Assert.Equal(0.55f, flash.Amount, 5);
    }

    [Fact]
    public void ACriticalHitFlashesGoldWhiteAndFadesSlower()
    {
        var flash = new HitFlash();
        flash.Start(critical: true);

        Assert.Equal(new Color(1.0f, 0.88f, 0.35f), flash.Color);
        Assert.True(flash.IsActive);
        flash.Fade(0.1f);
        Assert.True(flash.IsActive);
        Assert.Equal(0.68f, flash.Amount, 5);
    }

    [Fact]
    public void AFadedFlashHasNothingLeftToFade()
    {
        var flash = new HitFlash();
        flash.Start(critical: false);

        Assert.True(flash.IsActive);
        flash.Fade(1.0f);
        Assert.False(flash.IsActive);
        Assert.Equal(0.0f, flash.Amount);
        flash.Fade(0.1f);
        Assert.False(flash.IsActive);
    }

    [Fact]
    public void AHitAfterACriticalOneFlashesWhiteAgain()
    {
        var flash = new HitFlash();
        flash.Start(critical: true);

        flash.Start(critical: false);
        flash.Fade(0.1f);

        Assert.Equal(Colors.White, flash.Color);
        Assert.Equal(0.55f, flash.Amount, 5);
    }
}
