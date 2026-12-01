namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>A kill streak reaching a new tier: its headline and accent, and how hard it punches the camera.</summary>
internal sealed record StreakCallout(string Headline, BattleTone Tone, float CameraPunch);
