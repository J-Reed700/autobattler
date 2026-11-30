using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.BalanceRunner.Suites;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Runs the suites the options select: Encounters (matrix and commander parity), Units (combat telemetry and outlier
/// detector), Cards (paired A/B marginal power audit) and Drafts (Monte Carlo draft campaign).
/// </summary>
internal static class BalanceSuites
{
    public static void Execute(IContentCatalog catalog, BalanceRunOptions options)
    {
        TextWriter output = Console.Out;
        CommanderRoster roster = CommanderRoster.Resolve(catalog);
        ProgressionScenario scenario = ProgressionScenario.Resolve(catalog);
        var starterKit = new StarterKit(catalog);
        var profiles = new ProgressionProfileBuilder(catalog, scenario, starterKit);

        if (options.Suite is BalanceSuiteKind.Encounters or BalanceSuiteKind.All)
        {
            new EncountersSuite(catalog, roster, profiles, output).Run(options);
        }

        if (options.Suite is BalanceSuiteKind.Units or BalanceSuiteKind.All)
        {
            new UnitsSuite(catalog, roster, profiles, output).Run(options);
        }

        if (options.Suite is BalanceSuiteKind.Cards or BalanceSuiteKind.All)
        {
            new CardsSuite(catalog, roster, profiles, output).Run(options);
        }

        if (options.Suite is BalanceSuiteKind.Drafts or BalanceSuiteKind.All)
        {
            var simulator = new DraftRunSimulator(catalog, DraftWorld.Create(catalog), new DraftedCardUpgrade(catalog), starterKit);
            new DraftsSuite(catalog, roster, simulator, output).Run(options);
        }
    }
}
