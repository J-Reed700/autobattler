using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What the title tells its screen, as the screen's public events do.</summary>
/// <param name="StartRun">The player pressed EMBARK: the commander, battle mode, seed and Breach Depth to start a run with.</param>
/// <param name="ContinueRun">The player pressed CONTINUE SAVED RUN.</param>
/// <param name="OpenLeaderboard">The player pressed LEADERBOARD.</param>
/// <param name="Dress">
/// The player pressed EQUIP or UNEQUIP in the wardrobe: the commander, the slot, and the cosmetic to wear there, or null
/// to empty it.
/// </param>
internal sealed record TitleSignals(
    Action<CommanderDefId, BattleModeKind, ulong, int> StartRun,
    Action ContinueRun,
    Action OpenLeaderboard,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> Dress);
