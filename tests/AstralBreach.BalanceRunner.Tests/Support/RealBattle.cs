using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Support;

/// <summary>
/// Battles fought with the shipped content, for the tests that need a <see cref="BattleTrialOutcome"/>: its telemetry can only
/// be recorded from a real battle, so the tests take one and set the figures they care about on a copy. Every call fights
/// the battle again, so tests that run in parallel never share a telemetry collector.
/// </summary>
internal static class RealBattle
{
    public const BattleModeKind Mode = BattleModeKind.TacticalClash;

    public const int Depth = 1;

    // A battle in which statuses did damage that no unit's own attacks account for; the tests that sum that figure need it above zero.
    private const int DotBattleEncounterIndex = 1;
    private const ulong DotBattleSeed = 10;

    private static readonly CommanderDefinition Commander = ShippedContent.Catalog.GetCommander(new CommanderDefId("vaelis"));

    private static readonly ProgressionProfileBuilder Profiles = new(
        ShippedContent.Catalog,
        ProgressionScenario.Resolve(ShippedContent.Catalog),
        new StarterKit(ShippedContent.Catalog));

    public static CommanderDefinition Vaelis => Commander;

    public static ProgressionProfileBuilder ProfileBuilder => Profiles;

    /// <summary>A freshly fought battle that has unattributed status damage.</summary>
    /// <exception cref="InvalidOperationException">The content changed so that the battle no longer has any.</exception>
    public static BattleTrialOutcome Fought()
    {
        BattleTrialOutcome battle = Fight(GauntletEncounters.Resolve(ShippedContent.Catalog)[DotBattleEncounterIndex], DotBattleSeed);
        return battle.Telemetry.UnattributedStatusDamage > 0
            ? battle
            : throw new InvalidOperationException("The fixture battle has no unattributed status damage any more; pick another encounter or seed.");
    }

    /// <summary>A copy of a freshly fought battle with the figures the test sets.</summary>
    public static BattleTrialOutcome Outcome(bool won, int hpLeft, int maxHp, double hpLeftPercent, int pulses) =>
        Fought() with { Won = won, HpLeft = hpLeft, MaxHp = maxHp, HpLeftPercent = hpLeftPercent, Pulses = pulses };

    /// <summary>The battle the commander fights against <paramref name="encounter"/> with its first act's deck.</summary>
    public static BattleTrialOutcome Fight(EncounterDefinition encounter, ulong seed) =>
        BotBattleRunner.Run(
            ShippedContent.Catalog,
            Profiles.Build(Commander, actNumber: 1).RequestFor(TrialEncounters.AtTierFloor(encounter, Depth), Commander.UnitDefId, Mode, seed));
}
