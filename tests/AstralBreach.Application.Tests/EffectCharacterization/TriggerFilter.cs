namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>Whose acts a trigger answers, which decides the unit the harness has act.</summary>
internal enum TriggerFilter
{
    /// <summary>Only its owner's.</summary>
    Owner,

    /// <summary>Any unit on its owner's side.</summary>
    Allies,

    /// <summary>Any unit at all; the harness has an enemy of the owner act.</summary>
    Anyone
}
