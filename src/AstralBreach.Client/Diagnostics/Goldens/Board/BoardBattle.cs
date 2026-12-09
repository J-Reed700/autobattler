using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The seeded battles the board golden shows: Vaelis's starter deck against the act 1 boss, whose vault brings a boss,
/// a turret, troopers and later breaches, so one battle reaches most of what the board draws; then the same deck and
/// seed against an Act 4 boss, bound afresh in that act's theme. Both are fought on the Colossal 9x7 board.
/// </summary>
internal static class BoardBattle
{
    private const ulong Seed = 0xB0A2D601UL;
    private static readonly EncounterDefId Encounter = new("enc_act1_boss_scrapyard_sovereign");
    private static readonly CommanderDefId Commander = new("vaelis");

    /// <summary>The Act 4 boss whose battle is fought on the Colossal 9x7 board.</summary>
    public static EncounterDefId ColossalEncounter { get; } = new("enc_act4_boss_sol_maw");

    public static BattleSession Create(IContentCatalog catalog) => Against(catalog, catalog.Encounters[Encounter]);

    /// <summary>The battle against <see cref="ColossalEncounter"/>.</summary>
    /// <exception cref="InvalidOperationException">That boss is no longer fought on the Colossal board, so the scenario lost its way.</exception>
    public static BattleSession CreateColossal(IContentCatalog catalog)
    {
        EncounterDefinition encounter = catalog.Encounters[ColossalEncounter];
        return encounter.BoardLayout == BattlefieldLayout.Colossal9x7
            ? Against(catalog, encounter)
            : throw new InvalidOperationException($"{encounter.Id} is fought on the {encounter.BoardLayout} board, not the Colossal one.");
    }

    private static BattleSession Against(IContentCatalog catalog, EncounterDefinition encounter)
    {
        CommanderDefinition commander = catalog.Commanders[Commander];
        var setup = new BattleSetupConfig(
            Encounter: new BattleEncounterSetup(encounter.Id, encounter.ActNumber, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
            Commander: new BattleCommanderSetup(
                commander.UnitDefId,
                catalog.Units[commander.UnitDefId].BaseStats.MaxHp,
                RunMaxHp: null,
                EquippedItemIds: []),
            Deck: commander.StartingKit.DeckCardIds.Select(BattleDeckCard.Unmodified).ToList(),
            RelicIds: [commander.StartingKit.RelicId],
            Mode: BattleModeKind.TacticalClash,
            PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
            Seed: Seed);
        return new BattleFactory(catalog).CreateBattle(setup);
    }
}
