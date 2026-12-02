namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>What the harness needs to fire a trigger: the event it waits for and whose acts it answers.</summary>
internal sealed record TriggerShape(TriggerEvent Event, TriggerFilter Filter);
