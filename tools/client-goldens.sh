#!/usr/bin/env bash
# Golden masters of the Astral Breach Godot client's views.
#
# Builds the client (--no-build skips that for a caller that already has: tools/gate.sh builds once, then plays its
# Godot steps side by side, where builds of their own would collide), then plays every golden scene,
# src/AstralBreach.Client/Diagnostics/Goldens/*.tscn, headless at a fixed 60 fps (--fixed-fps 60, so no wall clock
# reaches a recording). Each scene drives a real view through a scripted scenario and records it at checkpoints: the
# node tree with its meshes, materials, lights, camera, environment and labels, what the dummy renderer of a
# headless run can't keep (2D draw calls), and every event the view raises. The scene prints "CLIENT GOLDEN SCENE PROGRESS: <Scene> frame <f>, <n> checkpoints" every two
# seconds of play, writes its recording to the file named by the user argument --golden-out=<file>, prints
# "CLIENT GOLDEN SCENE DONE: <Scene> <n> checkpoints" and quits. Nothing is imported first: the views load their art
# and fonts from the files themselves, so a fresh export with no .godot/ plays exactly as a worked-in tree does.
#
# Each recording must equal tools/client-goldens/<Scene>.golden.txt byte for byte. On a difference the recording is
# kept next to it as <Scene>.actual.txt (git-ignored) to diff against. A scene also fails when Godot exits non-zero,
# when it prints nothing new for CLIENT_GOLDENS_STALL_SECONDS or runs past CLIENT_GOLDENS_TIMEOUT_SECONDS (the
# failure names the last line it printed), when it writes anything to stderr or its log shows an ERROR, a WARNING,
# an unhandled exception or a crash (the script watches both and stops Godot at the first), when the DONE line is
# missing, or when it has no golden. A golden whose scene is gone fails the run too. Godot runs with
# HOME and the XDG folders pointed at throwaway directories, so it never reads or writes the player's own settings
# and data. On success the script prints
#   CLIENT GOLDENS PASS: <n> checkpoints identical across <k> scenes
#
# ASTRAL_UPDATE_GOLDEN=1 writes each recording as its scene's golden instead of comparing. A golden changes only in
# a commit of its own that explains the change in behavior, never alongside a refactor.
#
# Adding a golden scene:
#   1. Add <Scene>.tscn to src/AstralBreach.Client/Diagnostics/Goldens/ with one root node whose script owns a
#      GoldenSceneHost, built in _Ready and advanced from _Process, as Board/BoardGoldenScene does.
#   2. The host's set-up builds the view the way its screen does, subscribes a GoldenEvents to its public events, and
#      returns a GoldenSceneRunner over the scenario (an iterator of GoldenCue) and a capture of the scene's state
#      (NodeTreeDump, plus blocks of its own for anything the dump can't see). Keep the scene's own types in a
#      folder of their own beside Board/.
#   3. Record its golden once with  ASTRAL_UPDATE_GOLDEN=1 tools/client-goldens.sh <Scene>,  read it, and commit
#      it with the scene.
set -euo pipefail

DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"
GODOT="${GODOT:-/opt/homebrew/bin/godot-mono}"

# A scene prints a progress line every two seconds of play, about one a second on an idle machine, so one that
# prints nothing for this long has stalled, whatever the load. A scene that fails quits on its own, and the watch on
# its log and stderr stops one that reports an error without quitting.
STALL_SECONDS="${CLIENT_GOLDENS_STALL_SECONDS:-120}"
# An outer limit per scene, for a run that keeps printing but never ends; a full run takes about a minute idle.
TIMEOUT_SECONDS="${CLIENT_GOLDENS_TIMEOUT_SECONDS:-900}"
FAILURE_LOG_TAIL_LINES=40
DIFF_LINES=20

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CLIENT_DIR="$REPO_ROOT/src/AstralBreach.Client"
SCENE_DIR="$CLIENT_DIR/Diagnostics/Goldens"
GOLDEN_DIR="$REPO_ROOT/tools/client-goldens"

usage() {
  cat <<'EOF'
Usage: tools/client-goldens.sh [--no-build] [Scene ...]
       tools/client-goldens.sh --list

  --no-build  Skip building the client: the caller has built it.
  --list      Print each scene and its golden, "<Scene>\t<golden path from the repository root>", and play nothing.
  Scene       The name of a golden scene in src/AstralBreach.Client/Diagnostics/Goldens/ (without .tscn).
              Defaults to every scene there.

Environment: DOTNET, GODOT (tool paths), ASTRAL_UPDATE_GOLDEN=1 (write the goldens instead of comparing),
CLIENT_GOLDENS_STALL_SECONDS (how long a scene may print nothing, default 120),
CLIENT_GOLDENS_TIMEOUT_SECONDS (outer limit per scene, default 900).
EOF
}

# Every golden scene there is, by name.
all_scenes() {
  local path
  for path in "$SCENE_DIR"/*.tscn; do
    [[ -e "$path" ]] && basename "$path" .tscn
  done
  return 0
}

scenes=()
build=1
listing=0
while [[ $# -gt 0 ]]; do
  case "$1" in
    -h|--help) usage; exit 0 ;;
    --no-build) build=0; shift ;;
    --list) listing=1; shift ;;
    -*) echo "client-goldens.sh: unknown option '$1'" >&2; usage >&2; exit 2 ;;
    *) scenes+=("$1"); shift ;;
  esac
done

if [[ "$listing" -eq 1 ]]; then
  while IFS= read -r scene; do
    printf '%s\t%s\n' "$scene" "${GOLDEN_DIR#"$REPO_ROOT"/}/$scene.golden.txt"
  done < <(all_scenes)
  exit 0
fi

for tool in "$DOTNET" "$GODOT"; do
  if [[ ! -x "$tool" ]]; then
    echo "client-goldens.sh: '$tool' is missing or not executable (set DOTNET / GODOT)" >&2
    exit 2
  fi
done

if [[ ${#scenes[@]} -eq 0 ]]; then
  while IFS= read -r scene; do
    scenes+=("$scene")
  done < <(all_scenes)
fi
if [[ ${#scenes[@]} -eq 0 ]]; then
  echo "client-goldens.sh: no golden scenes in $SCENE_DIR" >&2
  exit 1
fi
for scene in "${scenes[@]}"; do
  if [[ ! -f "$SCENE_DIR/$scene.tscn" ]]; then
    echo "client-goldens.sh: no golden scene $SCENE_DIR/$scene.tscn" >&2
    exit 2
  fi
done

orphans=()
for golden in "$GOLDEN_DIR"/*.golden.txt; do
  [[ -e "$golden" ]] || continue
  owner="$(basename "$golden" .golden.txt)"
  [[ -f "$SCENE_DIR/$owner.tscn" ]] || orphans+=("$golden")
done
if [[ ${#orphans[@]} -gt 0 ]]; then
  for golden in "${orphans[@]}"; do
    echo "CLIENT GOLDENS FAIL: $golden has no scene in $SCENE_DIR: delete it with its scene" >&2
  done
  exit 1
fi

updating=0
[[ "${ASTRAL_UPDATE_GOLDEN:-}" == "1" ]] && updating=1

tmp_root="${TMPDIR:-/tmp}"
work_dir="$(mktemp -d "${tmp_root%/}/astral-client-goldens.XXXXXX")"
keep_work_dir=0
cleanup() {
  if [[ "$keep_work_dir" -eq 0 ]]; then
    rm -rf "$work_dir"
  fi
}
trap cleanup EXIT

# Runs Godot with HOME and the XDG folders in a throwaway directory named by $1, so it never reads or writes the
# player's own settings, caches or user:// data (kept under HOME on macOS and the XDG folders on Linux).
isolated_godot() {
  local home="$work_dir/$1"
  shift
  mkdir -p "$home/home" "$home/config" "$home/cache" "$home/data"
  HOME="$home/home" XDG_CONFIG_HOME="$home/config" XDG_CACHE_HOME="$home/cache" XDG_DATA_HOME="$home/data" \
    "$GODOT" "$@"
}

if [[ "$build" -eq 1 ]]; then
  echo "== build client"
  "$DOTNET" build "$CLIENT_DIR/AstralBreach.Client.csproj" -nologo -v q
fi

# What a log line shows when Godot reports a problem or crashes; the watch stops Godot at the first.
PROBLEM_PATTERN='ERROR|WARNING|Unhandled exception|handle_crash|Program crashed|CrashHandlerException'

# Plays one scene into $work_dir/<scene>.txt and prints its failures, one per line; prints nothing when it passed.
play_scene() {
  local scene="$1"
  local log="$work_dir/$scene.log"
  local errors="$work_dir/$scene.stderr.log"
  local recording="$work_dir/$scene.txt"

  local started_at
  started_at=$(date +%s)
  isolated_godot "$scene-home" --headless --fixed-fps 60 --path "$CLIENT_DIR" "res://Diagnostics/Goldens/$scene.tscn" \
    -- "--golden-out=$recording" >"$log" 2>"$errors" &
  local godot_pid=$!

  local timed_out=0
  local stalled=0
  local stopped=0
  local printed=0
  local printed_at="$started_at"
  while kill -0 "$godot_pid" 2>/dev/null; do
    local now
    now=$(date +%s)
    if [[ -s "$errors" ]] || grep -qsE "$PROBLEM_PATTERN" "$log"; then
      stopped=1
    elif (( now - started_at >= TIMEOUT_SECONDS )); then
      timed_out=1
    else
      local size
      size=$(wc -c <"$log")
      if (( size != printed )); then
        printed=$size
        printed_at=$now
      elif (( now - printed_at >= STALL_SECONDS )); then
        stalled=1
      fi
    fi
    if (( stopped + timed_out + stalled > 0 )); then
      kill "$godot_pid" 2>/dev/null || true
      break
    fi
    sleep 1
  done
  local godot_exit=0
  wait "$godot_pid" || godot_exit=$?

  local last_line
  last_line="$(grep -v '^[[:space:]]*$' "$log" | tail -n 1 || true)"
  if [[ "$stalled" -eq 1 ]]; then
    echo "Godot printed nothing for ${STALL_SECONDS} s and was killed; its last line: $last_line"
  fi
  if [[ "$timed_out" -eq 1 ]]; then
    echo "Godot was still running after ${TIMEOUT_SECONDS} s and was killed; its last line: $last_line"
  fi
  if [[ "$stopped" -eq 1 ]]; then echo "Godot was stopped at the first problem its log or stderr showed"; fi
  if [[ "$godot_exit" -ne 0 ]]; then echo "Godot exited with code $godot_exit"; fi
  if [[ -s "$errors" ]]; then echo "Godot wrote to stderr: $(head -n 3 "$errors" | tr '\n' ' ')"; fi
  if grep -qE "$PROBLEM_PATTERN" "$log"; then echo "the log shows a problem: $(grep -m 1 -E "$PROBLEM_PATTERN" "$log")"; fi
  if ! grep -q "^CLIENT GOLDEN SCENE DONE: $scene " "$log"; then echo "CLIENT GOLDEN SCENE DONE is missing"; fi
  if [[ ! -f "$recording" ]]; then echo "the scene wrote no recording"; fi
}

# Compares a scene's recording with its golden, or writes the golden; prints the failure, if any.
check_golden() {
  local scene="$1"
  local recording="$work_dir/$scene.txt"
  local golden="$GOLDEN_DIR/$scene.golden.txt"
  local actual="$GOLDEN_DIR/$scene.actual.txt"

  if [[ "$updating" -eq 1 ]]; then
    mkdir -p "$GOLDEN_DIR"
    cp "$recording" "$golden"
    rm -f "$actual"
  elif [[ ! -f "$golden" ]]; then
    mkdir -p "$GOLDEN_DIR"
    cp "$recording" "$actual"
    echo "no golden $golden: review $actual, then record it with ASTRAL_UPDATE_GOLDEN=1"
  elif cmp -s "$recording" "$golden"; then
    rm -f "$actual"
  else
    cp "$recording" "$actual"
    echo "the recording differs from $golden (full recording: $actual):"
    diff "$golden" "$actual" | head -n "$DIFF_LINES" || true
  fi
}

total_checkpoints=0
failed=0
for scene in "${scenes[@]}"; do
  echo "== $scene"
  failures="$(play_scene "$scene")"
  if [[ -z "$failures" ]]; then
    failures="$(check_golden "$scene")"
  fi

  if [[ -n "$failures" ]]; then
    failed=1
    keep_work_dir=1
    echo "== last $FAILURE_LOG_TAIL_LINES log lines of $scene"
    tail -n "$FAILURE_LOG_TAIL_LINES" "$work_dir/$scene.log"
    echo "== stderr of $scene"
    tail -n "$FAILURE_LOG_TAIL_LINES" "$work_dir/$scene.stderr.log"
    while IFS= read -r line; do
      echo "CLIENT GOLDENS FAIL: $scene: $line" >&2
    done <<<"$failures"
    continue
  fi

  checkpoints="$(sed -nE "s/^CLIENT GOLDEN SCENE DONE: $scene ([0-9]+) checkpoints.*/\1/p" "$work_dir/$scene.log")"
  total_checkpoints=$(( total_checkpoints + checkpoints ))
  if [[ "$updating" -eq 1 ]]; then
    echo "$scene: $checkpoints checkpoints written to $GOLDEN_DIR/$scene.golden.txt"
  else
    echo "$scene: $checkpoints checkpoints identical"
  fi
done

if [[ "$failed" -eq 1 ]]; then
  echo "client-goldens.sh: logs and recordings kept in $work_dir" >&2
  exit 1
fi

if [[ "$updating" -eq 1 ]]; then
  echo "CLIENT GOLDENS UPDATED: $total_checkpoints checkpoints written across ${#scenes[@]} scenes"
else
  echo "CLIENT GOLDENS PASS: $total_checkpoints checkpoints identical across ${#scenes[@]} scenes"
fi
