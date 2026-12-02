using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Plays cards the way a player does: click a hand card, then click target hexes until the battle accepts one.
/// Affordability and targeting legality stay with the battle screen and the battle itself.
/// </summary>
public sealed class BattleCardPlayer
{
    // Guards against a hand of free cards that never leave play turning one window into an endless loop.
    private const int MaxPlaysPerWindow = 12;

    private readonly BattleScreen _screen;
    private readonly RunProbe _probe;

    public BattleCardPlayer(BattleScreen screen, RunProbe probe)
    {
        _screen = screen ?? throw new ArgumentNullException(nameof(screen));
        _probe = probe ?? throw new ArgumentNullException(nameof(probe));
    }

    /// <summary>Plays cards until none of the hand can be played right now; returns how many were played.</summary>
    public int PlayWhatIsAffordable()
    {
        int played = 0;
        while (played < MaxPlaysPerWindow && TryPlayOneCard())
        {
            played++;
        }

        return played;
    }

    private bool TryPlayOneCard()
    {
        BattleSnapshot? battle = _probe.Battle;
        if (battle is null || battle.Flow.Outcome != BattleOutcome.InProgress)
        {
            return false;
        }

        foreach (CardSnapshot card in PlayOrder(battle.Deck.Hand))
        {
            if (TryPlay(card, battle))
            {
                return true;
            }
        }

        return false;
    }

    private bool TryPlay(CardSnapshot card, BattleSnapshot before)
    {
        _screen.SmokeCancelSelection();
        _screen.SmokeClickCard(card);
        if (!_screen.SmokeIsCardSelected(card))
        {
            // The screen refused the card (not enough energy or stars, or wrong phase).
            return false;
        }

        foreach (HexCoord hex in TargetCandidates.For(card, before))
        {
            _screen.SmokeClickHex(hex);
            if (WasPlayed(card, before))
            {
                return true;
            }
        }

        _screen.SmokeCancelSelection();
        return false;
    }

    private bool WasPlayed(CardSnapshot card, BattleSnapshot before)
    {
        BattleSnapshot? now = _probe.Battle;
        return now is null
            || now.Flow.Outcome != BattleOutcome.InProgress
            || !now.Resources.Energy.Equals(before.Resources.Energy)
            || now.Deck.Hand.All(c => c.InstanceId != card.InstanceId);
    }

    private static IEnumerable<CardSnapshot> PlayOrder(IReadOnlyList<CardSnapshot> hand) =>
        hand.OrderBy(PlayPriority).ThenByDescending(c => c.Profile.Rarity).ThenByDescending(c => c.Cost.Energy.EffectiveCost);

    // Free orders first (they tend to grant energy, stars or cards), then units, because bodies on the board carry
    // the fight through the clash, then augments for those units, then everything else.
    private static int PlayPriority(CardSnapshot card) => card.Profile.CardType switch
    {
        CardType.Order when card.Cost.Energy.EffectiveCost == 0 && !card.Cost.Energy.IsXCost => 0,
        CardType.Unit or CardType.Banner => 1,
        CardType.Augment => 2,
        _ => 3
    };
}
