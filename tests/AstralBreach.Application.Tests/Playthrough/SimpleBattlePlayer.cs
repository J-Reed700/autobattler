using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>
/// Fights a battle with a fixed routine: each Command Phase it plays the cheapest card it can aim, units and banners
/// first, then augments, then orders, then it runs the Clash Pulse. It stops after a fixed number of pulses, so a stalemate
/// ends the routine rather than the test run.
/// </summary>
internal sealed class SimpleBattlePlayer
{
    private const int MaxPulses = 20;
    private const int MaxPlaysPerCommandPhase = 20;

    private readonly CardTargetPicker _targetPicker;

    public SimpleBattlePlayer(IContentCatalog catalog) => _targetPicker = new CardTargetPicker(catalog);

    public void PlayToCompletion(BattleSession session)
    {
        for (int pulse = 0; pulse < MaxPulses; pulse++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress)
            {
                return;
            }

            if (snapshot.Flow.Phase == BattlePhase.Command)
            {
                PlayCommandPhase(session);
                session.Execute(new StartClashPulseCommand());
            }

            session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
        }
    }

    private void PlayCommandPhase(BattleSession session)
    {
        var skipped = new HashSet<CardInstanceId>();
        for (int step = 0; step < MaxPlaysPerCommandPhase; step++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress || snapshot.Flow.Phase != BattlePhase.Command)
            {
                return;
            }

            CardSnapshot? card = NextCard(snapshot, skipped);
            if (card is null)
            {
                return;
            }

            // A card the game refuses is left in hand for the rest of the phase, like one the player chose not to play.
            PlayDecision decision = _targetPicker.Decide(session, snapshot, card);
            if (!decision.ShouldPlay || !session.Execute(new PlayCardCommand(card.InstanceId, decision.Target)).Succeeded)
            {
                skipped.Add(card.InstanceId);
            }
        }
    }

    private static CardSnapshot? NextCard(BattleSnapshot snapshot, HashSet<CardInstanceId> skipped) =>
        snapshot.Deck.Hand
            .Where(c => !skipped.Contains(c.InstanceId) && c.Cost.HasEnoughEnergy)
            .OrderBy(static c => PlayPriority(c.Profile.CardType))
            .ThenBy(static c => c.Cost.Energy.EffectiveCost)
            .FirstOrDefault();

    private static int PlayPriority(CardType cardType) =>
        cardType switch
        {
            CardType.Unit or CardType.Banner => 0,
            CardType.Augment => 1,
            CardType.Order => 2,
            _ => throw new ArgumentOutOfRangeException(nameof(cardType), cardType, "The test player has no place for this kind of card in its order of play.")
        };
}
