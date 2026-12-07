using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Crosses to the next act. After asking for a relic the transition doesn't offer, visits alternate between
/// claiming one of its relics (then asking again) and passing them all up.
/// </summary>
internal sealed class TransitionVisit(ExplorationContext context)
{
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ActTransitionSnapshot transition = RunPhaseState.Require(snapshot.PhaseState.PendingActTransition, snapshot.Phase);
        RunRecorder recorder = context.Recorder;
        RelicDefId notOffered = context.Picks.RelicNotIn(transition.RelicChoices);
        recorder.Refused($"claim act relic {notOffered} (not offered)", RunOperationError.RelicNotOffered,
            s => s.ClaimActTransitionRelic(notOffered));
        if (_visits++ % 2 == 0 && transition.RelicChoices.Count > 0)
        {
            RelicDefId relic = transition.RelicChoices[_visits % transition.RelicChoices.Count];
            recorder.Do($"claim act relic {relic}", s => s.ClaimActTransitionRelic(relic));
            recorder.Refused($"claim act relic {relic} again", RunOperationError.RelicAlreadyClaimed, s => s.ClaimActTransitionRelic(relic));
        }

        if (transition.CanExtract)
        {
            recorder.Do($"extract victory", s => s.ExtractFromBreachThreshold());
            return;
        }

        recorder.Refused($"extract victory (not allowed)", RunOperationError.ExtractionNotAllowed, s => s.ExtractFromBreachThreshold());
        recorder.Do($"next act", s => s.ProceedToNextAct());
    }
}
