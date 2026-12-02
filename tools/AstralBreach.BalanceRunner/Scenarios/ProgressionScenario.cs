using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>
/// The content a commander is assumed to have collected by the second and third act: cards and a rare relic that
/// belong to the commander, and the boss relics and items that every commander shares. Resolving it checks that the
/// catalog defines each one, so a renamed or removed id stops the run instead of quietly changing a scenario.
/// </summary>
internal sealed class ProgressionScenario
{
    private static readonly FrozenDictionary<CommanderDefId, CommanderProgressionAdditions> CuratedAdditions =
        new Dictionary<CommanderDefId, CommanderProgressionAdditions>
        {
            [new("vaelis")] = new(
                Act2Cards: [new("card_arc_sentinel"), new("card_mana_relay")],
                Act2RareRelic: new("astral_capacitor"),
                Act3Cards: [new("card_seraphina_solar_vanguard"), new("card_orbital_lance")]),
            [new("kaelen")] = new(
                Act2Cards: [new("card_ossuary_behemoth"), new("card_plague_miasma")],
                Act2RareRelic: new("blood_furnace"),
                Act3Cards: [new("card_morthos_ossuary_sovereign"), new("card_bone_tide")]),
            [new("vexia")] = new(
                Act2Cards: [new("card_time_fracture"), new("card_reapers_toll")],
                Act2RareRelic: new("hourglass_scythe"),
                Act3Cards: [new("card_vex9_rift_phantom"), new("card_chronos4_temporal_archon")]),
            [new("solarius")] = new(
                Act2Cards: [new("card_celestial_hoard"), new("card_forge_star_cannon")],
                Act2RareRelic: new("celestial_crucible"),
                Act3Cards: [new("card_forge_solar_titan"), new("card_starfall_barrage")]),
            [new("selene")] = new(
                Act2Cards: [new("card_eclipse_pyromancer"), new("card_corona_detonation")],
                Act2RareRelic: new("eclipse_diadem"),
                Act3Cards: [new("card_eclipse_astral_oracle"), new("card_twilight_ascension")]),
            [new("varek")] = new(
                Act2Cards: [new("card_arm_inertial_plating"), new("card_orbital_impact")],
                Act2RareRelic: new("seismic_gyroscope"),
                Act3Cards: [new("card_kinetic_apex_valkyrie"), new("card_momentum_overdrive")])
        }.ToFrozenDictionary();

    private ProgressionScenario()
    {
    }

    /// <summary>The boss relic every commander holds from the second act on.</summary>
    public RelicDefId Act2BossRelicId { get; } = new("astral_reactor");

    /// <summary>The boss relic every commander holds in the third act.</summary>
    public RelicDefId Act3BossRelicId { get; } = new("astral_crown");

    /// <summary>The item the commander equips from the second act on.</summary>
    public ItemDefId Act2ItemId { get; } = new("item_aegis_core");

    /// <summary>The second item the commander equips in the third act.</summary>
    public ItemDefId Act3SecondItemId { get; } = new("item_flux_amplifier");

    /// <summary>The scenario as <paramref name="catalog"/> defines it; an id the catalog lacks throws.</summary>
    public static ProgressionScenario Resolve(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var scenario = new ProgressionScenario();
        foreach (CommanderProgressionAdditions additions in CuratedAdditions.Values)
        {
            Require(
                catalog,
                cardIds: [.. additions.Act2Cards, .. additions.Act3Cards],
                relicIds: [additions.Act2RareRelic],
                itemIds: []);
        }

        Require(
            catalog,
            cardIds: [],
            relicIds: [scenario.Act2BossRelicId, scenario.Act3BossRelicId],
            itemIds: [scenario.Act2ItemId, scenario.Act3SecondItemId]);
        return scenario;
    }

    /// <summary>What <paramref name="commanderId"/> gains in the later acts; a commander without additions throws.</summary>
    public static CommanderProgressionAdditions AdditionsFor(CommanderDefId commanderId) =>
        CuratedAdditions.TryGetValue(commanderId, out CommanderProgressionAdditions? additions)
            ? additions
            : throw new KeyNotFoundException($"The balance scenario has no progression additions for commander '{commanderId}'.");

    /// <summary>Checks that the catalog defines each id; one it lacks throws.</summary>
    private static void Require(
        IContentCatalog catalog,
        IEnumerable<CardDefId> cardIds,
        IEnumerable<RelicDefId> relicIds,
        IEnumerable<ItemDefId> itemIds)
    {
        foreach (CardDefId cardId in cardIds)
        {
            catalog.GetCard(cardId);
        }

        foreach (RelicDefId relicId in relicIds)
        {
            catalog.GetRelic(relicId);
        }

        foreach (ItemDefId itemId in itemIds)
        {
            catalog.GetItem(itemId);
        }
    }
}
