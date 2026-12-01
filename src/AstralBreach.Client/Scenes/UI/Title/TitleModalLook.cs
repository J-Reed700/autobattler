using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>How one of the title's modals looks.</summary>
/// <param name="Name">The overlay's node name.</param>
/// <param name="ZIndex">How far above the title (and the other modal) the overlay draws.</param>
/// <param name="CardHeight">The modal card's least height; every modal card is 920 wide.</param>
/// <param name="Border">The modal card's border.</param>
/// <param name="Accent">The strip across the card's top and the header's accent.</param>
/// <param name="Separation">The gap between the sections of the card's column.</param>
internal sealed record TitleModalLook(string Name, int ZIndex, float CardHeight, Color Border, Color Accent, int Separation);
