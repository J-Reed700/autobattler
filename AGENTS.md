# Working in this repository

Every agent that changes code here follows this file. The contract is [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md):
read §1–§3 before your first change. This file says how to work so the architecture stays clean, and lists the
patterns a full audit removed, which must not come back. Where the two disagree, ARCHITECTURE.md wins: fix this file
in the same change.

## The bar

The owner wants the code immaculate. A change is done only when it leaves:

- **One owner per rule, fact and table.** No split brain: nothing re-derived outside its owner, no copied constant, no
  second table, no two types doing one job.
- **No silent fallbacks.** Missing or invalid state throws, or is modelled explicitly.
- **No god objects and no mixed jobs.** A type does one job, however short it is.
- **No legacy.** The game is days old and has no players. No save migrations, compatibility shims, obsolete members or
  code kept for a removed caller. Delete dead code.

## Before you write code

1. **Find the owner.** Work out which layer and which type owns the rule or fact you are touching (see the map below),
   and change it there.
2. **Search for copies first.** Before you add a constant, table, check or helper, grep for the literal, the member
   name and the string. If a copy exists, the fix is to delete copies down to one owner, not to add another.
3. **Fix at the root.** Don't wrap a copy, add a fallback beside it, or keep the old path "just in case".
4. **Don't grow a god class.** Extract a single-job collaborator instead. The files on the ratchet baseline,
   `tests/AstralBreach.Architecture.Tests/Baseline/known-violations.txt`, only shrink. When yours shrinks, regenerate
   it with `ASTRAL_UPDATE_ARCH_BASELINE=1` on the architecture test project.

## Where things belong

| What you are adding or changing | Its one home |
|---|---|
| A game rule, or a number a rule uses | The Domain: a named constant in a tuning record, or `data/*.json` |
| A question a screen asks ("can this card be played?", "what stage is this unit?") | A Domain query. An Application snapshot carries its answer, and the Client shows it without re-deriving it |
| Content: a new key, id reference or kind | `data/*.json`, typed by the Infrastructure mapper as it loads, checked in `src/AstralBreach.Application/Validation/Checks`, and reported like every other content problem ([CONTENT-PROBLEMS.md](docs/CONTENT-PROBLEMS.md)) |
| A new effect kind | [CONTENT-EFFECTS.md](docs/CONTENT-EFFECTS.md), "Adding a kind" |
| Words the player reads | The Client's `Presentation/*Text` owners, written from the Domain's own figures. Never in the Domain or Application |
| Colours, fonts, shaders | `AstralPalette`, `ClientFonts`, `ClientShaders` |
| Art and sound | `ArtLibrary` and `SfxManager`, built once by `GameApp` and passed down to what draws or plays. Art recipes live in `AstralBreach.Art`; the unit forge works by [art/unitforge/GUIDE.md](art/unitforge/GUIDE.md) |
| Saves | Infrastructure DTOs in a versioned envelope, never a Domain type |
| The balance bot | `tools/AstralBreach.BalanceRunner`, which asks the Domain and Application for every rule it plays by |
| A helper the test projects share | `tests/AstralBreach.TestSupport`. The shipped catalog is `ShippedContent` |

## Patterns the audit removed

Each of these was found and fixed across the codebase. Bringing one back fails review.

### Fail loudly
- A `switch` over an enum names every member and ends with a throwing arm, never `_ => <a plausible value>`.
- Never compare enum members by their order (`stage >= PromotionStage.Apex`) or cast them to `int`. Ask the owner's
  query instead, such as `HasReachedApex`, `IsPromoted` or `Stars` on `PromotionStages`.
- A lookup that misses throws. That rules out `?? default`, an ignored `TryGetValue` miss, `if (x is null) return;` for
  a state that can't happen, an empty `catch`, and an unknown id that quietly does nothing.
- No clamp that hides bad input, such as `Math.Clamp(tier, 1, 3)` or `Math.Max(1, floors)`. Validate where the value
  comes in, and throw.
- No boolean or optional parameter that switches a rule or quietly turns it off. Make it required, or split the
  method.
- The one exception is a damaged save file: it is reported, never thrown at the player.

### One owner
- A snapshot field carries an answer the Domain computed. It never restates a rule that the Client then works out
  again.
- A figure the player reads, in a tooltip, the glossary or card text, comes from the same constant or data the rule
  uses.
- Content is typed when it loads: enums parsed, ids resolved, references checked. Runtime code never compares strings
  against content names, and engine code never names a content id.
- The balance runner, the golden harnesses and the tests hold no copy of a rule either.

### Shape
- CQS: a method either changes state or answers a question, except in the documented Try pattern.
- A record keeps to 7 positional parameters by grouping fields into sub-records, never by switching to
  `required init`.
- No static mutable state, static caches or static event hubs. Services are instances that the composition root passes
  in.
- No "context" bags, `Utils` or helper grab-bags, and no manager that both decides and draws.
- Behaviour never depends on the platform. Don't look up a file by an id and let the file system decide the match:
  macOS ignores case and Linux doesn't. Look the id up in the data that declares it.

### Comments
- Explain why. Don't restate the code, label design principles, or write numbers that can drift from a constant.
- Fix every comment that your change makes false.

### Tests
- Every change gets a test at the layer that owns the rule.
- A test asserts through the owner. It never copies the rule's constant to work out the expected value.
- Each fixture has one copy. Shared fixtures live in `TestSupport`.
- If you can break the rule, by flipping a comparison or dropping a branch, and every test still passes, the rule is
  untested. Add the test that fails.

## Verify before you commit

`tools/gate.sh` runs the gate in [ARCHITECTURE.md §4](docs/ARCHITECTURE.md#4-verification-gates): the builds, the
test projects, the architecture tests in all four configurations, and `tools/smoke.sh`, `tools/sfx-golden.sh` and
`tools/client-goldens.sh`, each scene on its own.
- **At every commit,** run `tools/gate.sh`. It runs the checks your change can affect that have not already passed on
  the same inputs, and all of them must pass.
- **Once at the tip, before landing,** run `tools/gate.sh --full`, which runs every check.
- **Never re-run a check by hand** that the gate reports as cached.
- **An unmapped path** selects every check, and the gate names it. Extend the input map in the same change: add
  what reads it to `DeclaredInputs`, or list it, with why, in `InertPaths`.

While you iterate, run only the projects and golden scenes your change touches.

- **Tools:**
  - Use SDK 11 at `/usr/local/share/dotnet/dotnet`; the Homebrew `dotnet` is SDK 10. Set
    `DOTNET_CLI_USE_MSBUILD_SERVER=0`. `tools/gate.sh` sets both.
  - The Godot scripts read `GODOT`, which defaults to `/opt/homebrew/bin/godot-mono`.
  - Build test projects one at a time, because the `.slnx` includes the Godot client.
- **Warnings are errors,** including unnecessary usings (IDE0005) and invalid doc comments.
- **The gate changes no tracked file.** A run that leaves a diff is a bug.

### Goldens
Goldens stay byte-identical unless your change is meant to change what they record.
- An unexplained golden diff is a bug in your change. Find the cause; never re-record to make a failure go away.
- For a deliberate change:
  1. Re-record only the scenes it affects, with `ASTRAL_UPDATE_GOLDEN=1 tools/client-goldens.sh <Scene>` (or the test
     project, for test goldens).
  2. Read every hunk.
  3. In the commit message, attribute each group of changed lines to its cause.

### Gameplay
Battle results stay identical unless your change is meant to change them.
- **Prove it with an A/B run:** `tools/gate.sh ab`. It builds `tools/AstralBreach.BalanceRunner` at the merge-base
  and at your working tree, runs `--suite all --trials 5 --mode both --act all` on each, and compares the two with
  the timings dropped. The runs are deterministic, so it matches rows by their keys (commander, mode, act, encounter,
  tier, card, unit), never by line: rows that only swap places are tie order, not change. It prints every changed
  row and rating flip, and each mode, act and tier's difficulty spread at the base and the tip.
- **A deliberate gameplay change** gets its own commit, with its goldens re-recorded and every rating flip listed.
- **Difficulty:** keep a spread of easy, standard and spike fights in every act and tier. Never flatten difficulty.
- **Baselines:** never re-capture a balance baseline without the owner's say-so.
- **Smoke timing:** the smoke run's Realtime Blitz battle depends on frame timing, so under load its outcome and step
  count can vary. Only a failure is a failure.

## Git

- **The main checkout:** it may hold someone else's uncommitted work.
  - Run `git status` before anything.
  - Never reset, restore, clean or stash it.
  - Work in your own worktree.
- **Authorship:** commit as the configured git user.
  - Never add `Co-Authored-By` or any other AI-attribution trailer, and never pass `--author`.
  - Put no "Generated with" line in a pull request.
- **History stays flat** while the project is young: a piece of work lands as one squashed commit.
  - The message is a one-line subject, then a body that says why, lists what changed and attributes every golden
    change.
  - Never mix a refactor and a behaviour change in one commit.
- **PixelForge**, the renderer at `external/PixelForge`, is part of this repository. Commit engine changes here like
  any other change.

## Reviewing a change

A reviewer, agent or person, checks each of these and reports every finding with its `path:line` and the quoted
lines:
1. **The claims hold.** Every claim in the commit message is true. Don't trust the author's report.
2. **One owner is left.** Grep the whole tree, tools and tests included, for the old literal, member, string compare or
   table.
3. **Nothing comes back** from "Patterns the audit removed".
4. **Behaviour is accounted for.** Every path that isn't a verbatim move is either shown to be equivalent or listed as
   a change, with a test or golden that catches a mutation there. Watch for reordered calls, RNG draws, event order and
   LINQ tie-breaks.
5. **Goldens and gate.** Every changed golden hunk is attributed, and the full gate passed at the tip.
6. **Mutants die.** Mutate the rules the change touches; a surviving mutant is a finding unless it is equivalent.

The verdict is LAND or NOT YET, with the findings ranked must-fix, should-fix and nit.
