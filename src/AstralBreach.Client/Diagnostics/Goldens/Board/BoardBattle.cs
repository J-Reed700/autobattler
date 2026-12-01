using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The seeded battle the board golden shows: Vaelis's starter deck against the act 1 boss, whose vault brings a boss,
/// a turret, troopers and later breaches, so one battle reaches most of what the board draws.
/// </summary>
internal static class BoardBattle
{
    private const ulong Seed = 0xB0A2D601UL;
    private static readonly EncounterDefId Encounter = new("enc_act1_boss_scrapyard_sovereign");
    private static readonly CommanderDefId Commander = new("vaelis");

    public static BattleSession Create(IContentCatalog catalog)
    {
        EncounterDefinition encounter = catalog.Encounters[Encounter];
        CommanderDefinition commander = catalog.Commanders[Commander];
        var setup = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(encounter.Id, encounter.ActNumber, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
            Commander: new BattleCommanderSetup(
                commander.UnitDefId,
                catalog.Units[commander.UnitDefId].BaseStats.MaxHp,
                MaxHpOverride: null,
                EquippedItemIds: []),
            Deck: commander.StartingKit.DeckCardIds.Select(BattleDeckCard.Unmodified).ToList(),
            RelicIds: [commander.StartingKit.RelicId],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: Seed);
        return new BattleFactory(catalog).CreateBattle(setup);
    }
}
