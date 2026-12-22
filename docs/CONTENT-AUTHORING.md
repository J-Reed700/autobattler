# Content Authoring Guide

All units, cards, relics, augments, commanders, encounters, and events live in `data/*.json`. Content is loaded and strictly validated at startup — unknown keys, missing required fields, and dangling IDs fail immediately with a full error report.

Use this guide as a practical cookbook alongside the two detailed references:
- **[CONTENT-EFFECTS.md](CONTENT-EFFECTS.md)** — every effect step, target selector, action, amount, and rider.
- **[CONTENT-PROBLEMS.md](CONTENT-PROBLEMS.md)** — every startup validation error and what every entry must declare.

---

## 1. Content Files Overview

| File | Defines | Key Cross-References |
|---|---|---|
| `data/units.json` | Playable units, commanders, summons, and enemies (`baseStats`, `activeAbility`, `innateTriggerIds`) | Referenced by `cards.json`, `commanders.json`, `encounters.json` |
| `data/cards.json` | Draftable & starter cards (`Unit`, `Order`, `Augment`, `Banner`) | Points to `deployUnitDefId` (`units.json`) or `augmentDefId` (`augments.json`) |
| `data/augments.json` | Passive stat bonuses, triggered effects, armaments, tier unlocks, and doctrine triggers | Referenced by `cards.json`, `units.json`, `relics.json`, `items.json`, `doctrines.json`, `enchantments.json` |
| `data/relics.json` | Run-wide passive relics (modifiers and/or `triggerId`) | Referenced by `commanders.json`; links to `augments.json` |
| `data/commanders.json` | The 6 playable commanders, their `startingRelicId`, and `starterDeckCardIds` | Links to `units.json`, `relics.json`, `cards.json` |
| `data/encounters.json` | Every act's enemy battles (`spawns` with hex `col` and `row` on the encounter's board, `spawnPulse`, optional `startingTier` (the promotion tier the enemy enters at, `1` to `3`; default `1`), optional `doctrineId`, optional `boardLayout`: `Standard7x6`, the default, with `col` 0–6 and `row` 0–5, `Colossal9x7`, with `col` 0–8 and `row` 0–6, or `Leviathan11x8`, with `col` 0–10 and `row` 0–7) | Links to `units.json`, `doctrines.json` |
| `data/doctrines.json` | Enemy encounter doctrines carried by a marked doctrine bearer | Links to `augments.json` (`priority: "Doctrine"`) |
| `data/items.json` | Consumables & run items (`grantedAugmentId`, etc.) | Links to `augments.json` |
| `data/enchantments.json` | Card/unit enchantments | Links to `augments.json` |
| `data/events.json` | Anomaly Shrine narrative events and choices | Links to rewards/effects |
| `data/cosmetics.json` | Unlockable cosmetics across cosmetic slots | Standalone |

> **Strict JSON rules:** Keys are case-sensitive `camelCase`. There are no hidden defaults — if a field is required and unused, state `null` (e.g. `"activeAbility": null`, `"orderEffects": null`). Unknown or misspelled keys always fail validation.

---

## 2. Recipe: Adding a New Playable Unit & Card

Adding a new unit touches a handful of well-tested places. Follow these steps in order:

### Step 1: Choose an ID with a faction keyword

Unit IDs follow `<faction>_<name>` (for example, `aegis_arc_dragoon`, `ossuary_blight_spitter`, `chrono_lancer`, `forge_anvil_smith`, `eclipse_sun_acolyte`, `kinetic_ram_trooper`).

`AstralBreach.Art.Tests` (`UnitKeywordCoverageTests`) verifies that every unit ID matches a faction keyword (unless explicitly listed as factionless), so a typo never silently falls back to neutral styling.

### Step 2: Add the unit to `data/units.json`

Copy an existing unit from the same faction and customize its stats, traits, and `activeAbility`:

```json
{
  "id": "aegis_arc_sentinel_mk2",
  "name": "Arc Sentinel Mk II",
  "unitClass": "Sentinel",
  "movementArchetype": "Skirmisher",
  "targetingPriority": "Nearest",
  "reforming": false,
  "traits": ["Aegis", "Flux"],
  "baseStats": {
    "maxHp": 44,
    "attack": 11,
    "flux": 10,
    "haste": 0.9,
    "armor": 2,
    "maxMana": 80,
    "manaRegen": 4.0,
    "critChance": 0.1,
    "critMultiplier": 1.5,
    "leech": 0.0,
    "range": 4,
    "moveTicks": 20
  },
  "activeAbility": {
    "id": "ab_aegis_arc_sentinel_mk2",
    "name": "Arc Lance",
    "description": "Deal 14 (+40% Flux) Flux damage to the target.",
    "effects": [
      {
        "kind": "targeted",
        "targets": { "kind": "primaryTarget" },
        "actions": [
          {
            "kind": "damage",
            "damageType": "Flux",
            "amount": { "kind": "fluxScaled", "base": 14, "fluxRatio": 0.4 }
          }
        ]
      }
    ]
  },
  "innateTriggerIds": [],
  "tier2BonusSummary": "★★ Veteran: +1 Range",
  "tier3BonusSummary": "★★★ Apex: +35% Ability Power, +10% Crit Chance & +2 Armor"
}
```

> Every active ability `id` must be unique across all units. See [CONTENT-EFFECTS.md](CONTENT-EFFECTS.md) for all effect kinds.

### Step 3: Add a Unit card to `data/cards.json`

```json
{
  "id": "card_aegis_arc_sentinel_mk2",
  "name": "Arc Sentinel Mk II",
  "description": "Deploy a ranged Hardlight Sentinel that fires Flux lances.",
  "cardType": "Unit",
  "energyCost": 3,
  "targetRule": "DeployOrPromoteHex",
  "deployUnitDefId": "aegis_arc_sentinel_mk2",
  "augmentDefId": null,
  "orderEffects": null,
  "factionTag": "aegis",
  "rarity": "Common"
}
```

### Step 4: Assign a weapon VFX profile

Open `src/AstralBreach.Client/Scenes/Board/Effects/WeaponVfxProfiles.cs` and add your unit ID to the matching `WeaponVfxProfile` list (`Hardlight`, `OssuaryBio`, `Chrono`, `Forge`, `Eclipse`, `Kinetic`, etc.).

`AstralBreach.Client.Tests` enforces that **every** unit in `data/units.json` has an entry here.

### Step 5: Author procedural unit art (Unit Forge)

Unit tokens are authored as procedural C# shapes in `art/unitforge/harness/` and baked to PNGs in `src/AstralBreach.Client/Assets/Units/`:

1. Follow [art/unitforge/GUIDE.md](../art/unitforge/GUIDE.md) to create `Designs<YourUnit>.cs`, register it in `art/unitforge/harness/Designs.cs`, and add its render spec to `art/unitforge/units.txt`.
2. Iterate visually with:
   ```sh
   cd art/unitforge
   scripts/look.sh aegis_arc_sentinel_mk2
   ```
   Confirm `0 flag(s)` from the linter and inspect `renders/look/aegis_arc_sentinel_mk2/look.png` at 4×/8× zoom.
3. Bake Godot PNGs (`*_standard.png`, `*_elite.png`, `*_champion.png`, `*_strip.png`) and update `src/AstralBreach.Client/Assets/Units/manifest.json`:
   ```sh
   tools/pf-studio.sh export-godot
   ```

### Step 6: Update catalog count tests & goldens

1. Update the expected counts in `tests/AstralBreach.Application.Tests/ContentCatalogTests.cs` (`Units.Count`, `Cards.Count`, etc.).
2. Run the validation, art, and client tests:
   ```sh
   $DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
   $DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj
   $DOTNET test tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj
   ```
3. Adding units/cards changes the characterization goldens in `Application.Tests`. Review the `*.actual.txt` diffs and re-record deliberately with:
   ```sh
   ASTRAL_UPDATE_GOLDEN=1 $DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
   ```

---

## 3. Recipe: Adding an Order Card, Augment, or Relic

### Order Card (`data/cards.json`)

An Order card sets `"cardType": "Order"`, `"deployUnitDefId": null`, `"augmentDefId": null`, and provides a non-empty `"orderEffects"` array:

```json
{
  "id": "card_aegis_dome",
  "name": "Aegis Dome",
  "description": "Grant 24 (+50% Flux) Shield and +2 Armor to all allied units within radius 1 of the target hex.",
  "cardType": "Order",
  "energyCost": 1,
  "targetRule": "AnyHex",
  "deployUnitDefId": null,
  "augmentDefId": null,
  "orderEffects": [
    {
      "kind": "targeted",
      "targets": {
        "kind": "withinRadius",
        "side": "Allies",
        "center": { "firstOf": ["TargetHex", "PrimaryTarget"] },
        "radius": 1
      },
      "actions": [
        {
          "kind": "grantShield",
          "amount": { "kind": "fluxScaled", "base": 24, "fluxRatio": 0.5 }
        }
      ]
    }
  ],
  "factionTag": "aegis",
  "rarity": "Common"
}
```

### Triggered Augment (`data/augments.json`) + Relic (`data/relics.json`)

An augment that reacts to a battle event declares `eventKind`, `priority`, `scope` (`Any`, `Allied`, or `Owner`), `slotCategory`, and at least one step in `effects`:

```json
{
  "id": "relic_example_trigger",
  "name": "Example Resonance",
  "description": "At the start of each Clash Pulse, grant 10 Shield to adjacent allies.",
  "eventKind": "PulseStarted",
  "priority": "Relic",
  "scope": "Any",
  "slotCategory": "Augment",
  "effects": [
    {
      "kind": "targeted",
      "targets": {
        "kind": "adjacent",
        "side": "Allies",
        "center": { "firstOf": ["SourceHex", "TargetHex"] }
      },
      "actions": [
        {
          "kind": "grantShield",
          "amount": { "kind": "fluxScaled", "base": 10, "fluxRatio": 0.0 }
        }
      ]
    }
  ]
}
```

Then wire it into `data/relics.json` via `"triggerId": "relic_example_trigger"` (or attach stat `modifiers`, or both — a relic with neither fails validation with `RelicWithoutEffect`).

---

## 4. Fast Validation Feedback

Whenever you edit `data/*.json`, run the catalog tests first to catch typos, missing fields, or broken references in seconds:

```sh
$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj --filter "FullyQualifiedName~Content"
```

Validation errors pinpoint the exact file, entry ID, and field, for example:

```text
UnknownField at cards.json: Cards[card_my_unit].EnrgyCost
MissingField at cards.json: Cards[card_my_unit].EnergyCost
DanglingReference at cards.json: Cards[card_my_unit].DeployUnitDefId (missing_unit_id)
```

See [CONTENT-PROBLEMS.md](CONTENT-PROBLEMS.md) for the meaning of every validation problem code.

---

## 5. Testing Balance with BalanceRunner

Use `tools/AstralBreach.BalanceRunner` to check how new or tweaked content performs across commanders, modes, and acts:

```sh
# Quick check across all suites (5 deterministic trials per scenario)
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite all --trials 5 --mode both --act all

# Focus on a single suite: encounters | units | cards | drafts | all
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite units --trials 10 --mode tactical --act 1
```

Available flags:

```text
--suite encounters|units|cards|drafts|all
--trials N
--mode tactical|blitz|both
--act 1|2|3|4|5|all
--depth N
```

- **encounters**: Encounter win-rate matrix and commander parity.
- **units**: Per-unit combat telemetry and outlier detection.
- **cards**: Paired A/B marginal power audit per card.
- **drafts**: Monte Carlo draft campaign simulations.
