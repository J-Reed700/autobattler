namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>Where a bark slot sits on the overlay: its horizontal anchor and its offsets from it.</summary>
/// <param name="Anchor">The slot's left and right anchor: 0 for the left edge, 1 for the right.</param>
/// <param name="OffsetLeft">The slot's left edge from its anchor.</param>
/// <param name="OffsetRight">The slot's right edge from its anchor.</param>
/// <param name="OffsetTop">The slot's top edge from the overlay's top.</param>
/// <param name="OffsetBottom">The slot's bottom edge from the overlay's top.</param>
internal readonly record struct BarkSlotBox(float Anchor, float OffsetLeft, float OffsetRight, float OffsetTop, float OffsetBottom);
