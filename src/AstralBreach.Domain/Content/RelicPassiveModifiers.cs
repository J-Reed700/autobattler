namespace AstralBreach.Domain.Content;

public sealed record RelicPassiveModifiers(
    int BonusEnergyPerPhase = 0,
    int BonusDrawPerPhase = 0,
    int BonusMaxEnergy = 0,
    bool PreserveUnspentEnergy = false,
    int StartingCommanderShield = 0,
    int FirstKillEnergyBankPerPulse = 0,
    bool RefundFirstAugmentPerBattle = false,
    double ShopDiscountPercent = 0.0,
    bool UpgradeDraftedUnits = false,
    int StartingStars = 0,
    int StartingConduit = 0,
    int ConduitOnPolarityShift = 0);
