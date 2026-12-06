#!/bin/zsh
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
SERVER_PROJ="$ROOT_DIR/tools/PixelForge.Studio.Server/PixelForge.Studio.Server.csproj"
HARNESS_PROJ="$ROOT_DIR/art/unitforge/harness/Harness.csproj"
WEB_DIR="$ROOT_DIR/tools/PixelForge.Studio.Web"
DOTNET="${DOTNET_BIN:-/usr/local/share/dotnet/dotnet}"

if [[ ! -x "$DOTNET" ]]; then
  DOTNET="dotnet"
fi

# Keep Harness.dll in sync with the current checkout so PixelForge.Studio.Server never loads a stale DLL.
if [[ -f "$HARNESS_PROJ" ]]; then
  echo "Building UnitForge Harness..."
  "$DOTNET" build "$HARNESS_PROJ" -c Debug -nologo -v q
fi

if [[ "${1:-}" == "submit" || "${1:-}" == "export-sprites" || "${1:-}" == "export-godot" ]]; then
  exec "$DOTNET" run --project "$SERVER_PROJ" -c Debug -- "$@"
fi

if [[ -d "$WEB_DIR" && ! -d "$WEB_DIR/dist" ]]; then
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
