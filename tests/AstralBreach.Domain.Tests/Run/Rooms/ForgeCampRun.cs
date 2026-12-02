using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Starting a run for the forge camp tests: the vanguard commander with a starter deck of one card of each type.</summary>
internal static class ForgeCampRun
{
    /// <summary>A run on <paramref name="map"/> whose deck is a unit, a banner, an order and an augment, in that order.</summary>
    public static RunAggregate Start(ActMap map, ulong seed)
    {
        CommanderDefinition commander = VanguardWorld.Commander(
            [VanguardWorld.UnitCardId, VanguardWorld.BannerCardId, VanguardWorld.OrderCardId, VanguardWorld.AugmentCardId]);
        return TestRuns.Start(commander, map, seed, VanguardWorld.Content(commander, map));
    }
}
