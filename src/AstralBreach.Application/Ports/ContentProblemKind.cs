namespace AstralBreach.Application.Ports;

public enum ContentProblemKind
{
    /// <summary>An effect holds a kind of part that the effect executor has no rule for.</summary>
    UnsupportedEffectKind = 0,

    /// <summary>An augment names an event kind that no domain event declares; the value is the name as stated.</summary>
    UnknownEventKind = 1,

    /// <summary>
    /// An augment states effects, a priority or a scope but no event kind, so it can never fire; or a relic or a unit
    /// carries as its trigger an augment that only grants stats, which answers nothing. The value is empty, or the
    /// augment's ID for a carried one.
    /// </summary>
    MissingEventKind = 2,

    /// <summary>An ID reference points at a definition that is not in the catalog.</summary>
    DanglingReference = 3,

    /// <summary>
    /// A definition lacks a reference its type requires (e.g. a Unit card without a unit), or gives a reference as
    /// blank text, which names nothing; the value is empty.
    /// </summary>
    MissingReference = 4,

    /// <summary>A catalog entry is stored under a key that differs from its definition's own ID.</summary>
    KeyMismatch = 5,

    /// <summary>A card prints a negative Energy or Star cost, which the cost floor in play would otherwise hide.</summary>
    NegativeCost = 6,

    /// <summary>
    /// A list holds fewer entries than the rules that use it need (e.g. a starter deck smaller than a run's least
    /// deck, or an ability with no effect steps).
    /// </summary>
    TooFewEntries = 7,

    /// <summary>An effect part in the content files names a kind the loader does not know.</summary>
    UnknownEffectKind = 8,

    /// <summary>An effect part, an entry, or an object an entry holds, such as a spawn, has a field it does not have.</summary>
    UnknownField = 9,

    /// <summary>
    /// An effect part lacks a field its kind requires, or a definition that holds effects lacks its effect list;
    /// an order card without order effects is one.
    /// </summary>
    MissingEffectField = 10,

    /// <summary>An effect field in the content files holds the wrong type of value, or a name its type does not have.</summary>
    WrongEffectFieldType = 11,

    /// <summary>An effect field in the content files holds a value outside the range its kind allows.</summary>
    EffectValueOutOfRange = 12,

    /// <summary>An effect part in the content files names one field twice, so which value counts is unclear.</summary>
    DuplicateEffectField = 13,

    /// <summary>A card that is not an order card has order effects, which only an order card runs; the value is its card type.</summary>
    OrderEffectsOnNonOrderCard = 14,

    /// <summary>
    /// An entry, or an object it holds, lacks a field it must state, other than an effect field or a blank
    /// reference: the field is left out or null, such as a card's cost, a unit's base stats or a spawn in an
    /// encounter's list, or is a text stated blank where it must name or show something, such as a card's faction
    /// tag. The value is empty.
    /// </summary>
    MissingField = 15,

    /// <summary>A relic has neither a trigger nor passive modifiers, so it does nothing; the value is empty.</summary>
    RelicWithoutEffect = 16,

    /// <summary>An encounter spawns an enemy on a hex outside the battle's board; the value is its column and row, e.g. <c>7, 2</c>.</summary>
    SpawnOffBoard = 17,

    /// <summary>
    /// A number in an entry, other than an effect field, lies outside the range the rules that use it allow, such as
    /// an encounter in an act no run is played in; the value is the number as stated.
    /// </summary>
    ValueOutOfRange = 18,

    /// <summary>
    /// A doctrine names a trigger that is not a doctrine trigger, whose priority is not <c>Doctrine</c>; the value is
    /// the trigger's ID.
    /// </summary>
    NotADoctrineTrigger = 19,

    /// <summary>
    /// A card, item, enchantment, relic or unit names a doctrine trigger, which only an encounter's doctrine bearer
    /// may carry, so the player could be offered it; the value is the trigger's ID.
    /// </summary>
    DoctrineTriggerOffered = 20,

    /// <summary>An encounter names a doctrine but marks no spawn its bearer; the value is the doctrine's ID.</summary>
    MissingDoctrineBearer = 21,

    /// <summary>
    /// An encounter marks a second spawn its doctrine's bearer, where one carries the doctrine; the value names the
    /// first bearer's spawn, e.g. <c>Spawns[2]</c>.
    /// </summary>
    DuplicateDoctrineBearer = 22,

    /// <summary>An encounter that names no doctrine marks a spawn its bearer; the value is empty.</summary>
    BearerWithoutDoctrine = 23,

    /// <summary>
    /// No unit is stated to be the unit a side's Swarm synergy leaves where one of the side's units falls; it lies at the
    /// units' section, and the value is the side.
    /// </summary>
    MissingSwarmSummon = 24,

    /// <summary>
    /// A unit's active ability refills a whole mana pool for free, so it can recast without end: it uses
    /// <c>fillMana</c>, or it grants at least the unit's max mana, whatever its targets; it lies at the action and the
    /// value is the action's kind.
    /// </summary>
    UnitManaLoop = 25,

    /// <summary>
    /// A second unit is stated to be a side's Swarm summon, though the synergy leaves exactly one; it lies at the second
    /// unit, and the value is the side.
    /// </summary>
    DuplicateSwarmSummon = 26,

    /// <summary>A trigger scoped to a unit or a side answers an event of a kind that is about no unit; the value is the scope.</summary>
    ScopeWithoutActor = 27,

    /// <summary>
    /// No augment is the tier unlock a promotion needs: the tier 2 unlock of a movement archetype, or the tier 3 apex
    /// unlock; the value names the archetype, or is <c>apex</c>.
    /// </summary>
    MissingTierUnlock = 28,

    /// <summary>
    /// More than one augment is the tier unlock a promotion needs, so which one a unit takes is unclear; the value names
    /// the archetype, or is <c>apex</c>; it lies at each of the augments that repeat one.
    /// </summary>
    DuplicateTierUnlock = 29,

    /// <summary>Two commanders stand at the same place in the roster; it lies at each of them, and the value is the place they share.</summary>
    DuplicateRosterOrder = 30,

    /// <summary>
    /// An act has no encounter of a tier its map draws battles from, so the map could not be filled; it lies at the
    /// encounters, and the value names the act and the tier.
    /// </summary>
    ActWithoutTier = 31,

    /// <summary>
    /// A boss-tier encounter spawns no unit of the boss class, so its battle has no boss to name or to end on; it lies at
    /// the encounter, and the value is the encounter's name.
    /// </summary>
    BossEncounterWithoutBoss = 32,

    /// <summary>
    /// The card pool leaves a shelf of the Void Market too thin for a commander's faction, so a slot could not be filled; it
    /// lies at the commanders, and the value names the faction and the shelf.
    /// </summary>
    ThinShopShelf = 33,

    /// <summary>
    /// Two units define active abilities with the same id; it lies at the later unit's ability id, and the value is
    /// that id.
    /// </summary>
    DuplicateAbilityId = 35,

    /// <summary>A unit other than a boss declares boss phases, which only bosses enter.</summary>
    BossPhasesOnNonBoss = 36,

    /// <summary>A boss phase states an HP threshold that is not strictly lower than the phase before it.</summary>
    BossPhaseThresholdsNotDescending = 37,

    /// <summary>An encounter places a multi-hex unit's footprint overlapping another spawn's occupied hexes.</summary>
    OverlappingSpawnFootprint = 38,

    /// <summary>A cosmetic color string is not a valid <c>#RRGGBB</c> hex color.</summary>
    InvalidHexColor = 39,

    /// <summary>A cosmetic set does not contain exactly one piece for every slot.</summary>
    InvalidCosmeticSet = 40,

    /// <summary>A battle trophy tier has no cosmetic in the catalog, so nothing could ever drop from it.</summary>
    EmptyCosmeticDropPool = 41,

    /// <summary>
    /// A cosmetic's unlock states a requirement its kind does not use: <c>requiredBreachDepth</c> outside a Breach Depth
    /// victory or <c>requiredGrade</c> outside a Run Grade unlock; it lies at the requirement, and the value is the
    /// unlock's kind.
    /// </summary>
    MisplacedUnlockRequirement = 42,

    /// <summary>
    /// An encounter below the boss tier spawns a unit of the boss class, which only a boss fight features; it lies at the
    /// spawn, and the value is the unit's ID.
    /// </summary>
    BossOutsideBossFight = 43,

    /// <summary>
    /// A commander's starter deck holds a card whose faction tag is neither the commander's faction nor neutral; it lies
    /// at the starter deck slot, and the value names the card and its faction tag.
    /// </summary>
    StarterDeckFactionMismatch = 44,

    /// <summary>
    /// A commander's starter deck holds a Unit, Banner or Augment card whose rarity is not <see cref="Domain.Primitives.CardRarity.Starter"/>;
    /// it lies at the starter deck slot, and the value names the card and its rarity.
    /// </summary>
    StarterDeckCardNotStarter = 45,

    /// <summary>
    /// A commander's <c>unitDefId</c> names a unit whose class is not <see cref="Domain.Primitives.UnitClass.Commander"/>
    /// or whose footprint is not <see cref="Domain.Primitives.UnitFootprint.Single"/>.
    /// </summary>
    InvalidCommanderUnit = 46,

    /// <summary>
    /// A Unit or Banner card's <c>deployUnitDefId</c> names a unit whose footprint is not
    /// <see cref="Domain.Primitives.UnitFootprint.Single"/> or whose class is
    /// <see cref="Domain.Primitives.UnitClass.Boss"/> or <see cref="Domain.Primitives.UnitClass.Commander"/>.
    /// </summary>
    InvalidDeployUnit = 47
}
