using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Client.Scenes.Board.Interaction;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>The label over the hovered hex saying what a click there does, in the color of that action.</summary>
internal readonly record struct HoveredCue(string Text, Color Color)
{
    /// <summary>
    /// The cue for a hex lit as <paramref name="highlight"/> holding <paramref name="hoveredUnit"/>, or null when a
    /// click there does nothing worth naming. An unlit hex names a drag only when nothing is selected and the unit
    /// under the pointer may still move.
    /// </summary>
    public static HoveredCue? For(HexHighlightKind highlight, BoardSelection selection, UnitSnapshot? hoveredUnit)
    {
        ArgumentNullException.ThrowIfNull(selection);
        if (highlight != HexHighlightKind.None)
        {
            return new HoveredCue(TextFor(highlight, selection.SelectedCard), HexHighlightColors.For(highlight).Cue);
        }

        return selection.IsFreeToDrag && hoveredUnit is { Condition.CanReposition: true }
            ? new HoveredCue(BoardOverlayText.DragOrMove, AstralPalette.AccentBrass)
            : null;
    }

    private static string TextFor(HexHighlightKind highlight, CardSnapshot? selectedCard) => highlight switch
    {
        HexHighlightKind.Promote => BoardOverlayText.PromoteCue,
        HexHighlightKind.CommanderStep => BoardOverlayText.StepHereCue,
        HexHighlightKind.Reposition => BoardOverlayText.MoveHereCue,
        HexHighlightKind.RepositionSwap => BoardOverlayText.SwapCue,
        HexHighlightKind.ValidTarget => CardVerb(
            selectedCard ?? throw new InvalidOperationException("A hex is lit as a target while no card is selected.")),
        _ => throw new ArgumentOutOfRangeException(nameof(highlight), highlight, "Only a lit hex names a move.")
    };

    private static string CardVerb(CardSnapshot card) => card.Profile.CardType switch
    {
        CardType.Unit => BoardOverlayText.DeployCue,
        CardType.Order => BoardOverlayText.CastCue,
        CardType.Banner => BoardOverlayText.AnchorCue,
        CardType.Augment => BoardOverlayText.EquipCue(BadgeText.ForArmamentSlot(CardSlot.OfAugment(card))),
        _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.CardType, "The card is of a type the board doesn't know.")
    };
}
