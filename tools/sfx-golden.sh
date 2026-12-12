#!/usr/bin/env bash
# Checks that Godot plays exactly the sound effects the golden records, the way the game plays them.
#
# Builds the client (--no-build skips that for a caller that already has, as tools/gate.sh does), then runs the scene
# res://Diagnostics/SfxEngineCheck.tscn headless. That scene:
#   - loads or bakes every cue through SfxStreamBank, the game's own path, and writes one line per cue (sample
#     count, mix rate, sample format, volume, cooldown, SHA-256 of the PCM bytes) read back from the AudioStreamWav
#     Godot holds. The lines must equal the cue lines of tests/AstralBreach.Audio.Tests/Golden/sfx-cues.golden.txt;
#   - plays every cue through an SfxManager started with a fixed pitch seed and clock and checks its voices: how
#     many there are, the stream, volume and pitch on each planned voice, reuse of an idle voice, and muting;
#   - plays through an SfxManager started as the game starts it (system clock, clock-seeded pitch): a replay inside
#     the cue's cooldown is dropped and one after it plays, each with its stream, volume and a pitch inside its jitter;
#   - plays through an SfxManager started through the game's SfxPlayback.Start with a bake that throws: the bake is
#     attempted once, leaves no voice behind, and no play throws. SfxManager reports that failure to Godot's error
#     log, and it is the one ERROR line the log may hold;
#   - loads override stand-ins (an .ogg and a .wav for one cue, a lone .wav for another) through Godot's
#     ResourceLoader, from a pack it writes to a temporary folder and mounts; then a remap whose resource is
#     missing, which SfxOverrides must refuse by throwing. Godot logs that load failure as ERROR lines, which are
#     the only other ERROR lines the log may hold.
# The one SfxManager line no check runs is its reading of the real display server's name: the check is headless,
# so it names a stand-in display that can play.
#
# The golden has one writer, the Audio tests (ASTRAL_UPDATE_GOLDEN=1); this script only compares.
#
# Exits non-zero when Godot exits non-zero or hangs, when the log contains SFX ENGINE CHECK FAIL or "Unhandled
# exception", when the deliberate start failure is not logged as an ERROR exactly once or the log holds any ERROR
# besides it and the unloadable override's load failure, when the check printed no pass line, or when any cue line differs from the golden.
set -euo pipefail

DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"
GODOT="${GODOT:-/opt/homebrew/bin/godot-mono}"
TIMEOUT_SECONDS="${SFX_GOLDEN_TIMEOUT_SECONDS:-120}"

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CLIENT_DIR="$REPO_ROOT/src/AstralBreach.Client"
GOLDEN="$REPO_ROOT/tests/AstralBreach.Audio.Tests/Golden/sfx-cues.golden.txt"
CHECK_SCENE="res://Diagnostics/SfxEngineCheck.tscn"
PASS_MARKER='SFX ENGINE CHECK OK: '
# What the failed-start check's deliberate failure says; stated here independently of SfxFailedStartCheck.
FAILED_START_MARKER='sfx-engine-check: deliberate playback start failure'
# The engine's own words for the stand-in override it cannot load: the missing resource, then the .wav that remaps to it.
UNLOADABLE_MARKER='sfx-engine-check-promote.wav\|Assets/Audio/promote.wav'

usage() {
  cat <<'EOF'
Usage: tools/sfx-golden.sh [--no-build]

  --no-build  Skip building the client: the caller has built it.

  Bakes every cue in Godot (headless) and compares the result with the checked-in golden, then checks that
  SfxManager plays every cue and loads overrides as planned; exits 1 on any difference.
  To change a sound deliberately, update the golden from the Audio tests (ASTRAL_UPDATE_GOLDEN=1), then rerun this.

Environment: DOTNET, GODOT (tool paths), SFX_GOLDEN_TIMEOUT_SECONDS (hang limit, default 120).
EOF
}

build=1
while [[ $# -gt 0 ]]; do
  case "$1" in
    -h|--help) usage; exit 0 ;;
    --no-build) build=0; shift ;;
    *) echo "sfx-golden.sh: unknown argument '$1'" >&2; usage >&2; exit 2 ;;
  esac
done

for tool in "$DOTNET" "$GODOT"; do
  if [[ ! -x "$tool" ]]; then
    echo "sfx-golden.sh: '$tool' is missing or not executable (set DOTNET / GODOT)" >&2
    exit 2
  fi
done
if [[ ! -s "$GOLDEN" ]]; then
  echo "sfx-golden.sh: no golden at $GOLDEN" >&2
  exit 2
fi

# The build is all a fresh checkout needs: the check scene loads one script and no imported resources, so the
# project is not imported first (a headless import of this project can crash Godot).
if [[ "$build" -eq 1 ]]; then
  echo "== build client"
  "$DOTNET" build "$CLIENT_DIR/AstralBreach.Client.csproj" -nologo -v q
fi

tmp_root="${TMPDIR:-/tmp}"
work_dir="$(mktemp -d "${tmp_root%/}/astral-sfx-golden.XXXXXX")"
log="$work_dir/godot.log"
dump="$work_dir/sfx-cues.godot.txt"
expected="$work_dir/sfx-cues.expected.txt"
keep_work_dir=0
cleanup() {
  if [[ "$keep_work_dir" -eq 0 ]]; then
    rm -rf "$work_dir"
  fi
}
trap cleanup EXIT

# Same isolation as tools/smoke.sh: the check touches no saves, but a throwaway user:// costs nothing.
echo "== bake and play every cue in Godot (headless)"
mkdir -p "$work_dir/home" "$work_dir/data"
started_at=$(date +%s)
HOME="$work_dir/home" XDG_DATA_HOME="$work_dir/data" \
  "$GODOT" --headless --path "$CLIENT_DIR" --scene "$CHECK_SCENE" -- "--sfx-golden-out=$dump" >"$log" 2>&1 &
godot_pid=$!

timed_out=0
while kill -0 "$godot_pid" 2>/dev/null; do
  if (( $(date +%s) - started_at >= TIMEOUT_SECONDS )); then
    timed_out=1
    kill "$godot_pid" 2>/dev/null || true
    break
  fi
  sleep 1
done
set +e
wait "$godot_pid"
godot_exit=$?
set -e

failures=()
if [[ "$timed_out" -eq 1 ]]; then failures+=("Godot was still running after ${TIMEOUT_SECONDS} s and was killed"); fi
if [[ "$godot_exit" -ne 0 ]]; then failures+=("Godot exited with code $godot_exit"); fi
if grep -q 'SFX ENGINE CHECK FAIL' "$log"; then failures+=("the check reported SFX ENGINE CHECK FAIL"); fi
error_lines=$(grep -c 'ERROR' "$log" || true)
logged_failures=$(grep 'ERROR' "$log" | grep -cF "$FAILED_START_MARKER" || true)
if [[ "$logged_failures" -ne 1 ]]; then failures+=("the deliberate start failure was logged as an ERROR $logged_failures times, not once"); fi
unloadable_lines=$(grep 'ERROR' "$log" | grep -c "$UNLOADABLE_MARKER" || true)
if [[ "$unloadable_lines" -eq 0 ]]; then failures+=("Godot logged no load failure for the unloadable override"); fi
if [[ "$error_lines" -ne $((logged_failures + unloadable_lines)) ]]; then failures+=("the log contains an ERROR besides the deliberate start failure and the unloadable override"); fi
if grep -q 'Unhandled exception' "$log"; then failures+=("the log contains an unhandled exception"); fi
if [[ ! -s "$dump" ]]; then failures+=("the check wrote no cue lines"); fi
if ! grep -q "^$PASS_MARKER" "$log"; then failures+=("the check printed no pass line"); fi

if [[ ${#failures[@]} -gt 0 ]]; then
  keep_work_dir=1
  tail -n 40 "$log" >&2
  printf 'sfx-golden.sh: FAILED: %s\n' "${failures[@]}" >&2
  echo "sfx-golden.sh: log kept at $log" >&2
  exit 1
fi

# The golden's comment lines belong to the Audio tests; only the cue lines describe sound.
grep -v '^#' "$GOLDEN" >"$expected"
if ! diff -u "$expected" "$dump"; then
  keep_work_dir=1
  echo "sfx-golden.sh: FAILED: Godot's cues differ from $GOLDEN (Godot's lines kept at $dump)" >&2
  exit 1
fi

grep "^$PASS_MARKER" "$log" | sed "s/^$PASS_MARKER/== in Godot: /"
echo "== sfx golden matches: $(wc -l <"$expected" | tr -d ' ') cues identical"
