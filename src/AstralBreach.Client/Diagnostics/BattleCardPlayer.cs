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
        while (played < GreedyPick.MostPlays && TryPlayOneCard())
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

        foreach (CardSnapshot card in DiagnosticCardPlayOrder.Sort(battle.Deck.Hand))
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

        BattleBoardSnapshot board = _probe.BattleBoard
            ?? throw new SmokeTestFailure("the active run has no battle board");
        foreach (HexCoord hex in TargetCandidates.For(card, before, board))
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
}
