namespace AstralBreach.Domain.Content;

/// <summary>What a relic changes about the Energy and the draws of each command phase; the default changes nothing.</summary>
/// <param name="BonusEnergyPerPhase">The Energy added at the start of each command phase.</param>
/// <param name="BonusDrawPerPhase">The cards added to each command phase's draw.</param>
/// <param name="BonusMaxEnergy">The change to the most Energy the player can hold, which never falls below 1.</param>
/// <param name="PreserveUnspentEnergy">Whether Energy left unspent carries into the next command phase.</param>
/// <param name="FirstKillEnergyBankPerPulse">The Energy banked for the next command phase by the first kill of each pulse.</param>
/// <param name="RefundFirstAugmentPerBattle">Whether the first augment played in a battle gives back an Energy and a card.</param>
public readonly record struct RelicCommandModifiers(
    int BonusEnergyPerPhase = 0,
    int BonusDrawPerPhase = 0,
    int BonusMaxEnergy = 0,
    bool PreserveUnspentEnergy = false,
    int FirstKillEnergyBankPerPulse = 0,
    bool RefundFirstAugmentPerBattle = false);
