namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What the combat protocol column shows of the battle mode picked.</summary>
/// <param name="TacticalSelected">Whether Tactical Clash is picked, which lights its button; otherwise Real-Time Blitz's is lit.</param>
/// <param name="Description">What the picked mode plays like.</param>
internal sealed record CombatProtocolModel(bool TacticalSelected, string Description);
