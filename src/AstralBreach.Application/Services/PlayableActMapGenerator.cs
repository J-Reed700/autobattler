using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Application.Services;

/// <summary>Creates the standard act map generator validated against playable-map rules.</summary>
internal static class PlayableActMapGenerator
{
    public static IActMapGenerator Create() => new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
}
