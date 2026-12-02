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
    /// Each relic's change to the cap is applied in turn and the cap never drops below 1 on the way, so the order of
    /// the relics can matter. A relic's starting Stars and Conduit count only when positive.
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
        MaxEnergy = Math.Max(1, MaxEnergy + m.Command.BonusMaxEnergy);
        PreserveUnspentEnergy |= m.Command.PreserveUnspentEnergy;
        FirstKillEnergyBankPerPulse += m.Command.FirstKillEnergyBankPerPulse;
        RefundFirstAugmentPerBattle |= m.Command.RefundFirstAugmentPerBattle;
        StartingCommanderShield += m.Battle.StartingCommanderShield;
        StartingStars += Math.Max(0, m.Battle.StartingStars);
        StartingConduit += Math.Max(0, m.Battle.StartingConduit);
        ConduitOnPolarityShift += Math.Max(0, m.Battle.ConduitOnPolarityShift);
    }
}
