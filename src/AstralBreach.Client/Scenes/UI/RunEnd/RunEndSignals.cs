using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>What the run end tells its screen, as the screen's public events do.</summary>
internal sealed record RunEndSignals(
    Action PlayAgain,
    Action ReturnToTitle,
    Action OpenLeaderboard,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> Equip);
