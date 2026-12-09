# Astral Breach

**Astral Breach** is a dark fantasy / sci-fi hex-grid deckbuilder auto-battler built with **C# (.NET 11)** and **Godot 4.7.2 (.NET)**.

Command one of six factions across a 3-act roguelike run: draft units, orders, armaments, and relics; deploy and promote units on a hex battlefield (`Standard` → `Elite` → `Champion`); and battle in either **Tactical Clash** (pulse-based tactical pacing) or **Realtime Blitz** (continuous real-time action).

All game art is rendered procedurally in C# by [PixelForge](external/PixelForge/README.md) (no image generators or external raster art), and all sound effects are synthesized from pure C# DSP recipes in `AstralBreach.Audio`.

---

## Factions & Commanders

| Commander | Faction | Core Fantasy & Mechanics |
|---|---|---|
| **Vaelis, The Aegis-Conduit** | `aegis` — Aegis Directorate | Hardlight mechs, reinforced shields, and cascading Flux relays |
| **Kaelen, The Reef Symbiont** | `ossuary` — Abyssal Verdance | Bioluminescent bio-swarms, virulent Blight spores, and reef leviathans |
| **Vexia, The Chrono-Weaver** | `chrono` — Chrono-Syndicate | Temporal Stasis control, Reaper assassins, and Rift Bleed executions |
| **Solarius, The Astral Forgemaster** | `forge` — Astral Forge | Persistent Star economy, forged armaments, and an upgrading Sovereign Colossus |
| **Selene, The Eclipse Weaver** | `eclipse` — Eclipse Order | Solar-Umbral polarity shifting and Conduit-scaled spells & shields |
| **Varek, The Kinetic Vanguard** | `kinetic` — Kinetic Vanguard | Hex-shift momentum, formation swaps, dashes, and collision slams |

---

## Prerequisites

- **Git** (with submodule support for `external/PixelForge`)
- **.NET 11 SDK** (`net11.0`)
  - *macOS note:* Install the official Microsoft .NET 11 SDK (installs to `/usr/local/share/dotnet/dotnet`). Homebrew's `dotnet` formula may be SDK 10 and cannot build `net11.0`.
  - *Windows:* `winget install -e --id Microsoft.DotNet.SDK.11`, then open a new terminal and check that `dotnet --list-sdks` lists an `11.x` SDK.
- **Godot 4.7.2 (.NET / Mono)**
  - *macOS:* `brew install --cask godot-mono` (installs `/opt/homebrew/bin/godot-mono`)
  - *Windows:* `winget install -e --id GodotEngine.GodotEngine.Mono`. The package id must end in `.Mono`: plain `GodotEngine.GodotEngine` is the build without C# support and cannot run this project. If you installed that one, remove it first with `winget uninstall -e --id GodotEngine.GodotEngine`, because both packages claim the same `godot` command alias.
  - *Linux:* Download **Godot 4.7.2 .NET** from [godotengine.org](https://godotengine.org/download)
- **Optional (art & studio tooling only):**
  - **Node.js + npm** — for the PixelForge Studio web UI (`tools/pf-studio.sh`)
  - **Python 3** (stdlib only, no pip packages) — for Unit Forge inspection & lint scripts (`art/unitforge/scripts/`)

For platform-specific installation notes, IDE setup, and troubleshooting, see [docs/GETTING-STARTED.md](docs/GETTING-STARTED.md).

---

## Quick Start

### 1. Clone with submodules

`external/PixelForge` is a git submodule referenced directly by `AstralBreach.Art`:

```sh
git clone --recurse-submodules https://github.com/J-Reed700/autobattler.git
cd autobattler
```

If you already cloned without `--recurse-submodules`:

```sh
git submodule update --init --recursive
```

### 2. Build & run the game

From the repository root, run one command. It builds the C# code, then opens the game:

| Platform | Command |
|---|---|
| macOS / Linux | `tools/run.sh` |
| Windows (Command Prompt or PowerShell) | `tools\run` |

Always start the game this way from a terminal. Godot started on its own doesn't rebuild C#. It runs whatever was last compiled, so after a pull, a branch switch or a code edit you would see an old build.

The scripts look for the tools in their usual install places: on macOS, `/usr/local/share/dotnet/dotnet` and `/opt/homebrew/bin/godot-mono`; on Windows, `dotnet` on your `PATH` and the Godot that winget installed. If yours are somewhere else, set `DOTNET` and `GODOT` to their full paths (`run.cmd` reads only `GODOT`).

You can also run the game from the editor. Open Godot 4.7.2 (.NET), import `src/AstralBreach.Client/project.godot` and press **F5**; the editor rebuilds C# itself.

To run a git worktree (for example `.claude/worktrees/<name>`), use that worktree's own script, such as `.claude/worktrees/<name>/tools/run.sh` (on Windows, `.claude\worktrees\<name>\tools\run`). It builds and opens that worktree, not the main checkout.

> On a brand-new clone, Godot will import project metadata into `src/AstralBreach.Client/.godot/` (git-ignored) on first launch.

### 3. Verify your setup

Run the domain test suite and headless end-to-end smoke test:

```sh
DOTNET_CLI_USE_MSBUILD_SERVER=0 /usr/local/share/dotnet/dotnet test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj
tools/smoke.sh
```

If `dotnet` or `godot-mono` live at custom paths on your machine, override them via environment variables:

```sh
DOTNET=/path/to/dotnet GODOT=/path/to/godot-mono tools/smoke.sh
```

**Windows:** Run `dotnet test tests\AstralBreach.Domain.Tests\AstralBreach.Domain.Tests.csproj` from any terminal. The Godot check scripts (`tools/smoke.sh`, `tools/sfx-golden.sh`, `tools/client-goldens.sh`) run on macOS and Linux only. They move Godot's save folder to a throwaway directory through `HOME` and the XDG folders, which Godot on Windows ignores, so the smoke test refuses to start there rather than touch your saves.

---

## Repository Map

| Path | Description |
|---|---|
| `src/AstralBreach.Domain` | Pure, deterministic C# game rules (combat, hex grid, deck, battle loop, run map, content model). Zero Godot/IO dependencies. |
| `src/AstralBreach.Application` | Use cases (`RunSession`, `BattleSession`), commands, immutable UI snapshots, startup content validation, and ports. |
| `src/AstralBreach.Infrastructure` | JSON catalog loader (`data/*.json`) and versioned save-file persistence implementing Application ports. |
| `src/AstralBreach.Audio` | Pure-C# DSP sound-effect synthesizer (BCL only, zero dependencies). Renders 16-bit PCM cues. |
| `src/AstralBreach.Art` | Procedural pixel-art recipes (portraits, emblems, banners, backdrops) built on PixelForge. |
| `src/AstralBreach.Client` | Godot 4.7.2 presentation layer: scenes, presenters/views, shaders, audio playback, and baked unit sprites (`Assets/Units/`). |
| `data/` | Single source of truth for game content (`units.json`, `cards.json`, `augments.json`, `relics.json`, `commanders.json`, `encounters.json`, `doctrines.json`, `items.json`, `enchantments.json`, `events.json`, `cosmetics.json`). |
| `tests/` | Unit, characterization/golden, architecture-enforcement, audio, art, client-presentation, and tool test suites. |
| `tools/` | `AstralBreach.BalanceRunner`, `PixelForge.Studio.Server` / `Web`, `AstralBreach.Art.Sheet`, client goldens, and the game launchers (`run.sh`, `run.cmd`), and verification scripts (`smoke.sh`, `sfx-golden.sh`, `client-goldens.sh`, `pf-studio.sh`). |
| `art/unitforge/` | Procedural 3D-to-pixel-art Unit Forge for authoring standing unit tokens (Standard / Elite / Champion). |
| `external/PixelForge/` | Git submodule: the pure-C# SDF raymarching & cel-shading pixel-art engine. |
| `docs/` | Architecture contract, onboarding guides, and content schemas. |

---

## Architecture at a Glance

```text
            ┌──────────────────────────────────────────┐      ┌────────────────┐
            │ Client (Godot)  — presentation only      ├─────►│     Audio      │  pure C# DSP (BCL only)
            │                                          │ uses └────────────────┘
            │                                          ├──────► Art ──► PixelForge (submodule)
            └───────┬───────────────────────┬──────────┘
                    │ uses                  │ composition roots only
            ┌───────▼────────┐      ┌───────▼────────┐
            │  Application   │◄─────┤ Infrastructure │  JSON loading & saves
            └───────┬────────┘      └───────┬────────┘
                    │ uses                  │
            ┌───────▼───────────────────────▼────────┐
            │  Domain  — pure, deterministic C#      │
            └────────────────────────────────────────┘
```

- **Strict layer boundaries & code metrics** are enforced automatically by `tests/AstralBreach.Architecture.Tests` across all 4 build configurations (`Debug`, `Release`, `ExportDebug`, `ExportRelease`).
- **One owner per rule:** Game logic lives in `Domain`; `Application` exposes snapshots; `Client` renders without re-deriving rules.
- **Data-driven content:** All units, cards, relics, encounters, and effects are defined in `data/*.json` and strictly validated at startup.
- **Warnings are errors** across the entire codebase, including unused `using` directives (`IDE0005`) and XML doc comments.

Read [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) before making structural changes.

---

## Testing & Verification

Build and test projects **individually** (because `AstralBreach.slnx` includes the Godot client project):

```sh
export DOTNET=/usr/local/share/dotnet/dotnet
export DOTNET_CLI_USE_MSBUILD_SERVER=0

# Core & tool builds
$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj
$DOTNET build tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj

# Test suites
$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj
$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
$DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj
$DOTNET test tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj
$DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj
$DOTNET test tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj
$DOTNET test tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj
$DOTNET test tests/PixelForge.Studio.Server.Tests/PixelForge.Studio.Server.Tests.csproj

# Architecture rules (all 4 build configurations)
for c in Debug Release ExportDebug ExportRelease; do
  $DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj -c $c
done

# Headless Godot checks
tools/smoke.sh
tools/sfx-golden.sh
tools/client-goldens.sh
```

While iterating, run only the test projects and golden scenes relevant to your change; run the full gate before opening a PR or committing.

---

## Developer Tools

| Tool | Command | Purpose |
|---|---|---|
| **Balance Runner** | `$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite all --trials 5 --mode both --act all` | Deterministic bot simulations for encounter winrates, unit telemetry, card A/B power audits, and draft campaigns |
| **Smoke Test (windowed)** | `tools/smoke.sh --screenshots /tmp/astral-shots` | Plays a seeded end-to-end run through real screens and captures screenshots |
| **PixelForge Studio** | `tools/pf-studio.sh` | Local web UI (`http://127.0.0.1:4173`) for inspecting renders, pixel overrides, and exporting sprites to Godot (`export-godot`) |
| **Roster Review & Pins** | `tools/roster-review.sh` | Local click-to-pin review UI (`http://127.0.0.1:5188`) for triaging all units, comparing Before vs After, and saving pixel-level fix requests to `art/unitforge/reviews/feedback.json` |
| **Unit Forge** | `cd art/unitforge && scripts/look.sh <unit_id>` | Procedural unit token design loop (build, render, face/lint check, zoom sheet). Run `scripts/freeze.sh` once on a fresh clone |
| **Art Contact Sheets** | `$DOTNET run --project tools/AstralBreach.Art.Sheet -- <out-dir>` | Generates portrait/emblem/banner/backdrop contact sheets, clone analysis, and review pages |

---

## Documentation Index

### Onboarding & Navigation
- **[docs/GETTING-STARTED.md](docs/GETTING-STARTED.md)** — Full environment setup (macOS/Linux/Windows), IDE tips, inner-loop workflows, and troubleshooting.
- **[docs/CODEBASE-MAP.md](docs/CODEBASE-MAP.md)** — "Where do I find X?" lookup table and folder-by-folder map of `src/`, `tests/`, `tools/`, and `data/`.
- **[docs/TOOLS-AND-TESTING.md](docs/TOOLS-AND-TESTING.md)** — Complete CLI reference for running tests, headless goldens, smoke tests, and the Balance Runner.
- **[CONTRIBUTING.md](CONTRIBUTING.md)** — Team conventions, automatically enforced code rules, golden-master workflow, and pre-PR checklist.

### Art & Unit Forge
- **[docs/UNIT-FORGE-AND-STUDIO.md](docs/UNIT-FORGE-AND-STUDIO.md)** — Practical handbook for running Unit Forge (`look.sh`, `lintall.sh`, `regress.sh`, `forge.sh`), PixelForge Studio (`tools/pf-studio.sh`), and baking PNGs to Godot (`export-godot`).
- **[art/unitforge/GUIDE.md](art/unitforge/GUIDE.md)** — Deep design guide for procedural 3D-to-pixel-art unit authoring.
- **[art/unitforge/design/factions.md](art/unitforge/design/factions.md)** — Authoritative faction palettes, shape languages, emissives, and silhouette hooks.
- **[external/PixelForge/README.md](external/PixelForge/README.md)** — Overview of the PixelForge procedural pixel-art renderer submodule.

### Content & Architecture
- **[docs/CONTENT-AUTHORING.md](docs/CONTENT-AUTHORING.md)** — Step-by-step cookbook for adding/editing units, cards, relics, augments, and encounters in `data/*.json`.
- **[docs/CONTENT-EFFECTS.md](docs/CONTENT-EFFECTS.md)** — Complete schema for ability, order, and augment effect steps.
- **[docs/CONTENT-PROBLEMS.md](docs/CONTENT-PROBLEMS.md)** — Reference for all startup content validation errors.
- **[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)** — Authoritative layer contract, code rules, and verification gates.
- **[AGENTS.md](AGENTS.md)** — Strict working contract used by AI coding agents and code reviewers in this repo.
