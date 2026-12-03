using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class UnitTrialRunnerTests
{
    private const int Trials = 3;

    [Fact]
    public void EveryTrialIsCountedOnceInTheLedger()
    {
        EncounterDefinition encounter = GauntletEncounters.Resolve(ShippedContent.Catalog)[0];
        CardDefinition card = ShippedContent.Catalog.Cards.Values.First(c => c.Play.CardType == CardType.Unit && c.Play.DeployUnitDefId.HasValue);
        var entry = new UnitAuditEntry(card, RealBattle.Vaelis, DraftPools.CardsFor(ShippedContent.Catalog, RealBattle.Vaelis));
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, Trials);

        UnitTelemetryLedger ledger = new UnitTrialRunner(ShippedContent.Catalog).Run(
            entry,
            RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, actNumber: 1),
            encounter,
            conditions);

        // The commander is on the opening board of every battle, once.
        Assert.Equal(Trials, ledger.Find(RealBattle.Vaelis.UnitDefId)!.Deployments);
    }
}
