using AstralBreach.Application.Validation;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Damage written into copies of the real content files, as an author might make it. Each effect defect, each key
/// an entry does not have, and each defect in an entry's references and lists (a reference that is blank or names
/// nothing, a list left out, a rule about the entry's shape) must come back as a problem naming the file, the
/// owning entry and the field, never as an exception and never loading quietly. <see cref="ContentEntryDamageTests"/>
/// damages the rest of an entry's fields. A key repeated outside effect JSON (D12) still stops the load, naming the
/// file and the JSON path; it never loads quietly either.
/// </summary>
public sealed class ContentDamageTests
{
    private const string Hook = "cards.json card_gravity_hook";
    private const string HookAt = "cards.json: Cards[card_gravity_hook].OrderEffects";
    private const string Railgunner = "cards.json card_railgunner";
    private const string RailgunnerAt = "cards.json: Cards[card_railgunner]";
    private const string Repair = "cards.json card_emergency_repair";
    private const string RepairAt = "cards.json: Cards[card_emergency_repair].OrderEffects[3].Actions[0].Modifier";
    private const string Lancer = "units.json kinetic_grav_lancer";
    private const string LancerAt = "units.json: Units[kinetic_grav_lancer].ActiveAbility";
    private const string Warden = "units.json kinetic_impact_warden";
    private const string WardenAt = "units.json: Units[kinetic_impact_warden].ActiveAbility.Effects[0]";
    private const string Drop = "augments.json innate_boss_scrap_turret_drop";
    private const string DropAt = "augments.json: Augments[innate_boss_scrap_turret_drop]";
    private const string Pylon = "units.json hardlight_pylon";
    private const string PylonAt = "units.json: Units[hardlight_pylon]";
    private const string Core = "relics.json vanguard_core";
    private const string CoreAt = "relics.json: Relics[vanguard_core]";
    private const string Skirmish = "encounters.json enc_01_skirmish";
    private const string SkirmishAt = "encounters.json: Encounters[enc_01_skirmish]";
    private const string Vaelis = "commanders.json vaelis";
    private const string VaelisAt = "commanders.json: Commanders[vaelis]";
    private const string Monolith = "events.json evt_fractured_monolith";
    private const string MonolithAt = "events.json: AnomalyEvents[evt_fractured_monolith]";
    private const string Step = "{ \"kind\": \"drawCards\", \"cards\": 1 }";
    private const string NoneOfOne = ": '0, under the minimum of 1'";

    [Theory]
    // D01 unknown step kind
    [InlineData(Hook + " set /orderEffects/0/kind \"targetted\"", "UnknownEffectKind at " + HookAt + "[0].Kind: 'targetted'")]
    // D02 unknown selector kind
    [InlineData(Hook + " set /orderEffects/0/targets/kind \"primeTarget\"", "UnknownEffectKind at " + HookAt + "[0].Targets.Kind: 'primeTarget'")]
    // D03 unknown action kind
    [InlineData(Hook + " set /orderEffects/0/actions/0/kind \"yank\"", "UnknownEffectKind at " + HookAt + "[0].Actions[0].Kind: 'yank'")]
    // D04 unknown amount kind
    [InlineData(Hook + " set /orderEffects/0/actions/1/amount/kind \"fluxScaling\"", "UnknownEffectKind at " + HookAt + "[0].Actions[1].Amount.Kind: 'fluxScaling'")]
    // D05 unknown rider kind
    [InlineData(Hook + " set /orderEffects/0/riders/0/kind \"statusOnStrike\"", "UnknownEffectKind at " + HookAt + "[0].Riders[0].Kind: 'statusOnStrike'")]
    // D06 a required field missing (damageType)
    [InlineData(Hook + " remove /orderEffects/0/actions/1/damageType", "MissingEffectField at " + HookAt + "[0].Actions[1].DamageType")]
    // D07 a field the kind lacks (radius on damage)
    [InlineData(Hook + " set /orderEffects/0/actions/1/radius 2", "UnknownField at " + HookAt + "[0].Actions[1].Radius: 'radius'")]
    // D08 the wrong JSON type (distance as text)
    [InlineData(Hook + " set /orderEffects/0/actions/0/distance \"2\"", "WrongEffectFieldType at " + HookAt + "[0].Actions[0].Distance: '\"2\"'")]
    // D09 an empty step list on an ability
    [InlineData(Lancer + " set /activeAbility/effects []", "TooFewEntries at " + LancerAt + ".Effects" + NoneOfOne)]
    // D10 an unknown status name
    [InlineData(Hook + " set /orderEffects/0/riders/0/status \"Frozen\"", "WrongEffectFieldType at " + HookAt + "[0].Riders[0].Status: '\"Frozen\"'")]
    // D11 an unknown unit summoned
    [InlineData(Drop + " set /effects/0/unit \"no_such_unit\"", "DanglingReference at " + DropAt + ".Effects[0].Unit: 'no_such_unit'")]
    // D12, an unknown innate trigger ID, is a problem at its field (F01 below). Still thrown while loading, naming
    // the file and the JSON path: a key repeated on an entry outside its effect JSON (the test below).
    // D13 a summon count of 0
    [InlineData(Drop + " set /effects/0/count 0", "EffectValueOutOfRange at " + DropAt + ".Effects[0].Count: '0'")]
    // D14 a negative radius
    [InlineData(Warden + " set /activeAbility/effects/0/targets/radius -1", "EffectValueOutOfRange at " + WardenAt + ".Targets.Radius: '-1'")]
    // D15 a field given twice (distance 2, then 9)
    [InlineData(Hook + " text \"distance\": 2 => \"distance\": 2, \"distance\": 9", "DuplicateEffectField at " + HookAt + "[0].Actions[0].Distance: 'distance'")]
    // D16 a number beyond a double's range
    [InlineData(Hook + " text \"fluxRatio\": 0.0 => \"fluxRatio\": 1e400", "EffectValueOutOfRange at " + HookAt + "[0].Actions[1].Amount.FluxRatio: '1e400'")]
    // D17 an ability without its effects key
    [InlineData(Lancer + " remove /activeAbility/effects", "MissingEffectField at " + LancerAt + ".Effects")]
    // D18 an ability's effects as an object, not a list
    [InlineData(Lancer + " set /activeAbility/effects {}", "WrongEffectFieldType at " + LancerAt + ".Effects: '{}'")]
    // D19 an execute threshold above 1
    [InlineData("cards.json card_reapers_toll set /orderEffects/1/actions/0/healthThreshold 5",
        "EffectValueOutOfRange at cards.json: Cards[card_reapers_toll].OrderEffects[1].Actions[0].HealthThreshold: '5'")]
    // D20 an unknown hex anchor
    [InlineData(Hook + " set /orderEffects/0/actions/0/toward/firstOf [\"Nowhere\"]", "WrongEffectFieldType at " + HookAt + "[0].Actions[0].Toward.FirstOf[0]: '\"Nowhere\"'")]
    // D21 an empty firstOf with no fallback
    [InlineData(Hook + " set /orderEffects/0/actions/0/toward {\"firstOf\":[]}", "TooFewEntries at " + HookAt + "[0].Actions[0].Toward.FirstOf" + NoneOfOne)]
    // D22 a fractional count
    [InlineData(Drop + " set /effects/0/count 1.5", "WrongEffectFieldType at " + DropAt + ".Effects[0].Count: '1.5'")]
    // D23 a null amount
    [InlineData(Hook + " set /orderEffects/0/actions/1/amount null", "WrongEffectFieldType at " + HookAt + "[0].Actions[1].Amount: 'null'")]
    // D24 an order card with no steps
    [InlineData(Hook + " set /orderEffects []", "TooFewEntries at " + HookAt + NoneOfOne)]
    // D25 four defects in three files at once, all reported
    [InlineData(
        Hook + " set /orderEffects/0/riders/0/status \"Frozen\" | " + Hook + " set /orderEffects/0/actions/0/kind \"yank\" | "
            + Warden + " set /activeAbility/effects/0/targets/radius -1 | " + Drop + " set /effects/0/unit \"no_such_unit\"",
        "EffectValueOutOfRange at " + WardenAt + ".Targets.Radius: '-1'",
        "UnknownEffectKind at " + HookAt + "[0].Actions[0].Kind: 'yank'",
        "WrongEffectFieldType at " + HookAt + "[0].Riders[0].Status: '\"Frozen\"'",
        "DanglingReference at " + DropAt + ".Effects[0].Unit: 'no_such_unit'")]
    // D26 a fallback hex off the board
    [InlineData(Hook + " set /orderEffects/0/actions/0/toward/fallback/col 99", "EffectValueOutOfRange at " + HookAt + "[0].Actions[0].Toward.Fallback.Col: '99'")]
    // D27 a step that is not an object
    [InlineData(Hook + " append /orderEffects 5", "WrongEffectFieldType at " + HookAt + "[1]: '5'")]
    // D28 a negative knockback distance
    [InlineData(Warden + " set /activeAbility/effects/0/actions/0/distance -2", "EffectValueOutOfRange at " + WardenAt + ".Actions[0].Distance: '-2'")]
    // D29 a status rider of 0 stacks
    [InlineData(Hook + " set /orderEffects/0/riders/0/stacks 0", "EffectValueOutOfRange at " + HookAt + "[0].Riders[0].Stacks: '0'")]
    // D30 a kind in the wrong case
    [InlineData(Hook + " set /orderEffects/0/kind \"Targeted\"", "UnknownEffectKind at " + HookAt + "[0].Kind: 'Targeted'")]
    // D31 a status as its number
    [InlineData(Hook + " set /orderEffects/0/riders/0/status 3", "WrongEffectFieldType at " + HookAt + "[0].Riders[0].Status: '3'")]
    // D32 a targeted step with no actions
    [InlineData(Hook + " set /orderEffects/0/actions []", "TooFewEntries at " + HookAt + "[0].Actions" + NoneOfOne)]
    // D33 an order card's orderEffects key misspelled
    [InlineData(Hook + " rename /orderEffects orderEffect",
        "UnknownField at cards.json: Cards[card_gravity_hook].OrderEffect: 'orderEffect'", "MissingEffectField at " + HookAt)]
    // D34 an ability's effects key misspelled
    [InlineData(Lancer + " rename /activeAbility/effects effect",
        "UnknownField at " + LancerAt + ".Effect: 'effect'", "MissingEffectField at " + LancerAt + ".Effects")]
    // D35 an augment's effects key misspelled
    [InlineData(Drop + " rename /effects efects",
        "UnknownField at " + DropAt + ".Efects: 'efects'", "MissingEffectField at " + DropAt + ".Effects")]
    // D36 an order card's orderEffects removed
    [InlineData(Hook + " remove /orderEffects", "MissingEffectField at " + HookAt)]
    // D37 order effects on a unit card, which never runs them
    [InlineData(Railgunner + " set /orderEffects [" + Step + "]", "OrderEffectsOnNonOrderCard at " + RailgunnerAt + ".OrderEffects: 'Unit'")]
    // D38 an order card whose order effects are null
    [InlineData(Hook + " set /orderEffects null", "MissingEffectField at " + HookAt)]
    // D39 a unit card without its orderEffects key, which must say null
    [InlineData(Railgunner + " remove /orderEffects", "MissingEffectField at " + RailgunnerAt + ".OrderEffects")]
    // D40 an ability whose effects are null
    [InlineData(Lancer + " set /activeAbility/effects null", "WrongEffectFieldType at " + LancerAt + ".Effects: 'null'")]
    // D41 an augment whose effects are null
    [InlineData(Drop + " set /effects null", "WrongEffectFieldType at " + DropAt + ".Effects: 'null'")]
    // D42 a buff that changes no stat
    [InlineData(Repair + " set /orderEffects/3/actions/0/modifier {}", "EffectValueOutOfRange at " + RepairAt + ": '{}'")]
    // D43 a buff whose only stat is 0
    [InlineData(Repair + " set /orderEffects/3/actions/0/modifier {\"armor\":0}", "EffectValueOutOfRange at " + RepairAt + ": '{\"armor\":0}'")]
    // D44 a key an ability does not have
    [InlineData(Lancer + " set /activeAbility/cooldown 3", "UnknownField at " + LancerAt + ".Cooldown: 'cooldown'")]
    // D45 a key an augment does not have
    [InlineData(Drop + " set /cooldown 3", "UnknownField at " + DropAt + ".Cooldown: 'cooldown'")]
    // D46 an order card's order effects as text, which also leaves the card without order effects, reported once
    [InlineData(Hook + " set /orderEffects \"none\"", "WrongEffectFieldType at " + HookAt + ": '\"none\"'")]
    // D47 an unknown unit forged, in a step nested in a polarity step
    [InlineData(Hook + " set /orderEffects/0 {\"kind\":\"polarity\",\"solar\":"
        + Step + ",\"umbral\":{\"kind\":\"forgeConstruct\",\"construct\":\"no_such_unit\",\"attackBonus\":0,\"maxHpBonus\":0,\"shieldBonus\":0}}",
        "DanglingReference at " + HookAt + "[0].Umbral.Construct: 'no_such_unit'")]
    // D48 a field given twice in an ability's effects, and D49 in an augment's: each effect list keeps its repeats
    [InlineData(Warden + " text \"radius\": 1 => \"radius\": 1, \"radius\": 2", "DuplicateEffectField at " + WardenAt + ".Targets.Radius: 'radius'")]
    [InlineData(Drop + " text \"count\": 1 => \"count\": 1, \"count\": 2", "DuplicateEffectField at " + DropAt + ".Effects[0].Count: 'count'")]
    // E27 a unit's innateTriggerIds key misspelled, which would otherwise load as no innate triggers: the list it
    // was meant to be is then missing too
    [InlineData(Pylon + " rename /innateTriggerIds innateTriggerId",
        "UnknownField at " + PylonAt + ".InnateTriggerId: 'innateTriggerId'", "MissingField at " + PylonAt + ".InnateTriggerIds")]
    // E12 a key in the wrong case: keys match only as spelled, so the card has no order effects
    [InlineData(Hook + " rename /orderEffects OrderEffects", "UnknownField at " + HookAt + ": 'OrderEffects'", "MissingEffectField at " + HookAt)]
    // E14 a broken step loads none of its list, so the validator does not check the step after it
    [InlineData(Drop + " insert /effects/0 {\"kind\":\"bogus\"} | " + Drop + " set /effects/1/unit \"no_such_unit\"",
        "UnknownEffectKind at " + DropAt + ".Effects[0].Kind: 'bogus'")]
    // A load problem hides no other defect at its place: an empty list of order effects on a unit card is both too
    // short and on a card that never runs them
    [InlineData(Railgunner + " set /orderEffects []",
        "TooFewEntries at " + RailgunnerAt + ".OrderEffects" + NoneOfOne, "OrderEffectsOnNonOrderCard at " + RailgunnerAt + ".OrderEffects: 'Unit'")]
    // nor does a stray key in the wrong case, which is located where the field it resembles is: beside a negative cost,
    [InlineData(Railgunner + " set /energyCost -1 | " + Railgunner + " set /EnergyCost 1",
        "UnknownField at " + RailgunnerAt + ".EnergyCost: 'EnergyCost'", "NegativeCost at " + RailgunnerAt + ".EnergyCost: '-1'")]
    // an unknown unit in an order card's order effects,
    [InlineData(Hook + " set /OrderEffects [] | " + Hook + " set /orderEffects/0 {\"kind\":\"forgeConstruct\",\"construct\":\"no_such_unit\",\"attackBonus\":0,\"maxHpBonus\":0,\"shieldBonus\":0}",
        "UnknownField at " + HookAt + ": 'OrderEffects'", "DanglingReference at " + HookAt + "[0].Construct: 'no_such_unit'")]
    // an unknown unit in an augment's effects,
    [InlineData(Drop + " set /Effects [] | " + Drop + " set /effects/0/unit \"no_such_unit\"",
        "UnknownField at " + DropAt + ".Effects: 'Effects'", "DanglingReference at " + DropAt + ".Effects[0].Unit: 'no_such_unit'")]
    // and an order card whose order effects are null: only a missing or unreadable list is the loader's own defect
    [InlineData(Hook + " set /orderEffects null | " + Hook + " set /OrderEffects [" + Step + "]",
        "UnknownField at " + HookAt + ": 'OrderEffects'", "MissingEffectField at " + HookAt)]
    // A step the loader could not read loads none of its list, yet the file gives the augment effects, which need an
    // event kind to fire
    [InlineData("augments.json vaelis_pulse_aegis set /effects/0/kind \"yank\" | augments.json vaelis_pulse_aegis remove /eventKind",
        "UnknownEffectKind at augments.json: Augments[vaelis_pulse_aegis].Effects[0].Kind: 'yank'",
        "MissingEventKind at augments.json: Augments[vaelis_pulse_aegis].EventKind")]
    // A stat-only augment needs no event kind, but effects it states need one, whether or not they can be read
    [InlineData("augments.json aug_arm_gilded_plate set /effects null",
        "WrongEffectFieldType at augments.json: Augments[aug_arm_gilded_plate].Effects: 'null'",
        "MissingEventKind at augments.json: Augments[aug_arm_gilded_plate].EventKind")]
    // and a countdown or a fire-once flag it states makes it a reaction, which needs effects and an event kind
    [InlineData("augments.json aug_arm_gilded_plate set /afterActivations 2",
        "MissingEffectField at augments.json: Augments[aug_arm_gilded_plate].Effects",
        "MissingEventKind at augments.json: Augments[aug_arm_gilded_plate].EventKind")]
    [InlineData("augments.json aug_arm_gilded_plate set /fireOnce true",
        "MissingEffectField at augments.json: Augments[aug_arm_gilded_plate].Effects",
        "MissingEventKind at augments.json: Augments[aug_arm_gilded_plate].EventKind")]
    [InlineData("augments.json aug_arm_gilded_plate set /fireOnce false",
        "MissingEffectField at augments.json: Augments[aug_arm_gilded_plate].Effects",
        "MissingEventKind at augments.json: Augments[aug_arm_gilded_plate].EventKind")]
    // F01 an unknown innate trigger (D12), F02 a blank one, and F03 the list as null: the loader resolves these
    [InlineData(Pylon + " set /innateTriggerIds/0 \"no_such_trigger\"", "DanglingReference at " + PylonAt + ".InnateTriggerIds[0]: 'no_such_trigger'")]
    [InlineData(Pylon + " set /innateTriggerIds/0 \"\"", "MissingReference at " + PylonAt + ".InnateTriggerIds[0]")]
    [InlineData(Pylon + " set /innateTriggerIds null", "MissingField at " + PylonAt + ".InnateTriggerIds")]
    // F04 an unknown tier-2 unlock trigger, which threw, and F05 a blank one, which loaded as none
    [InlineData(Lancer + " set /tier2UnlockTriggerId \"no_such_trigger\"",
        "DanglingReference at units.json: Units[kinetic_grav_lancer].Tier2UnlockTriggerId: 'no_such_trigger'")]
    [InlineData(Lancer + " set /tier2UnlockTriggerId \" \"", "MissingReference at units.json: Units[kinetic_grav_lancer].Tier2UnlockTriggerId")]
    // F06 a blank ability ID, which threw without naming the file
    [InlineData(Lancer + " set /activeAbility/id \"\"", "MissingField at " + LancerAt + ".Id")]
    // F07 an unknown unit on a unit card, which threw, and F08 a blank one, which the card needs: reported once
    [InlineData(Railgunner + " set /deployUnitDefId \"no_such_unit\"", "DanglingReference at " + RailgunnerAt + ".DeployUnitDefId: 'no_such_unit'")]
    [InlineData(Railgunner + " set /deployUnitDefId \"\"", "MissingReference at " + RailgunnerAt + ".DeployUnitDefId")]
    // F09 an unknown augment on a card, which threw, and F10 a blank one, which loaded as none
    [InlineData(Hook + " set /augmentDefId \"no_such_augment\"", "DanglingReference at cards.json: Cards[card_gravity_hook].AugmentDefId: 'no_such_augment'")]
    [InlineData(Hook + " set /augmentDefId \"\"", "MissingReference at cards.json: Cards[card_gravity_hook].AugmentDefId")]
    // F11 a card's faction tag blank, and F12 left out, each of which loaded as neutral
    [InlineData(Hook + " set /factionTag \"\"", "MissingField at cards.json: Cards[card_gravity_hook].FactionTag")]
    [InlineData(Hook + " remove /factionTag", "MissingField at cards.json: Cards[card_gravity_hook].FactionTag")]
    // F13 an unknown relic trigger, which threw, and F14 a blank one beside modifiers, which loaded as none
    [InlineData(Core + " set /triggerId \"no_such_trigger\"", "DanglingReference at " + CoreAt + ".TriggerId: 'no_such_trigger'")]
    [InlineData("relics.json astral_reactor set /triggerId \"\"", "MissingReference at relics.json: Relics[astral_reactor].TriggerId")]
    // F15 a relic with neither a trigger nor modifiers, which threw
    [InlineData(Core + " set /triggerId null", "RelicWithoutEffect at " + CoreAt)]
    // F16 a relic's faction tag left out, which loaded as neutral
    [InlineData(Core + " remove /factionTag", "MissingField at " + CoreAt + ".FactionTag")]
    // F17 an unknown enemy unit, which threw, and F18 one left out, which threw without naming the file
    [InlineData(Skirmish + " set /spawns/0/unitDefId \"no_such_unit\"", "DanglingReference at " + SkirmishAt + ".Spawns[0].UnitDefId: 'no_such_unit'")]
    [InlineData(Skirmish + " remove /spawns/0/unitDefId", "MissingReference at " + SkirmishAt + ".Spawns[0].UnitDefId")]
    // F19 a spawn one column past the board, and F20 one row before it, which threw
    [InlineData(Skirmish + " set /spawns/0/col 7", "SpawnOffBoard at " + SkirmishAt + ".Spawns[0]: '7, 1'")]
    [InlineData(Skirmish + " set /spawns/1/row -1", "SpawnOffBoard at " + SkirmishAt + ".Spawns[1]: '4, -1'")]
    // F21 an encounter's spawns left out, which failed the load without naming the file: reported once, by the
    // load, not again as too few
    [InlineData(Skirmish + " remove /spawns", "MissingField at " + SkirmishAt + ".Spawns")]
    // F22 a commander's unknown unit, F23 relic and F24 starter card, which threw
    [InlineData(Vaelis + " set /unitDefId \"no_such_unit\"", "DanglingReference at " + VaelisAt + ".UnitDefId: 'no_such_unit'")]
    [InlineData(Vaelis + " set /startingRelicId \"no_such_relic\"", "DanglingReference at " + VaelisAt + ".StartingRelicId: 'no_such_relic'")]
    [InlineData(Vaelis + " set /starterDeckCardIds/0 \"no_such_card\"", "DanglingReference at " + VaelisAt + ".StarterDeckCardIds[0]: 'no_such_card'")]
    // F25 a commander's blank unit, F26 relic and F27 starter card, which threw without naming the file: each is
    // reported once, by the load, not again as naming nothing
    [InlineData(Vaelis + " set /unitDefId \"\"", "MissingReference at " + VaelisAt + ".UnitDefId")]
    [InlineData(Vaelis + " set /startingRelicId \"\"", "MissingReference at " + VaelisAt + ".StartingRelicId")]
    [InlineData(Vaelis + " set /starterDeckCardIds/0 \" \"", "MissingReference at " + VaelisAt + ".StarterDeckCardIds[0]")]
    // F28 an empty starter deck, which threw, and F29 one left out, reported once, by the load, not again as too short
    [InlineData(Vaelis + " set /starterDeckCardIds []", "TooFewEntries at " + VaelisAt + ".StarterDeckCardIds: '0, under the minimum of 4'")]
    [InlineData(Vaelis + " remove /starterDeckCardIds", "MissingField at " + VaelisAt + ".StarterDeckCardIds")]
    // F30 a commander's faction tag blank, which loaded as neutral
    [InlineData(Vaelis + " set /factionTag \" \"", "MissingField at " + VaelisAt + ".FactionTag")]
    // a commander's title blank, which every screen would draw as a dangling dash
    [InlineData(Vaelis + " set /title \" \"", "MissingField at " + VaelisAt + ".Title")]
    // F31 an enchantment's and F32 an item's unknown augment, which threw, and F33 a blank one, which loaded as none
    [InlineData("enchantments.json ench_volatile set /grantedAugmentId \"no_such_augment\"",
        "DanglingReference at enchantments.json: Enchantments[ench_volatile].GrantedAugmentId: 'no_such_augment'")]
    [InlineData("items.json item_blight_reactor set /grantedAugmentId \"no_such_augment\"",
        "DanglingReference at items.json: Items[item_blight_reactor].GrantedAugmentId: 'no_such_augment'")]
    [InlineData("items.json item_blight_reactor set /grantedAugmentId \"\"", "MissingReference at items.json: Items[item_blight_reactor].GrantedAugmentId")]
    // F34 an event with no choices, which threw, and F35 its choices left out, reported once, by the load
    [InlineData(Monolith + " set /choices []", "TooFewEntries at " + MonolithAt + ".Choices" + NoneOfOne)]
    [InlineData(Monolith + " remove /choices", "MissingField at " + MonolithAt + ".Choices")]
    // F36 an augment's event kind left out, which loaded as empty: reported once, by the load, not again as unknown
    // and not again at each innate trigger or relic that carries the augment
    [InlineData("augments.json vaelis_pulse_aegis remove /eventKind", "MissingEventKind at augments.json: Augments[vaelis_pulse_aegis].EventKind")]
    [InlineData("augments.json vaelis_pulse_aegis set /eventKind \"UnitExploded\"", "UnknownEventKind at augments.json: Augments[vaelis_pulse_aegis].EventKind: 'UnitExploded'")]
    // an event stated with no effects to run, and a slot every augment must state
    [InlineData("augments.json vaelis_pulse_aegis set /effects []", "TooFewEntries at augments.json: Augments[vaelis_pulse_aegis].Effects" + NoneOfOne)]
    [InlineData("augments.json vaelis_pulse_aegis remove /slotCategory", "MissingField at augments.json: Augments[vaelis_pulse_aegis].SlotCategory")]
    [InlineData("augments.json vaelis_pulse_aegis remove /scope", "MissingField at augments.json: Augments[vaelis_pulse_aegis].Scope")]
    // a scope needs a unit the event is about
    [InlineData("augments.json vaelis_pulse_aegis set /scope \"Owner\"", "ScopeWithoutActor at augments.json: Augments[vaelis_pulse_aegis].Scope: 'Owner'")]
    [InlineData("augments.json vaelis_pulse_aegis set /scope \"Allied\"", "ScopeWithoutActor at augments.json: Augments[vaelis_pulse_aegis].Scope: 'Allied'")]
    // a relic carries an augment that answers an event, not one that only grants stats
    [InlineData("relics.json vanguard_core set /triggerId \"aug_arm_gilded_plate\"", "MissingEventKind at relics.json: Relics[vanguard_core].TriggerId: 'aug_arm_gilded_plate'")]
    // a tier unlock: each part is stated, and a defect is reported once
    [InlineData("augments.json tier2_swarm_brood remove /unlocks/archetype", "MissingField at augments.json: Augments[tier2_swarm_brood].Unlocks.Archetype")]
    [InlineData("augments.json tier2_swarm_brood remove /unlocks/tier", "MissingField at augments.json: Augments[tier2_swarm_brood].Unlocks.Tier")]
    [InlineData("augments.json tier3_apex_surge remove /unlocks/tier", "MissingField at augments.json: Augments[tier3_apex_surge].Unlocks.Tier")]
    [InlineData("augments.json tier2_swarm_brood set /unlocks/tier 4", "ValueOutOfRange at augments.json: Augments[tier2_swarm_brood].Unlocks.Tier: '4'")]
    [InlineData("augments.json tier3_apex_surge set /unlocks/archetype \"Swarm\"", "UnknownField at augments.json: Augments[tier3_apex_surge].Unlocks.Archetype: 'archetype'")]
    [InlineData("augments.json tier3_apex_surge set /unlocks/archetype \"Swarm\" | augments.json tier2_vanguard_cleave remove /unlocks",
        "UnknownField at augments.json: Augments[tier3_apex_surge].Unlocks.Archetype: 'archetype'",
        "MissingTierUnlock at augments.json: Augments: 'Vanguard'")]
    [InlineData("augments.json tier3_apex_surge remove /unlocks", "MissingTierUnlock at augments.json: Augments: 'apex'")]
    [InlineData("augments.json tier2_bulwark_bastion set /unlocks/archetype \"Vanguard\"",
        "DuplicateTierUnlock at augments.json: Augments[tier2_bulwark_bastion].Unlocks.Archetype: 'Vanguard'",
        "DuplicateTierUnlock at augments.json: Augments[tier2_vanguard_cleave].Unlocks.Archetype: 'Vanguard'",
        "MissingTierUnlock at augments.json: Augments: 'Bulwark'")]
    // a roster place is stated, and shared by none
    [InlineData("commanders.json kaelen set /rosterOrder 0",
        "DuplicateRosterOrder at commanders.json: Commanders[kaelen].RosterOrder: '0'",
        "DuplicateRosterOrder at commanders.json: Commanders[vaelis].RosterOrder: '0'")]
    [InlineData("commanders.json kaelen remove /rosterOrder", "MissingField at commanders.json: Commanders[kaelen].RosterOrder")]
    public void EachDefectIsReportedAtItsFileOwnerAndField(string edits, params string[] expected)
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(edits);

        Assert.Equal(expected, report.Problems.Select(problem => problem.ToString()));
    }

    [Fact]
    public void AKeyRepeatedOnACardStopsTheLoadNamingTheFileAndTheKey()
    {
        var error = Assert.Throws<InvalidDataException>(() =>
            ContentEdits.ValidateEdited(Hook + " text \"orderEffects\": [ => \"orderEffects\": [], \"orderEffects\": ["));

        Assert.Contains("cards.json at $[", error.Message, StringComparison.Ordinal);
        Assert.Contains("].orderEffects, line ", error.Message, StringComparison.Ordinal);
    }
}
