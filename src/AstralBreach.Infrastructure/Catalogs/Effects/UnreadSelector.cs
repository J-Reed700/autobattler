using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// Stands in for a target selector that could not be read. It is no real kind, so the effect executor has no rule for it and
/// it can never run; the reader leaves out every step that holds one.
/// </summary>
internal sealed record UnreadSelector : TargetSelector;
