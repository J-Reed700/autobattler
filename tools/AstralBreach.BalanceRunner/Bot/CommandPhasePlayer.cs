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
internal sealed class CommandPhasePlayer(PlayPriority priority, CardTargetChooser targets)
{
    /// <summary>The most cards the bot plays in one command phase.</summary>
    public const int MaxPlaysPerCommandPhase = 24;

    public void Play(BattleSession session, BattleTelemetryCollector collector)
    {
        for (int plays = 0; plays < MaxPlaysPerCommandPhase; plays++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress)
            {
                return;
            }

            var view = new BoardView(snapshot, session.Board);
            bool playedAny = false;
            foreach (CardSnapshot card in priority.Order(snapshot.Deck.Hand.Where(c => c.Cost.IsAffordable), view))
            {
                TargetChoice choice = targets.Choose(card, view);
                if (choice.ShouldPlay && session.Execute(choice.PlayCommandFor(card.InstanceId)).Succeeded)
                {
                    collector.RecordCardPlayed(card.DefId);
                    playedAny = true;
                    break;
                }
            }

            if (!playedAny)
            {
                return;
            }
        }
    }
}
