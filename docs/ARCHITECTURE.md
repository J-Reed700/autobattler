# Astral Breach — Architecture

This document is the contract for all code in this repository. Every change is reviewed against it,
and the architecture tests (`tests/AstralBreach.Architecture.Tests`) enforce the measurable parts.

## 1. Layers

```
            ┌──────────────────────────────────────────┐      ┌────────────────┐
            │ Client (Godot)  — presentation only      ├─────►│     Audio      │  sound synthesis, BCL only
            │                                          │ uses └────────────────┘
            │                                          ├──────► Art ──► PixelForge  (engine)
            └───────┬───────────────────────┬──────────┘
                    │ uses                  │ composition roots only
            ┌───────▼────────┐      ┌───────▼────────┐
            │  Application   │◄─────┤ Infrastructure │  implements Application ports
            └───────┬────────┘      └───────┬────────┘
                    │ uses                  │
            ┌───────▼───────────────────────▼────────┐
            │  Domain  — pure, deterministic C#      │
            └────────────────────────────────────────┘
```

| Layer | Owns | Must never |
|---|---|---|
| **Domain** | Game rules: battle simulation, run progression, content model | Reference a type from `Godot`, `System.IO` or `System.Net`, or an assembly off its allowlist (§3); call native code; use clocks, `System.Random` or UI text |
| **Application** | Use cases (`RunSession`, `BattleSession`), commands, snapshots, ports | Reference a type from `Godot`, `System.IO` or `System.Net`, or an assembly off its allowlist (§3); call native code; expose aggregates |
| **Infrastructure** | JSON content loading, persistence (implements ports) | Contain game rules |
| **Audio** | Sound-effect synthesis: DSP primitives, one recipe per cue, the cue table; renders 16-bit PCM bytes plus their format | Reference a type from `Godot`, `System.IO` or `System.Net`, or an assembly off its allowlist (§3); call native code; reference any package or any other layer (the BCL only) |
| **Client** | Rendering, input, audio playback, screen flow | Contain game rules; touch aggregates; reference Infrastructure outside a composition root |
| **Art** | The game's art recipes (unit portraits, map emblems, card banners, backdrops) keyed by content id strings, rendered by the PixelForge engine | Reference any other `AstralBreach.*` layer, a type from `Godot`, `System.IO` or `System.Net`, or an assembly off its allowlist (§3); call native code |
| **Tools / Tests** | Balance runner, test suites, shared test support | — (may reference any layer; only test projects may use `AstralBreach.TestSupport` or xunit) |

### 1.1 Published language

Outside the Domain/Application boundary, only these Domain namespaces are visible:

| Namespace | Contents |
|---|---|
| `AstralBreach.Domain.Primitives` | Strongly typed IDs, `HexCoord`, shared enums (including `BattleModeKind`), the deterministic RNG, small value types |
| `AstralBreach.Domain.Content` | Immutable content definitions loaded from `data/*.json` (units, cards, relics, items, cosmetics, encounters, commanders, enchantments, anomaly events), the value objects they are built from (`UnitStats`, `StatModifier`, the typed effect steps in `Content.Effects`), the Breach Depth difficulty presets, the sector modifier rules (`SectorModifierRules`), each side's trait synergy bonus tables (`Content.Traits`) and the promotion bonuses (`Content.Promotions`): the figures the rules read and the Client's text is written from |
| `AstralBreach.Domain.Events` | Immutable domain event records (read-only consumers) |

- The **Client** may reference `AstralBreach.Application.*`, the published-language namespaces, `AstralBreach.Audio.*`,
  `AstralBreach.Art.*`, the `PixelForge.*` engine and its own code. The composition roots may additionally reference
  `AstralBreach.Infrastructure.*`: `GameApp`, the game's, `Startup/GameContent`, which loads and validates the
  content for both `GameApp` and the client goldens, so a golden scene drives its view with exactly the content the
  game plays, and `Startup/GoldenRunStore`, which hands the goldens an in-memory run store and reads its latest save
  back, so no golden calls a port's members.
- **Audio** references only the BCL and its own namespaces: no type from `Godot`, `System.IO` or `System.Net`, no
  native call, no game layer. Its built assembly references only `System.Runtime`, `System.Collections`,
  `System.Collections.Immutable` and `System.Memory`, and its project file declares no project, package or framework
  reference. It hands the Client PCM bytes and their format, which the Client wraps in Godot streams. Every
  playback decision (muting, headless, starting and a failed start, cooldown, voice, volume, pitch, override paths,
  stream layout) lives in `Client/Presentation/Audio` in code that needs no running engine, and is tested by
  `AstralBreach.Client.Tests`; `SfxManager` and the Godot-facing classes there only apply those decisions.
- The **Application public API** (public members of public types) may expose only Application types,
  published-language types and BCL types. Sessions never expose `RunAggregate`, `BattleAggregate`,
  mode controllers, grids, RNGs or event buses.
- **Ports** (`AstralBreach.Application.Ports`) are the exception: they may carry Domain types (for example
  `IRunRepository` persists `RunMemento` and `ActMap`), because only Infrastructure implements them in the
  game and only a composition root wires them. A tool or a test may also implement one as its own double or
  decorator (the balance runner's dud-card catalog, a test's stub). The Client implements no port and calls
  no port's members except `IContentCatalog`'s.

### 1.2 Domain modules

Each module may reference only modules to its left. A namespace's module is its first segment after
`AstralBreach.Domain` (`Combat.Abilities` is part of `Combat`). The architecture tests enforce this order
(`DomainModuleOrder`): a Domain file that references a module to its right is a violation, and so is a Domain
namespace whose module is not in the list, so adding a module means changing this section. They also reject
namespace cycles (`DomainNamespaceCycle`), which catches cycles between the sub-namespaces of one module.

```
Primitives ← Content ← Events ← Spatial ← Deck ← Combat ← Battle ← Run ← Meta
```

- `Primitives`: IDs, `HexCoord`, shared enums, the deterministic RNG.
- `Content`: content definitions and the rule tables built on them (sector modifier rules, trait bonus tables in `Content.Traits`, promotion bonuses in `Content.Promotions`, Breach Depth rules); references only `Primitives`.
- `Events`: domain event records and the event bus.
- `Spatial`: battlefield grid, pathfinding.
- `Deck`: in-battle deck (`DeckAggregate`, `CardInstance`).
- `Combat`: units, statuses, ability effects (`Combat.Abilities`: the effect executor, with one rule per kind of effect part in `Combat.Abilities.Execution`), trait synergies (which read the bonus tables in `Content.Traits`), targeting/movement policies.
- `Battle`: `BattleAggregate` and its collaborators, battle modes, the tick loop, sector enemy scaling (`Battle.Scaling`).
- `Run`: `RunAggregate` and its collaborators, run phases and rooms, rewards, shop, map generation, and the offer
  pickers for cards, relics, items and cosmetics (`Run.Picking`).
- `Meta`: meta progression profile.

## 2. Target design

- **Run phases are types, not flags.** The run's position holds one room from a closed set
  (map, battle, reward, shop, forge, shrine, vault, armory, act transition, victory, defeat). A room is a
  passive record of that room's state; the phase is read from it. Invalid combinations such as "in shop
  with a pending reward" cannot be built.
- **Aggregates stay small and delegate.** `BattleAggregate` coordinates focused collaborators
  (command economy, deployment, damage pipeline, forced movement, waves). `RunAggregate` holds the run's
  state and content and hands each command to the single-job collaborator that owns its rule (node
  selection, battle completion, rewards, shop, forge, vault, armory, shrine, loadout, act transition),
  which returns the next state or a refusal. Tuning numbers live in named tuning records.
- **Passives are modifiers.** Relic and trait effects plug into modifier pipelines instead of each
  getting a dedicated property or `if` branch.
- **Effects are composed.** An effect is a target selector plus an action plus scaling, with typed
  parameters per effect kind. No generic parameter bags whose fields mean different things to different handlers.
  [CONTENT-EFFECTS.md](CONTENT-EFFECTS.md) documents every kind and field, and how to add a kind.
- **Events are matched by type.** Triggers and presentation code subscribe to event types. There are
  no string comparisons against event names.
- **Content is validated at startup.** Every key and ID reference in `data/*.json` is checked when
  content loads. Unknown keys, effect kinds and event kinds, missing keys and dangling references stop
  startup with a complete error list. Only an entry that cannot be read at all, such as one whose ID is
  missing or repeated, stops the load at once, with an error naming the file and the entry's JSON path
  ([CONTENT-PROBLEMS.md](CONTENT-PROBLEMS.md)). A load hands its catalog only to the validator, and
  `ContentValidator.ValidCatalog` returns it once it is clean, so nothing runs on content with a problem.
- **Saves are versioned DTOs.** Persistence writes a versioned envelope of Infrastructure DTOs. It never
  serializes Domain types directly. A save that can't be loaded is reported, never thrown at the player.
- **Client: presenters and dumb views.** `GameApp` composes the object graph and routes screens by run
  phase. Each screen has a presenter that talks to the Application layer; views only build nodes and
  forward input. A view that builds its scene lazily keeps what it is told in a state object, and builds its
  collaborators with the scene, which share that state and live exactly as long as the scene (the hex board's
  `BoardState` and `LiveBoard`). Board effects, audio and the combat log each register one handler per event type
  instead of using large type switches. Colors and fonts come from the palette and theme. Client
  services are owned by the game's composition root and passed in: `GameApp` makes the `ArtLibrary` (the
  texture cache) and hands it to the screens that draw art, and each passes it down to what draws; fonts and
  shaders are bundled files that `ClientFonts` and `ClientShaders` load once; audio is the `SfxManager`, which
  `GameApp` builds and passes in. A missing bundled file, or art asked for with a blank or unknown id (a backdrop
  included), throws, so no screen carries a fallback for missing art. A glossary link raises a request that
  travels up the node tree to the nearest `IGlossaryRequestHandler` (`GameApp` in play, the golden's host in a
  golden); a blank or unknown id, or no handler, throws. There are no static mutable caches and no static event
  hubs.

## 3. Code rules

Enforced by `AstralBreach.Architecture.Tests` for all code in `src/`, `tools/`, `tests/`, `external/PixelForge/src/` and `external/PixelForge/tests/`. Pre-existing
violations are tracked in a ratchet baseline that may only shrink. A baselined size violation (file
or method length, complexity, parameter count) records its exact measure: it may not grow, and a
shrink is locked in by regenerating the baseline. New code must not add entries.

| Rule | Limit |
|---|---|
| Top-level types per file | 1, and the file is named after it. A type lives in one file: `partial` only where a framework requires it (Godot nodes), never to split a type across files |
| Namespace | Folder = namespace: all of a file's code (every type, no top-level statements) is inside the one namespace it declares, which is its project's root namespace plus one segment per folder below the project (a dotted folder name gives one segment per part). The root is the project file's literal `<RootNamespace>`, else the project file name; the scan fails, naming the file, on a project file it cannot read that way (several values, a condition, an empty value, a property reference, a value that is not a valid C# namespace, an `<Import>`, or a `RootNamespace` outside a top-level property group), on a `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props` or `.csproj.user` (any case, at the repository root or under a scanned folder) that sets `RootNamespace` or imports anything, on any `Directory.Build.rsp`, whose switches it does not read, and on a `.cs` file outside every project. Out of scope are files above the repository root, machine- and user-level MSBuild imports, environment variables and package build props restored into `obj/`. No segment of a namespace below the root equals the name of a type the project declares, of any kind, arity or nesting, compared case-sensitively (such a namespace hides the type); one clash is reported once per namespace prefix |
| File length | ≤ 400 lines |
| Method / constructor / accessor length | ≤ 40 lines |
| Cyclomatic complexity per method | ≤ 15 |
| Parameters per method, constructor or record | ≤ 7 (group related values into a record) |
| Static mutable state | none: no non-readonly static fields, no static events, no static readonly arrays or mutable collections (use `ImmutableArray`, `Frozen*` or `IReadOnly*` types) |
| Domain/Application/Audio/Art/PixelForge assemblies, types and native calls | checked in each built assembly's metadata, in every configuration it is built in, whatever brought a reference in (a global using, a root build file, a package, a fully qualified name). Each references exactly the assemblies on its allowlist: Domain `System.Runtime`, `System.Collections`, `System.Collections.Immutable`, `System.Linq` and, of `System.Runtime.InteropServices`, only `CollectionsMarshal` (which the compiler calls to fill collection expressions); Application the same without `System.Runtime.InteropServices`, plus `AstralBreach.Domain`; Audio `System.Runtime`, `System.Collections`, `System.Collections.Immutable` and `System.Memory`; Art the `PixelForge` engine, `System.Runtime`, `System.Collections`, `System.Collections.Immutable`, `System.Linq` and `System.Numerics.Vectors`; PixelForge `System.Collections`, `System.Collections.Immutable`, `System.Numerics.Vectors`, `System.Runtime`, `System.Threading` and `System.Threading.Tasks.Parallel`. No type from `Godot`, `System.IO` or `System.Net`, or a namespace inside one, and neither `System.Runtime.ProfileOptimization` nor `System.Resources.ResourceManager`, which write or read files by path. No native call that leaves a mark in metadata: no P/Invoke (`DllImport` or `LibraryImport`), no reference to `System.Runtime.InteropServices.Marshal` or `.NativeLibrary` or to any type in `System.Reflection.Emit`, no `[ComImport]` type, and not compiled with unsafe code allowed (`AllowUnsafeBlocks`). Not seen: what is reached by reflection, which leaves only references to reflection types in `System.Runtime` (`Type.GetType("System.IO.File")` and an invoke, or `NativeLibrary` found by its name). The rule checks assemblies and the types listed here, not every member of an allowed assembly that can reach outside the process |
| Art dependencies | only `AstralBreach.Art.*`, the `PixelForge.*` engine and the BCL; it returns pixels, and the Client turns them into textures |
| Texture filter | the Client's canvas art samples by one policy, the project's default canvas texture filter in `project.godot`; no Client source assigns `TextureFilter` |
| Audio project file | `src/AstralBreach.Audio/AstralBreach.Audio.csproj` holds only an allowlist of elements (the plain SDK; target framework, exactly `net11.0`; nullable; implicit usings; `Using`), so it declares no project, package or framework reference and no import itself. The test reads that one file, not the root build files that also apply to the project |

Rules the tests can't measure, which reviewers enforce:

- **Fail loudly.** No silent skips, no `?? new HexCoord(0, 0)`-style fallbacks that hide missing state, and no
  optional parameters that quietly turn a rule off. Missing required state throws, or is modelled explicitly.
- **CQS.** Methods that return a value don't mutate state (`RunState.Step` returns the stepped state and its
  generator instead of advancing the run's step counter in place).
- **No magic numbers in rules.** Use named constants grouped in tuning records, or data that designers can edit.
- **No duplicated rules.** Each rule has exactly one implementation. Tooltip and glossary numbers are
  generated from the same constants or data the rules use.
- **No UI text in Domain/Application.** Operations return typed results or error codes, and the Client owns the wording.
- **No public mutable state** on entities or aggregates. Mutation happens through intention-revealing methods.
- **Comments explain why.** No design-principle labels ("SOLID", "ISP"), no restating the code, no
  numbers that can drift from constants.
- **Analyzers on everywhere.** `AnalysisLevel=latest-recommended` and warnings-as-errors in every project,
  the client included. Unnecessary usings (IDE0005) and invalid doc comments (a stale `cref`, a mismatched
  `param`) fail the build; a missing doc comment does not. Suppressions are rule-specific and justified
  in `.editorconfig`.

## 4. Verification gates

Every change must pass all of these before merge. `tools/gate.sh` runs them:

```sh
tools/gate.sh                    # what the change can affect and has not passed on these inputs; at every commit
tools/gate.sh --full             # every check; once at the tip before landing
tools/gate.sh ab                 # the balance A/B against the merge-base
tools/gate.sh --explain <path>   # which checks read a path, and why
tools/gate.sh --list             # every check and its inputs
```

The checks, each a step of the gate, with `tools/client-goldens.sh` a step per scene:

```sh
DOTNET=/usr/local/share/dotnet/dotnet   # SDK 11 — the Homebrew `dotnet` on PATH is SDK 10 and cannot build net11.0
$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj          # client compiles (Godot SDK is cached)
$DOTNET build tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj
$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj
$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
for c in Debug Release ExportDebug ExportRelease; do                      # architecture tests, once per configuration
  $DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj -c $c
done
$DOTNET test tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj
$DOTNET test tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj
$DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj   # client presentation code that needs no running engine
$DOTNET test tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj
$DOTNET test tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj   # the balance runner's option parser, statistics and scenario lookups
$DOTNET test tests/AstralBreach.Gate.Tests/AstralBreach.Gate.Tests.csproj   # the gate's input map, fingerprint, cache, scheduler and A/B comparison
$DOTNET test external/PixelForge/tests/PixelForge.Tests/PixelForge.Tests.csproj   # the PixelForge renderer engine's tests
tools/smoke.sh                                                            # headless end-to-end client run
tools/sfx-golden.sh                                                       # Godot bakes and plays every cue as the sound golden records
tools/client-goldens.sh                                                   # client views recorded headless, against their goldens
```

- **What a check reads.** The gate derives each check's inputs: its project's folder and every project it references,
  transitively; the files their items name outside their folders; the shared build files in every folder above them
  (`BuildFilesInput` names them), and what those name; and a Godot check's script and goldens. What code opens while
  it runs, which no project file names, such as `data/` for whatever loads the shipped content, is declared in
  `DeclaredInputs`; paths no check reads are listed, with why, in `InertPaths`. A test project under `tests/` that no
  step runs stops the gate: give it a step, or list it, with why, in `UngatedTestProjects`.
- **What a change runs.** The change is every path that differs from the merge-base with `main`, committed or not,
  untracked files included. A check runs when the change reaches it and no pass is recorded on its inputs as they now
  are. A changed path reaches the checks it is an input of; a file read only by name, as a script's list of goldens,
  is changed by its appearing or going, not by an edit. A change to the gate's own source reaches every check, and so
  does a changed path that is neither an input nor inert, which the gate names and counts as an input of every check:
  extend `DeclaredInputs` or `InertPaths` in the same change. A check nothing changed is not run, on the strength of
  `main` having passed, which is why `--full` runs once at the tip.
- **Recorded passes.** A pass is recorded under a fingerprint of the check's inputs as the working tree holds them,
  the SDK and Godot versions, the configuration and the gate's own source, in `astral-gate/` in the git common
  directory, which every worktree shares. A failure is never recorded, and an entry that does not read back is
  reported and ignored. Never re-run a cached check by hand. The gate refuses to run while any `ASTRAL_*` variable is
  set, since those switch tests out of checking.
- **How it runs.** It restores once, builds each project once per configuration, then runs `dotnet test --no-build`
  and the Godot scripts with `--no-build` side by side, within limits on processes and on Godot runs that every gate
  on the machine shares (`GATE_JOBS`, `GATE_GODOT_JOBS`). It prints a line per check and the folder of its logs.
- **Architecture tests in every configuration.** The rules that read built assemblies (the pure layers, test
  support) see only what one configuration compiled, so code under `#if DEBUG`, `#if RELEASE` or
  `#if EXPORTRELEASE`, or a reference or item a build file adds for some configurations, is checked only in those.
  The architecture tests therefore run once in each configuration the projects are built in: Debug (editor play,
  and `dotnet test` with no `-c`), Release, ExportDebug and ExportRelease (Godot's exported games).
- **Golden master.** The battle, run and effect characterization traces in the Application tests must stay
  byte-identical through refactors. An intentional behavior change gets its own commit that updates the
  golden files and explains why. An effect golden line holds only event counts and a hash; to see why one
  changed, run `EffectCharacterizationTests` at both commits with `ASTRAL_EFFECT_TRACE_FILE` set to a path and
  `ASTRAL_EFFECT_TRACE_FILTER` set to the start of the line's key (such as `play:card:card_solar_flare`), and
  diff the two files.
- **Sound golden.** `tests/AstralBreach.Audio.Tests/Golden/sfx-cues.golden.txt` records every cue's PCM bytes
  (SHA-256), sample count, format, volume and cooldown. The Audio tests are its only writer: a deliberate
  change to a sound updates it in the same commit. `tools/sfx-golden.sh` bakes every cue inside Godot,
  through the stream path the game plays, and must agree with it line for line; it never writes the file.
  The same run (`Diagnostics/SfxEngineCheck`) plays every cue through a real `SfxManager` with a fixed pitch
  seed and clock and checks the voices (their number, each planned voice's stream, volume and pitch, reuse of
  an idle voice, muting). It plays through a manager started as the game starts it, checking the cooldown on
  the system clock and that each pitch stays inside its cue's jitter, and through one started by the game's
  `SfxPlayback.Start` with a bake that throws a `NotSupportedException`: the bake must be attempted once, leave
  no voice behind, and be logged as the run's only `ERROR`. It also loads override stand-ins (an `.ogg` and a
  `.wav` for one cue, a lone `.wav` for another) through Godot's `ResourceLoader` from a resource pack it writes
  to a temporary folder and mounts, so nothing is written into the project; the stand-ins are ready-made
  resources, so Godot's audio importers are not checked. Not run there: `SfxManager`'s parameterless constructor
  (the check names a stand-in display that can play), the argument guards, an override that exists but fails to
  load, and a stream for a cue the bank never resolved.
- **Client goldens.** `tools/client-goldens.sh` plays every scene in `src/AstralBreach.Client/Diagnostics/Goldens/`
  headless at a fixed 60 fps and compares what it records (the node tree, resources, draw calls and events at
  each checkpoint) with `tools/client-goldens/<Scene>.golden.txt`; the golden master rule applies. The recording
  comes from Godot, so the script compares and updates it as `GoldenFile` does: a mismatch keeps
  `<Scene>.actual.txt` (git-ignored) next to the golden, and only `ASTRAL_UPDATE_GOLDEN=1` rewrites it. To cover
  another view, add a scene beside `BoardGolden.tscn` whose root script hands a `GoldenSceneHost` a
  `GoldenSceneRunner` (see `Board/BoardGoldenScene` and the script's header), then record its golden once with
  `ASTRAL_UPDATE_GOLDEN=1 tools/client-goldens.sh <Scene>`. The host plays each frame inside a `CollectionFence`, a
  no-GC region, so the .NET collector never runs while Godot's finalizers destroy native values. Two runs under CPU
  load crashed on the finalizer thread with "Disposable not registered" (godotengine/godot#123707), cause unknown,
  and the fence rules out one suspected cause (godotengine/godot#125385); and the host prints progress, so the
  script fails a run that stalls within `CLIENT_GOLDENS_STALL_SECONDS`, naming its last line, however slow the
  machine.
  What a recording cannot see: state set straight on the RenderingServer through an object's RID rather than on the
  node or resource (a camera's cull mask, a viewport's 3D switched off), a MultiMesh's instance buffer, which a
  headless run reads back empty (the board uses none today), the rendered pixels, and whether the overlay's draw
  calls reach the canvas: the board's overlay is recorded by a canvas wrapped round its own, which passes every call
  on, so those calls run but only the recorder's copy is compared. A capture never walks a ShaderMaterial's property
  list, which would drop a Vector3 set on a colour uniform, and the board golden checks that each capture leaves
  every shader parameter as it found it.
- **Updating a golden.** Every golden in the test projects goes through `GoldenFile`: a mismatch writes
  `*.actual.txt` next to the golden (git-ignored) for diffing, and rerunning the test project with
  `ASTRAL_UPDATE_GOLDEN=1` rewrites the golden. Only exactly `1` updates; any other value, or none, compares
  (`GoldenFolder.ModeFrom`, tested). Review the diff before committing it.
- **Test support.** `tests/AstralBreach.TestSupport` is a plain library for helpers the test projects share:
  `GoldenFile` (over `GoldenFolder`), `RepositoryRoot`, the one place a test finds the checkout, and `ShippedContent`,
  the shipped catalog loaded and validated once for every test project. `ShippedContent` makes TestSupport reference
  Infrastructure, privately, so a test project sees a layer only if it references that layer itself.
  `AstralBreach.TestSupport.Tests` tests it. It is not a test project: its own project file names no
  `Microsoft.NET.Test.Sdk` and sets `IsTestProject` to false. Only test projects may use it or xunit: no assembly
  built from `src/` or `tools/`, nor any assembly one of them references, may reference `AstralBreach.TestSupport`
  or an `xunit` assembly or define a type in the `AstralBreach.TestSupport` namespace. The projects checked must
  match the project files under `src/` and `tools/`, compared by name, and each must be a C# project. The check
  loads each referenced assembly as the architecture test project resolves it, so a package version that differs
  between projects is not seen. Nor is a reference nothing uses (the build still copies the library beside the
  assembly), test code copied in as text under another namespace, or an assembly loaded by path at run time.
- Build the test projects individually. The `.slnx` includes the Godot client.
- `AstralBreach.Architecture.Tests` runs with no coverage collector. It switches off `Microsoft.CodeCoverage`, the
  "Code Coverage" collector that `Microsoft.NET.Test.Sdk` brings in, and does not reference coverlet, the "XPlat
  Code Coverage" one. It reads the metadata of the assemblies it references, and a collector rewrites those copies
  with references of its own. Asked for either collector, a run reports that it found none and runs the tests
  uninstrumented.

## 5. Working conventions

- Small, focused commits whose messages explain the why.
- Never mix a behavior change with a refactor in one commit.
- Keep `data/*.json` the single source of truth for content. Engine code never names specific content IDs.

## PixelForge engine

The renderer lives at `external/PixelForge`, with its own projects and tests, and is committed in this repository
like the rest of the game. `AstralBreach.Art` references its project directly, so the engine builds with the game.
