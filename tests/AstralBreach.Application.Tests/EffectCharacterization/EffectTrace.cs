namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>What one effect execution did: how many events it raised and the full text of its outcome.</summary>
internal sealed record EffectTrace(int EventCount, string Text);
