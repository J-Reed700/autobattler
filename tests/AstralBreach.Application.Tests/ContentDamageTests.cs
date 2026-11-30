using AstralBreach.Application.Validation;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Damage written into copies of the real content files, as an author might make it. Each effect defect, and each
/// key a unit, ability, card or augment does not have, must come back as a problem naming the file, the owning
/// entry and the field, never as an exception and never loading quietly. The defects noted at D12 still stop the
/// load by throwing, naming the file; none of them loads quietly either.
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
    // D12, an unknown innate trigger ID, still throws while loading; it is outside the effect format. So do a key
    // repeated on an entry outside its effect JSON, a unit's activeAbility key left out or misspelled, and a key an
    // entry other than a unit, ability, card or augment does not have, such as a relic's (the tests below). They
    // become problems with the catalog mappers.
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
    // E27 a unit's innateTriggerIds key misspelled, which would otherwise load as no innate triggers
    [InlineData("units.json hardlight_pylon rename /innateTriggerIds innateTriggerId",
        "UnknownField at units.json: Units[hardlight_pylon].InnateTriggerId: 'innateTriggerId'")]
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
    [InlineData("augments.json vaelis_pulse_aegis set /effects/0/kind \"yank\" | augments.json vaelis_pulse_aegis set /eventKind \"\"",
        "UnknownEffectKind at augments.json: Augments[vaelis_pulse_aegis].Effects[0].Kind: 'yank'",
        "MissingEventKind at augments.json: Augments[vaelis_pulse_aegis].EventKind")]
    // A stat-only augment needs no event kind, and effects that are not a list give no step, so null effects on one
    // are only the loader's problem
    [InlineData("augments.json aug_arm_gilded_plate set /effects null",
        "WrongEffectFieldType at augments.json: Augments[aug_arm_gilded_plate].Effects: 'null'")]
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

    /// <summary>E01: a unit must state its activeAbility, null for none, so a misspelled key cannot load as no ability.</summary>
    [Theory]
    [InlineData("rename /activeAbility activeAbilty")]
    [InlineData("remove /activeAbility")]
    public void AUnitWithoutItsActiveAbilityKeyStopsTheLoadNamingTheFileAndTheKey(string edit)
    {
        var error = Assert.Throws<InvalidDataException>(() => ContentEdits.ValidateEdited(Lancer + " " + edit));

        Assert.Contains("units.json at $[", error.Message, StringComparison.Ordinal);
        // The edited file is written on one line, and lines count from 1 as an editor shows them.
        Assert.Contains("], line 1: ", error.Message, StringComparison.Ordinal);
        Assert.Contains("'activeAbility'", error.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// A key an entry does not have, on an entry that does not report its unknown keys as problems, would otherwise
    /// load as the default of the key it was meant to be: a relic with no trigger (E28 with modifiers), a spawn on
    /// pulse 1, a unit with 0 health.
    /// </summary>
    [Theory]
    [InlineData("relics.json astral_reactor rename /triggerId triggerID", "relics.json", "'triggerID'")]
    [InlineData("encounters.json enc_01_skirmish rename /spawns/3/spawnPulse spawnPulses", "encounters.json", "'spawnPulses'")]
    [InlineData(Lancer + " rename /baseStats/maxHp MaxHp", "units.json", "'MaxHp'")]
    [InlineData("relics.json vanguard_core rename /triggerId triggerID", "relics.json", "'triggerID'")]
    [InlineData("encounters.json enc_03_obsidian_warden rename /isBossEncounter IsBossEncounter", "encounters.json", "'IsBossEncounter'")]
    public void AKeyAnEntryDoesNotHaveStopsTheLoadNamingTheFileAndTheKey(string edit, string file, string key)
    {
        var error = Assert.Throws<InvalidDataException>(() => ContentEdits.ValidateEdited(edit));

        Assert.Contains(file + " at $[", error.Message, StringComparison.Ordinal);
        Assert.Contains(key, error.Message, StringComparison.Ordinal);
    }
}
