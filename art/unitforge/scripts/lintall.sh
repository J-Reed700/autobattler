#!/bin/zsh
# lintall.sh: scripts/lint.py and the face check over every unit in units.txt at once, for after a merge and before a
# final review. It builds, renders one cutout sheet and one face check of the whole roster under renders/lint/, and
# prints each unit's FLAGS (look.sh gives one unit's full report).
cd "$(dirname "$0")/.." || exit 1
export PYTHONDONTWRITEBYTECODE=1
O="$PWD/renders/lint"; mkdir -p "$O"
errors=$(scripts/build.sh | grep -e ' error ')
[[ -z "$errors" ]] || { echo "$errors"; exit 1; }
specs=($(grep -v -e '^ *#' -e '^ *$' units.txt))
./scripts/forge.sh "$O/cutout.png" 150 1 cutout $specs >/dev/null 2>&1 || exit 1
./scripts/forge.sh "$O/faces.txt" 150 1 facecheck 96 $specs 2>/dev/null > "$O/faces.txt" || exit 1
python3 scripts/lint.py "$O/cutout.png" "$O/faces.txt"
