#!/usr/bin/env bash
set -euo pipefail

export DOTNET_CLI_USE_MSBUILD_SERVER=0

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SERVER_PROJ="$ROOT_DIR/tools/PixelForge.Studio.Server/PixelForge.Studio.Server.csproj"
HARNESS_PROJ="$ROOT_DIR/art/unitforge/harness/Harness.csproj"
WEB_DIR="$ROOT_DIR/tools/PixelForge.Studio.Web"
DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"

if [[ ! -x "$DOTNET" ]]; then
  echo "pf-studio.sh: '$DOTNET' is missing or not executable (set DOTNET to SDK 11)" >&2
  exit 2
fi

# Keep Harness.dll in sync with the current checkout so PixelForge.Studio.Server never loads a stale DLL.
if [[ -f "$HARNESS_PROJ" ]]; then
  echo "Building UnitForge Harness..."
  "$DOTNET" build "$HARNESS_PROJ" -c Debug -nologo -v q
fi

if [[ "${1:-}" == "submit" || "${1:-}" == "export-sprites" || "${1:-}" == "export-godot" ]]; then
  exec "$DOTNET" run --project "$SERVER_PROJ" -c Debug -- "$@"
fi

web_needs_build() {
  local dist_index="$WEB_DIR/dist/index.html"
  [[ ! -f "$dist_index" ]] && return 0
  if [[ -n "$(find "$WEB_DIR/src" -type f -newer "$dist_index" -print -quit 2>/dev/null || true)" ]]; then
    return 0
  fi
  if [[ -d "$WEB_DIR/public" && -n "$(find "$WEB_DIR/public" -type f -newer "$dist_index" -print -quit 2>/dev/null || true)" ]]; then
    return 0
  fi
  local cfg
  for cfg in "$WEB_DIR/index.html" "$WEB_DIR/package.json" "$WEB_DIR/package-lock.json" "$WEB_DIR"/vite.config.*; do
    [[ -f "$cfg" && "$cfg" -nt "$dist_index" ]] && return 0
  done
  return 1
}

if [[ -d "$WEB_DIR" ]] && web_needs_build; then
  echo "Building PixelForge.Studio.Web SPA..."
  (cd "$WEB_DIR" && [[ -d node_modules ]] || npm install)
  (cd "$WEB_DIR" && npm run build)
fi

echo "Building PixelForge.Studio.Server..."
"$DOTNET" build "$SERVER_PROJ" -c Debug -nologo -v q

PORT=4173
ARGS=("$@")
if [[ ${#ARGS[@]} -eq 0 ]]; then
  ARGS=(serve --port "$PORT")
fi

exec "$DOTNET" run --no-build --project "$SERVER_PROJ" -c Debug -- "${ARGS[@]}"
