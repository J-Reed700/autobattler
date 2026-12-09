using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A unit dossier's header: the team's accent, the eyebrow over the unit's name, its portrait, and commander cosmetics.</summary>
/// <param name="Accent">The team's accent, which tints the dossier's top strip.</param>
/// <param name="Eyebrow">The line over the name: the unit's side, tier and movement archetype.</param>
/// <param name="EyebrowInk">The eyebrow's color.</param>
/// <param name="Name">The unit's name.</param>
/// <param name="Portrait">The unit whose portrait the header shows, when the art has one.</param>
/// <param name="Stage">How far promoted the unit shows, which picks the portrait the forge baked for it.</param>
/// <param name="Cosmetics">Equipped cosmetics for the player's Commander, or empty for any other unit.</param>
internal sealed record UnitDossierHeaderModel(
    Color Accent,
    string Eyebrow,
    Color EyebrowInk,
    string Name,
    UnitDefId Portrait,
    PromotionStage Stage,
    CommanderCosmeticLook Cosmetics);
