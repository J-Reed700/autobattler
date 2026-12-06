using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>What the run end tells its screen, as the screen's public events do.</summary>
/// <param name="PlayAgain">The player pressed NEW EXPEDITION.</param>
/// <param name="ReturnToTitle">The player pressed RETURN TO TITLE.</param>
/// <param name="OpenLeaderboard">The player pressed LEADERBOARD to inspect this run on the leaderboard.</param>
/// <param name="Equip">The player asked to dress the commander in the final boss trophy, or (with null) to empty its slot.</param>
internal sealed record RunEndSignals(
    Action PlayAgain,
    Action ReturnToTitle,
    Action OpenLeaderboard,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> Equip);
