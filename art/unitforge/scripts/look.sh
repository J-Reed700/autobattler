#!/bin/zsh
# look.sh <unit> [<baseline dir>]: the one-call loop for working on a unit; run it after every change. It builds, renders
# the unit (its 2x ladder row, a 1x cutout and its board token, under renders/look/<unit>/), prints the face check (each
# face mark's ink pixels landed of drawn, per tier and on the board) and scripts/lint.py's report, and composes
# renders/look/<unit>/look.png: the row now with the board token beside it, the row in the baseline (a regress dir such
# as start_all; relative dirs are under renders/), and each tier's upper body at 4x. Read that one image; fix every
# FLAGS line or know why it stands.
cd "$(dirname "$0")/.." || exit 1
export PYTHONDONTWRITEBYTECODE=1
U="$1"; B="$2"
[[ -n "$U" ]] || { echo "usage: look.sh <unit> [<baseline dir>]"; exit 1; }
spec=$(grep -m1 -e ":$U:" units.txt) || { echo "$U is not in units.txt"; exit 1; }
[[ -z "$B" || "$B" = /* ]] || B="$PWD/renders/$B"
O="$PWD/renders/look/$U"; mkdir -p "$O"
errors=$(scripts/build.sh | grep -e ' error ')
[[ -z "$errors" ]] || { echo "$errors"; exit 1; }
./scripts/forge.sh "$O/ladder.png" 150 2 ladder "$spec" 2>/dev/null || exit 1
./scripts/forge.sh "$O/cutout.png" 150 1 cutout "$spec" 2>/dev/null || exit 1
./scripts/forge.sh "$O/board.png" 96 1 mesh 1 "$spec" 2>/dev/null || exit 1
./scripts/forge.sh "$O/faces.txt" 150 1 facecheck 96 "$spec" 2>/dev/null > "$O/faces.txt" || exit 1
echo "faces (landed/inks: standard | elite | champion | board): $(cat "$O/faces.txt")"
python3 scripts/lint.py "$O/cutout.png" "$O/faces.txt"
python3 scripts/lookpage.py "$O" "$U" "$B" && echo "look: $O/look.png"
