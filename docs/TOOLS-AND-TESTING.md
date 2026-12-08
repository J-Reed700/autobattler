# Tools, Balance Runner & Testing Reference

Complete command reference for every developer tool, test project, and headless Godot verification script in **Astral Breach**.

> **macOS environment setup:** Set these once in your terminal (or `~/.zshrc`) so every command uses **.NET 11** and avoids stale MSBuild daemons:
> ```sh
> export DOTNET=/usr/local/share/dotnet/dotnet
> export GODOT=/opt/homebrew/bin/godot-mono
> export DOTNET_CLI_USE_MSBUILD_SERVER=0
> ```
> On Linux or Windows where `dotnet --version` is already `11.x`, use `export DOTNET=dotnet` and point `GODOT` to your Godot 4.7.2 (.NET) binary.

---

## 1. Running the Game

```sh
# Build the Godot C# client
$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj

# Launch the game from terminal
"$GODOT" --path src/AstralBreach.Client

# First-time headless import (if .godot/ doesn't exist yet)
"$GODOT" --headless --path src/AstralBreach.Client --import
```

Or open `src/AstralBreach.Client/project.godot` in the **Godot 4.7.2 (.NET)** editor and press **F5**.

---

## 2. Automated Test Suites (`tests/`)

Always pass **individual `.csproj` paths** (do not run `dotnet test AstralBreach.slnx`, which includes the Godot client project):

| Test Project | Command | Scope |
|---|---|---|
| **Domain** | `$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj` | Pure combat, hex, deck, status, trait, promotion, and run rules |
| **Application** | `$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj` | Sessions, content validation, effect characterization goldens |
| **Audio** | `$DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj` | Pure-C# DSP synthesis + `sfx-cues.golden.txt` SHA-256 check |
| **Art** | `$DOTNET test tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj` | Faction keyword coverage, procedural art recipes, symmetry |
| **Client** | `$DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj` | Presentation text/formatting & `WeaponVfxProfiles` completeness |
| **TestSupport** | `$DOTNET test tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj` | Shared test harness & shipped catalog integrity |
| **BalanceRunner** | `$DOTNET test tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj` | Balance CLI parser & simulation suites |
| **Studio Server** | `$DOTNET test tests/PixelForge.Studio.Server.Tests/PixelForge.Studio.Server.Tests.csproj` | PixelForge Studio HTTP API, overrides, Godot export |
| **Architecture** | `$DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj -c <Config>` | Enforces layer boundaries, file/method limits, complexity, static state (`Debug`, `Release`, `ExportDebug`, `ExportRelease`) |
| **PixelForge** | `$DOTNET test external/PixelForge/tests/PixelForge.Tests/PixelForge.Tests.csproj` | Submodule raymarching, cel-shading, and edge-line unit tests |

### Run the Full Verification Gate

```sh
$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj
$DOTNET build tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj

for proj in \
  tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj \
  tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj \
  tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj \
  tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj \
  tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj \
  tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj \
  tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj \
  tests/PixelForge.Studio.Server.Tests/PixelForge.Studio.Server.Tests.csproj; do
  $DOTNET test "$proj"
done

for c in Debug Release ExportDebug ExportRelease; do
  $DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj -c "$c"
done

tools/smoke.sh
tools/sfx-golden.sh
tools/client-goldens.sh
```

---

## 3. Headless Godot Verification Scripts (`tools/`)

### End-to-End Smoke Test (`tools/smoke.sh`)
Builds the client and plays a full seeded run through the real Godot screens (`--smoke-test` via `SmokeTestDriver`).

```sh
# Headless fast verification
tools/smoke.sh

# Custom RNG seed
tools/smoke.sh --seed 42

# Run windowed and save a PNG screenshot of every screen
tools/smoke.sh --screenshots /tmp/astral-smoke-shots
```

> **Timing note:** Realtime Blitz depends on frame timing, so under heavy CPU load its exact battle step count can vary; only a `SMOKE FAIL` / non-zero exit is a failure.

### Audio Engine Golden Check (`tools/sfx-golden.sh`)
Runs `res://Diagnostics/SfxEngineCheck.tscn` headless inside Godot to verify every cue baked through `SfxStreamBank` matches `tests/AstralBreach.Audio.Tests/Golden/sfx-cues.golden.txt` byte-for-byte, plus voice pooling, cooldowns, pitch jitter, muting, and override error handling.

```sh
tools/sfx-golden.sh

# Intentionally update the audio golden after changing an SFX recipe:
ASTRAL_UPDATE_GOLDEN=1 $DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj
tools/sfx-golden.sh
```

### Client View Goldens (`tools/client-goldens.sh`)
Runs deterministic 60 fps (`--fixed-fps 60`) headless recordings of all 21 UI & board scenes in `src/AstralBreach.Client/Diagnostics/Goldens/` and compares them byte-for-byte against `tools/client-goldens/*.golden.txt`.

```sh
# Run all client golden scenes
tools/client-goldens.sh

# Run a single scene while iterating (much faster!)
tools/client-goldens.sh BoardGolden

# Intentionally re-record one scene after a deliberate UI/board change:
ASTRAL_UPDATE_GOLDEN=1 tools/client-goldens.sh BoardGolden
```

On any mismatch, a `<Scene>.actual.txt` file (git-ignored) is left beside the golden so you can inspect the exact diff.

---

## 4. Balance Simulation Bot (`tools/AstralBreach.BalanceRunner`)

Deterministic bot runner that plays battles and full draft campaigns using the exact Domain and Application rules.

```text
Usage: AstralBreach.BalanceRunner [--suite encounters|units|cards|drafts|all] [--trials N] [--mode tactical|blitz|both] [--act 1|2|3|4|all] [--depth N]
```

### Common Runs

```sh
# Full deterministic audit across all suites, acts, and both combat modes (standard A/B gate)
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite all --trials 5 --mode both --act all

# Quick encounter difficulty spread check (Act 1 only)
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite encounters --trials 5 --mode tactical --act 1

# Unit power & telemetry audit
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite units --trials 5 --mode both --act all

# Card power A/B audit
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite cards --trials 5 --mode tactical --act all

# Full draft campaign simulation
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite drafts --trials 5 --mode both --act all
```

### Proving a Refactor Did Not Change Gameplay (A/B Run)
1. Build and run `--suite all --trials 5 --mode both --act all` on the base commit and save output to `/tmp/base.txt`.
2. Build and run the same command on your branch tip and save output to `/tmp/tip.txt`.
3. Compare rows matched by key (`commander`, `mode`, `act`, `encounter`, `tier`, `card`, `unit`) ignoring timing lines and equal-value tie-order swaps.

---

## 5. Art & Studio Tools Quick Summary

See [UNIT-FORGE-AND-STUDIO.md](UNIT-FORGE-AND-STUDIO.md) for the full handbook:

- **Unit Forge quick inspect:** `cd art/unitforge && scripts/look.sh <unit_id>`
- **Unit Forge full roster lint:** `cd art/unitforge && scripts/lintall.sh`
- **PixelForge Studio Web UI:** `tools/pf-studio.sh` (`http://127.0.0.1:4173`)
- **Roster Review & Click-to-Pin Feedback UI:** `tools/roster-review.sh` (`http://127.0.0.1:5188`)
- **Bake all unit sprites to Godot:** `tools/pf-studio.sh export-godot`
- **Procedural art contact sheets:** `$DOTNET run --project tools/AstralBreach.Art.Sheet -- /tmp/astral-sheets`

---

## 6. Architecture Ratchet Baseline

If a refactor shrinks a legacy violation tracked in `tests/AstralBreach.Architecture.Tests/Baseline/known-violations.txt`, regenerate the baseline file with:

```sh
ASTRAL_UPDATE_ARCH_BASELINE=1 $DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj
```
