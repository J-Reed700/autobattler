using AstralBreach.Domain.Content;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Client.Scenes.Board.Overlay;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Overlay;

public sealed class HoveredCueTests
{
    private readonly BoardSelection _selection = new();
    private readonly UnitSnapshot _settledUnit = TestBattle.Unit(1, Faction.Player, new HexCoord(1, 1));

    [Fact]
    public void ALitHexNamesTheMoveItOffers()
    {
        Assert.Equal(new HoveredCue("PROMOTE ★", AstralPalette.AccentBrass), HoveredCue.For(HexHighlightKind.Promote, _selection, null));
        Assert.Equal(new HoveredCue("STEP HERE", AstralPalette.HpGreen), HoveredCue.For(HexHighlightKind.CommanderStep, _selection, null));
        Assert.Equal(new HoveredCue("MOVE HERE", AstralPalette.PlayerAccent), HoveredCue.For(HexHighlightKind.Reposition, _selection, null));
        Assert.Equal(new HoveredCue("SWAP", AstralPalette.AccentBrass), HoveredCue.For(HexHighlightKind.RepositionSwap, _selection, _settledUnit));
    }

    [Theory]
    [InlineData(CardType.Unit, null, "DEPLOY")]
    [InlineData(CardType.Banner, null, "ANCHOR")]
    [InlineData(CardType.Augment, ArmamentSlot.Weapon, "EQUIP WEAPON")]
    [InlineData(CardType.Augment, ArmamentSlot.Augment, "EQUIP AUGMENT")]
    [InlineData(CardType.Order, null, "CAST")]
    public void AValidTargetNamesWhatTheSelectedCardDoes(CardType cardType, ArmamentSlot? augmentSlot, string text)
    {
        CardSnapshot card = TestBattle.Card(cardType, CardTargetRule.AnyHex);
        _selection.Select(card with { Payload = card.Payload with { AugmentSlot = augmentSlot } }, false, null, null);

        Assert.Equal(new HoveredCue(text, AstralPalette.PlayerAccent), HoveredCue.For(HexHighlightKind.ValidTarget, _selection, null));
    }

    [Fact]
    public void AnAugmentCardWithNoSlotFailsLoudly()
    {
        CardSnapshot card = TestBattle.Card(CardType.Augment, CardTargetRule.AnyHex);
        _selection.Select(card with { Payload = card.Payload with { AugmentSlot = null } }, false, null, null);

        Assert.Throws<InvalidOperationException>(() => HoveredCue.For(HexHighlightKind.ValidTarget, _selection, null));
    }

    [Fact]
    public void AHexLitAsATargetWithNoCardSelectedFailsLoudly()
    {
        Assert.Throws<InvalidOperationException>(() => HoveredCue.For(HexHighlightKind.ValidTarget, _selection, null));
    }

    [Fact]
    public void AnUnlitHexOffersToDragAUnitPlacedThisRound()
    {
        UnitSnapshot placed = _settledUnit with { Condition = _settledUnit.Condition with { CanReposition = true } };

        Assert.Equal(new HoveredCue("DRAG / MOVE", AstralPalette.AccentBrass), HoveredCue.For(HexHighlightKind.None, _selection, placed));
        Assert.Null(HoveredCue.For(HexHighlightKind.None, _selection, _settledUnit));
        Assert.Null(HoveredCue.For(HexHighlightKind.None, _selection, null));
    }

    [Fact]
    public void NothingIsOfferedToDragWhileSomethingIsSelected()
    {
        UnitSnapshot placed = _settledUnit with { Condition = _settledUnit.Condition with { CanReposition = true } };
        _selection.Select(null, true, null, null);

        Assert.Null(HoveredCue.For(HexHighlightKind.None, _selection, placed));
    }
}
