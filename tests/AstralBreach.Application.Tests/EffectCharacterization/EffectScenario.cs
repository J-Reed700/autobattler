namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>One canonical execution: a battle state and the invocation made in it.</summary>
internal sealed record EffectScenario(string Name, ArenaLayout Layout, Func<ArenaRoster, EffectInvocation> Invoke);
