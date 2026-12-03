using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board;

/// <summary>The figures a trait synergy snapshot carries for a side, as the game's own content gives them.</summary>
internal static class TestTraitFigures
{
    public static TraitSynergyFigures For(Faction side) => new(
        Tier1Threshold: 2,
        Tier2Threshold: 4,
        BlightBurnIntervalSeconds: 1,
        BlightStacksShedPerBurn: 1,
        SwarmSummonName: side == Faction.Player ? "Spore Skitterer" : "Swarm Mite");
}
