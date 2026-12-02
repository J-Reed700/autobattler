#!/bin/zsh
# freeze.sh: builds the game's Art project (with PixelForge) and copies both assemblies into lib/art-bin, the frozen
# copy the harness builds against. It refuses while src/AstralBreach.Art or external/PixelForge has uncommitted
# changes, so the forge never freezes half-done game work. Run it once in a fresh clone, or on purpose to take a game
# change; then run regress.sh against the last golden to see which renders moved.
cd "$(dirname "$0")/.." || exit 1
F="$PWD"
R="$(git -C "$F" rev-parse --show-toplevel)" || exit 1
dirty=$(git -C "$R" status --porcelain -- src/AstralBreach.Art external/PixelForge)
[[ -z "$dirty" ]] || { echo "uncommitted game art changes; commit or set them aside first:"; echo "$dirty"; exit 1; }
[[ -f "$R/external/PixelForge/src/PixelForge/PixelForge.csproj" ]] || { echo "external/PixelForge is not checked out"; exit 1; }
/usr/local/share/dotnet/dotnet build "$R/src/AstralBreach.Art/AstralBreach.Art.csproj" -c Debug -v q -nologo 2>&1 | grep -E ' error ' && exit 1
B="$R/src/AstralBreach.Art/bin/Debug/net11.0"
mkdir -p "$F/lib/art-bin" && cp "$B/AstralBreach.Art.dll" "$B/PixelForge.dll" "$F/lib/art-bin/" || exit 1
echo "froze $(git -C "$R" rev-parse --short HEAD) into $F/lib/art-bin"
