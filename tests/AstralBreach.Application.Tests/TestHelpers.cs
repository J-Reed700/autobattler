using AstralBreach.Application.Services;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

internal static class TestHelpers
{
    public static readonly UnitDefId CommanderVaelisId = new("commander_vaelis");
    public static readonly EncounterDefId SkirmishEncounterId = new("enc_01_skirmish");
    public static readonly EncounterDefId AmbushEncounterId = new("enc_02_ambush");
    public static readonly EncounterDefId BossEncounterId = new("enc_03_obsidian_warden");

    public static string ResolveDataDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string candidate = Path.Combine(dir.FullName, "data");
            if (File.Exists(Path.Combine(candidate, "units.json")))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not locate 'data/units.json' walking up from '{AppContext.BaseDirectory}'.");
    }

    public static JsonContentCatalog LoadRealCatalog()
    {
        JsonContentCatalog catalog = JsonContentCatalog.LoadFromDirectory(ResolveDataDirectory());
        ContentValidator.CreateDefault().Validate(catalog).ThrowIfInvalid();
        return catalog;
    }

    public static IReadOnlyList<CardDefId> BuildVaelisStarterDeck() =>
    [
        new("card_aegis_bulwark"),
        new("card_aegis_bulwark"),
        new("card_flux_battery"),
        new("card_railgunner"),
        new("card_bone_drone"),
        new("card_bone_drone"),
        new("card_hardlight_pylon"),
        new("card_hardlight_link"),
        new("card_shield_reflect"),
        new("card_aegis_dome"),
        new("card_stasis_bolt"),
        new("card_phase_step")
    ];

    public static BattleSession CreateVaelisSession(
        JsonContentCatalog catalog,
        EncounterDefId encounterId,
        IReadOnlyList<CardDefId>? deckCardIds = null,
        ulong seed = 12345UL,
        BattleModeKind mode = BattleModeKind.TacticalClash,
        int commanderStartingHp = 80,
        IReadOnlyList<RelicDefId>? relicIds = null)
    {
        var factory = new BattleFactory(catalog);
        var config = new BattleSetupConfig(
            EncounterId: encounterId,
            CommanderUnitId: CommanderVaelisId,
            CommanderCurrentHp: commanderStartingHp,
            DeckCardIds: deckCardIds ?? BuildVaelisStarterDeck(),
            Seed: seed,
            Mode: mode,
            RelicIds: relicIds);

        return factory.CreateBattle(config);
    }
}
