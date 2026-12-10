using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The units the inspector shows from nine seeded battles: every unit kind (ally, enemy, commander, boss, summoned,
/// banner, legendary hero), every tier a promotion reaches, up to 5, the Skirmisher and Swarm veterans, gear, armaments in every
/// slot, shields, every status a battle leaves standing, a frozen unit, and act 2's sector-scaled enemies. Each unit
/// carries the badges the scenario then clicks, one of each kind of keyword.
/// </summary>
internal sealed class InspectorBattles
{
    private readonly IContentCatalog _catalog;

    public InspectorBattles(IContentCatalog catalog)
    {
        _catalog = catalog;
    }

    /// <summary>Each unit in the order the scene shows them.</summary>
    public IEnumerable<InspectedUnit> All() =>
        Swarm().Concat(Skirmisher()).Concat(Brood()).Concat(Statuses()).Concat(Raiders()).Concat(Gear()).Concat(Hero()).Concat(ActTwo()).Concat(Veterans());

    // A bone drone promoted twice, and a flux battery whose overclocked injector adds haste and attack.
    private IEnumerable<InspectedUnit> Swarm()
    {
        InspectorFight fight = Fight("vaelis", "enc_01_skirmish", 0x5B0A0001UL,
            Plain("card_bone_drone"),
            Plain("card_bone_drone"),
            Plain("card_bone_drone"),
            new BattleDeckCard(new CardDefId("card_flux_battery"), UpgradeLevel: 0, PromotionTiers.Base, EnchantmentId: null, [new ItemDefId("item_overclocked_injector")]),
            Plain("card_aegis_dome"),
            Plain("card_phase_step"));
        fight.Play("card_bone_drone");
        yield return fight.Unit(5, "a bone drone deployed: tier 1, reforming, its mana passive", "★ TIER 1", "SWARM", "REFORMING");
        fight.PlayOn("card_bone_drone", 5);
        yield return fight.Unit(5, "the bone drone promoted to tier 2: a Swarm veteran", "★★ VETERAN");
        fight.PlayOn("card_bone_drone", 5);
        yield return fight.Unit(5, "the bone drone promoted to tier 3: Apex", "★★★ APEX", "[AUGMENT]");
        fight.Play("card_flux_battery");
        yield return fight.Unit(6, "a flux battery carrying an overclocked injector", "SKIRMISHER", "CHRONO");
        yield return fight.Unit(1, "the commander, Vaelis", "AEGIS");
        yield return fight.Unit(2, "a breach trooper: an act 1 enemy", "VANGUARD", "KINETIC");
        yield return fight.Unit(4, "a plasma marksman: it targets the lowest HP");
    }

    // A Skirmisher with tier summaries of its own, promoted and shielded, then promoted again after a pulse.
    private IEnumerable<InspectedUnit> Skirmisher()
    {
        InspectorFight fight = Fight("varek", "enc_01_skirmish", 0x5B0A0002UL,
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_bone_drone"),
            Plain("card_aegis_dome"),
            Plain("card_phase_step"));
        fight.Play("card_kinetic_vector_interceptor");
        yield return fight.Unit(5, "a vector interceptor deployed: tier 1, its ascension previewed");
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        yield return fight.Unit(5, "the interceptor promoted to tier 2: a Skirmisher veteran, Apex next");
        fight.PlayOn("card_aegis_dome", 5);
        yield return fight.Unit(5, "the tier 2 interceptor shielded by an aegis dome");
        fight.ClashToTheEnd();
        yield return fight.Unit(3, "a breach trooper after a pulse: wounded, its mana filling");
        yield return fight.Unit(1, "the commander, Varek, after a pulse");
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        yield return fight.Unit(5, "the shielded interceptor promoted to tier 3: Apex");
    }

    // The act 1 boss's fight: a drone in gilded plate, the drones a hive surge raises, the commander with an aura core,
    // then the boss, its turrets and the turret it drops, shielded and blighted 25 ticks into the first pulse.
    private IEnumerable<InspectedUnit> Brood()
    {
        InspectorFight fight = Fight("kaelen", "enc_act1_boss_scrapyard_sovereign", 0xB2007D01UL,
            Plain("card_hive_surge"),
            Plain("card_bone_drone"),
            Plain("card_aether_surge"),
            Plain("card_aegis_dome"),
            Plain("card_arm_gilded_plate"),
            Plain("card_arm_solar_aura_core"));
        fight.Play("card_aether_surge");
        fight.Play("card_bone_drone");
        fight.Play("card_hive_surge");
        fight.PlayOn("card_arm_gilded_plate", 5);
        fight.PlayOn("card_arm_solar_aura_core", 1);
        yield return fight.Unit(5, "a bone drone in gilded plate: thorns and a shield from its plating slot", "THORNS 3", "[PLATING]");
        yield return fight.Unit(6, "a bone drone the hive surge raised");
        yield return fight.Unit(1, "the commander, Kaelen, with a solar aura core", "[MODULE]", "BLIGHT");
        fight.Clash(25);
        yield return fight.Unit(2, "the act 1 boss 25 ticks in: shielded and blighted", "BULWARK", "FORGE", "BLG 2");
        yield return fight.Unit(3, "a scrap turret: a Swarm unit that anchors, shielded and blighted", "ANCHOR");
        yield return fight.Unit(8, "the scrap turret the boss dropped");
    }

    // Stasis built up to a freeze, then four statuses on one trooper.
    private IEnumerable<InspectedUnit> Statuses()
    {
        InspectorFight fight = Fight("vaelis", "enc_01_skirmish", 0x5B0A0004UL,
            Plain("card_time_fracture"),
            Plain("card_stasis_bolt"),
            Plain("card_soul_harvest"),
            Plain("card_crimson_harvest"),
            Plain("card_eclipse_solar_scourge"),
            Plain("card_emp_barrage"));
        fight.Play("card_time_fracture");
        fight.PlayOn("card_stasis_bolt", 2);
        yield return fight.Unit(2, "a breach trooper frozen by a stasis bolt", "FROZEN");
        fight.Play("card_soul_harvest");
        fight.Play("card_crimson_harvest");
        fight.Play("card_eclipse_solar_scourge");
        yield return fight.Unit(3, "a breach trooper under four statuses", "BRN 3", "BLD 4", "STA 5");
    }

    // A banner, and a raider that phases in to hunt commanders.
    private IEnumerable<InspectedUnit> Raiders()
    {
        InspectorFight fight = Fight("vaelis", "enc_elite_rift_stalkers", 0x5B0A0008UL,
            Plain("card_hardlight_pylon"),
            Plain("card_bone_drone"),
            Plain("card_aegis_dome"),
            Plain("card_phase_step"),
            Plain("card_solar_flare"),
            Plain("card_flux_battery"));
        fight.Play("card_hardlight_pylon");
        yield return fight.Unit(6, "a hardlight pylon: a banner");
        yield return fight.Unit(3, "a void assassin: a phase stalker that hunts commanders", "PHASE STALKER", "REAPER");
    }

    // A railgunner carrying two items, with a glaive in its weapon slot.
    private IEnumerable<InspectedUnit> Gear()
    {
        InspectorFight fight = Fight("vaelis", "enc_01_skirmish", 0x5B0A0005UL,
            new BattleDeckCard(new CardDefId("card_railgunner"), UpgradeLevel: 0, PromotionTiers.Base, EnchantmentId: null, [new ItemDefId("item_vampiric_fang"), new ItemDefId("item_thorns_carapace")]),
            Plain("card_arm_starforged_glaive"),
            Plain("card_seraphina_solar_vanguard"),
            Plain("card_aegis_dome"),
            Plain("card_bone_drone"),
            Plain("card_phase_step"));
        fight.Play("card_railgunner");
        fight.PlayOn("card_arm_starforged_glaive", 5);
        yield return fight.Unit(5, "a railgunner with two items and a starforged glaive", "THORNS 6", "[WEAPON]", "FLUX");
    }

    private IEnumerable<InspectedUnit> Hero()
    {
        InspectorFight fight = Fight("vaelis", "enc_01_skirmish", 0x5B0A0006UL,
            Plain("card_seraphina_solar_vanguard"),
            Plain("card_bone_drone"),
            Plain("card_aegis_dome"),
            Plain("card_phase_step"),
            Plain("card_arm_gilded_plate"),
            Plain("card_solar_flare"));
        fight.Play("card_seraphina_solar_vanguard");
        yield return fight.Unit(5, "Seraphina, a legendary hero", "HERO");
    }

    // The act 2 boss's fight, whose enemies its sector scales up.
    private IEnumerable<InspectedUnit> ActTwo()
    {
        var fight = new InspectorFight(_catalog, WidgetBattle.WithStarterDeck(_catalog, "solarius", "enc_act2_boss_forge_colossus", 0xAC7200B5UL));
        yield return fight.Unit(2, "the act 2 boss, scaled to its sector");
        yield return fight.Unit(3, "a slag juggernaut: an act 2 enemy");
        yield return fight.Unit(4, "an arc conductor: it targets the highest mana");
        yield return fight.Unit(1, "the commander, Solarius");
    }

    // A unit card played on a living copy promotes it with no cap, so an interceptor goes on past Apex. Three plays fit
    // the first turn with an Aether Surge's Energy, and the last two the next.
    private IEnumerable<InspectedUnit> Veterans()
    {
        InspectorFight fight = Fight("varek", "enc_01_skirmish", 0x5B0A0009UL,
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_kinetic_vector_interceptor"),
            Plain("card_aether_surge"));
        fight.Play("card_aether_surge");
        fight.Play("card_kinetic_vector_interceptor");
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        fight.ClashToTheEnd();
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        yield return fight.Unit(5, "the interceptor promoted to tier 4, past Apex");
        fight.PlayOn("card_kinetic_vector_interceptor", 5);
        yield return fight.Unit(5, "the interceptor promoted to tier 5");
    }

    private InspectorFight Fight(string commanderId, string encounterId, ulong seed, params BattleDeckCard[] deck) =>
        new(_catalog, WidgetBattle.Create(_catalog, commanderId, encounterId, deck, seed));

    private static BattleDeckCard Plain(string cardId) => BattleDeckCard.Unmodified(new CardDefId(cardId));
}
