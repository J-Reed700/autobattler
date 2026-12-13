namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>Post-battle headline summary shown in the Breach Spoils debrief strip and Recount header.</summary>
internal sealed record BattleDebriefModel(
    string? MvpHeadline,
    string? TopEnablerHeadline,
    string? TurningPointCaption,
    string TotalsCaption);
