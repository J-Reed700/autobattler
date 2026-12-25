using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Economy;

/// <summary>
/// The player's means of command: the energy cards cost, the energy banked for the next Command Phase, the Stars some
/// cards also cost, and the hand the deck deals each phase, with the relic passives that change them.
/// </summary>
internal sealed class CommandEconomy(
    RelicPassives relics,
    BattleRoster roster,
    BattleTimeline timeline,
    DeckAggregate deck,
    IRandomNumberGenerator rng) : IPulseAllowance
{
    public const int OpeningCommandEnergy = 5;
    public const int OpeningHandDrawCount = 6;
    public const int BaseCommandEnergy = 4;
    public const int BaseHandDrawCount = 5;
    public const int DefaultMaxEnergy = 10;

    private bool _firstKillBankedThisPulse;

    public double Energy { get; private set; }

    public int MaxEnergy => relics.MaxEnergy;

    public int BankedForNextPhase { get; private set; }

    public bool FirstAugmentRefundUsed { get; private set; }

    public int Embers { get; private set; } = relics.StartingEmbers;

    /// <summary>
    /// Refills energy and deals a fresh hand for a Command Phase: the opening phase's allowance before the first
    /// pulse, the usual one after. Unspent energy carries over only with a relic
    /// that preserves it; banked energy and the player units' bonuses are added, and the total is capped.
    /// </summary>
    public void BeginCommandPhase()
    {
        bool isOpening = timeline.PulseNumber == 0;
        int baseEnergy = isOpening ? OpeningCommandEnergy : BaseCommandEnergy;
        int baseDraw = isOpening ? OpeningHandDrawCount : BaseHandDrawCount;
        int unitEnergyBonus = roster.GetAlive(Faction.Player).Sum(unit => unit.Definition.Kit.CommandPhaseEnergyBonus);

        double carried = relics.PreserveUnspentEnergy ? Energy : 0.0;
        Energy = Math.Clamp(carried + baseEnergy + relics.BonusEnergyPerPhase + BankedForNextPhase + unitEnergyBonus, 0.0, MaxEnergy);
        BankedForNextPhase = 0;
        deck.DiscardHand();
        deck.Draw(baseDraw + relics.BonusDrawPerPhase, rng);
    }

    /// <summary>A real-time battle starts with <paramref name="startingEnergy"/> and an opening hand, and never has a Command Phase.</summary>
    public void StartRealtime(double startingEnergy)
    {
        Energy = Math.Clamp(startingEnergy + relics.BonusEnergyPerPhase, 0.0, MaxEnergy);
        deck.Draw(OpeningHandDrawCount + relics.BonusDrawPerPhase, rng);
    }

    /// <summary>A real-time hand below its draw size is dealt one card.</summary>
    public void RefillRealtimeHand()
    {
        if (deck.Hand.Count < BaseHandDrawCount + relics.BonusDrawPerPhase)
        {
            deck.Draw(1, rng);
        }
    }

    public void BeginPulse() => _firstKillBankedThisPulse = false;

    public void Add(double delta)
    {
        if (!double.IsFinite(delta) || delta < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Energy delta must be finite and non-negative.");
        }

        Energy = Math.Min(MaxEnergy, Energy + delta);
    }

    /// <summary>Pays <paramref name="cost"/>, which the caller has checked the player can afford.</summary>
    public void Spend(int cost) => Energy = Math.Max(0.0, Energy - cost);

    /// <summary>
    /// Gives the player energy now when they can spend it, in a Command Phase or a real-time battle; in a clash it is
    /// banked, rounded up, for the next Command Phase.
    /// </summary>
    public void AddPlayerEnergy(double amount)
    {
        if (!double.IsFinite(amount) || amount < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Energy amount must be finite and non-negative.");
        }

        if (amount == 0.0)
        {
            return;
        }

        if (timeline.Phase == BattlePhase.Command || timeline.IsRealtime)
        {
            Add(amount);
        }
        else
        {
            BankedForNextPhase = Math.Min(MaxEnergy, BankedForNextPhase + (int)Math.Ceiling(amount));
        }
    }

    /// <summary>Banks energy for the next Command Phase; a real-time battle has none, so there it is given at once.</summary>
    public void Bank(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        if (amount == 0)
        {
            return;
        }

        if (timeline.IsRealtime)
        {
            Add(amount);
        }
        else
        {
            BankedForNextPhase = Math.Min(MaxEnergy, BankedForNextPhase + amount);
        }
    }

    /// <summary>The first enemy to fall in a pulse banks the energy of the player's first-kill relics.</summary>
    public void OnEnemyKilled()
    {
        if (relics.FirstKillEnergyBankPerPulse > 0 && !_firstKillBankedThisPulse)
        {
            _firstKillBankedThisPulse = true;
            Bank(relics.FirstKillEnergyBankPerPulse);
        }
    }

    public const int FirstAugmentRefundEnergy = 1;
    public const int FirstAugmentRefundCards = 1;

    /// <summary>With the relic that refunds it, the battle's first augment gives back 1 energy and a card, once.</summary>
    public bool TryRefundFirstAugment()
    {
        if (!relics.RefundFirstAugmentPerBattle || FirstAugmentRefundUsed)
        {
            return false;
        }

        FirstAugmentRefundUsed = true;
        AddPlayerEnergy(FirstAugmentRefundEnergy);
        DrawCards(FirstAugmentRefundCards);
        return true;
    }

    public void AddEmbers(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Embers += amount;
    }

    /// <summary>Pays <paramref name="amount"/> Stars, which the caller has checked the player can afford.</summary>
    public void SpendEmbers(int amount) => Embers -= amount;

    /// <summary>Deals <paramref name="count"/> cards into the hand, as many as the deck has.</summary>
    public void DrawCards(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (count > 0)
        {
            deck.Draw(count, rng);
        }
    }

    /// <summary>
    /// A fallen unit's card goes back to the deck as the unit's kind decides: to the discard pile, or out of the battle.
    /// Summons, commanders, and direct deployments without a deck card are ignored.
    /// </summary>
    public void ReturnCardOf(Unit fallen) => _ = deck.TryHandleDeployedUnitDeath(fallen.Id, fallen.Definition.Reforming);
}
