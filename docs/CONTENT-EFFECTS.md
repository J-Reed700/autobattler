# Content effects

Unit abilities, order cards and augments describe what they do as **effects**: a list of typed steps in
`data/*.json`. This page is the schema. Every kind and field named here is checked when content loads.

| File | Where the effects are | Steps |
|---|---|---|
| `units.json` | `activeAbility.effects` | at least 1 |
| `cards.json` | `orderEffects`: a list on order cards, `null` on every other card | at least 1 |
| `augments.json` | `effects` | any number; an augment that only grants stats has `[]` |

The key is required wherever it belongs, so a misspelled or missing key is a problem rather than an owner with
no effects. For the same reason every entry in every content file may hold only the keys its file defines, so a
misspelled key never loads as the default of the key it was meant to be. Keys match only as spelled, in
camelCase: `OrderEffects` is not `orderEffects`.

- **A misspelled key** is a key its object does not have. On any entry, on any object an entry holds, such as an
  ability or a spawn, and inside an effect, it is an `UnknownField` problem naming the key. The key it was meant
  to be is then missing too, a second problem when that key is required (`MissingEffectField` for an effect list
  or a required field inside an effect, `MissingField` for any other key an entry must state). It is reported
  beside any other problem of its object, except in an effect object whose kind is missing, not text, blank or
  unknown: none of that object's fields is known, so the kind's problem is the only one.
- **A missing key** that is required is `MissingEffectField` at the key: an effect list, `orderEffects` on any
  card (`null` when it is not an order), or a required field inside an effect.
- **A unit's `activeAbility`** must be stated, `null` for a unit with none. A unit without the key, misspelled
  or left out, is a `MissingField` at its `ActiveAbility`.

## How an effect runs

- The steps run in order, and each step sees what the steps before it did.
- Most steps are `targeted`: a **selector** chooses the targets, every **action** is applied to each target in
  turn, and **riders** apply to the step as a whole.
  - A selector only chooses living units, in a fixed order (see each selector).
  - An action is skipped for a target that died earlier in the step.
  - Some actions are **hits** (`damage`, `execute`, `burstBlight`, `detonateBlight`, `detonatePlasmaBurn`,
    `shieldBash`, `dashAndCleave`, `sacrifice`). A hit of 0 or less deals no damage, but on-hit riders still
    see it. Splash damage is not a hit.
- An action computes its numbers with **amounts**. An amount that scales with Embers or Conduit uses the value
  the step started with. The source's flux and tier are read when the amount is computed. An effect with no
  source unit counts flux 0 and no apex multiplier.
- Steps that grant the player a resource (`bankEnergy`, `drawCards`, `grantEnergy`, `gainEmbers`,
  `forgeConstruct`) and the `rewardOnKill` rider do nothing when the effect acts for the enemy.

## JSON rules

- Every object that has a kind names it in `"kind"`. Kinds and field names are case-sensitive camelCase.
- Enum values are the exact names listed below (`"Flux"`, `"Enemies"`, `"PlasmaBurn"`).
- Every field listed is required unless it is marked optional. Data states every value: there are no hidden
  defaults.
- **int** fields take whole numbers only. **number** fields take any number. A kind or a unit ID that is
  empty or only spaces is out of range.
- A range such as `≥ 1` is checked when content loads.

When content loads, each of these is a content problem. Startup stops with the full list, and an effect list
with a problem in any of its steps loads no steps at all.

| Problem | Value reported |
|---|---|
| `UnknownEffectKind`: a kind that isn't listed here | the kind |
| `UnknownField`: a field the kind does not have, or a key the entry or the object it is in does not have | the key, as spelled |
| `MissingEffectField`: a required field or effect list is absent, or an order card's order effects are `null` | (empty) |
| `DuplicateEffectField`: a field given twice in one object | the field name |
| `WrongEffectFieldType`: wrong JSON type, an unknown enum name, a step that isn't an object, or an effect list that isn't a list | the raw JSON |
| `TooFewEntries`: a list with fewer entries than it must hold, such as an ability with no steps | the count and the minimum, e.g. `0, under the minimum of 1` |
| `EffectValueOutOfRange`: a value outside its range, or a stat modifier that changes nothing | the raw JSON |
| `OrderEffectsOnNonOrderCard`: order effects, even an empty list, on a card that is not an order | the card type, e.g. `Unit` |

A problem's location names the file, then the path to the field in PascalCase, such as
`cards.json: Cards[card_aegis_dome].OrderEffects[0].Targets.Radius`. Content validation also reports two more
problems, each at the path of the part: `UnsupportedEffectKind` for a part the executor has no rule for (such as
`…OrderEffects[2].Actions[0]`), and `DanglingReference` for a unit ID that names no unit (such as
`augments.json: Augments[augment_x].Effects[0].Unit`). Validation sees only what loaded: a list with a load
problem loaded no steps, so validation reports nothing more about its steps until the load problems are fixed.
The file still gave the list steps, so an augment with a step that failed to load still needs its `eventKind`.

Every other problem is reported beside the load problems, even at the same location: an empty `orderEffects` on a
unit card is both `TooFewEntries` and `OrderEffectsOnNonOrderCard`. A key in the wrong case is located where the
key it resembles is, so a stray `EnergyCost` beside `"energyCost": -1` gives an `UnknownField` and a
`NegativeCost` at the same location. Each defect is still reported once: order effects that are missing or given
as text are reported by the load, not also as missing by validation.

A key repeated outside effect JSON, such as `orderEffects` given twice on one card, is not a content problem: the
load stops at once with an error naming the file, the JSON path and the line. [CONTENT-PROBLEMS.md](CONTENT-PROBLEMS.md)
lists the problems of the rest of an entry, and what else stops the load.

## Shared values

### Enums

| Enum | Values |
|---|---|
| side | `Allies`, `Enemies`. This is relative to the faction the effect acts for. |
| damage type | `Kinetic`, `Flux`, `True` |
| status | `PlasmaBurn`, `RiftBleed`, `Stasis`, `Overload`, `Blight` |
| stat | `Attack`, `Flux`, `Armor` |
| anchor | `TargetHex` is the hex the card or ability was aimed at. `SourceHex` is the hex the effect comes from (the caller's, else the source unit's). `PrimaryTarget` is the primary target's hex. `Commander` is the acting faction's commander's hex. `FrontlineAlly` is the hex of the acting faction's forward-most living ally (column ties prefer the ally with the most adjacent living allies, then the lowest unit ID). |
| relocate strategy | `DensestEnemyRow` chooses the anchor on the unit's own side whose rows hold the most living enemies. `FurthestFromEnemies` chooses the anchor on the unit's own side farthest from its nearest living enemy. |

### Hex point

`{ "firstOf": ["TargetHex", "SourceHex"], "fallback": { "col": 3, "row": 2 } }` is the hex of the first anchor
that has one. An anchor has no hex when what it names is absent or off the board.

| Field | Type |
|---|---|
| `firstOf` | non-empty list of anchors |
| `fallback` | optional. `{ "col": 0–6, "row": 0–5 }`, a hex on every board. Used when no anchor has a hex. Without it, there is no hex. |

### Status dose

`{ "status": "Stasis", "stacks": 1 }`: `status` is a status; `stacks` is an int ≥ 1.

### Stat modifier

An object with any of these fields: `maxHp`, `attack`, `flux`, `armor`, `range` (int ≥ 0) and `haste`, `leech`
(number ≥ 0). A stat that is left out does not change. At least one stat must be above 0, since a modifier that
changes nothing makes its buff do nothing. The modifier is additive and lasts for the rest of the battle.

## Steps

| Kind | Fields | What it does |
|---|---|---|
| `targeted` | `targets`: selector; `actions`: list of ≥ 1 action; `riders`: optional list of riders | Applies the actions to each chosen target in turn. Riders apply to the whole step. |
| `polarity` | `solar`: step; `umbral`: step | Runs `solar` while the battle's polarity is Solar, and `umbral` otherwise. |
| `summon` | `unit`: unit ID; `count`: int ≥ 1; `at`: hex point | Summons `count` units for the acting faction on the open hexes nearest `at`. |
| `forgeConstruct` | `construct`: unit ID; `attackBonus`, `maxHpBonus`, `shieldBonus`: int ≥ 0 | Summons the player's construct near the commander, or strengthens the one already fighting. |
| `bankEnergy` | `energy`: int ≥ 1 | The player banks energy for the next command phase. |
| `drawCards` | `cards`: int ≥ 1 | The player draws cards. |
| `grantEnergy` | `energy`: int ≥ 1 | The player gains energy now. |
| `gainEmbers` | `embers`: int ≥ 1 | The player gains Embers. |
| `gainConduit` | `conduit`: int ≥ 1 | The battle gains conduit. |
| `shiftPolarity` | `bonusConduit`: int ≥ 0 | Shifts the battle's polarity, with extra conduit. |
| `payCommanderHealth` | `health`: int ≥ 1 | The acting commander loses health as True damage from no source. |

## Selectors

Each selector chooses only living units.

| Kind | Fields | Chooses |
|---|---|---|
| `self` | none | the source unit |
| `commander` | none | the acting faction's commander |
| `primaryTarget` | none | the primary target, of either side |
| `primaryTargetOrCommander` | none | the primary target. Without one, the acting commander. A dead primary target chooses nobody. |
| `targetAllyOrSelf` | none | the primary target when it is an ally, else the source unit when that is an ally |
| `targetNonCommanderAlly` | none | the primary target when it is an ally other than a commander |
| `all` | `side` | every unit on the side, in ID order |
| `hexLine` | `side`; `reach`: int ≥ 1, optional | units on the side along the hex line from the source unit to the target hex (or the primary target's hex), nearest first, not counting the source's own hex. With `reach`, the line stops that many hexes from the source; without it, it runs to the target. Each hex is checked when the line reaches it. |
| `lowestHealth` | `side` | the unit on the side with the least health plus shield. Ties go to the lower ID. |
| `lowestHealthRatio` | `side` | the most hurt unit on the side: the lowest share of its Max HP left, shield aside. Ties go to the lower ID, so a unit at full HP is chosen only when none is hurt. The source counts like any unit on its side. With `heal` it heals the most hurt ally, with `grantShield` it shields it. |
| `targetOrLowestHealth` | `side` | the primary target when it is on the side, else the unit there with the least health plus shield |
| `targetOrMostStacks` | `side`; `status` | the primary target while it lives, whichever side it is on (unlike `targetOrLowestHealth`). Otherwise the unit on the side with the most stacks of the status (at least 1). Ties go to the lower ID. |
| `adjacent` | `side`; `center`: hex point | every unit on the side on a board hex next to `center`, in ID order |
| `nearestFirst` | `side`; `center`: hex point | every unit on the side, nearest to `center` first. Ties, and units off the board, go by ID. |
| `withinRadius` | `side`; `center`: hex point; `radius`: int ≥ 1 | every unit on the side within `radius` of `center`, in ID order. Nobody when `center` has no hex. |

## Actions

| Kind | Fields | What it does to each target |
|---|---|---|
| `damage` | `damageType`; `amount`: amount | Hits for the amount. |
| `heal` | `amount`: amount | Heals by the amount, when it is above 0. |
| `grantShield` | `amount`: amount | Shields by the amount, when it is above 0. |
| `grantMana` | `mana`: int ≥ 1 | Gives that much mana. |
| `drainMana` | `amount`: int ≥ 1 | Drains up to `amount` mana (clamped at 0). |
| `fillMana` | none | Fills the mana pool, when the target has one and it is not full. |
| `applyStatus` | `status`; `stacks`: int ≥ 1 | Applies the stacks. |
| `cleanse` | none | Removes negative statuses. |
| `stripShield` | none | Removes all shield. |
| `promote` | none | Promotes the target one tier. Commanders are never promoted. |
| `blink` | none | Moves the target to the target hex, when there is one. |
| `despawn` | none | Cleanly removes the target from the battlefield without treating it as a kill (no `UnitDiedEvent`, no on-death triggers, and no kill rewards). |
| `relocate` | `strategy`: relocate strategy | Moves the target, a multi-hex unit included, to the anchor its strategy chooses, moving any single-hex units standing there to their nearest open hexes. Nothing moves when no anchor fits. |
| `buff` | `modifier`: stat modifier | Raises stats by the modifier for the rest of the battle. |
| `buffStat` | `stat`; `amount`: amount | Raises one stat by the amount for the rest of the battle, when it is above 0. |
| `execute` | `healthThreshold`: number 0–1 | Kills the target with a True hit when its health is at most this fraction of its maximum (half that for bosses). |
| `burstBlight` | `damagePerStack`: int ≥ 1; `damageType` | Hits for `damagePerStack` per Blight stack, and consumes half of the stacks, rounded up. |
| `detonateBlight` | `damagePerStack`: int ≥ 1; `damageType`; `splashRadius`: int ≥ 0 | Consumes all Blight and hits for `damagePerStack` per stack. With a radius of 1 or more, the other enemies in that radius take half (at least 1). |
| `detonatePlasmaBurn` | `damagePerStack`: int ≥ 1; `conduitPerBonusDamage`: int ≥ 1; `damageType`; `splashRadius`: int ≥ 0 | Consumes all Plasma Burn and hits once for stacks × (`damagePerStack` + Conduit at the start of the step ÷ `conduitPerBonusDamage`). Splash works as for `detonateBlight`. |
| `shieldBash` | `baseDamage`: int ≥ 0; `shieldRatio`: number ≥ 0; `damageType` | Hits for `baseDamage` plus `shieldRatio` of a shield, raised by the source's apex multiplier. Aimed at an ally, the ally's shield powers a hit on the enemy nearest it. Aimed at an enemy, the source's own shield powers the hit. |
| `pull` | `toward`: hex point; `distance`: int ≥ 1 | Pulls the target up to `distance` hexes toward the point. |
| `knockback` | `awayFrom`: hex point; `distance`: int ≥ 1; `collisionDamage`: amount; `collisionStatus`: optional status dose | Pushes the target up to `distance` hexes away from the point. Running into something deals the collision damage and applies the status. |
| `dashAndCleave` | `dashDistance`, `cleaveRadius`, `knockbackDistance`: int ≥ 1; `damageType`; `damage`: amount; `collisionStatus`: optional status dose | The target dashes toward the nearest enemy. It then hits every enemy within `cleaveRadius` of where it stops, and knocks back the first one still standing. The dasher counts as the attacker. |
| `siphonMana` | `manaDrained`: int ≥ 1; `minimumGrant`: number ≥ 0; `recipients`: int ≥ 1; `recipientsNear`: hex point | Drains up to `manaDrained` mana. Gives the drained amount (at least `minimumGrant`) to each of the `recipients` allies with a mana pool nearest the point. |
| `swap` | `shield`: amount; `attackBonus`: int ≥ 0 | Swaps places with the acting commander (or, when the commander is dead or is the target, with the ally farthest from the target). Then it shields both and raises both their attack. |
| `sacrifice` | `commanderHeal`: int ≥ 0; `burstDamageType`; `burstDamage`: amount | Kills the target and heals the acting commander. Then it hits the enemy with the least health plus shield. |

## Amounts

| Kind | Fields | Value |
|---|---|---|
| `flat` | `value`: int ≥ 0 | `value` |
| `fluxScaled` | `base`: int ≥ 0; `fluxRatio`: number ≥ 0 | `base` + source flux × `fluxRatio` (rounded), raised by the source's apex multiplier, which is above 1 from tier 3 |
| `perX` | `perX`: int ≥ 0; `fluxRatio`: number ≥ 0 | `perX` × X spent + source flux × `fluxRatio` (rounded). No apex multiplier. |
| `half` | `of`: amount; `atLeast`: int ≥ 0 | half of `of`, rounded toward zero, but never below `atLeast` |
| `plusPerConduit` | `base`: amount; `bonusPerConduit`: int ≥ 0 | `base` + `bonusPerConduit` × Conduit at the start of the step |
| `plusPerEmber` | `base`: amount; `bonusPerEmber`: int ≥ 0 | `base` + `bonusPerEmber` × Embers held at the start of the step |
| `plusPerForge` | `base`: amount; `bonusPerForge`: int ≥ 0 | `base` + `bonusPerForge` × the forges the acting side's living units have recorded. A side with a living Forge unit but no forges counts one. |
| `plusPerTargetStatus` | `base`: amount; `status`; `bonusPerStack`: int ≥ 0 | `base` + `bonusPerStack` × the target's stacks of the status |

## Riders

| Kind | Fields | Effect on the step |
|---|---|---|
| `requireX` | none | The step runs only when at least 1 X was spent. |
| `spendAllEmbers` | none | Spends all Embers before the step acts. Per-Ember amounts still count the Embers held at the start. |
| `statusOnHit` | `status`; `stacks`: int ≥ 1 | Every hit also applies the stacks to a victim that survives it. |
| `rewardOnKill` | `energy`, `cards`: int ≥ 0 | When a hit of the step killed a unit, the player gains energy and draws cards. |
| `shiftPolarityAfter` | `bonusConduit`: int ≥ 0 | Shifts the battle's polarity after the step, with extra conduit. |

## Trigger reactions (`augments.json`)

An augment or innate trigger that reacts to a domain event declares `eventKind`, `priority`, `scope` and `effects`,
and may also state two optional countdown controls:

| Field | Type | Default | Meaning |
|---|---|---|---|
| `afterActivations` | int ≥ 1 | `1` | Number of matching event activations on that trigger instance before its effects fire. |
| `fireOnce` | bool | `false` | When `true`, the trigger fires once (on reaching `afterActivations`) and then deactivates for the rest of the battle. |

## Example

The Stasis Bolt order deals flux-scaled damage, then freezes the target, then draws a card:

```json
"orderEffects": [
  {
    "kind": "targeted",
    "targets": { "kind": "primaryTarget" },
    "actions": [
      { "kind": "damage", "damageType": "Flux", "amount": { "kind": "fluxScaled", "base": 24, "fluxRatio": 0.6 } }
    ]
  },
  {
    "kind": "targeted",
    "targets": { "kind": "primaryTarget" },
    "actions": [{ "kind": "applyStatus", "status": "Stasis", "stacks": 10 }]
  },
  { "kind": "drawCards", "cards": 1 }
]
```

## Adding a kind

A new kind is one record, one rule, one reader entry, one threat classification (for steps, selectors and actions) and
one row on this page. Prefer composing existing kinds: a heal of the ally with the least health plus shield is a
`targeted` step with `lowestHealth` (`Allies`) and `heal`, not a new kind. A new way to choose targets is just a new
selector; every action works with it.

1. **Record.** Add a sealed record to `AstralBreach.Domain.Content.Effects` (a step), or to its `Targeting`,
   `Actions`, `Amounts` or `Riders` namespace. Derive from `EffectStep`, `TargetSelector`, `UnitAction`,
   `Amount` or `StepRider`.
   - Give it exactly the fields it uses, each named for what it means.
   - If it holds other parts, override `Parts`. If it names unit definitions, override `UnitsNamed`, so that
     validation checks those IDs.
2. **Rule.** Add one class to the matching namespace under `AstralBreach.Domain.Combat.Abilities.Execution`.
   Derive it from `StepRunner<T>`, `TargetChooser<T>`, `ActionRunner<T>`, `AmountRule<T>` or `RiderRule<T>`.
   Register it in `StandardEffectKinds`.
   - The test `TheExecutorSupportsEveryKindOfEffectPart` fails until it is registered.
   - Content validation asks the executor which kinds it supports.
3. **Reader.** Add the kind's entry to the kind table in the matching reader in
   `AstralBreach.Infrastructure.Catalogs.Effects` (`StepJson`, `SelectorJson`, `ActionJson`, `AmountJson` or
   `RiderJson`). Read each field through `JsonFields` with its range, so that a bad value is a content problem.
4. **Threat scoring.** If the new kind is an `EffectStep`, `TargetSelector`, or `UnitAction`, add it to the matching
   switch in `AstralBreach.Domain.Run.MapGeneration.EncounterThreat`.
   - The test `EncounterThreatClassifiesEveryEffectStepSelectorAndAction` fails until it is classified.
5. **Docs.** Add a row to the table above.
6. **Golden.** If content uses the new kind, the effect characterization golden
   (`tests/AstralBreach.Application.Tests/Golden/effects.golden.txt`) gains lines for it. Review the new lines
   before you accept them.
