namespace AstralBreach.Domain.Meta;

/// <summary>Final hull, economy, deck forging, and gear counts of a completed expedition.</summary>
/// <param name="RemainingHp">Commander hull HP when the run ended (0 on defeat).</param>
/// <param name="MaxHp">Commander max hull HP when the run ended.</param>
/// <param name="FinalSalvage">Unspent Salvage carried at run end.</param>
/// <param name="DeckSize">Total cards in the final deck.</param>
/// <param name="UpgradedCards">Cards in the final deck upgraded at least once.</param>
/// <param name="EnchantedCards">Cards in the final deck bearing an enchantment.</param>
/// <param name="EquippedGearCount">Total items equipped across the commander and deck cards.</param>
public sealed record RunPerformance(
    int RemainingHp,
    int MaxHp,
    int FinalSalvage,
    int DeckSize,
    int UpgradedCards,
    int EnchantedCards,
    int EquippedGearCount);
