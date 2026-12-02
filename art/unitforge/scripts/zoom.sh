#!/bin/zsh
# zoom.sh <in.png> <out.png> <x> <y> <w> <h> [factor=4]: nearest-neighbour crop of a render for pixel inspection (absolute paths).
cd "$(dirname "$0")/../harness" && /usr/local/share/dotnet/dotnet bin/Debug/net11.0/Harness.dll "$2" "${7:-4}" 1 zoom "$1" $3 $4 $5 $6
