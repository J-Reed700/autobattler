using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks that the passives of relics and items lie where the battle takes them as stated: none takes anything away,
/// and an item's execute threshold stays within the cap the rule keeps.
/// </summary>
internal sealed class PassiveChecks(ValueChecks values)
{
    public void Relic(string at, RelicPassiveModifiers modifiers)
    {
        RelicCommandModifiers command = modifiers.Command;
        RelicBattleModifiers battle = modifiers.Battle;
        NotNegative($"{at}.BonusEnergyPerPhase", command.BonusEnergyPerPhase);
        NotNegative($"{at}.BonusDrawPerPhase", command.BonusDrawPerPhase);
        NotNegative($"{at}.BonusMaxEnergy", command.BonusMaxEnergy);
        NotNegative($"{at}.FirstKillEnergyBankPerPulse", command.FirstKillEnergyBankPerPulse);
        NotNegative($"{at}.StartingCommanderShield", battle.StartingCommanderShield);
        NotNegative($"{at}.StartingEmbers", battle.StartingEmbers);
        NotNegative($"{at}.StartingConduit", battle.StartingConduit);
        NotNegative($"{at}.ConduitOnPolarityShift", battle.ConduitOnPolarityShift);
        values.InRange(
            $"{at}.ShopDiscountPercent",
            modifiers.Run.ShopDiscountPercent is >= 0.0 and <= ShopPricing.MaxDiscount,
            modifiers.Run.ShopDiscountPercent);
    }

    public void Item(string at, ItemPassives passives)
    {
        NotNegative($"{at}.ThornsDamage", passives.ThornsDamage);
        values.InRange(
            $"{at}.ExecuteThresholdPercent",
            passives.ExecuteThresholdPercent is >= 0.0 and <= ItemPassives.MaxExecuteThreshold,
            passives.ExecuteThresholdPercent);
    }

    private void NotNegative(string at, int amount) => values.InRange(at, amount >= 0, amount);
}
