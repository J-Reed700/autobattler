# Astral Breach — Architecture

This document is the contract for all code in this repository. Every change is reviewed against it,
and the architecture tests (`tests/AstralBreach.Architecture.Tests`) enforce the measurable parts.

## 1. Layers

```
            ┌──────────────────────────────────────────┐
            │ Client (Godot)  — presentation only       │
            └───────┬───────────────────────┬──────────┘
                    │ uses                  │ composition root only
            ┌───────▼────────┐      ┌───────▼────────┐
            │  Application   │◄─────┤ Infrastructure │  implements Application ports
            └───────┬────────┘      └───────┬────────┘
                    │ uses                  │
            ┌───────▼───────────────────────▼────────┐
            │  Domain  — pure, deterministic C#       │
            └─────────────────────────────────────────┘
```

| Layer | Owns | Must never |
|---|---|---|
| **Domain** | Game rules: battle simulation, run progression, content model | Reference Godot, files, clocks, `System.Random`, UI text |
| **Application** | Use cases (`RunSession`, `BattleSession`), commands, snapshots, ports | Reference Godot or the file system; expose aggregates |
| **Infrastructure** | JSON content loading, persistence (implements ports) | Contain game rules |
| **Client** | Rendering, input, audio, screen flow | Contain game rules; touch aggregates; reference Infrastructure outside the composition root |
| **Tools / Tests** | Balance runner, test suites | — (may reference any layer) |

### 1.1 Published language

Outside the Domain/Application boundary, only these Domain namespaces are visible:

| Namespace | Contents |
|---|---|
| `AstralBreach.Domain.Primitives` | Strongly typed IDs, `HexCoord`, shared enums (including `BattleModeKind`), the deterministic RNG, small value types |
| `AstralBreach.Domain.Content` | Immutable content definitions loaded from `data/*.json` (units, cards, relics, items, cosmetics, encounters, commanders, enchantments, anomaly events), the value objects they are built from (`UnitStats`, `EffectSpec`), and the Breach Depth difficulty presets |
| `AstralBreach.Domain.Events` | Immutable domain event records (read-only consumers) |

- The **Client** may reference `AstralBreach.Application.*`, the published-language namespaces and its own code.
  `GameApp` (the composition root) may additionally reference `AstralBreach.Infrastructure.*`.
- The **Application public API** (public members of public types) may expose only Application types,
  published-language types and BCL types. Sessions never expose `RunAggregate`, `BattleAggregate`,
  mode controllers, grids, RNGs or event buses.
- **Ports** (`AstralBreach.Application.Ports`) are the exception: they may carry Domain types (for example
  `IRunRepository` persists `RunMemento` and `ActMap`), because only Infrastructure implements them and only
  the composition root wires them. The Client never calls a port's members itself.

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
- `Content`: content definitions; references only `Primitives`.
- `Events`: domain event records and the event bus.
- `Spatial`: battlefield grid, pathfinding.
- `Deck`: in-battle deck (`DeckAggregate`, `CardInstance`).
- `Combat`: units, statuses, ability effects (`Combat.Abilities`, handlers in `Combat.Abilities.Effects`), traits, targeting/movement policies.
- `Battle`: `BattleAggregate` and its collaborators, battle modes, the tick loop, sector enemy scaling (`Battle.Scaling`).
- `Run`: `RunAggregate`, run phases, rewards, shop, map generation.
- `Meta`: meta progression profile.

## 2. Target design

- **Run phases are types, not flags.** The run's current phase is one object from a closed set
  (map, battle, reward, shop, forge, event, vault, armory, act transition, ended). Each phase object
  owns its own state and commands. Invalid combinations such as "in shop with a pending reward" cannot be built.
- **Aggregates stay small and delegate.** `BattleAggregate` coordinates focused collaborators
  (command economy, deployment, damage pipeline, forced movement, waves). `RunAggregate` coordinates
  phase objects and generators (rewards, shop stock). Tuning numbers live in named tuning records.
- **Passives are modifiers.** Relic and trait effects plug into modifier pipelines instead of each
  getting a dedicated property or `if` branch.
- **Effects are composed.** An effect is a target selector plus an action plus scaling, with typed
  parameters per effect kind. No generic parameter bags whose fields mean different things to different handlers.
- **Events are matched by type.** Triggers and presentation code subscribe to event types. There are
  no string comparisons against event names.
- **Content is validated at startup.** Every key and ID reference in `data/*.json` is checked when
  content loads. Unknown effect kinds, unknown event kinds, dangling references and duplicate IDs stop
  startup with a complete error list.
- **Saves are versioned DTOs.** Persistence writes a versioned envelope of Infrastructure DTOs. It never
  serializes Domain types directly. A save that can't be loaded is reported, never thrown at the player.
- **Client: presenters and dumb views.** `GameApp` composes the object graph and routes screens by run
  phase. Each screen has a presenter that talks to the Application layer; views only build nodes and
  forward input. Board effects, audio and the combat log each register one handler per event type
  instead of using large type switches. Colors and fonts come from the palette and theme. Client
  services (art cache, audio, glossary) are owned by the composition root and passed in. There are
  no static mutable caches and no static event hubs.

## 3. Code rules

Enforced by `AstralBreach.Architecture.Tests` for all code in `src/`, `tools/` and `tests/`. Pre-existing
violations are tracked in a ratchet baseline that may only shrink. A baselined size violation (file
or method length, complexity, parameter count) records its exact measure: it may not grow, and a
shrink is locked in by regenerating the baseline. New code must not add entries.

| Rule | Limit |
|---|---|
| Top-level types per file | 1, and the file is named after it. A type lives in one file: `partial` only where a framework requires it (Godot nodes), never to split a type across files |
| File length | ≤ 400 lines |
| Method / constructor / accessor length | ≤ 40 lines |
| Cyclomatic complexity per method | ≤ 15 |
| Parameters per method, constructor or record | ≤ 7 (group related values into a record) |
| Static mutable state | none: no non-readonly static fields, no static events, no static readonly arrays or mutable collections (use `ImmutableArray`, `Frozen*` or `IReadOnly*` types) |
| Domain/Application I/O | no `Godot`, no `System.IO` |

Rules the tests can't measure, which reviewers enforce:

- **Fail loudly.** No silent skips, no `?? new HexCoord(0, 0)`-style fallbacks that hide missing state, and no
  optional parameters that quietly turn a rule off. Missing required state throws, or is modelled explicitly.
- **CQS.** Methods that return a value don't mutate state (`DeriveStepSeed` must not advance a counter).
- **No magic numbers in rules.** Use named constants grouped in tuning records, or data that designers can edit.
- **No duplicated rules.** Each rule has exactly one implementation. Tooltip and glossary numbers are
  generated from the same constants or data the rules use.
- **No UI text in Domain/Application.** Operations return typed results or error codes, and the Client owns the wording.
- **No public mutable state** on entities or aggregates. Mutation happens through intention-revealing methods.
- **Comments explain why.** No design-principle labels ("SOLID", "ISP"), no restating the code, no
  numbers that can drift from constants.
- **Analyzers on everywhere.** `AnalysisLevel=latest-recommended` and warnings-as-errors in every project,
  the client included (its CA analyzers stay off until Godot's partial node classes get rule-specific
  suppressions). Unnecessary usings (IDE0005) and invalid doc comments (a stale `cref`, a mismatched
  `param`) fail the build; a missing doc comment does not. Suppressions are rule-specific and justified
  in `.editorconfig`.

## 4. Verification gates

Every change must pass all of these before merge:

```sh
DOTNET=/usr/local/share/dotnet/dotnet   # SDK 11 — the Homebrew `dotnet` on PATH is SDK 10 and cannot build net11.0
$DOTNET build src/AstralBreach.Client/AstralBreach.Client.csproj          # client compiles (Godot SDK is cached)
$DOTNET build tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj
$DOTNET test tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj
$DOTNET test tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj
$DOTNET test tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj
$DOTNET test tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj   # client presentation code that uses no Godot types
tools/smoke.sh                                                            # headless end-to-end client run
```

- **Golden master.** The battle and run characterization traces in the Application tests must stay
  byte-identical through refactors. An intentional behavior change gets its own commit that updates the
  golden files and explains why.
- Build the test projects individually. The `.slnx` includes the Godot client.

## 5. Working conventions

- Small, focused commits whose messages explain the why.
- Never mix a behavior change with a refactor in one commit.
- Keep `data/*.json` the single source of truth for content. Engine code never names specific content IDs.
