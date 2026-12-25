using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>One commander's drafted run as it goes: the deck and relics it has gathered, its HP and how many fights it has fought.</summary>
internal sealed class DraftRun
{
    private readonly List<BattleDeckCard> _deck;
    private readonly List<RelicDefId> _relics;
    private int _fightsCleared;
    private int _fightsSimulated;
    private long _unattributedDot;

    public DraftRun(IEnumerable<BattleDeckCard> starterDeck, IEnumerable<RelicDefId> startingRelics, int maxHp)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHp);
        _deck = [.. starterDeck];
        _relics = [.. startingRelics];
        MaxHp = maxHp;
        CurrentHp = maxHp;
    }

    public IReadOnlyList<BattleDeckCard> Deck => _deck;

    public IReadOnlyList<RelicDefId> Relics => _relics;

    public int MaxHp { get; }

    public int CurrentHp { get; private set; }

    /// <summary>Takes in how a fight ended: a win leaves the commander the HP it finished with. A lost run ends there, so its HP is never read.</summary>
    public void Record(BattleTrialOutcome outcome)
    {
        _fightsSimulated++;
        _unattributedDot += outcome.Telemetry.UnattributedStatusDamage;

        if (outcome.Won)
        {
            if (outcome.HpLeft < 1 || outcome.HpLeft > outcome.MaxHp)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(outcome),
                    outcome.HpLeft,
                    $"A won fight's remaining HP must be between 1 and its battle Max HP ({outcome.MaxHp}).");
            }

            _fightsCleared++;
            // Temporary in-battle Max HP bonuses do not carry between fights (matching BattleCompletion).
            CurrentHp = Math.Min(MaxHp, outcome.HpLeft);
        }
    }

    public void AddCard(CardDefId cardId, int upgradeLevel, int startingTier) =>
        _deck.Add(new BattleDeckCard(cardId, upgradeLevel, startingTier, EnchantmentId: null, EquippedItemIds: []));

    public void AddRelic(RelicDefId relicId) => _relics.Add(relicId);

    /// <summary>Upgrades a random card that can still be upgraded; a deck with none is left as it is.</summary>
    public void UpgradeRandomCard(DeterministicRng rng)
    {
        List<int> eligibleIndices =
            [.. Enumerable.Range(0, _deck.Count).Where(i => CardInstance.CanBeUpgradedFrom(_deck[i].UpgradeLevel))];

        if (eligibleIndices.Count == 0)
        {
            return;
        }

        int chosenIndex = eligibleIndices[rng.NextInt(eligibleIndices.Count)];
        _deck[chosenIndex] = _deck[chosenIndex] with { UpgradeLevel = CardUpgradeLevel.Upgraded };
    }

    public void RestoreFullHp() => CurrentHp = MaxHp;

    public void HealBetweenFights()
    {
        int healAmount = (int)Math.Round(MaxHp * DraftCampaign.BetweenFightHealFraction);
        CurrentHp = Math.Min(MaxHp, CurrentHp + healAmount);
    }

    /// <summary>How the run ended; the HP it finished with counts only for a run that cleared the whole campaign.</summary>
    public DraftTrialOutcome ToOutcome()
    {
        double finalHpPercent = _fightsCleared >= DraftCampaign.Fights.Length
            ? (CurrentHp * 100.0) / MaxHp
            : 0.0;

        return new DraftTrialOutcome(_fightsCleared, _fightsSimulated, finalHpPercent, _unattributedDot);
    }
}
