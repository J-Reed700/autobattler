#!/bin/zsh
# forge.sh <out.png> <size> <scale> <mode> [mode args...]: runs the harness from its own folder (the rig path is relative).
# An <out.png> without a leading / lands under renders/.
O="$1"; shift; [[ "$O" = /* ]] || O="$(cd "$(dirname "$0")/.." && pwd)/renders/$O"; mkdir -p "$(dirname "$O")"
cd "$(dirname "$0")/../harness" && /usr/local/share/dotnet/dotnet bin/Debug/net11.0/Harness.dll "$O" "$@"
