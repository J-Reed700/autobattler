using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>An attached augment's card: its slot badge and name, the bonuses it adds, and its description.</summary>
/// <param name="Slot">The badge naming the augment's armament slot.</param>
/// <param name="Title">The augment's name, in capitals.</param>
/// <param name="Bonuses">What the augment adds to the unit; null for an augment that adds nothing.</param>
/// <param name="Description">The augment's description; null when it has none.</param>
/// <param name="Accent">The tint of the card's edge and title, from the augment's slot.</param>
internal sealed record ArmamentCardModel(
    DossierBadgeModel Slot,
    string Title,
    string? Bonuses,
    string? Description,
    Color Accent);
