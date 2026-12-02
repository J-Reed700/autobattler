#!/bin/zsh
# regress.sh <out dir> [<earlier out dir>]: renders every unit in units.txt at every tier, eight to a sheet, as ladders
# (ladder_1.png, ...) and board-size tokens (board_1.png, ...). Given an earlier set, it compares each sheet with the
# earlier one byte for byte and says which cells changed. A relative dir lands under renders/. Run scripts/build.sh
# first: forge.sh renders whatever was last built.
cd "$(dirname "$0")/.." || exit 1
O="$1"; B="$2"
[[ -n "$O" ]] || { echo "usage: regress.sh <out dir> [<earlier out dir>]"; exit 1; }
[[ "$O" = /* ]] || O="$PWD/renders/$O"
[[ -z "$B" || "$B" = /* ]] || B="$PWD/renders/$B"
mkdir -p "$O"
specs=(${(f)"$(grep -v -e '^[[:space:]]*#' -e '^[[:space:]]*$' units.txt)"})
n=0
for ((i = 1; i <= $#specs; i += 8)); do
  n=$((n + 1)); sheet=(${specs[i,i+7]})
  ./scripts/forge.sh "$O/ladder_$n.png" 150 2 ladder $sheet >/dev/null || exit 1
  ./scripts/forge.sh "$O/board_$n.png" 96 1 mesh 8 $sheet >/dev/null || exit 1
done
echo "$#specs units on $n sheets in $O"
[[ -n "$B" ]] || exit 0
for f in "$O"/*.png; do
  g="$B/${f:t}"
  if [[ ! -f "$g" ]]; then echo "${f:t}: new"
  elif cmp -s "$f" "$g"; then echo "${f:t}: identical"
  else
    [[ "${f:t}" = ladder_* ]] && cell=302 || cell=98
    echo "${f:t}: $(python3 scripts/pixdiff.py "$g" "$f" $cell)"
  fi
done
