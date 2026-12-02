namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The primary target, or the acting faction's commander when there is no primary target. A dead primary target
/// chooses nobody rather than the commander.
/// </summary>
public sealed record PrimaryTargetOrCommanderSelector : TargetSelector;
