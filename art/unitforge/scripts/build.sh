#!/bin/zsh
# build.sh: builds the harness against the already-built Art project (never rebuilds or re-restores shared projects once restored).
cd "$(dirname "$0")/../harness" || exit 1
R=(); [[ -f obj/project.assets.json ]] && R=(--no-restore)
/usr/local/share/dotnet/dotnet build -c Debug -v q -nologo -p:BuildProjectReferences=false $R 2>&1 | grep -E 'error|Elapsed' | head -30
