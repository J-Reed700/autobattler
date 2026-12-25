# Content problems

Every entry of every content file is checked when content loads. A defect comes back as a **content problem**
naming the file, the entry and the field, such as `commanders.json: Commanders[vaelis].StartingRelicId`, and
startup stops with the full list. The effect lists (`activeAbility.effects`, `orderEffects`, an augment's
`effects`) have their own problems, described in [CONTENT-EFFECTS.md](CONTENT-EFFECTS.md); this page covers
everything else in an entry.

## Problems in an entry

| Problem | When | Value reported |
|---|---|---|
| `UnknownField` | A key an entry, or an object it holds (an ability, `baseStats`, a spawn, a choice, a relic's `modifiers`), does not have. | the key, as spelled |
| `MissingField` | A key the entry or object must state (see [What an entry must state](#what-an-entry-must-state)) is left out or `null`, or a text that must show or name something is blank. A `null` in a list of objects, such as a spawn or a choice, is missing at its index. | (empty) |
| `MissingReference` | A reference the entry needs is left out, `null` or blank: a commander's `unitDefId` and `startingRelicId`, a spawn's `unitDefId`, a starter deck card, an innate trigger. A Unit or Banner card has no unit, or an Augment card no augment. Any other reference (`deployUnitDefId`, `augmentDefId`, a relic's `triggerId`, `tier2UnlockTriggerId`, `grantedAugmentId`) is blank: it is `null` for none. | (empty) |
| `DanglingReference` | A reference names no definition of its kind. | the ID |
| `KeyMismatch` | A catalog entry is stored under a key that differs from its definition's own ID. | the definition's ID |
| `TooFewEntries` | `commanders.json` with no commanders, `events.json` with no events, a starter deck under the least run deck (4 cards), an event with no choices, an encounter with no spawns, or a doctrine with no triggers. | the count and the minimum |
| `ValueOutOfRange` | An encounter's `actNumber` outside the acts a run is played in, a spawn's `spawnPulse` below 1, a spawn's `startingTier` outside 1–3, a card's `embersGranted` below 0, a unit's `commandPhaseEnergyBonus` below 0, an augment's `afterActivations` below 1, a unit's `critMultiplier` not above 0, or an unlock's `tier` other than 2 or 3 (it lies at `unlocks.tier`). | the number, as stated |
| `RelicWithoutEffect` | A relic with neither a `triggerId` nor `modifiers`, which does nothing. | (empty) |
| `SpawnOffBoard` | A spawn outside its encounter's board (`col` 0–6, `row` 0–5 on `Standard7x6`; `col` 0–8, `row` 0–6 on `Colossal9x7`), or a multi-hex unit any of whose hexes is. | the column and row, e.g. `7, 2` |
| `OverlappingSpawnFootprint` | An encounter places a multi-hex unit's footprint overlapping another spawn's occupied hexes, or two single-hex spawns on the same hex and `spawnPulse`; it lies at the later spawn. | the earlier spawn and shared hex, e.g. `Spawns[0] at 6, 3` |
| `NegativeCost` | A card's `energyCost` or `emberCost` below 0. | the cost |
| `NotADoctrineTrigger` | A doctrine's `triggerIds` names a trigger whose `priority` is not `Doctrine`. | the trigger's ID |
| `DoctrineTriggerOffered` | A card's `augmentDefId`, a unit's `innateTriggerIds` or `tier2UnlockTriggerId`, an item's or enchantment's `grantedAugmentId` or a relic's `triggerId` names a doctrine trigger, which only an encounter's bearer may carry. | the trigger's ID |
| `MissingDoctrineBearer` | An encounter names a `doctrineId` but marks no spawn `isDoctrineBearer`. | the doctrine's ID |
| `DuplicateDoctrineBearer` | An encounter marks a second spawn `isDoctrineBearer`; it lies at that spawn. | the first bearer's spawn, e.g. `Spawns[2]` |
| `BearerWithoutDoctrine` | An encounter with no `doctrineId` marks a spawn `isDoctrineBearer`; it lies at that spawn. | (empty) |
| `MissingSwarmSummon` | No unit in `units.json` states `swarmSummonFor` for a side: the unit a side's Swarm synergy leaves where one of the side's units falls. It lies at the section, `units.json: Units`. | the side, `Player` or `Enemy` |
| `DuplicateSwarmSummon` | A second unit states `swarmSummonFor` for a side that already has one; it lies at that unit. | the side, `Player` or `Enemy` |
| `UnitManaLoop` | A unit's `activeAbility` (or a boss phase's `phaseAbility`) uses `fillMana`, or `grantMana` or `siphonMana` (`minimumGrant`) of at least the unit's `maxMana`, whatever its targets. The cast spends the caster's mana before its effects run, so a refill that reaches the caster, or a copy of it in the same squad, makes it cast again next tick; a whole pool given to foes has no use. Cards and orders may use `fillMana`: the player pays Energy for them. | the action's kind, `fillMana`, `grantMana` or `siphonMana` |
| `UnknownEventKind` | An augment's `eventKind` names no event the battle publishes. | the name, as spelled |
| `MissingEventKind` | An augment states effects, `priority`, `scope`, `afterActivations` or `fireOnce` but no `eventKind`; or a relic's `triggerId` or a unit's `innateTriggerIds` names an augment that states none, which only grants stats and so answers nothing. | (empty), or the augment's ID for a reference |
| `ScopeWithoutActor` | An augment is scoped `Allied` or `Owner` but its event is about no unit (such as `PulseStarted`), so it has no unit to be scoped by. | the scope |
| `MissingTierUnlock` | No augment is the tier 2 unlock of a movement archetype, or the tier 3 apex unlock. It lies at `augments.json: Augments`. | the archetype, or `apex` |
| `DuplicateTierUnlock` | More than one augment is the tier 2 unlock of an archetype, or the apex unlock; it lies at each of them. | the archetype, or `apex` |
| `DuplicateRosterOrder` | Two commanders state the same `rosterOrder`; it lies at each of them. | the place they share |
| `ActWithoutTier` | An act has no encounter of a tier its map layout draws battles from; it lies at `encounters.json: Encounters`. | the act and tier, e.g. `Act 3 Boss` |
| `BossEncounterWithoutBoss` | A boss-tier encounter spawns no opening-wave unit of the `Boss` class; it lies at the encounter. | the encounter's name |
| `ThinShopShelf` | The card pool leaves a Void Market shelf too thin for a commander's faction; it lies at `commanders.json: Commanders`. | the faction and shelf |
| `DuplicateAbilityId` | Two units, or a boss phase's `phaseAbility`, define active abilities with the same `id`; it lies at the later unit's `ActiveAbility.Id` or `BossPhases[i].PhaseAbility.Id`. | the ability's ID |
| `BossPhasesOnNonBoss` | A unit whose `unitClass` is not `Boss` declares `bossPhases`; it lies at `BossPhases`. | the unit's class |
| `BossPhaseThresholdsNotDescending` | A boss phase states an `hpThresholdPercent` not strictly lower than the phase before it. | the threshold |
| `InvalidHexColor` | A cosmetic's color string is not a valid `#RRGGBB` hex color. | the color string, as stated |
| `InvalidCosmeticSet` | A cosmetic set does not hold one piece for each slot (`cosmetics.json: Cosmetics`). A cosmetic's slot is the one its `style` is made for. | the `setId` name |
| `EmptyCosmeticDropPool` | A battle trophy tier (`EliteAndBoss`, `ApexOrBoss` or `ActBoss`, the unlock kinds `EliteAndBossDrop`, `ApexOrBossDrop` and `ActBossDrop`) has no cosmetic in the catalog (`cosmetics.json: Cosmetics`). | the trophy tier |
| `MisplacedUnlockRequirement` | A cosmetic's `unlock` states a requirement its `kind` does not use: `requiredBreachDepth` unless the kind is `BreachDepthVictory`, or `requiredGrade` unless it is `RunGradeAchieved`; it lies at the requirement. | the unlock kind |
| `BossOutsideBossFight` | An encounter whose `tier` is not `Boss` spawns a unit whose `unitClass` is `Boss`, which only a boss fight features; it lies at the spawn. | the unit's ID |
| `StarterDeckFactionMismatch` | A commander's `starterDeckCardIds` includes a card whose `factionTag` is neither that commander's faction nor `neutral`; it lies at the starter deck slot. | the card's ID and faction tag |
| `StarterDeckCardNotStarter` | A commander's `starterDeckCardIds` includes a Unit, Banner or Augment card whose `rarity` is not `Starter`; it lies at the starter deck slot. | the card's ID and rarity |
| `InvalidCommanderUnit` | A commander's `unitDefId` names a unit whose `unitClass` is not `Commander` or whose `footprint` is not `Single`; it lies at `UnitDefId`. | the unit's ID and offending class or footprint |
| `InvalidDeployUnit` | A `Unit` or `Banner` card's `deployUnitDefId` names a unit whose `footprint` is not `Single` or whose `unitClass` is `Boss` or `Commander`; it lies at `DeployUnitDefId`. | the unit's ID and offending class or footprint |

A problem lies at the field, named as its key is but in PascalCase, with an index for a list entry: a blank third
starter card is `MissingReference at commanders.json: Commanders[vaelis].StarterDeckCardIds[2]`, and a field of an
object an entry holds lies under it, as in `Encounters[enc_01_skirmish].Spawns[0].SpawnPulse`. A problem about the
entry as a whole, such as `RelicWithoutEffect`, lies at the entry, `SpawnOffBoard` at the spawn, and a problem
about a whole section, such as `commanders.json` holding no commanders, at the section (`commanders.json: Commanders`).

A misspelled key, or one in the wrong case, is an `UnknownField`, and the key it was meant to be is then left out:
a second problem when that key must be stated. A card whose `name` is spelled `nmae` gives
`UnknownField at cards.json: Cards[card_x].Nmae` and `MissingField at cards.json: Cards[card_x].Name`.

## What an entry must state

Each of these keys is a `MissingField` when left out or `null`, unless noted:

- **a unit:** `name`, `unitClass`, `movementArchetype`, `targetingPriority`, `reforming`, `weaponVfx`, `baseStats` and each of
  its twelve stats, `activeAbility` (`null` for a unit without one) and `innateTriggerIds` (`[]` for none);
- **an ability:** `id`, which may not be blank either, `name` and `description`;
- **a card:** `name`, `description`, `cardType`, `energyCost`, `targetRule`, `rarity`, `deployUnitDefId` and
  `augmentDefId` (`null` for none), `artKind` (`null` for `Unit`/`Banner` cards, required for `Order`/`Augment`), and `factionTag`;
- **an augment:** `name`, `description` and `slotCategory` (`Augment`, `Weapon`, `Armor` or `Aura`; `Augment` for
  an augment that fills no armament slot). An augment that answers an event also states `eventKind`, `priority`,
  `scope` (`Any`, `Allied` or `Owner`, by whose events it answers) and at least one effect; one that only grants stats
  states none of the four. A tier unlock states `unlocks`: `tier` 2 with the `archetype` it is for, or `tier` 3 with
  no archetype;
- **a relic:** `name`, `description`, `rarity`, `artKind` and `factionTag`;
- **an encounter:** `name`, `tier`, `actNumber` and `spawns`, and each spawn's `col`, `row` and
  `spawnPulse`; its `unitDefId` left out is a `MissingReference`;
- **a commander:** `rosterOrder` (the place it stands in the roster), `name`, `title`, `description`, `factionTag` and
  `starterDeckCardIds`; its `unitDefId` and
  `startingRelicId` left out are `MissingReference`s;
- **an event:** `title`, `description` and `choices`, and each choice's `label` and `resultText`;
- **an enchantment:** `name` and `description`;
- **an item:** `name`, `description`, `rarity` and `artKind`;
- **a doctrine:** `name`, `description` and `triggerIds`, each a trigger in `augments.json` with `priority`
  `Doctrine`;
- **a cosmetic:** `name`, `description`, `rarity`, `style`, `primaryColorHex`,
  `secondaryColorHex`, `setId` and `unlock` (`kind`, plus `requiredBreachDepth` for `BreachDepthVictory` or
  `requiredGrade` for `RunGradeAchieved`).

Every required display text (`name`, `description`, `title`, `label`, `resultText`), `factionTag` (`"neutral"` for a
card, relic or commander that belongs to no faction) and an ability's `id` must not be blank either. The effect lists
are stated as [CONTENT-EFFECTS.md](CONTENT-EFFECTS.md) says.

## What may be left out

Every other key may be left out: a unit's `traits`, `isLegendaryHero`, `swarmSummonFor`, `footprint` (default
`Single`), `commandPhaseEnergyBonus`, `tier2UnlockTriggerId` and a boss
phase's `phaseAbility` (`null` to keep the base ability); a card's `isXCost`, `exhaustsOnPlay`, `emberCost` and
`embersGranted`; an augment's bonuses, `unlocks`, `afterActivations` (default `1`) and `fireOnce` (default `false`);
a relic's `triggerId` and `modifiers`, and each modifier; an encounter's `boardLayout` (default `Standard7x6`),
`doctrineId` and a spawn's `isDoctrineBearer` and `startingTier` (default `1`); an enchantment's and an item's bonuses and `grantedAugmentId`; a
choice's changes and grants. Every optional number left out is `0`, every optional flag is `false`, and an omitted
`swarmSummonFor` is `null`.

A key that may be left out is still checked when it is stated: a bonus summary stated blank shows
nothing, so it is a `MissingField`, and a blank reference is a `MissingReference`. A unit's `traits` stated as
`[]` count as none, as when left out.

## One defect, one problem

Each rule has one place:

- **The load** reports what only the file shows: a key the entry does not have; a key, list, text or reference
  left out, `null` or blank; a reference the definition holds as the definition itself rather than its ID (a
  unit's innate triggers, a relic's trigger), which it leaves out so that nothing runs on it; and two units
  declaring the same active ability ID (`DuplicateAbilityId`).
- **Validation** checks what the loaded catalog shows: the references held as IDs, a relic with neither a
  `triggerId` nor effective `modifiers` (`RelicWithoutEffect`, suppressed when `TriggerId` or `Modifiers` failed
  at load), a spawn on the board, at least one commander, the least size of a starter deck, an event's choices and
  an encounter's spawns, and the ranges of numbers, costs, passives and event kinds.

A check never reports at or under a field the load found missing, blank or unreadable, since it would only see
that defect again, through the stand-in the load put in its place: a blank `startingRelicId` is one
`MissingReference`, not also a `DanglingReference`; a commander without `starterDeckCardIds` is one
`MissingField`, not also `TooFewEntries`; an encounter without `actNumber`, a unit without `baseStats` and a `null`
spawn are each one `MissingField`, not also a `ValueOutOfRange` or a `DanglingReference` for what they lack. Any
other problem at the same field is still reported, such as an `UnknownField` for a stray key in the wrong case.

## What stops the load

These stop the load at once, with an error naming the file, and for a defect inside it the JSON path, such as
`cards.json at $[5]` for the sixth card, and the line where the reader knows it:

- a content file missing, not a JSON array of entries, or holding a `null` top-level entry;
- an entry's `id` left out, `null`, blank or given to two entries of one file. An entry without its own ID cannot
  be placed in the catalog, and a repeated one would replace the entry before it. The error for a repeated ID
  names both entries;
- a key repeated on an entry outside its effect lists. The serializer can only refuse a repeat or keep its last
  value, so reporting it as a problem would take a second, raw read of every file, one that knew which keys hold
  the effect lists whose repeats the effect reader reports itself;
- a value the reader cannot take for its key at all: one of the wrong JSON type, such as `"energyCost": "two"`, an
  explicit `null` for an optional number, flag, enum or list (`emberCost`, `afterActivations`, `fireOnce`,
  `boardLayout`, `startingTier`, `footprint`, `traits`, `bossPhases`), a `null` in `traits`, or an enum string that
  is not an exact single-token match in the declared casing (PascalCase across content files, except `swarmSummonFor`
  which is camelCase `"player"` / `"enemy"`). Inside an effect list these are problems instead (see
  [CONTENT-EFFECTS.md](CONTENT-EFFECTS.md)).
