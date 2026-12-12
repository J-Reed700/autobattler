#!/usr/bin/env bash
# The verification gate: the checks of docs/ARCHITECTURE.md §4 that a change can affect and that have not already
# passed on the same inputs, run side by side.
#
# Builds the gate tool, tools/AstralBreach.Gate, into a folder of its own (so no step it runs rebuilds the program
# that is running), then runs it with these arguments:
#   tools/gate.sh                    the steps the branch's changes reach (since its merge-base with main, committed
#                                    or not, untracked files included) that have not passed on their current inputs
#   tools/gate.sh --full             every step, reading no recorded pass; once at the branch tip before landing
#   tools/gate.sh --list             every step and every input it reads
#   tools/gate.sh --explain <path>   which steps a change to <path> selects, and why
#   tools/gate.sh ab                 the balance runner's A/B: the merge-base against the working tree
# tools/gate.sh --help prints the options and the variables the gate reads. Passes are recorded under the git
# directory every worktree shares, so a step that passed in one worktree is cached in all of them; nothing the gate
# writes is tracked.
set -euo pipefail

export DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"
export GODOT="${GODOT:-/opt/homebrew/bin/godot-mono}"
# Builds share no long-lived MSBuild server, so concurrent builds in other worktrees never hand each other work.
export DOTNET_CLI_USE_MSBUILD_SERVER=0

if [[ ! -x "$DOTNET" ]]; then
  echo "gate.sh: '$DOTNET' is missing or not executable (set DOTNET)" >&2
  exit 2
fi

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
tool_dir="$(mktemp -d "${TMPDIR:-/tmp}/astral-gate-tool.XXXXXX")"
trap 'rm -rf "$tool_dir"' EXIT

if ! build_output="$("$DOTNET" build "$REPO_ROOT/tools/AstralBreach.Gate/AstralBreach.Gate.csproj" -nologo -v q -nr:false -o "$tool_dir" 2>&1)"; then
  echo "$build_output" >&2
  echo "gate.sh: the gate tool does not build" >&2
  exit 2
fi

"$DOTNET" "$tool_dir/AstralBreach.Gate.dll" "$@"
