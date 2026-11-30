using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Golden master for battles: every encounter against every commander, autopiloted to the end. Any change
/// to combat behavior changes a hash here; regenerate with ASTRAL_UPDATE_GOLDEN=1 only when the change is intended.
/// </summary>
public sealed class BattleGoldenMasterTests
{
    private const ulong Seed = 0x5EED0001UL;

    [Theory]
    [InlineData(BattleModeKind.TacticalClash)]
    [InlineData(BattleModeKind.RealtimeBlitz)]
    public void EveryEncounterAgainstEveryCommanderPlaysOutAsRecorded(BattleModeKind mode)
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        var factory = new BattleFactory(catalog);
        var lines = new List<string>();

        foreach (EncounterDefinition encounter in catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal))
        {
            foreach (CommanderDefinition commander in catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal))
            {
                BattleSession session = factory.CreateBattle(Setup(catalog, encounter, commander, mode));
                BattleRecord record = BattleAutopilot.Play(session);
                lines.Add(string.Create(
                    CultureInfo.InvariantCulture,
                    $"{encounter.Id} | {commander.Id} | {mode} | seed={Seed:X16} | {record.Describe()}"));
            }
        }

        GoldenFile.AssertMatches($"battles-{mode}", lines);
    }

    private static BattleSetupConfig Setup(
        JsonContentCatalog catalog,
        EncounterDefinition encounter,
        CommanderDefinition commander,
        BattleModeKind mode) =>
        new(
            EncounterId: encounter.Id,
            CommanderUnitId: commander.UnitDefId,
            CommanderCurrentHp: catalog.GetUnit(commander.UnitDefId).BaseStats.MaxHp,
            DeckCardIds: commander.StarterDeckCardIds,
            Seed: Seed,
            Mode: mode,
            RelicIds: [commander.StartingRelicId],
            ActNumber: encounter.ActNumber);
}
