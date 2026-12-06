using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>What the act transition tells its screen, as the screen's public events do.</summary>
/// <param name="ClaimRelic">The player pressed CLAIM RELIC on the boss relic with this id.</param>
/// <param name="Proceed">The player pressed ADVANCE TO NEXT ACT or DESCEND INTO MYTHIC BREACH.</param>
/// <param name="Extract">The player pressed EXTRACT · CLAIM VICTORY at the Act 3 Breach Threshold.</param>
/// <param name="Equip">The player asked to dress the commander in the boss trophy, or (with null) to empty its slot.</param>
internal sealed record ActTransitionSignals(
    Action<RelicDefId> ClaimRelic,
    Action Proceed,
    Action Extract,
    Action<CommanderDefId, CosmeticSlot, CosmeticDefId?> Equip);
