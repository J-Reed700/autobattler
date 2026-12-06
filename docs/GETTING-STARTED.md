# Getting Started

This guide walks you through setting up a working local environment for **Astral Breach**, opening the project in your IDE / Godot, and running the most common day-to-day workflows.

---

## 1. Install Prerequisites

### .NET 11 SDK (`net11.0`)

All C# projects target `net11.0`.

- **macOS:** Download the official **.NET 11 SDK** installer from Microsoft (installs to `/usr/local/share/dotnet/dotnet`).
  > **Watch out for Homebrew `dotnet`:** If you have `dotnet` installed via Homebrew (`/opt/homebrew/bin/dotnet`), it may be SDK 10 and fail with a `net11.0` target-framework error. Check with:
  > ```sh
  > /usr/local/share/dotnet/dotnet --version   # should report 11.x
  > ```
- **Linux / Windows:** Install the **.NET 11 SDK** via Microsoft's installer, `winget`, or your package manager and verify `dotnet --version` reports `11.x`.

### Godot 4.7.2 (.NET / Mono)

The client project (`src/AstralBreach.Client/AstralBreach.Client.csproj`) uses `Godot.NET.Sdk/4.7.2`. You must install the **.NET (Mono)** build of Godot — the standard GDScript-only build cannot run C# scripts.

- **macOS (Homebrew):**
  ```sh
  brew install --cask godot-mono
  /opt/homebrew/bin/godot-mono --version   # should report 4.7.2.stable.mono...
  ```
- **Linux / Windows:** Download **Godot 4.7.2 .NET** from [godotengine.org](https://godotengine.org/download) and ensure the `godot` / `godot-mono` binary is on your `PATH` (or note its full path for the `GODOT` environment variable).

### Optional Tools (Only for Art & Studio Tooling)

You do **not** need these to build, play, or test the game itself:

- **Python 3** (standard library only — zero `pip` packages needed): used by `art/unitforge/scripts/` for face checks, pixel diffs, and linting.
- **Node.js + npm**: used only if you launch the PixelForge Studio web frontend (`tools/pf-studio.sh`).

---

## 2. Clone the Repository

`external/PixelForge` is a git submodule built directly by `src/AstralBreach.Art`. Always clone with submodules initialized:

```sh
git clone --recurse-submodules https://github.com/J-Reed700/autobattler.git
cd autobattler
```

If you cloned normally and `external/PixelForge/` is empty, run:

```sh
git submodule update --init --recursive
```

---

## 3. Configure Tool Paths (Recommended)

The helper scripts in `tools/` (`smoke.sh`, `sfx-golden.sh`, `client-goldens.sh`) default to macOS paths:

- `DOTNET=/usr/local/share/dotnet/dotnet`
- `GODOT=/opt/homebrew/bin/godot-mono`

If either binary lives somewhere else on your machine (for example, on Linux, Windows/Git Bash/WSL, or a custom macOS install), export overrides in your shell profile (`~/.zshrc` or `~/.bashrc`):

```sh
export DOTNET="$(which dotnet)"               # or /usr/local/share/dotnet/dotnet on macOS
export GODOT="/path/to/godot-mono"            # e.g. /opt/homebrew/bin/godot-mono
export DOTNET_CLI_USE_MSBUILD_SERVER=0        # prevents stale MSBuild server processes between builds
```

> `tools/pf-studio.sh` reads `DOTNET_BIN` (falling back to `/usr/local/share/dotnet/dotnet`, then `dotnet` on `PATH`).

---

## 4. Build & Launch the Game

### Run via Godot Editor

1. Open **Godot 4.7.2 (.NET)**.
2. Click **Import** and choose `src/AstralBreach.Client/project.godot`.
3. Wait for the initial C# build and asset import to finish.
4. Press **F5** (or click **Play**) to launch `Scenes/Main.tscn`.

### Run directly from the command line

> **Important:** Launching `godot-mono --path src/AstralBreach.Client` from the terminal **does NOT rebuild C#** — Godot loads the prebuilt DLL in `src/AstralBreach.Client/.godot/mono/temp/bin/Debug/AstralBreach.Client.dll`. Always run `dotnet build` first (or use the combined command below) after pulling, switching branches, or editing C# files, otherwise you will run a stale build/UI.

```sh
# If running from main, pull latest first:
git pull --ff-only origin main

# Build + launch together:
DOTNET_CLI_USE_MSBUILD_SERVER=0 "$DOTNET" build src/AstralBreach.Client/AstralBreach.Client.csproj && \
  "$GODOT" --path src/AstralBreach.Client
```

If you are testing a feature branch inside a **git worktree**, `cd` into that worktree (so both `dotnet build` and `--path src/AstralBreach.Client` target that worktree's code and DLL rather than the main checkout):

```sh
cd .claude/worktrees/<branch-worktree>
DOTNET_CLI_USE_MSBUILD_SERVER=0 "$DOTNET" build src/AstralBreach.Client/AstralBreach.Client.csproj && \
  "$GODOT" --path src/AstralBreach.Client
```

If this is a fresh clone with no `src/AstralBreach.Client/.godot/` folder yet, run an initial import once:

```sh
"$GODOT" --headless --path src/AstralBreach.Client --import
```

### Run the headless smoke test

```sh
tools/smoke.sh
```

This builds the client, boots the real game with `--smoke-test`, plays a seeded run across the actual screens, and prints `SMOKE PASS` when done. To watch it run windowed and capture screenshots of every screen:

```sh
tools/smoke.sh --screenshots /tmp/astral-smoke-shots
```

---

## 5. IDE Setup

- **JetBrains Rider / Visual Studio / VS Code (C# Dev Kit):** Open `AstralBreach.slnx` at the repo root for full IntelliSense, navigation, and test explorer support.
- **Godot external editor:** In Godot Editor → **Editor Settings → Dotnet → Editor**, point Godot to Rider or VS Code so clicking a C# script opens your IDE.
- **CLI builds & tests:** When running `dotnet test` from the terminal, pass **individual test `.csproj` paths** rather than `AstralBreach.slnx`, because the solution includes the Godot client project.

---

## 6. First-Time Art Tooling Setup (Optional)

### Unit Forge (`art/unitforge/`)

Unit Forge compiles against a frozen copy of `AstralBreach.Art.dll` and `PixelForge.dll` stored in `art/unitforge/lib/art-bin/` (git-ignored). Before running any Unit Forge script on a fresh clone, run `freeze.sh` once:

```sh
cd art/unitforge
scripts/freeze.sh
scripts/look.sh aegis_bulwark
```

Inspect the resulting zoom sheet at `art/unitforge/renders/look/aegis_bulwark/look.png`. See [art/unitforge/GUIDE.md](../art/unitforge/GUIDE.md) for the full unit design workflow.

### PixelForge Studio (`tools/pf-studio.sh`)

To open the local web UI for browsing rendered unit sprites, editing pixel overrides, and exporting baked PNGs to Godot:

```sh
tools/pf-studio.sh
```

On the first run, this installs npm dependencies and builds `tools/PixelForge.Studio.Web/dist/`, then starts the Kestrel server at `http://127.0.0.1:4173`.

To bake unit PNGs directly into `src/AstralBreach.Client/Assets/Units/` from the CLI:

```sh
tools/pf-studio.sh export-godot                    # re-exports every unit + manifest.json
tools/pf-studio.sh export-godot --unit aegis_bulwark
```

> **Note:** Passing `--unit <id>` rewrites `manifest.json` with only that unit; if you only want to refresh one unit's PNGs while keeping the rest of `manifest.json`, either run `export-godot` without `--unit` or restore `manifest.json` afterward.

---

## 7. Daily Inner-Loop Workflows

| What you are working on | Fast feedback loop |
|---|---|
| **Combat / Run / Deck rules** (`src/AstralBreach.Domain`, `Application`) | `$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj` and `Application.Tests` |
| **Game content** (`data/*.json`) | See [CONTENT-AUTHORING.md](CONTENT-AUTHORING.md), then run `Application.Tests` + `Client.Tests` + `Art.Tests` |
| **Godot UI / Board presentation** (`src/AstralBreach.Client`) | Run in Godot Editor or run a single golden scene: `tools/client-goldens.sh BoardGolden` |
| **Sound effects** (`src/AstralBreach.Audio`) | `$DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj` then `tools/sfx-golden.sh` |
| **Unit art** (`art/unitforge/`) | `cd art/unitforge && scripts/look.sh <unit_id>` (takes ~7s per edit) |
| **Game balance** (`data/*.json` or tuning) | `$DOTNET run --project tools/AstralBreach.BalanceRunner -- --suite encounters --trials 5 --mode both --act all` |

---

## 8. Troubleshooting

- **`NETSDK1045: The current .NET SDK does not support targeting .NET 11.0`**
  You are invoking an older `dotnet` (often Homebrew's SDK 10 on macOS). Use `/usr/local/share/dotnet/dotnet` (or install .NET 11 SDK and put it first on `PATH`).
- **Build fails referencing `external/PixelForge/...`**
  The submodule isn't checked out. Run `git submodule update --init --recursive`.
- **`smoke.sh: '/opt/homebrew/bin/godot-mono' is missing or not executable`**
  Pass `GODOT=/path/to/your/godot-mono` (and/or `DOTNET=/path/to/dotnet`) in the environment.
- **Build fails on unused `using` or XML doc comments**
  `Directory.Build.props` enables `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild` (`IDE0005`), and `GenerateDocumentationFile`. Remove unused `using` statements and keep `<see cref="..."/>` / `<param name="..."/>` valid.
- **Architecture test fails with `FileLength`, `MethodLength`, `Complexity`, `Namespace`, etc.**
  The repo enforces strict structural rules via `AstralBreach.Architecture.Tests`. See [CONTRIBUTING.md](../CONTRIBUTING.md) and [ARCHITECTURE.md](ARCHITECTURE.md#3-code-rules) for the exact limits and how to fix them.
- **Stuck or flaky MSBuild daemon between runs**
  Set `export DOTNET_CLI_USE_MSBUILD_SERVER=0`.
