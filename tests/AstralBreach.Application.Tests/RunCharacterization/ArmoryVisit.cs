using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Visits an armory relay: after asking for gear and a card it doesn't offer and replicating a card the deck doesn't
/// hold, visits rotate between taking gear, taking a card, replicating a deck card and leaving empty-handed.
/// </summary>
internal sealed class ArmoryVisit(ExplorationContext context)
{
    private const int Options = 4;
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArmoryRelaySnapshot armory = RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveArmory, snapshot.Phase);
        Probe(armory);
        RunRecorder recorder = context.Recorder;
        IReadOnlyList<RunCardSnapshot> deck = snapshot.Inventory.Deck;
        int option = _visits++ % Options;
        if (option == 0 && armory.GearChoices.Count > 0)
        {
            ItemDefId gear = armory.GearChoices[_visits % armory.GearChoices.Count];
            recorder.Do($"armory gear {gear}", s => s.ClaimArmoryGear(gear));
        }
        else if (option == 1 && armory.RequisitionCards.Count > 0)
        {
            CardDefId card = armory.RequisitionCards[_visits % armory.RequisitionCards.Count].CardDefId;
            recorder.Do($"armory card {card}", s => s.ClaimArmoryCard(card));
        }
        else if (option == 2)
        {
            RunCardId card = deck[_visits % deck.Count].RunCardId;
            recorder.Do($"armory replicate card {card}", s => s.ReplicateDeckCardAtArmory(card));
        }
        else
        {
            recorder.Do($"armory leave", s => s.LeaveArmoryRelay());
        }
    }

    private void Probe(ArmoryRelaySnapshot armory)
    {
        RunRecorder recorder = context.Recorder;
        CardDefId card = context.Picks.CardNotIn(armory.RequisitionCards.Select(static c => c.CardDefId));
        RunCardId noCard = ContentPicks.MissingRunCardId;
        if (context.Picks.ItemNotIn(armory.GearChoices) is { } gear)
        {
            recorder.Refused($"armory gear {gear} (not offered)", RunOperationError.ItemNotOffered, s => s.ClaimArmoryGear(gear));
        }

        recorder.Refused($"armory card {card} (not offered)", RunOperationError.CardNotOffered, s => s.ClaimArmoryCard(card));
        recorder.Refused($"armory replicate card {noCard}", RunOperationError.RunCardNotFound, s => s.ReplicateDeckCardAtArmory(noCard));
    }
}
