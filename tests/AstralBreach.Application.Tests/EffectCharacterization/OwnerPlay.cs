namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// One production-shaped run of an effect owner: the arena it runs in, and the production call it makes there,
/// which notes what the call reported.
/// </summary>
internal sealed record OwnerPlay(string Label, Func<ArenaRoster> Build, Action<ArenaRoster, PlayNotes> Play);
