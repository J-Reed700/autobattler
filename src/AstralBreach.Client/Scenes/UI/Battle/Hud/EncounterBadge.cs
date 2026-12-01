namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>A micro-tag beside the encounter's name: its text, its accent, how strongly its pill is filled, and its tooltip if it has one.</summary>
internal sealed record EncounterBadge(string Text, BattleTone Tone, float FillOpacity, string? Tooltip);
