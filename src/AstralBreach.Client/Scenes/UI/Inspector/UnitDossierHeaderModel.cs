using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A unit dossier's header: the team's accent, the eyebrow over the unit's name, and its portrait.</summary>
/// <param name="Accent">The team's accent, which tints the dossier's top strip.</param>
/// <param name="Eyebrow">The line over the name: the unit's side, tier and movement archetype.</param>
/// <param name="EyebrowInk">The eyebrow's color.</param>
/// <param name="Name">The unit's name.</param>
/// <param name="Portrait">The unit whose portrait the header shows, when the art has one.</param>
/// <param name="Stage">The unit's promotion stage, which picks the portrait the forge baked for it.</param>
internal sealed record UnitDossierHeaderModel(Color Accent, string Eyebrow, Color EyebrowInk, string Name, UnitDefId Portrait, PromotionStage Stage);
