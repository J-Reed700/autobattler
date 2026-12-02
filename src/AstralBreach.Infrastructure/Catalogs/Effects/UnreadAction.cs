using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// Stands in for an action that could not be read. It is no real kind, so the effect executor has no rule for it and
/// it can never run; the reader leaves out every step that holds one.
/// </summary>
internal sealed record UnreadAction : UnitAction;
