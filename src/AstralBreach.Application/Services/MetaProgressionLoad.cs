using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Services;

/// <summary>The player's progress as <see cref="MetaProgression.Load"/> found it.</summary>
/// <param name="Progression">The saved progress, or a fresh one when there was no usable save.</param>
/// <param name="SaveStatus">What the save on disk turned out to be.</param>
/// <param name="Diagnostic">Developer-facing reason the save couldn't be used, for logs; null when it loaded or there was none.</param>
public sealed record MetaProgressionLoad(MetaProgression Progression, SaveLoadStatus SaveStatus, string? Diagnostic);
