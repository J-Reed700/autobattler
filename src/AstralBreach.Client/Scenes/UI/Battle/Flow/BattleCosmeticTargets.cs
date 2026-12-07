using AstralBreach.Client.Scenes.UI.Battle.Hud;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>Battle UI surfaces styled by the player Commander's equipped cosmetics.</summary>
internal sealed record BattleCosmeticTargets(
    TopBar TopBar,
    CommanderBarkOverlay Barks,
    UnitInspectorPanel Inspector,
    CardHandView Hand);
