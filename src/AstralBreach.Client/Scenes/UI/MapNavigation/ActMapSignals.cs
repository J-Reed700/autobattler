using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What the act map tells its screen, as the screen's public events do, and the toast's dismissal.</summary>
/// <param name="SelectNode">The player clicked the medallion of this node.</param>
/// <param name="ViewDeck">The player pressed the deck button.</param>
/// <param name="ToggleMode">The player pressed the mode pill.</param>
/// <param name="SaveAndReturnToTitle">The player pressed MENU.</param>
/// <param name="DismissToast">The player pressed the toast's ✕.</param>
/// <param name="AwakenActBoss">The player pressed the Awakened Boss pact button on the Boss Dossier.</param>
internal sealed record ActMapSignals(
    Action<MapNodeId> SelectNode,
    Action ViewDeck,
    Action ToggleMode,
    Action SaveAndReturnToTitle,
    Action DismissToast,
    Action AwakenActBoss);
