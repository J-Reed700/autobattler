using AstralBreach.Application.Validation;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Damage written into the fields of entries in copies of the real content files, outside their effects and
/// references (see <see cref="ContentDamageTests"/>). A key an entry, or an object it holds, does not have, a key it
/// must state left out, null or (where it shows or names something) blank, and a number outside its range must each
/// come back as a problem naming the file, the owning entry and the field, never as an exception and never loading as
/// a default. Only an entry that cannot be read at all stops the load, naming the file and the JSON path.
/// </summary>
public sealed class ContentEntryDamageTests
{
    private const string Hook = "cards.json card_gravity_hook";
    private const string HookAt = "cards.json: Cards[card_gravity_hook]";
    private const string Railgunner = "cards.json card_railgunner";
    private const string RailgunnerAt = "cards.json: Cards[card_railgunner]";
    private const string Lancer = "units.json kinetic_grav_lancer";
    private const string LancerAt = "units.json: Units[kinetic_grav_lancer]";
    private const string Duelist = "units.json forge_sunblade_duelist";
    private const string DuelistAt = "units.json: Units[forge_sunblade_duelist]";
    private const string Aegis = "augments.json vaelis_pulse_aegis";
    private const string AegisAt = "augments.json: Augments[vaelis_pulse_aegis]";
    private const string Plate = "augments.json aug_arm_gilded_plate";
    private const string PlateAt = "augments.json: Augments[aug_arm_gilded_plate]";
    private const string Core = "relics.json vanguard_core";
    private const string CoreAt = "relics.json: Relics[vanguard_core]";
    private const string Reactor = "relics.json astral_reactor";
    private const string ReactorAt = "relics.json: Relics[astral_reactor]";
    private const string Skirmish = "encounters.json enc_01_skirmish";
    private const string SkirmishAt = "encounters.json: Encounters[enc_01_skirmish]";
    private const string Vaelis = "commanders.json vaelis";
    private const string VaelisAt = "commanders.json: Commanders[vaelis]";
    private const string Fang = "items.json item_vampiric_fang";
    private const string FangAt = "items.json: Items[item_vampiric_fang]";
    private const string Warhead = "items.json item_apex_warhead";
    private const string WarheadAt = "items.json: Items[item_apex_warhead]";
    private const string Vampiric = "enchantments.json ench_vampiric";
    private const string VampiricAt = "enchantments.json: Enchantments[ench_vampiric]";
    private const string Monolith = "events.json evt_fractured_monolith";
    private const string MonolithAt = "events.json: AnomalyEvents[evt_fractured_monolith]";
    private const string Halo = "cosmetics.json cos_crown_scrapyard_halo";
    private const string HaloAt = "cosmetics.json: Cosmetics[cos_crown_scrapyard_halo]";
    private const string Laurel = "cosmetics.json cos_crown_breach_laurel";
    private const string LaurelAt = "cosmetics.json: Cosmetics[cos_crown_breach_laurel]";
    private const string Slipstream = "cosmetics.json cos_aura_slipstream_rings";
    private const string SlipstreamAt = "cosmetics.json: Cosmetics[cos_aura_slipstream_rings]";

    [Theory]
    // K01-K07 a key misspelled or in the wrong case, which stopped the load where the key was required: the key it
    // was meant to be is then missing too. K03 damages two files, and both are reported.
    [InlineData(Railgunner + " rename /name nmae", "UnknownField at " + RailgunnerAt + ".Nmae: 'nmae'", "MissingField at " + RailgunnerAt + ".Name")]
    [InlineData(Railgunner + " rename /energyCost EnergyCost",
        "UnknownField at " + RailgunnerAt + ".EnergyCost: 'EnergyCost'", "MissingField at " + RailgunnerAt + ".EnergyCost")]
    [InlineData("units.json hardlight_pylon rename /name nmae | " + Railgunner + " set /Foo 1",
        "UnknownField at units.json: Units[hardlight_pylon].Nmae: 'nmae'", "MissingField at units.json: Units[hardlight_pylon].Name",
        "UnknownField at " + RailgunnerAt + ".Foo: 'Foo'")]
    [InlineData(Aegis + " rename /description Description",
        "UnknownField at " + AegisAt + ".Description: 'Description'", "MissingField at " + AegisAt + ".Description")]
    [InlineData(Railgunner + " rename /deployUnitDefId DeployUnitDefId",
        "UnknownField at " + RailgunnerAt + ".DeployUnitDefId: 'DeployUnitDefId'", "MissingField at " + RailgunnerAt + ".DeployUnitDefId")]
    [InlineData(Lancer + " rename /activeAbility/name nam",
        "UnknownField at " + LancerAt + ".ActiveAbility.Nam: 'nam'", "MissingField at " + LancerAt + ".ActiveAbility.Name")]
    [InlineData(Railgunner + " rename /factionTag FactionTag",
        "UnknownField at " + RailgunnerAt + ".FactionTag: 'FactionTag'", "MissingField at " + RailgunnerAt + ".FactionTag")]
    // A key that every entry other than a unit, ability, card or augment does not have, which stopped the load, and
    // one that each of them must state, which stopped it too, or loaded as a default: a relic, its modifiers,
    [InlineData(Core + " set /cursed true", "UnknownField at " + CoreAt + ".Cursed: 'cursed'")]
    [InlineData(Core + " remove /rarity", "MissingField at " + CoreAt + ".Rarity")]
    [InlineData(Reactor + " set /modifiers/bonusEnergy 1", "UnknownField at " + ReactorAt + ".Modifiers.BonusEnergy: 'bonusEnergy'")]
    [InlineData(Reactor + " rename /triggerId triggerID", "UnknownField at " + ReactorAt + ".TriggerID: 'triggerID'")]
    [InlineData(Core + " rename /triggerId triggerID", "UnknownField at " + CoreAt + ".TriggerID: 'triggerID'", "RelicWithoutEffect at " + CoreAt)]
    // an encounter, each spawn,
    [InlineData(Skirmish + " set /difficulty 2", "UnknownField at " + SkirmishAt + ".Difficulty: 'difficulty'")]
    [InlineData(Skirmish + " remove /tier", "MissingField at " + SkirmishAt + ".Tier")]
    [InlineData(Skirmish + " remove /actNumber", "MissingField at " + SkirmishAt + ".ActNumber")]
    [InlineData(Skirmish + " remove /name", "MissingField at " + SkirmishAt + ".Name")]
    [InlineData("encounters.json enc_03_obsidian_warden set /isBossEncounter true",
        "UnknownField at encounters.json: Encounters[enc_03_obsidian_warden].IsBossEncounter: 'isBossEncounter'")]
    [InlineData(Skirmish + " set /spawns/0/elite true", "UnknownField at " + SkirmishAt + ".Spawns[0].Elite: 'elite'")]
    [InlineData(Skirmish + " remove /spawns/0/col", "MissingField at " + SkirmishAt + ".Spawns[0].Col")]
    [InlineData(Skirmish + " remove /spawns/0/spawnPulse", "MissingField at " + SkirmishAt + ".Spawns[0].SpawnPulse")]
    [InlineData(Skirmish + " rename /spawns/3/spawnPulse spawnPulses",
        "UnknownField at " + SkirmishAt + ".Spawns[3].SpawnPulses: 'spawnPulses'", "MissingField at " + SkirmishAt + ".Spawns[3].SpawnPulse")]
    // a unit's base stats,
    [InlineData(Lancer + " set /baseStats/armour 2", "UnknownField at " + LancerAt + ".BaseStats.Armour: 'armour'")]
    [InlineData(Lancer + " remove /baseStats/maxHp", "MissingField at " + LancerAt + ".BaseStats.MaxHp")]
    [InlineData(Lancer + " rename /baseStats/maxHp MaxHp",
        "UnknownField at " + LancerAt + ".BaseStats.MaxHp: 'MaxHp'", "MissingField at " + LancerAt + ".BaseStats.MaxHp")]
    [InlineData(Lancer + " remove /baseStats", "MissingField at " + LancerAt + ".BaseStats")]
    // a commander, an item, an enchantment, an event, each choice and a cosmetic;
    [InlineData(Vaelis + " set /portrait \"x\"", "UnknownField at " + VaelisAt + ".Portrait: 'portrait'")]
    [InlineData(Vaelis + " remove /title", "MissingField at " + VaelisAt + ".Title")]
    [InlineData(Fang + " set /bonusCrit 1", "UnknownField at " + FangAt + ".BonusCrit: 'bonusCrit'")]
    [InlineData(Fang + " remove /rarity", "MissingField at " + FangAt + ".Rarity")]
    [InlineData(Vampiric + " set /bonusRange 1", "UnknownField at " + VampiricAt + ".BonusRange: 'bonusRange'")]
    [InlineData(Vampiric + " remove /name", "MissingField at " + VampiricAt + ".Name")]
    [InlineData(Monolith + " set /weight 2", "UnknownField at " + MonolithAt + ".Weight: 'weight'")]
    [InlineData(Monolith + " remove /title", "MissingField at " + MonolithAt + ".Title")]
    [InlineData(Monolith + " set /choices/0/cost 5", "UnknownField at " + MonolithAt + ".Choices[0].Cost: 'cost'")]
    [InlineData(Monolith + " remove /choices/0/label", "MissingField at " + MonolithAt + ".Choices[0].Label")]
    [InlineData(Halo + " set /glow true", "UnknownField at " + HaloAt + ".Glow: 'glow'")]
    [InlineData(Halo + " remove /rarity", "MissingField at " + HaloAt + ".Rarity")]
    [InlineData(Halo + " remove /style", "MissingField at " + HaloAt + ".Style")]
    [InlineData(Halo + " remove /primaryColorHex", "MissingField at " + HaloAt + ".PrimaryColorHex")]
    [InlineData(Halo + " remove /secondaryColorHex", "MissingField at " + HaloAt + ".SecondaryColorHex")]
    [InlineData(Halo + " remove /setId", "MissingField at " + HaloAt + ".SetId")]
    [InlineData(Halo + " remove /unlock", "MissingField at " + HaloAt + ".Unlock")]
    [InlineData(Halo + " remove /unlock/kind", "MissingField at " + HaloAt + ".Unlock.Kind")]
    [InlineData(Halo + " set /primaryColorHex \"badhex\"", "InvalidHexColor at " + HaloAt + ".PrimaryColorHex: 'badhex'")]
    [InlineData(Halo + " set /slot \"Crown\"", "UnknownField at " + HaloAt + ".Slot: 'slot'")]
    [InlineData(Halo + " set /unlock/requiredBreachDepth 1", "MisplacedUnlockRequirement at " + HaloAt + ".Unlock.RequiredBreachDepth: 'EliteAndBossDrop'")]
    [InlineData(Halo + " set /unlock/requiredGrade \"S\"", "MisplacedUnlockRequirement at " + HaloAt + ".Unlock.RequiredGrade: 'EliteAndBossDrop'")]
    [InlineData(Laurel + " set /unlock/requiredGrade \"S\"", "MisplacedUnlockRequirement at " + LaurelAt + ".Unlock.RequiredGrade: 'BreachDepthVictory'")]
    [InlineData(Slipstream + " set /unlock/requiredBreachDepth 1", "MisplacedUnlockRequirement at " + SlipstreamAt + ".Unlock.RequiredBreachDepth: 'RunGradeAchieved'")]
    [InlineData(Laurel + " remove /unlock/requiredBreachDepth", "MissingField at " + LaurelAt + ".Unlock.RequiredBreachDepth")]
    [InlineData(Laurel + " set /unlock/requiredBreachDepth 9", "ValueOutOfRange at " + LaurelAt + ".Unlock.RequiredBreachDepth: '9'")]
    [InlineData(Slipstream + " remove /unlock/requiredGrade", "MissingField at " + SlipstreamAt + ".Unlock.RequiredGrade")]
    // and a key a card, a unit or an augment must state, which loaded as a default.
    [InlineData(Hook + " remove /rarity", "MissingField at " + HookAt + ".Rarity")]
    [InlineData(Hook + " remove /name", "MissingField at " + HookAt + ".Name")]
    [InlineData(Railgunner + " remove /deployUnitDefId", "MissingField at " + RailgunnerAt + ".DeployUnitDefId")]
    [InlineData(Hook + " remove /augmentDefId", "MissingField at " + HookAt + ".AugmentDefId")]
    [InlineData(Lancer + " remove /reforming", "MissingField at " + LancerAt + ".Reforming")]
    [InlineData(Aegis + " remove /priority", "MissingField at " + AegisAt + ".Priority")]
    // A unit states its ability as null when it has none, so leaving the key out, or misspelling it, is missing.
    [InlineData(Lancer + " set /activeAbility null")]
    [InlineData(Lancer + " remove /activeAbility", "MissingField at " + LancerAt + ".ActiveAbility")]
    [InlineData(Lancer + " rename /activeAbility activeAbilty",
        "UnknownField at " + LancerAt + ".ActiveAbilty: 'activeAbilty'", "MissingField at " + LancerAt + ".ActiveAbility")]
    // A number outside its range, which loaded as the lowest one in range: an act before the first or after the
    // last, a spawn before the first pulse and a critical multiplier below 1.
    [InlineData(Skirmish + " set /actNumber 0", "ValueOutOfRange at " + SkirmishAt + ".ActNumber: '0'")]
    [InlineData(Skirmish + " set /actNumber 6", "ValueOutOfRange at " + SkirmishAt + ".ActNumber: '6'")]
    [InlineData(Skirmish + " set /spawns/0/spawnPulse 0", "ValueOutOfRange at " + SkirmishAt + ".Spawns[0].SpawnPulse: '0'")]
    [InlineData(Skirmish + " set /spawns/0/startingTier 0", "ValueOutOfRange at " + SkirmishAt + ".Spawns[0].StartingTier: '0'")]
    [InlineData(Skirmish + " set /spawns/0/startingTier 4", "ValueOutOfRange at " + SkirmishAt + ".Spawns[0].StartingTier: '4'")]
    [InlineData(Skirmish + " set /spawns/0/startingTier 3")]
    [InlineData(Lancer + " set /baseStats/critMultiplier 0", "ValueOutOfRange at " + LancerAt + ".BaseStats.CritMultiplier: '0'")]
    [InlineData(Lancer + " set /baseStats/critMultiplier 0.99", "ValueOutOfRange at " + LancerAt + ".BaseStats.CritMultiplier: '0.99'")]
    [InlineData(Lancer + " set /baseStats/critMultiplier 1")]
    // A relic's or an item's passive outside the range its rule keeps it in, which was clamped where it was used: a
    // relic that takes energy, cards, shield, stars or conduit away, an item with negative thorns or an execute
    // threshold over the cap.
    [InlineData(Reactor + " set /modifiers/bonusEnergyPerPhase -1", "ValueOutOfRange at " + ReactorAt + ".Modifiers.BonusEnergyPerPhase: '-1'")]
    [InlineData(Reactor + " set /modifiers/startingConduit -2", "ValueOutOfRange at " + ReactorAt + ".Modifiers.StartingConduit: '-2'")]
    [InlineData(Reactor + " set /modifiers/bonusDrawPerPhase -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.BonusDrawPerPhase: '-3'")]
    [InlineData(Reactor + " set /modifiers/bonusMaxEnergy -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.BonusMaxEnergy: '-3'")]
    [InlineData(Reactor + " set /modifiers/firstKillEnergyBankPerPulse -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.FirstKillEnergyBankPerPulse: '-3'")]
    [InlineData(Reactor + " set /modifiers/startingCommanderShield -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.StartingCommanderShield: '-3'")]
    [InlineData(Reactor + " set /modifiers/startingStars -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.StartingStars: '-3'")]
    [InlineData(Reactor + " set /modifiers/conduitOnPolarityShift -3", "ValueOutOfRange at " + ReactorAt + ".Modifiers.ConduitOnPolarityShift: '-3'")]
    [InlineData(Reactor + " set /modifiers/shopDiscountPercent -0.1", "ValueOutOfRange at " + ReactorAt + ".Modifiers.ShopDiscountPercent: '-0.1'")]
    [InlineData(Reactor + " set /modifiers/shopDiscountPercent 0.6", "ValueOutOfRange at " + ReactorAt + ".Modifiers.ShopDiscountPercent: '0.6'")]
    [InlineData(Reactor + " set /modifiers/shopDiscountPercent 0.5")]
    [InlineData(Core + " set /triggerId null | " + Core + " set /modifiers {}", "RelicWithoutEffect at " + CoreAt)]
    [InlineData(Warhead + " set /executeThresholdPercent 0.36", "ValueOutOfRange at " + WarheadAt + ".Passives.ExecuteThresholdPercent: '0.36'")]
    [InlineData(Warhead + " set /executeThresholdPercent 0.35")]
    [InlineData(Warhead + " set /thornsDamage -1", "ValueOutOfRange at " + WarheadAt + ".Passives.ThornsDamage: '-1'")]
    // A unit's stat outside the bounds a stat change keeps it in, so it would shift at the unit's first change: a Max
    // HP below 1; an attack, flux, armor, mana regeneration or range below 0; a haste below 0.1 or finer than a
    // thousandth, or of 0 on a unit with an attack; a critical chance outside 0 to 1; and a leech outside 0 to 0.95.
    // The bounds themselves are in range, and so is a haste of 0 on a unit with no attack, which never attacks.
    [InlineData(Lancer + " set /baseStats/maxHp 0", "ValueOutOfRange at " + LancerAt + ".BaseStats.MaxHp: '0'")]
    [InlineData(Lancer + " set /baseStats/maxHp 1")]
    [InlineData(Lancer + " set /baseStats/attack -1", "ValueOutOfRange at " + LancerAt + ".BaseStats.Attack: '-1'")]
    [InlineData(Lancer + " set /baseStats/flux -1", "ValueOutOfRange at " + LancerAt + ".BaseStats.Flux: '-1'")]
    [InlineData(Lancer + " set /baseStats/armor -1", "ValueOutOfRange at " + LancerAt + ".BaseStats.Armor: '-1'")]
    [InlineData(Lancer + " set /baseStats/maxMana -1", "ValueOutOfRange at " + LancerAt + ".BaseStats.MaxMana: '-1'")]
    [InlineData(Lancer + " set /baseStats/attack 0 | " + Lancer + " set /baseStats/flux 0 | " + Lancer + " set /baseStats/armor 0")]
    [InlineData(Lancer + " set /baseStats/haste 0.05", "ValueOutOfRange at " + LancerAt + ".BaseStats.Haste: '0.05'")]
    [InlineData(Lancer + " set /baseStats/haste -0.5", "ValueOutOfRange at " + LancerAt + ".BaseStats.Haste: '-0.5'")]
    [InlineData(Lancer + " set /baseStats/haste 1.2345", "ValueOutOfRange at " + LancerAt + ".BaseStats.Haste: '1.2345'")]
    [InlineData(Lancer + " set /baseStats/haste 0", "ValueOutOfRange at " + LancerAt + ".BaseStats.Haste: '0'")]
    [InlineData(Lancer + " set /baseStats/haste 0.1")]
    [InlineData(Lancer + " set /baseStats/haste 0 | " + Lancer + " set /baseStats/attack 0")]
    [InlineData(Lancer + " set /baseStats/critChance -0.05", "ValueOutOfRange at " + LancerAt + ".BaseStats.CritChance: '-0.05'")]
    [InlineData(Lancer + " set /baseStats/critChance 1.25", "ValueOutOfRange at " + LancerAt + ".BaseStats.CritChance: '1.25'")]
    [InlineData(Lancer + " set /baseStats/critChance 1 | " + Lancer + " set /baseStats/manaRegen 0 | " + Lancer + " set /baseStats/range 0")]
    [InlineData(Lancer + " set /baseStats/manaRegen -0.5", "ValueOutOfRange at " + LancerAt + ".BaseStats.ManaRegen: '-0.5'")]
    [InlineData(Lancer + " set /baseStats/leech -0.05", "ValueOutOfRange at " + LancerAt + ".BaseStats.Leech: '-0.05'")]
    [InlineData(Lancer + " set /baseStats/leech 0.96", "ValueOutOfRange at " + LancerAt + ".BaseStats.Leech: '0.96'")]
    [InlineData(Lancer + " set /baseStats/leech 0.95")]
    [InlineData(Lancer + " set /baseStats/range -1", "ValueOutOfRange at " + LancerAt + ".BaseStats.Range: '-1'")]
    // A text stated blank where it shows something, which loaded as its default or as none; left out, it keeps it.
    [InlineData(Plate + " remove /slotCategory", "MissingField at " + PlateAt + ".SlotCategory")]
    [InlineData(Halo + " set /primaryColorHex \" \"", "MissingField at " + HaloAt + ".PrimaryColorHex")]
    [InlineData(Duelist + " set /tier2BonusSummary \"\"", "MissingField at " + DuelistAt + ".Tier2BonusSummary")]
    [InlineData(Duelist + " set /tier3BonusSummary \" \"", "MissingField at " + DuelistAt + ".Tier3BonusSummary")]
    [InlineData(Duelist + " remove /tier2BonusSummary | " + Duelist + " remove /tier3BonusSummary")]
    // A null in a list, which threw: each is missing at its index, and the entries after it keep theirs.
    [InlineData(Skirmish + " set /spawns/1 null | " + Skirmish + " set /spawns/2/col 9",
        "MissingField at " + SkirmishAt + ".Spawns[1]", "SpawnOffBoard at " + SkirmishAt + ".Spawns[2]: '9, 2'")]
    [InlineData(Monolith + " set /choices/0 null", "MissingField at " + MonolithAt + ".Choices[0]")]
    [InlineData("units.json hardlight_pylon set /innateTriggerIds/0 null", "MissingReference at units.json: Units[hardlight_pylon].InnateTriggerIds[0]")]
    // An encounter with no enemy to fight, which was won as it began.
    [InlineData(Skirmish + " set /spawns []", "TooFewEntries at " + SkirmishAt + ".Spawns: '0, under the minimum of 1'")]
    // R16 a blank trigger on a relic without modifiers names nothing, which is the one problem: the relic states one.
    [InlineData(Core + " set /triggerId \"\"", "MissingReference at " + CoreAt + ".TriggerId")]
    // Two units omitting their active ability id load as missing fields rather than colliding on 'unloaded'.
    [InlineData(
        Lancer + " remove /activeAbility/id | " + Duelist + " remove /activeAbility/id",
        "MissingField at " + LancerAt + ".ActiveAbility.Id",
        "MissingField at " + DuelistAt + ".ActiveAbility.Id")]
    // Two units declaring the same active ability id report DuplicateAbilityId rather than throwing.
    [InlineData(
        Duelist + " set /activeAbility/id \"ab_kinetic_grav_harpoon\"",
        "DuplicateAbilityId at " + DuelistAt + ".ActiveAbility.Id: 'ab_kinetic_grav_harpoon'")]
    public void EachEntryDefectIsReportedAtItsFileOwnerAndField(string edits, params string[] expected)
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(edits);

        Assert.Equal(expected, report.Problems.Select(problem => problem.ToString()));
    }

    /// <summary>
    /// An entry the catalog cannot hold, or whose value is not of its key's type, cannot be read, so it stops the
    /// load: the error names the file and the entry's JSON path, which for a repeated ID is the second entry's, with
    /// the first's beside it.
    /// </summary>
    [Theory]
    [InlineData(Hook + " remove /id", "cards.json at $[130], line 1: ")]
    [InlineData(Hook + " set /id \"\"", "cards.json at $[130].")]
    [InlineData(Hook + " set /id null", "cards.json at $[130].")]
    [InlineData(Railgunner + " set /id \"card_gravity_hook\"", "cards.json at $[130]; the entry at $[2] has it too.")]
    [InlineData(Railgunner + " set /energyCost \"two\"", "cards.json at $[2].energyCost, line 1: ")]
    [InlineData(Railgunner + " set /cardType \"Unitt\"", "cards.json at $[2].cardType, line 1: ")]
    public void AnEntryThatCannotBeReadStopsTheLoadNamingTheFileAndThePath(string edit, string where)
    {
        var error = Assert.Throws<InvalidDataException>(() => ContentEdits.ValidateEdited(edit));

        Assert.Contains(where, error.Message, StringComparison.Ordinal);
    }
}
