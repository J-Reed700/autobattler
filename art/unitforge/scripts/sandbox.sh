#!/bin/zsh
# sandbox.sh <name>: a fresh working copy of this forge tree at <repo>/.claude/worktrees/unitforge-<name> (ignored by
# git), for one batch of work. Everything is copied but renders and build output, including the frozen assemblies in
# lib/; assets/, design/ and reference/ become links to this tree's read-only folders. It refuses a name already
# taken, then builds the copy once so it is ready to use.
[[ -n "$1" ]] || { echo "usage: sandbox.sh <name>"; exit 1; }
cd "$(dirname "$0")/.." || exit 1
[[ -f lib/art-bin/AstralBreach.Art.dll ]] || { echo "no frozen assemblies: run scripts/freeze.sh first"; exit 1; }
R="$(git rev-parse --show-toplevel)" || exit 1
D="$R/.claude/worktrees/unitforge-$1"
[[ -e "$D" ]] && { echo "$D already exists: pick another name"; exit 1; }
rsync -a --exclude '/renders' --exclude '/harness/bin' --exclude '/harness/obj' --exclude '__pycache__' \
  --exclude '/assets' --exclude '/design' --exclude '/reference' ./ "$D/" || exit 1
for shared in assets design reference; do ln -s "$(readlink -f "$shared")" "$D/$shared" || exit 1; done
mkdir -p "$D/renders"
errors=$("$D/scripts/build.sh" | grep -e ' error ')
[[ -z "$errors" ]] || { echo "$errors"; exit 1; }
echo "$D"
