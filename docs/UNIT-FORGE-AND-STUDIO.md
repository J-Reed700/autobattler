# Unit Forge & PixelForge Studio Guide

This is the practical quick-reference for running **Unit Forge** (the procedural 3D-to-pixel-art unit token pipeline), **PixelForge Studio** (the local browser UI for inspecting sprites, editing pixel overrides, and baking Godot PNGs), and the **Art Contact Sheet** tool.

For deep design philosophy and historical pixel-craft notes, see [art/unitforge/GUIDE.md](../art/unitforge/GUIDE.md), [art/unitforge/LESSONS.md](../art/unitforge/LESSONS.md), and [art/unitforge/design/factions.md](../art/unitforge/design/factions.md).

---

## 1. How the 4 Art Layers Connect

```text
external/PixelForge/          (Engine: SDF + mesh rasterizer + cel-shading + edge-line pass)
         │
         ▼
src/AstralBreach.Art/         (Shared palettes, faction profiles, backdrops, emblems, banners, rigs)
         │  scripts/freeze.sh copies compiled DLLs into art/unitforge/lib/art-bin/
         ▼
art/unitforge/harness/        (All standing unit designs: Designs*.cs + Parts/*.cs + units.txt)
         │  tools/pf-studio.sh export-godot (applies art/unitforge/overrides/*.pfo.json)
         ▼
src/AstralBreach.Client/Assets/Units/   (Baked PNGs + manifest.json loaded directly by Godot)
```

---

## 2. Quick Start: Running Unit Forge (`art/unitforge/`)

### First-Time Setup (Fresh Clone or After Editing `AstralBreach.Art` / `PixelForge`)

Unit Forge builds against a frozen copy of `AstralBreach.Art.dll` and `PixelForge.dll` in `art/unitforge/lib/art-bin/` (git-ignored) so iterating on unit designs takes ~2 seconds instead of rebuilding the whole solution.

```sh
cd art/unitforge
scripts/freeze.sh
```

> `scripts/freeze.sh` refuses to run while `src/AstralBreach.Art` or `external/PixelForge` has uncommitted changes so half-finished engine edits aren't frozen accidentally.

### Daily Design Loop (Edit → Build → Inspect in ~7 Seconds)

After editing any file in `art/unitforge/harness/`:

```sh
cd art/unitforge
scripts/look.sh <unit_id>
# Example:
scripts/look.sh aegis_bulwark
```

`look.sh` automatically:
1. Rebuilds `art/unitforge/harness/Harness.csproj` (`scripts/build.sh`).
2. Renders Standard / Elite / Champion at 2× ladder size, 1× cutout, and board size into `art/unitforge/renders/look/<unit_id>/`.
3. Runs the face-ink check and `scripts/lint.py`, printing any `FLAGS` to the terminal.
4. Builds **`art/unitforge/renders/look/<unit_id>/look.png`** (full tier row + board token + 4× upper-body zooms).

To compare against an earlier baseline directory (from `regress.sh`):

```sh
scripts/look.sh aegis_bulwark baseline_name
```

### Complete Unit Forge Script Reference (`art/unitforge/scripts/`)

Run these from `art/unitforge/`:

| Script | Usage | What it does |
|---|---|---|
| `scripts/freeze.sh` | `scripts/freeze.sh` | Builds `AstralBreach.Art` + `PixelForge` and freezes DLLs into `lib/art-bin/`. |
| `scripts/build.sh` | `scripts/build.sh` | Fast incremental build of `harness/Harness.csproj` (~1–2s). |
| `scripts/look.sh` | `scripts/look.sh <unit_id> [baseline]` | Full single-unit loop: build, render, lint, face check, compose `look.png`. |
| `scripts/lintall.sh` | `scripts/lintall.sh` | Runs build + `lint.py` + face check across **every unit** in `units.txt`. Outputs to `renders/lint/`. |
| `scripts/regress.sh` | `scripts/regress.sh <out_dir> [earlier_dir]` | Renders every unit in `units.txt` (8 per sheet) at ladder & board size; byte-diffs against `earlier_dir` if provided. |
| `scripts/forge.sh` | `scripts/forge.sh <out.png> <size> <scale> <mode> [args...]` | Low-level harness runner. Relative `<out.png>` paths write under `art/unitforge/renders/`. |
| `scripts/zoom.sh` | `scripts/zoom.sh <in.png> <out.png> <x> <y> <w> <h> [factor=4]` | Nearest-neighbor crop of any render for close-up pixel inspection. |
| `scripts/board.sh` | `scripts/board.sh <run_name>` | Renders a mock multi-unit board still into `renders/<run_name>/board/f_000.png`. |
| `scripts/showcase.sh` | `scripts/showcase.sh <run_name>` | Renders the core showcase lineup (tier ladder, lineup, face crops). |
| `scripts/sandbox.sh` | `scripts/sandbox.sh <name>` | Creates an isolated scratch copy of Unit Forge in `.claude/worktrees/unitforge-<name>`. |

#### Useful Environment Variables
- `UNITFORGE_NO_OVERRIDES=1` — Ignores `art/unitforge/overrides/*.pfo.json` when rendering so you can inspect the raw C# harness output.

#### Direct `forge.sh` Modes
```sh
cd art/unitforge

# Tier ladder (Standard / Elite / Champion side by side):
scripts/forge.sh test_ladder.png 150 2 ladder u:aegis_bulwark:Sword_Idle:0.3

# Single mesh render (specify exact tier with @elite or @champion):
scripts/forge.sh test_champ.png 150 2 mesh 1 u:aegis_bulwark@champion:Sword_Idle:0.3

# Cutout (transparent / magenta-keyed sheet used by lint.py):
scripts/forge.sh test_cutout.png 150 1 cutout u:aegis_bulwark:Sword_Idle:0.3
```

---

## 3. Quick Start: Running PixelForge Studio (`tools/pf-studio.sh`)

**PixelForge Studio** is a local web application (`tools/PixelForge.Studio.Server` + `tools/PixelForge.Studio.Web`) for browsing rendered sprites, painting non-destructive pixel overrides (`art/unitforge/overrides/<unit_id>.pfo.json`), triaging review batches, and exporting baked PNGs to Godot.

### Launch the Studio Web UI

From the repository root:

```sh
tools/pf-studio.sh
```

- Opens on **`http://127.0.0.1:4173`** (or pass a custom port: `tools/pf-studio.sh serve --port 4200`).
- On the first run, it automatically installs npm packages and builds `tools/PixelForge.Studio.Web/dist/`.
- Override the `.NET 11` path if needed via `DOTNET_BIN=/path/to/dotnet tools/pf-studio.sh`.

### Bake / Export Sprites to Godot (`export-godot`)

When you are ready to bake Unit Forge designs (with saved `.pfo.json` overrides applied) into `src/AstralBreach.Client/Assets/Units/`:

```sh
# Export EVERY unit in art/unitforge/units.txt + regenerate manifest.json:
tools/pf-studio.sh export-godot

# Export only units that have saved .pfo.json pixel overrides:
tools/pf-studio.sh export-godot --only-overridden

# Export a single unit to another folder, which must be inside art/unitforge or the game's Assets/Units:
tools/pf-studio.sh export-godot --unit aegis_bulwark --out art/unitforge/renders/preview-export
```

Each exported unit produces 7 PNGs in `src/AstralBreach.Client/Assets/Units/`:
- `<unit_id>_standard.png` (`256×256` portrait token, `512×512` for a multi-hex unit)
- `<unit_id>_elite.png` (`256×256` portrait token, `512×512` for a multi-hex unit)
- `<unit_id>_champion.png` (`256×256` portrait token, `512×512` for a multi-hex unit)
- `<unit_id>_cutout_standard.png`, `_cutout_elite.png` and `_cutout_champion.png` (the same tokens on a transparent background)
- `<unit_id>_strip.png` (`320×160` wide card portrait strip)

> **Warning on `--unit`:** Running `export-godot --unit <id>` directly against `src/AstralBreach.Client/Assets/Units` overwrites `manifest.json` with only that single unit. To update all units cleanly, run `tools/pf-studio.sh export-godot` without `--unit` (or export `--unit` to a folder under `art/unitforge/renders/`, copy the PNGs, and keep the full `manifest.json`).

### Other Studio CLI Subcommands

```sh
# Export transparent sprites + sprites_manifest.json:
tools/pf-studio.sh export-sprites [--unit <id>] [--only-overridden] [--out <dir>]

# Submit a review manifest into the Studio Review Inbox:
tools/pf-studio.sh submit --manifest <path/to/review_manifest.json> [--port 4173]
```

---

## 3b. Quick Start: UnitForge Roster Review & Click-to-Pin Feedback App (`tools/roster-review.sh`)

To review the full unit roster side-by-side (`T1` / `T2` / `T3`, plus Before-vs-After against baked Godot sprites) and request fixes by dropping numbered pixel pins directly on sprites:

```sh
# Launch (renders any missing units automatically, then serves http://127.0.0.1:5188):
tools/roster-review.sh

# Useful flags:
tools/roster-review.sh --port 5188          # custom port (default: 5188)
tools/roster-review.sh --render             # force re-render every unit in units.txt first
tools/roster-review.sh --no-render          # start immediately using existing art/unitforge/renders/review/ PNGs
tools/roster-review.sh --render-only        # batch render all units into art/unitforge/renders/review/ and exit
```

### How the Review & Fix-Request Loop Works
1. Open **`http://127.0.0.1:5188`** in your browser.
2. Browse all units (filter by `Unreviewed`, `Flagged`, `Approved`, `Changed vs Baked`, faction, or search by unit ID; switch toolbar between **`T1 / T2 / T3`** and **`Before vs After (T3)`**).
3. Click any unit to open the zoomed inspector:
   - **Click anywhere on a sprite** to drop a numbered pin (`#1`, `#2`, ...) at exact `(x, y)` pixel coordinates with optional tags and a short fix note.
   - Keyboard shortcuts: **`A`** = Approve & Next, **`F`** = Flag, **`←`/`→`** = Prev/Next, hold **`Space`** = peek at Original baked Godot sprite, **`Esc`** = Close.
   - Click **`↻ Re-render`** inside the modal to re-render just that single unit live after a C# harness fix.
4. Every approval, flag, and pin auto-saves live to **`art/unitforge/reviews/feedback.json`** and **`art/unitforge/reviews/feedback.md`** (both git-ignored).
5. Click **`Copy Feedback Prompt`** in the top bar (or simply tell your AI agent *"fix my flagged units in `art/unitforge/reviews/feedback.json`"*).

---

## 4. Authoring or Editing a Unit in Unit Forge

### File Layout (`art/unitforge/`)
- **`harness/Designs.cs`** — Master registry mapping every `<unit_id>` string to its `Func<Tier, UnitBuild>` method.
- **`harness/Designs<Name>.cs`** — One file per unit (or closely related unit variant).
- **`harness/Parts/*.cs`** — Shared reusable 3D kit pieces (`Breastplate`, `Greathelm`, `Bodice`, `Tabard`, `PlatePauldrons`, `ClockDial`, `LongHammer`, `Symmetry`, `ChestSquare`, `TokenStance`, `Faces*.cs`, etc.).
- **`units.txt`** — Master list of render specs (`u:<unit_id>:<clip>:<phase>`) processed by `lintall.sh`, `regress.sh`, and `export-godot`.
- **`overrides/*.pfo.json`** — Non-destructive per-pixel studio overrides. Never delete or overwrite these unless intentionally retiring an override.
- **`design/factions.md`** — Authoritative faction palette, shape language, emissive color, and silhouette-hook registry (check this first so no two units in a faction share a silhouette hook).

### Steps to Add a New Unit Token
1. Check [art/unitforge/design/factions.md](../art/unitforge/design/factions.md) for the faction's palette, emissive color, and unused silhouette hook.
2. Create `art/unitforge/harness/Designs<UnitName>.cs`:
   - Humanoids use `new UnitBuild(Ual, UnitFaction.<Faction>)` with `.Standing("Sword_Idle", 0.3f)` (or `"Pistol_Aim_Neutral"`, `"Spell_Simple_Idle_Loop"`, `"Idle_Loop"`), followed by `ChestSquare.Level(u); TokenStance.Square(u, headOn: true);`.
   - Immobile structures / turrets use `new UnitBuild(new StructureRig(...), UnitFaction.<Faction>)` with `.Standing(ProceduralRig.Idle, 0f)` and `ViewerFrame.On(u, "base", Vector3.Zero)`.
   - Ensure clear silhouette progression across `Tier.Standard`, `Tier.Elite`, and `Tier.Champion`.
3. Register the ID in `art/unitforge/harness/Designs.cs`.
4. Append the unit spec (`u:<unit_id>:<clip>:<phase>`) to `art/unitforge/units.txt`.
5. Run `cd art/unitforge && scripts/look.sh <unit_id>` and inspect `renders/look/<unit_id>/look.png` until there are zero lint flags and `100%` face ink landing.
6. Run `tools/pf-studio.sh export-godot` to bake the PNGs into `src/AstralBreach.Client/Assets/Units/`.
7. Verify architecture tests still pass (`tests/AstralBreach.Architecture.Tests`).

---

## 5. Procedural Art Contact Sheets (`tools/AstralBreach.Art.Sheet`)

To inspect runtime procedural art generated by `src/AstralBreach.Art` (portraits, faction emblems, banners, battle vistas, and clone analysis):

```sh
/usr/local/share/dotnet/dotnet run --project tools/AstralBreach.Art.Sheet -- /tmp/astral-art-sheets
```
