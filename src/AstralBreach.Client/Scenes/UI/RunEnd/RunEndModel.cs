using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>What the run end shows of a finished run.</summary>
internal sealed record RunEndModel(
    string BackdropKey,
    RunEndOutcomeModel Outcome,
    RunEndCommanderModel Commander,
    RunEndTelemetryModel Telemetry,
    RunEndDebriefModel Debrief,
    CosmeticDefId? Trophy,
    RunEndRelicsModel Relics);
