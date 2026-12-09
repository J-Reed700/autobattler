#!/usr/bin/env bash
# Builds the C# client and opens the game in Godot 4.7.2 (.NET) on macOS or Linux. Godot launched from a
# terminal runs whatever DLL was last compiled, so building first keeps it from running stale code.
# Windows uses tools/run.cmd.
#
# Environment: DOTNET, GODOT (tool paths).
set -euo pipefail

DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"
GODOT="${GODOT:-/opt/homebrew/bin/godot-mono}"

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CLIENT_DIR="$REPO_ROOT/src/AstralBreach.Client"

for tool in "$DOTNET" "$GODOT"; do
  if [[ ! -x "$tool" ]]; then
    echo "run.sh: '$tool' is missing or not executable (set DOTNET / GODOT)" >&2
    exit 2
  fi
done

# Don't leave a background MSBuild server running after the build.
DOTNET_CLI_USE_MSBUILD_SERVER=0 "$DOTNET" build "$CLIENT_DIR/AstralBreach.Client.csproj"
"$GODOT" --path "$CLIENT_DIR"
