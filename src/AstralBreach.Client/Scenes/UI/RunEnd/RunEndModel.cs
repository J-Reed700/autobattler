using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>What the run end shows of a finished run.</summary>
/// <param name="BackdropKey">The backdrop's art: the citadel for a won run, otherwise the act the run ended in.</param>
/// <param name="Outcome">The outcome header.</param>
/// <param name="Commander">The commander identity tray.</param>
/// <param name="Telemetry">The expedition score breakdown and telemetry grid.</param>
/// <param name="Debrief">The debrief block.</param>
/// <param name="Trophy">The final boss's cosmetic drop, or null when none dropped.</param>
/// <param name="Relics">The relics recovered.</param>
internal sealed record RunEndModel(
    string BackdropKey,
    RunEndOutcomeModel Outcome,
    RunEndCommanderModel Commander,
    RunEndTelemetryModel Telemetry,
    RunEndDebriefModel Debrief,
    CosmeticDefId? Trophy,
    RunEndRelicsModel Relics);
