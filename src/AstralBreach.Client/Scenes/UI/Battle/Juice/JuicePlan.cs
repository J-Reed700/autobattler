using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// What the screen plays for a batch of battle events, in this order: the toasts, a kill streak's camera punch, the
/// moment callout, a boss's entrance taunt, the commander's bark and the sound cues; and the kill streak the batch
/// leaves, for the next batch of the pulse to carry on.
/// </summary>
/// <param name="Toasts">Each legendary hero deployed, in turn.</param>
/// <param name="CameraPunch">The strength of a kill streak's camera punch, if one was called.</param>
/// <param name="Callout">The one moment callout the batch earns, if any.</param>
/// <param name="BossTaunt">The boss that arrived, whose entrance taunt plays.</param>
/// <param name="Bark">What the commander barks about, if anything.</param>
/// <param name="Sounds">The sound cues, at most one of each.</param>
/// <param name="Streak">The clash pulse's kill streak after the batch, the tier the batch reached marked called.</param>
internal sealed record JuicePlan(
    IReadOnlyList<string> Toasts,
    float? CameraPunch,
    MomentCue? Callout,
    BossArrival? BossTaunt,
    CommanderBarkOverlay.BarkTrigger? Bark,
    IReadOnlyList<SfxCueId> Sounds,
    KillStreak Streak);
