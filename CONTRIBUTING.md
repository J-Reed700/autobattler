# Contributing to Astral Breach

Welcome! This codebase is kept intentionally clean, deterministic, and strictly layered. Most of the hard rules are verified automatically by tests, so you get fast feedback before merging.

The authoritative engineering contract lives in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) (and [AGENTS.md](AGENTS.md) covers detailed review criteria). This guide summarizes how we work day-to-day so your PRs sail through smoothly.

---

## 1. Core Principles

- **One owner per rule, fact, or table:** Never duplicate a formula, constant, lookup table, or condition across layers. Game rules live in `Domain`; `Application` passes computed answers in snapshots; `Client` displays them without re-deriving logic.
- **Fail loudly:** Missing or invalid state throws (or is modelled explicitly). Avoid silent fallbacks (`?? default`, ignored `TryGetValue` misses, clamps that hide bad inputs, or catch-all `_ =>` arms on enum switches). The one exception is a corrupted player save file, which is reported gracefully rather than crashing.
- **Keep types small and single-purpose:** Prefer focused collaborators over god classes or `Utils` grab-bags.
- **No legacy shims:** The game is actively in pre-release development — delete dead code instead of keeping compatibility wrappers.
- **Data is the single source of truth for content:** Engine code never hardcodes specific unit/card/relic IDs.

---

## 2. Where Things Belong

| What you are adding or changing | Where it goes |
|---|---|
| A game rule or tuning constant | `src/AstralBreach.Domain` (named tuning record) or `data/*.json` |
| A UI question ("can this card be played?", "what tier is this unit?") | Query in `Domain` → carried on an `Application` snapshot → rendered in `Client` |
| New units, cards, relics, augments, encounters, etc. | `data/*.json` (see [docs/CONTENT-AUTHORING.md](docs/CONTENT-AUTHORING.md)) |
| A new effect kind | Follow "Adding a kind" in [docs/CONTENT-EFFECTS.md](docs/CONTENT-EFFECTS.md) |
| Player-facing text & tooltips | `src/AstralBreach.Client/Presentation/*Text` (reading numbers from Domain/content; never UI text in Domain or Application) |
| Colors, fonts, shaders | `AstralPalette`, `ClientFonts`, `ClientShaders` |
| Procedural art & sound recipes | `src/AstralBreach.Art`, `art/unitforge/`, and `src/AstralBreach.Audio` |
| Save files | Versioned Infrastructure DTOs in `src/AstralBreach.Infrastructure/Persistence` (never serialize Domain types directly) |
| Shared test helpers & fixtures | `tests/AstralBreach.TestSupport` (shipped content is `ShippedContent.Catalog`) |

---

## 3. Automatically Enforced Code Rules

`tests/AstralBreach.Architecture.Tests` checks every `.cs` file in `src/`, `tools/`, and `tests/` and fails CI/local runs on violations:

| Rule | Limit |
|---|---|
| Top-level types per file | **1** (filename matches type name; `partial` only for Godot nodes) |
| Namespace | **Matches folder path** (`RootNamespace` + subfolders) |
| File length | **≤ 400 lines** |
| Method / constructor / accessor length | **≤ 40 lines** |
| Cyclomatic complexity | **≤ 15** |
| Parameters (method, constructor, or record) | **≤ 7** (group related parameters into sub-records) |
| Static mutable state | **None** (use `ImmutableArray`, `Frozen*`, or `IReadOnly*`, and pass services from composition roots) |
| Layer purity | `Domain`, `Application`, `Audio`, and `Art` may never reference `Godot`, `System.IO`, `System.Net`, or native calls; `Domain` module dependencies only flow left (`Primitives ← Content ← Events ← Spatial ← Deck ← Combat ← Battle ← Run ← Meta`) |
| Compiler warnings | **Warnings are errors** everywhere, including unused usings (`IDE0005`) and invalid XML doc comments |

---

## 4. Working with Golden Masters

Astral Breach uses golden-master recordings to catch accidental changes to gameplay, sound, and UI:

1. **Application goldens** (`tests/AstralBreach.Application.Tests`): battle, run, and effect characterization traces.
2. **Audio golden** (`tests/AstralBreach.Audio.Tests/Golden/sfx-cues.golden.txt`): SHA-256 hash and metadata of every synthesized sound cue, cross-checked inside Godot by `tools/sfx-golden.sh`.
3. **Client view goldens** (`tools/client-goldens/*.golden.txt`): deterministic 60 fps headless recordings of Godot screens, run by `tools/client-goldens.sh`.

### Rules for golden diffs

- **During a refactor:** All goldens must remain **byte-identical**. An unexpected diff means a behavior regression — investigate it using the `*.actual.txt` file written beside the golden (git-ignored).
- **For an intentional behavior, content, audio, or UI change:**
  1. Re-record only the affected goldens using `ASTRAL_UPDATE_GOLDEN=1`:
     ```sh
     # Application or Audio test goldens:
     ASTRAL_UPDATE_GOLDEN=1 $DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj

     # A specific client golden scene (e.g. BoardGolden):
     ASTRAL_UPDATE_GOLDEN=1 tools/client-goldens.sh BoardGolden
     ```
  2. Read every changed hunk with `git diff` to verify only expected lines changed.
  3. Explain why each golden changed in your commit message / PR description.

> For `EffectCharacterizationTests` diffs, set `ASTRAL_EFFECT_TRACE_FILE=/tmp/trace.txt` and `ASTRAL_EFFECT_TRACE_FILTER=<key-prefix>` at base and tip to inspect exact step-by-step differences.

---

## 5. Git & Commit Conventions

- **Work on a feature branch** (e.g. `feat/long-range-units`, `fix/shield-bash-order`) and open a PR into `main`.
- **Keep commits focused:** Never mix a pure refactor and a behavior change in the same commit.
- **Write clear commit messages:** A concise one-line subject, followed by a body explaining *why*, what changed, and attributing any golden updates.
- **PixelForge submodule changes:** `external/PixelForge` is its own repository (`J-Reed700/PixelForge`). Commit and push engine changes in `external/PixelForge` first, then commit the updated submodule pointer in this repo.
- **Do not leave dirty tracked files:** Running builds, tests, or scripts should never modify tracked files.

---

## 6. Gameplay & Balance Changes

If your change modifies gameplay rules or `data/*.json` stats, verify its impact with `tools/AstralBreach.BalanceRunner`:

```sh
$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite all --trials 5 --mode both --act all
```

For refactors that must **not** alter gameplay, run the command above at base and at your branch tip and verify all deterministic battle results match (ignoring timing lines and tie-order swaps).

---

## 7. Pre-PR Verification Checklist

Before opening a PR (or merging to `main`), run the full gate from [docs/ARCHITECTURE.md §4](docs/ARCHITECTURE.md#4-verification-gates):

```sh
export DOTNET=/usr/local/share/dotnet/dotnet   # or `dotnet` if SDK 11 is on PATH
export DOTNET_CLI_USE_MSBUILD_SERVER=0

$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj
$DOTNET build tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj

$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj
$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
$DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj
$DOTNET test tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj
$DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj
$DOTNET test tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj
$DOTNET test tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj
$DOTNET test tests/PixelForge.Studio.Server.Tests/PixelForge.Studio.Server.Tests.csproj

for c in Debug Release ExportDebug ExportRelease; do
  $DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj -c $c
done

tools/smoke.sh
tools/sfx-golden.sh
tools/client-goldens.sh
```

Every build, test suite, architecture configuration, and Godot script must pass with zero warnings and no unexpected diffs.
