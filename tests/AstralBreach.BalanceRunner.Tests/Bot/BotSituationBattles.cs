using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// Battles staged to reach what the progression decks seldom do: a board with no open deploy hex, a command phase
/// between two enemy waves, a self-damage card beside cheap cards the Stars cannot pay for, a Flux weapon with only
/// Swarms to carry it, a swap with no partner but banners, a blitz battle that runs out of time, a command phase that
/// only the play cap ends, dashes with enemies to land among and polarity choices beside shields to top up. Each staging
/// is a deck built for the situation; each battle was picked because the bot meets the situation in it.
/// </summary>
internal static class BotSituationBattles
{
    // A flooded board takes the whole battle to fill, so the commander must outlive it.
    private const int FloodedCommanderMaxHp = 3000;

    private const int FloodedUnitMaxEnergyCost = 3;

    // Upgraded, each copy costs nothing and draws its successor, so the hand never runs dry.
    private const int EndlessDrawCopies = 8;

    private const string EndlessDrawCard = "card_command_overdrive";

    private const int LateAct = 3;

    private const int DeepestBreach = BreachDepthModifiers.MaxBreachDepth;

    private const int EarlyAct = 1;

    private const int MiddleAct = 2;

    private const BattleModeKind Tactical = BattleModeKind.TacticalClash;

    private const BattleModeKind Blitz = BattleModeKind.RealtimeBlitz;

    private static readonly ImmutableArray<string> FloodOrders =
        ["card_phase_step", "card_bone_tide", "card_hive_surge", "card_orbital_impact"];

    private static readonly ImmutableArray<string> BetweenWavesCards =
    [
        "card_aegis_bastion_patch", "card_emergency_repair", "card_starfall_barrage", "card_orbital_impact",
        "card_virulent_burst", "card_stasis_field", "card_kinetic_concussion_wave", "card_kinetic_ram",
        "card_hammer_of_dawn",
    ];

    private static readonly ImmutableArray<string> KineticRamCards = ["card_kinetic_ram"];

    private static readonly ImmutableArray<string> PolarityAndShieldCards =
        ["card_phase_shift", "card_eclipse_solstice_vow", "card_emergency_repair", "card_aegis_bastion_patch"];

    private static readonly ImmutableArray<Battle> Battles =
    [
        new(Staging.FloodedWithBanners, "solarius", "enc_act3_boss_apex_leviathan", DeepestBreach, Tactical, 2),
        new(Staging.FloodedWithBanners, "varek", "enc_act3_boss_apex_leviathan", DeepestBreach, Tactical, 1),
        new(Staging.FloodedWithBanners, "vexia", "enc_act3_boss_apex_leviathan", 0, Tactical, 2),
        new(Staging.FloodedWithBanners, "varek", "enc_act2_boss_eclipse_archon", 0, Blitz, 2),
        new(Staging.FloodedWithUnitsAndBanners, "solarius", "enc_act3_rift_choir", 0, Tactical, 2),
        new(Staging.FloodedWithUnitsAndBanners, "selene", "enc_act3_boss_apex_leviathan", 0, Tactical, 2),
        new(Staging.BetweenWaves, "varek", "enc_02_ambush", 0, Tactical, 3),
        new(Staging.BetweenWaves, "vexia", "enc_02_ambush", 0, Tactical, 1),
        new(Staging.BetweenWaves, "vexia", "enc_02_ambush", 0, Tactical, 2),
        new(Staging.BetweenWaves, "varek", "enc_07_sniper_cordon", 0, Blitz, 3),
        new(Staging.BetweenWaves, "selene", "enc_04_hound_pack", 0, Tactical, 1),
        new(Staging.BetweenWaves, "solarius", "enc_01_skirmish", 0, Tactical, 3),
        new(Staging.BetweenWaves, "kaelen", "enc_03_obsidian_warden", 0, Blitz, 2),
        new(Staging.DarkPact, "varek", "enc_03_obsidian_warden", 0, Blitz, 3),
        new(Staging.DarkPact, "vexia", "enc_02_ambush", 0, Tactical, 1),
        new(Staging.DarkPact, "solarius", "enc_02_ambush", 0, Tactical, 3),
        new(Staging.DarkPact, "solarius", "enc_01_skirmish", 0, Tactical, 3),
        new(Staging.FluxWeaponsOnSwarms, "vexia", "enc_02_ambush", 0, Tactical, 1),
        new(Staging.FluxWeaponsOnSwarms, "vexia", "enc_02_ambush", 0, Tactical, 2),
        new(Staging.MiddleActDeck, "varek", "enc_act2_elite_reactor_wardens", 0, Tactical, 1),
        new(Staging.MiddleActDeck, "varek", "enc_act2_elite_kinetic_breachers", 0, Blitz, 2),
        new(Staging.MiddleActDeck, "varek", "enc_act2_elite_crucible_guard", 5, Blitz, 2),
        new(Staging.EndlessDraw, "varek", "enc_01_skirmish", 1, Tactical, 1),
        new(Staging.KineticRams, "selene", "enc_act1_boss_scrapyard_sovereign", 1, Tactical, 2),
        new(Staging.PolarityAndShields, "vaelis", "enc_act2_elite_reactor_wardens", 1, Tactical, 3),
    ];

    private enum Staging
    {
        FloodedWithBanners,
        FloodedWithUnitsAndBanners,
        BetweenWaves,
        DarkPact,
        FluxWeaponsOnSwarms,
        MiddleActDeck,
        EndlessDraw,
        KineticRams,
        PolarityAndShields,
    }

    public static IEnumerable<BotBattleCase> Cases(IContentCatalog catalog, ProgressionProfileBuilder profiles)
    {
        foreach (Battle battle in Battles)
        {
            CommanderDefinition commander = catalog.GetCommander(new CommanderDefId(battle.Commander));
            EncounterDefinition encounter = catalog.GetEncounter(new EncounterDefId(battle.Encounter));
            ProgressionProfile profile = Staged(battle.Staging, catalog, profiles, commander);
            string key = string.Create(
                CultureInfo.InvariantCulture,
                $"{battle.Staging} | {battle.Commander} | {battle.Encounter} | depth {battle.Depth} | {battle.Mode} | seed {battle.Seed}");
            yield return new BotBattleCase(
                key,
                profile.RequestFor(TrialEncounters.AtTierFloor(encounter, battle.Depth), commander.UnitDefId, battle.Mode, battle.Seed));
        }
    }

    private static ProgressionProfile Staged(
        Staging staging,
        IContentCatalog catalog,
        ProgressionProfileBuilder profiles,
        CommanderDefinition commander) =>
        staging switch
        {
            Staging.FloodedWithBanners => profiles.Build(commander, LateAct) with
            {
                Deck = [.. Banners(catalog).SelectMany(id => new[] { Upgraded(id), Upgraded(id) }), .. FloodOrderCards()],
                CommanderMaxHp = FloodedCommanderMaxHp,
            },
            Staging.FloodedWithUnitsAndBanners => profiles.Build(commander, LateAct) with
            {
                Deck = [.. CheapUnits(catalog).Select(Upgraded), .. Banners(catalog).Select(Upgraded), .. FloodOrderCards()],
                CommanderMaxHp = FloodedCommanderMaxHp,
            },
            Staging.BetweenWaves => WithAdded(profiles.Build(commander, LateAct), BetweenWavesCards.SelectMany(id => new[] { Plain(id), Upgraded(id) })),
            Staging.DarkPact => WithAdded(profiles.Build(commander, EarlyAct), DarkPactCards()),
            Staging.FluxWeaponsOnSwarms => profiles.Build(commander, EarlyAct) with { Deck = FluxWeaponsOnSwarmsDeck() },
            Staging.MiddleActDeck => profiles.Build(commander, MiddleAct),
            Staging.EndlessDraw => profiles.Build(commander, EarlyAct) with
            {
                Deck = [.. Enumerable.Repeat(Upgraded(EndlessDrawCard), EndlessDrawCopies)],
            },
            Staging.KineticRams => WithAdded(profiles.Build(commander, EarlyAct), TwiceEach(KineticRamCards)),
            Staging.PolarityAndShields => WithAdded(profiles.Build(commander, MiddleAct), TwiceEach(PolarityAndShieldCards)),
            _ => throw new ArgumentOutOfRangeException(nameof(staging), staging, "Unknown staging."),
        };

    private static ProgressionProfile WithAdded(ProgressionProfile profile, IEnumerable<BattleDeckCard> cards) =>
        profile with { Deck = [.. profile.Deck, .. cards] };

    // Two drafted copies, then two upgraded, of each card.
    private static IEnumerable<BattleDeckCard> TwiceEach(ImmutableArray<string> cards) =>
        cards.SelectMany(id => new[] { Plain(id), Plain(id), Upgraded(id), Upgraded(id) });

    private static IEnumerable<BattleDeckCard> FloodOrderCards() => FloodOrders.SelectMany(id => new[] { Upgraded(id), Upgraded(id) });

    private static IEnumerable<BattleDeckCard> DarkPactCards() =>
    [
        Plain("card_dark_pact"), Plain("card_dark_pact"), Upgraded("card_dark_pact"),
        Plain("card_hammer_of_dawn"), Upgraded("card_hammer_of_dawn"),
        Plain("card_forge_star_barrage"), Upgraded("card_forge_star_barrage"),
    ];

    private static List<BattleDeckCard> FluxWeaponsOnSwarmsDeck() =>
    [
        Upgraded("card_bone_drone"), Upgraded("card_forge_ember_drone"), Upgraded("card_eclipse_star_moth"),
        Upgraded("card_kinetic_thruster_drone"),
        Plain("card_arm_corona_rod"), Upgraded("card_arm_corona_rod"),
        Plain("card_eclipse_arm_solstice_edge"), Upgraded("card_eclipse_arm_solstice_edge"),
    ];

    private static IEnumerable<string> Banners(IContentCatalog catalog) =>
        CardsInIdOrder(catalog).Where(c => c.Play.CardType == CardType.Banner).Select(c => c.Id.Value);

    private static IEnumerable<string> CheapUnits(IContentCatalog catalog) =>
        CardsInIdOrder(catalog).Where(c => c.Play.CardType == CardType.Unit && c.Cost.Energy <= FloodedUnitMaxEnergyCost).Select(c => c.Id.Value);

    private static IEnumerable<CardDefinition> CardsInIdOrder(IContentCatalog catalog) =>
        catalog.Cards.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal);

    private static BattleDeckCard Plain(string cardId) => BattleDeckCard.Unmodified(new CardDefId(cardId));

    private static BattleDeckCard Upgraded(string cardId) => new(new CardDefId(cardId), CardInstance.UpgradedLevel, null, []);

    private sealed record Battle(Staging Staging, string Commander, string Encounter, int Depth, BattleModeKind Mode, ulong Seed);
}
