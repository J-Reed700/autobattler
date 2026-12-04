using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Bot;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests;

public sealed class BattleTelemetryCollectorTests
{
    [Fact]
    public void OnlyStatusDamageWithOrWithoutSourceCountsAsUnattributedStatusDamage()
    {
        BoardView view = StagedBattle.With("card_aegis_bulwark").View();
        var collector = new BattleTelemetryCollector(view.Snapshot);
        UnitId enemyId = view.Enemies[0].Id;
        HexCoord enemyHex = view.Enemies[0].Position;

        collector.Observe(
        [
            new DamageDealtEvent(1, SourceId: null, enemyId, enemyHex, new LandedDamage(12, 0, 12, DamageType.True, DamageOrigin.BlightDetonation, false, false)),
            new DamageDealtEvent(2, SourceId: null, enemyId, enemyHex, new LandedDamage(9, 0, 9, DamageType.Kinetic, DamageOrigin.Collision, false, false)),
            new DamageDealtEvent(3, SourceId: null, enemyId, enemyHex, new LandedDamage(7, 0, 7, DamageType.True, DamageOrigin.BlightBurn, false, false)),
        ]);

        Assert.Equal(7, collector.UnattributedStatusDamage);
    }
}
