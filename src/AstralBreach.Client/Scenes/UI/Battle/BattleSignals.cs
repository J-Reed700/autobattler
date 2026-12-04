using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>What the battle screen tells the game, as the screen's public events do.</summary>
/// <param name="ViewDeckRequested">The player opened the deck.</param>
/// <param name="ReturnToMapRequested">The battle left no reward, or the player settled it: the run goes back to its map.</param>
/// <param name="RunEndedRequested">The battle ended the act or the run.</param>
/// <param name="SaveAndMenuRequested">The player asked to save and go to the menu.</param>
/// <param name="EquipCosmeticRequested">The player put on, or took off, the cosmetic the battle dropped.</param>
internal sealed record BattleSignals(
    Action ViewDeckRequested,
    Action ReturnToMapRequested,
    Action RunEndedRequested,
    Action SaveAndMenuRequested,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> EquipCosmeticRequested);
