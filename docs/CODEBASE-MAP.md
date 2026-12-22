# Codebase Navigation Map

Use this map whenever you need to find where a feature, rule, screen, asset, or test lives in **Astral Breach**.

For the strict dependency rules between layers, see [ARCHITECTURE.md](ARCHITECTURE.md).

---

## 1. "Where Do I Go To..." Quick Lookup

| What you want to change or inspect | Start here |
|---|---|
| Unit stats, traits, abilities, or card costs | `data/units.json`, `data/cards.json` (see [CONTENT-AUTHORING.md](CONTENT-AUTHORING.md)) |
| Relics, augments, doctrines, items, events, encounters | `data/*.json` |
| Damage math, armor, shields, crits, leech | `src/AstralBreach.Domain/Battle/Damage/` |
| Status effects (Blight, Stasis, Overload, Burn, etc.) | `src/AstralBreach.Domain/Combat/Statuses/` |
| Unit targeting priorities (`Nearest`, `Furthest`, `HighestMana`, etc.) | `src/AstralBreach.Domain/Combat/Policies/` |
| Ability / Order / Augment effect step execution | `src/AstralBreach.Domain/Combat/Abilities/` & `Domain/Content/Effects/` |
| Hex grid math, distance, line-of-sight, neighbors | `src/AstralBreach.Domain/Spatial/` |
| Unit movement, dashes, knockback, collisions | `src/AstralBreach.Domain/Battle/Movement/` |
| Deploying cards & unit promotions (`Standard` → `Elite` → `Champion`) | `src/AstralBreach.Domain/Battle/Deployment/` & `Domain/Content/Promotions/` |
| Tactical Clash vs Realtime Blitz pacing | `src/AstralBreach.Domain/Battle/Modes/` & `Battle/Pulses/` |
| Eclipse Solar/Umbral polarity & Forge Star economy | `src/AstralBreach.Domain/Battle/Polarity/` & `Battle/Economy/` |
| Deck draw, hand, discard, energy | `src/AstralBreach.Domain/Deck/` |
| Run map generation, acts, rewards, shops, shrines | `src/AstralBreach.Domain/Run/` |
| Meta progression, unlocks, cosmetics | `src/AstralBreach.Domain/Meta/` |
| Session orchestration & UI snapshots | `src/AstralBreach.Application/Services/` & `Application/Snapshots/` |
| Startup JSON content validation checks | `src/AstralBreach.Application/Validation/Checks/` |
| JSON loading & save-file serialization | `src/AstralBreach.Infrastructure/Catalogs/` & `Persistence/` |
| Sound effect DSP recipes & cue definitions | `src/AstralBreach.Audio/Recipes/` & `Audio/Cues/` |
| How SFX play in Godot & map to game events | `src/AstralBreach.Client/Presentation/Audio/` |
| 3D HD-2D board, hex tiles, lighting, camera, standees | `src/AstralBreach.Client/Scenes/Board/` |
| Weapon projectiles, beams, hit VFX, faction profiles | `src/AstralBreach.Client/Scenes/Board/Effects/` & `Board/Vfx/` |
| Tactical range/target overlays & hex highlights | `src/AstralBreach.Client/Scenes/Board/Overlay/` & `Board/Highlight/` |
| Hand cards, battle HUD, star chart, market, armory, tooltips | `src/AstralBreach.Client/Scenes/UI/` |
| Player-facing text, colors, fonts, glossary entries | `src/AstralBreach.Client/Presentation/` |
| Godot shaders | `src/AstralBreach.Client/Shaders/` |
| Procedural unit tokens (3D-to-pixel-art Unit Forge) | `art/unitforge/harness/` (see [UNIT-FORGE-AND-STUDIO.md](UNIT-FORGE-AND-STUDIO.md)) |
| Baked Godot unit portraits & strips | `src/AstralBreach.Client/Assets/Units/` |
| Procedural emblems, banners, vistas, runtime SDF fallbacks | `src/AstralBreach.Art/` |
| Core PixelForge raymarching & cel-shading engine | `external/PixelForge/` |
| Balance simulation bot | `tools/AstralBreach.BalanceRunner/` |
| Verification gate: what a change must pass, cached passes, the balance A/B | `tools/AstralBreach.Gate/`, run by `tools/gate.sh` |

---

## 2. Source Projects (`src/`)

### `src/AstralBreach.Domain` — Pure Deterministic Game Rules
Zero Godot, zero `System.IO`, zero networking. Internal modules follow a strict left-to-right dependency order:

```text
Primitives ← Content ← Events ← Spatial ← Deck ← Combat ← Battle ← Run ← Meta
```

- **`Primitives/`** — Strongly typed IDs, deterministic RNG (`DeterministicRng`), fixed-point / tick primitives, enums.
- **`Content/`** — Immutable content definitions loaded from `data/*.json`:
  - `Effects/` — Typed effect step AST (`TargetedStep`, `SummonStep`, `ShiftPolarityStep`, `GainStarsStep`, etc.)
  - `Promotions/` — Tier promotion rules (`PromotionStages`: `Standard`, `Elite`, `Champion`, `HasReachedApex`, `Stars`)
  - `Stats/` — Stat blocks, modifiers, and scaling math
  - `Traits/` — Faction & class trait definitions and thresholds
- **`Events/`** — Strongly typed battle and run domain events emitted during simulation.
- **`Spatial/`** — Axial/offset hex coordinates, grid bounds for each board layout (standard 7×6, colossal 9×7, leviathan 11×8), multi-hex footprints, pathing, line/radius queries.
- **`Deck/`** — Draw pile, hand, discard, exhaust, card play eligibility queries.
- **`Combat/`** — Unit runtime state & rules:
  - `Abilities/` — Active ability & order execution
  - `Entities/` — `Unit` state
  - `Policies/` — Target selection & movement policies
  - `Statuses/` — Status definitions, stacking, decay, triggers
  - `Traits/` — Active trait synergy evaluation
  - `ValueObjects/` — Damage packets, shields, mana transfers
- **`Battle/`** — Full battle simulation loop broken into single-job folders:
  - `Augments/`, `Damage/`, `Deployment/`, `Economy/`, `Modes/`, `Movement/`, `Outcome/`, `Polarity/`, `Pulses/`, `Scaling/`, `Setup/`, `Spawning/`, `Timeline/`, `Triggers/`, `Units/`
- **`Run/`** — Roguelike five-act run loop:
  - `MapGeneration/` — Star chart node graph & act generation
  - `Picking/` — Draft offers, shop/market rolls, relic/augment pools
- **`Meta/`** — Cross-run unlocks, commander mastery, cosmetic selection.

### `src/AstralBreach.Application` — Use Cases, Snapshots & Validation
- **`Commands/`** — Input commands sent from Client (play card, end prep, pick reward, buy market item, etc.).
- **`Ports/`** — Interfaces implemented by `Infrastructure` (content catalog loading, run/meta save repositories).
- **`Rules/`** — Application-level queries and screen-flow rules.
- **`Services/`** — Stateful session coordinators (`RunSession`, `BattleSession`) that advance `Domain` and emit snapshots.
- **`Snapshots/`** — Immutable DTOs carrying pre-computed Domain answers straight to the Client so UI code never re-derives rules.
- **`Validation/Checks/`** — Exhaustive startup content integrity checks (see [CONTENT-PROBLEMS.md](CONTENT-PROBLEMS.md)).

### `src/AstralBreach.Infrastructure` — JSON Loading & Saves
- **`Catalogs/`** — Strict JSON deserialization and enum/ID resolution for `data/*.json` (plus `Catalogs/Effects/` for polymorphic effect step parsing).
- **`Persistence/RunSaves/` & `Persistence/MetaSaves/`** — Versioned save envelopes and DTO mappers (never serializes Domain types directly; damaged saves are reported gracefully).

### `src/AstralBreach.Audio` — Pure-C# DSP Audio Engine
Zero external dependencies (BCL only).
- **`Cues/`** — `SfxCue` enum and cue metadata (volume, cooldown, pitch jitter).
- **`Dsp/`** — Oscillators, filters, envelopes, noise, reverb/delay building blocks.
- **`Recipes/`** — Procedural sound synthesis recipes for every UI, combat, ability, and faction cue.
- **`Synthesis/`** — 16-bit PCM baker consumed by both `AstralBreach.Audio.Tests` and Godot's `SfxStreamBank`.

### `src/AstralBreach.Art` — Procedural Pixel-Art Recipes
Built on `external/PixelForge`.
- **`Backdrops/` & `Backdrops/Vistas/`** — Act & faction battle vistas and atmospheric backdrops.
- **`Props/Banners/` & `Props/Emblems/`** — Faction emblems, banners, and UI iconography.
- **`Units/`** — Shared rig profiles (`Units/Profile/`), gear primitives (`Units/Gear/`), human/rig helpers (`Units/Humans/`, `Units/Rig/`), and runtime SDF portrait fallbacks.

### `src/AstralBreach.Client` — Godot 4.7.2 Presentation Layer
Presentation only — reads Application snapshots, dispatches Commands, owns no game rules.
- **`Startup/`** — Composition root (`GameApp`), service wiring (`ArtLibrary`, `SfxManager`, catalog loading, save loading).
- **`Presentation/`** — Pure C# formatting/text owners (`*Text`), `AstralPalette`, `ClientFonts`, `ClientShaders`, `Audio/` playback wiring, and `Glossary/` entries.
- **`Scenes/Board/`** — The 3D HD-2D hex battlefield:
  - `Camera/` — Camera rig & framing
  - `Effects/` — `WeaponVfxProfiles.cs` (maps every unit ID to its weapon VFX style)
  - `Geometry/` — Hex board meshes & monoliths
  - `Highlight/` — Hover, range, target, and deployment highlights
  - `Interaction/` & `Pointer/` — Raycasting, drag-and-drop card targeting
  - `Lighting/` — Board lighting & environment
  - `Overlay/` — Tactical overlays, range arcs, intent indicators
  - `Scene/` — Board scene root & orchestration
  - `Standees/` — Unit token standees (256px mipmapped art), health/mana/status bars, promotion badges
  - `Vfx/` — Projectiles, beams, impacts, explosions, floating combat numbers
- **`Scenes/UI/`** — All 2D screens & HUD views:
  - `Title/`, `MapNavigation/`, `Battle/`, `HandFan/`, `CardFace/`, `Inspector/`, `CombatLog/`, `Deck/`, `Market/`, `Armory/`, `Forge/`, `Shrine/`, `Vault/`, `ActTransition/`, `RunEnd/`, `Glossary/`, `Leaderboard/`, `Barks/`, `Parts/`
- **`Shaders/`** — Custom Godot shaders for cards, standees, hexes, and screen effects.
- **`Assets/Units/`** — Baked unit sprites (`<id>_standard.png`, `<id>_elite.png`, `<id>_champion.png`, `<id>_strip.png`, and `manifest.json`) exported from Unit Forge / PixelForge Studio.
- **`Assets/Fonts/`** — Game & symbol fonts.
- **`Diagnostics/`** — `--smoke-test` driver (`SmokeTestDriver`), `SfxEngineCheck.tscn`, and `Goldens/` (21 deterministic headless golden view scenes).

---

## 3. Test Projects (`tests/`)

| Project | What it verifies |
|---|---|
| `AstralBreach.Domain.Tests` | Combat math, hex grid, targeting, deck, statuses, traits, abilities, run generation, promotions |
| `AstralBreach.Application.Tests` | `RunSession`/`BattleSession` flows, startup content validation, effect characterization goldens |
| `AstralBreach.Audio.Tests` | DSP synthesis stability and `Golden/sfx-cues.golden.txt` SHA-256 hashes |
| `AstralBreach.Art.Tests` | Faction keyword coverage (`UnitKeywordCoverageTests`), silhouette/symmetry & art recipe checks |
| `AstralBreach.Client.Tests` | Pure C# presentation/text logic, `WeaponVfxProfiles` coverage for all units in `data/units.json` |
| `AstralBreach.Architecture.Tests` | Layer boundaries, file/method length, complexity, param counts, static state, naming (tested in all 4 build configs) |
| `AstralBreach.BalanceRunner.Tests` | CLI argument parsing and balance runner suite logic |
| `AstralBreach.Gate.Tests` | The gate's input map, fingerprint, pass cache, coverage check, scheduler and A/B row matching |
| `PixelForge.Studio.Server.Tests` | Studio API endpoints, override persistence, and Godot export pipeline |
| `AstralBreach.TestSupport` / `.Tests` | Shared test fixtures and `ShippedContent.Catalog` |
| `external/PixelForge/tests/PixelForge.Tests` | Core PixelForge SDF, cel-shading, edge-line, and rasterizer tests |

---

## 4. Tools & Art Pipeline Directories

- **`art/unitforge/`** — Standalone 3D-to-pixel-art token authoring harness, scripts, overrides, and design briefs. See [UNIT-FORGE-AND-STUDIO.md](UNIT-FORGE-AND-STUDIO.md).
- **`tools/`** — Balance runner, PixelForge Studio server/web app, art contact-sheet generator, and headless verification scripts. See [TOOLS-AND-TESTING.md](TOOLS-AND-TESTING.md).
- **`data/`** — All 11 game content JSON catalogs. See [CONTENT-AUTHORING.md](CONTENT-AUTHORING.md).
- **`external/PixelForge/`** — The procedural renderer engine. See [external/PixelForge/README.md](../external/PixelForge/README.md).
