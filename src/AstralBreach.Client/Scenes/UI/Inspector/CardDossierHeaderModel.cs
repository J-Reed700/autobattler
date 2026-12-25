using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A card dossier's header: its costs, the eyebrow over its name, and the unit it deploys.</summary>
/// <param name="Accent">The card type's accent, which tints the dossier's top strip.</param>
/// <param name="Cost">The Energy cost in the cost square.</param>
/// <param name="EmberCost">The Ember cost pill; null for a card that costs no Embers.</param>
/// <param name="Eyebrow">The line over the name: the card's type or armament slot, and whether it is a hero's.</param>
/// <param name="EyebrowInk">The eyebrow's color.</param>
/// <param name="Name">The card's name, with its upgrade level.</param>
/// <param name="Portrait">The unit the card deploys, whose portrait shows under the header; null for a card that deploys none.</param>
internal sealed record CardDossierHeaderModel(
    Color Accent,
    EnergyCostSnapshot Cost,
    CardEmberCost? EmberCost,
    string Eyebrow,
    Color EyebrowInk,
    string Name,
    UnitDefId? Portrait);
