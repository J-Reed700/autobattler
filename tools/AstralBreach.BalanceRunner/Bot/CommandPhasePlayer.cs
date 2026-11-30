using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Plays the bot's cards for one command phase, one card per pass. A pass orders the affordable cards in hand by
/// <see cref="PlayPriority"/> and tries each in turn: it plays the first one the targeting chooses to play and the
/// battle accepts, and the next pass starts from the board that play left. The phase ends when a pass plays nothing,
/// the battle ends, or <see cref="MaxPlaysPerCommandPhase"/> cards have been played.
/// </summary>
/// <remarks>
/// The skip set holds the cards the current pass has tried without playing, and a pass leaves out the cards in it, so
/// it guards against trying a card twice in one pass. Today it never leaves a card out: a pass reads the set only when
/// it starts, and by then the set is empty, because it is cleared after every play and a pass that plays nothing ends
/// the phase.
/// </remarks>
internal sealed class CommandPhasePlayer(PlayPriority priority, CardTargetChooser targets)
{
    /// <summary>The most cards the bot plays in one command phase.</summary>
    public const int MaxPlaysPerCommandPhase = 24;

    // A pulse can open with the commander already felled (a doctrine's reaction to a wave arriving, say); the battle
    // reports its defeat at the next tick, so until then the bot has no card to play.
    private static bool HasCommander(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units.Any(u => u.Faction == Faction.Player && u.Profile.UnitClass == UnitClass.Commander);

    public void Play(BattleSession session, BattleTelemetryCollector collector)
    {
        var unplayableThisPass = new HashSet<CardInstanceId>();

        for (int plays = 0; plays < MaxPlaysPerCommandPhase; plays++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress || !HasCommander(snapshot))
            {
                return;
            }

            var view = new BoardView(snapshot, session.Board);
            bool playedAny = false;
            foreach (CardSnapshot card in priority.Order(
                snapshot.Deck.Hand.Where(c => !unplayableThisPass.Contains(c.InstanceId) && c.Cost.IsAffordable), view))
            {
                TargetChoice choice = targets.Choose(card, view);
                if (choice.ShouldPlay && session.Execute(choice.PlayCommandFor(card.InstanceId)).Succeeded)
                {
                    collector.RecordCardPlayed(card.DefId);
                    playedAny = true;
                    unplayableThisPass.Clear();
                    break;
                }

                unplayableThisPass.Add(card.InstanceId);
            }

            if (!playedAny)
            {
                return;
            }
        }
    }
}
