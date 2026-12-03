using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Battle.Setup;

/// <summary>The passive modifiers of the player's relics, added up in the order the relics are held.</summary>
internal sealed class RelicPassives
{
    private RelicPassives(int maxEnergy) => MaxEnergy = maxEnergy;

    public int BonusEnergyPerPhase { get; private set; }

    public int BonusDrawPerPhase { get; private set; }

    public int MaxEnergy { get; private set; }

    public bool PreserveUnspentEnergy { get; private set; }

    public int FirstKillEnergyBankPerPulse { get; private set; }

    public bool RefundFirstAugmentPerBattle { get; private set; }

    public int StartingCommanderShield { get; private set; }

    public int StartingStars { get; private set; }

    public int StartingConduit { get; private set; }

    public int ConduitOnPolarityShift { get; private set; }

    /// <summary>
    /// Adds up <paramref name="relics"/>' modifiers onto a battle whose energy cap is <paramref name="baseMaxEnergy"/>.
    /// Content validation keeps every modifier from taking anything away, so the sums only grow.
    /// </summary>
    public static RelicPassives Of(IReadOnlyList<RelicDefinition> relics, int baseMaxEnergy)
    {
        var passives = new RelicPassives(baseMaxEnergy);
        foreach (RelicDefinition relic in relics)
        {
            if (relic.Modifiers is not null)
            {
                passives.Add(relic.Modifiers);
            }
        }

        return passives;
    }

    private void Add(RelicPassiveModifiers m)
    {
        BonusEnergyPerPhase += m.Command.BonusEnergyPerPhase;
        BonusDrawPerPhase += m.Command.BonusDrawPerPhase;
        MaxEnergy += m.Command.BonusMaxEnergy;
        PreserveUnspentEnergy |= m.Command.PreserveUnspentEnergy;
        FirstKillEnergyBankPerPulse += m.Command.FirstKillEnergyBankPerPulse;
        RefundFirstAugmentPerBattle |= m.Command.RefundFirstAugmentPerBattle;
        StartingCommanderShield += m.Battle.StartingCommanderShield;
        StartingStars += m.Battle.StartingStars;
        StartingConduit += m.Battle.StartingConduit;
        ConduitOnPolarityShift += m.Battle.ConduitOnPolarityShift;
    }
}
