using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class UnitAuditRunnerTests
{
    private const int Trials = 3;

    [Fact]
    public void EveryEntryAndEveryEncounterContributesItsTrialsToTheLedger()
    {
        ImmutableArray<EncounterDefinition> gauntlet = [.. GauntletEncounters.Resolve(ShippedContent.Catalog).Take(2)];
        ImmutableArray<CardDefId> draftPool = DraftPools.CardsFor(ShippedContent.Catalog, RealBattle.Vaelis);
        UnitAuditEntry[] entries =
        [
            .. ShippedContent.Catalog.Cards.Values
                .Where(c => c.Play.CardType == CardType.Unit && c.Play.DeployUnitDefId.HasValue)
                .Take(2)
                .Select(card => new UnitAuditEntry(card, RealBattle.Vaelis, draftPool))
        ];
        var conditions = new TrialConditions(RealBattle.Mode, RealBattle.Depth, Trials);

        UnitTelemetryLedger ledger = new UnitAuditRunner(ShippedContent.Catalog, RealBattle.ProfileBuilder).Run(entries, gauntlet, conditions);

        var trials = new UnitTrialRunner(ShippedContent.Catalog);
        UnitTelemetryLedger expected = UnitTelemetryLedger.Sum(
            entries.SelectMany(entry => gauntlet.Select(encounter =>
                trials.Run(entry, RealBattle.ProfileBuilder.Build(RealBattle.Vaelis, encounter.ActNumber), encounter, conditions))));

        // The commander is on the opening board of every battle, once, whichever entry and encounter the battle belongs to.
        Assert.Equal(entries.Length * gauntlet.Length * Trials, ledger.Find(RealBattle.Vaelis.UnitDefId)!.Deployments);
        foreach (UnitDefId unit in entries.Select(e => e.Card.Play.DeployUnitDefId!.Value).Append(RealBattle.Vaelis.UnitDefId))
        {
            Assert.Equal(expected.Find(unit)!.Deployments, ledger.Find(unit)!.Deployments);
            Assert.Equal(expected.Find(unit)!.TotalDamageDealt, ledger.Find(unit)!.TotalDamageDealt);
        }
    }
}
