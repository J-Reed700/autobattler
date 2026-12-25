#!/usr/bin/env bash
# End-to-end smoke test of the Astral Breach Godot client.
#
# Builds the client (--no-build skips that for a caller that already has, as tools/gate.sh does), then launches the
# real game with the user argument --smoke-test, which attaches src/AstralBreach.Client/Diagnostics/SmokeTestDriver.
# The driver plays a seeded run through the actual screens and prints "SMOKE STEP:" lines, then "SMOKE PASS" or
# "SMOKE FAIL: <reason>".
#
# Exits non-zero when Godot exits non-zero or hangs, when the log contains SMOKE FAIL, ERROR or
# "Unhandled exception", or when SMOKE PASS is missing.
set -euo pipefail

DOTNET="${DOTNET:-/usr/local/share/dotnet/dotnet}"
GODOT="${GODOT:-/opt/homebrew/bin/godot-mono}"

# The driver fails itself after 180 s; this outer limit only catches an engine that hangs outside the driver.
TIMEOUT_SECONDS="${SMOKE_TIMEOUT_SECONDS:-240}"
FAILURE_LOG_TAIL_LINES=40

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
CLIENT_DIR="$REPO_ROOT/src/AstralBreach.Client"

usage() {
  cat <<'EOF'
Usage: tools/smoke.sh [--no-build] [--seed N] [--screenshots <dir>]

  --no-build           Skip building the client: the caller has built it.
  --seed N             Run seed (positive integer). Defaults to the driver's fixed seed.
  --screenshots <dir>  Run windowed instead of headless and save a PNG of each screen into <dir>.

Environment: DOTNET, GODOT (tool paths), SMOKE_TIMEOUT_SECONDS (outer hang limit, default 240).
EOF
}

seed=""
screenshot_dir=""
build=1
while [[ $# -gt 0 ]]; do
  case "$1" in
    --no-build) build=0; shift ;;
    --seed) seed="${2:?--seed needs a value}"; shift 2 ;;
    --screenshots) screenshot_dir="${2:?--screenshots needs a directory}"; shift 2 ;;
    -h|--help) usage; exit 0 ;;
    *) echo "smoke.sh: unknown argument '$1'" >&2; usage >&2; exit 2 ;;
  esac
done

for tool in "$DOTNET" "$GODOT"; do
  if [[ ! -x "$tool" ]]; then
    echo "smoke.sh: '$tool' is missing or not executable (set DOTNET / GODOT)" >&2
    exit 2
  fi
done

started_at=$(date +%s)

if [[ "$build" -eq 1 ]]; then
  echo "== build client"
  "$DOTNET" build "$CLIENT_DIR/AstralBreach.Client.csproj" -nologo -v q
fi

# Must live under the same temp root .NET reports (TMPDIR, else /tmp): the driver's UserDataGuard refuses to
# run unless user:// is inside it.
tmp_root="${TMPDIR:-/tmp}"
work_dir="$(mktemp -d "${tmp_root%/}/astral-smoke.XXXXXX")"
log="$work_dir/godot.log"
keep_work_dir=0
cleanup() {
  if [[ "$keep_work_dir" -eq 0 ]]; then
    rm -rf "$work_dir"
  fi
}
trap cleanup EXIT

# The smoke run creates, saves and ends runs. Godot keeps user:// under $HOME on macOS (it ignores XDG_DATA_HOME
# there) and under $XDG_DATA_HOME on Linux, so point all of them at a throwaway directory to keep real data untouched.
mkdir -p "$work_dir/home" "$work_dir/config" "$work_dir/cache" "$work_dir/data"

run_with_timeout() {
  local run_log="$1"
  shift
  local run_started_at
  run_started_at=$(date +%s)
  HOME="$work_dir/home" XDG_CONFIG_HOME="$work_dir/config" XDG_CACHE_HOME="$work_dir/cache" XDG_DATA_HOME="$work_dir/data" \
    "$GODOT" "$@" >"$run_log" 2>&1 &
  local godot_pid=$!

  timed_out=0
  while kill -0 "$godot_pid" 2>/dev/null; do
    if (( $(date +%s) - run_started_at >= TIMEOUT_SECONDS )); then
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
  godot_seconds=$(( $(date +%s) - run_started_at ))
}

if [[ ! -d "$CLIENT_DIR/.godot" ]]; then
  echo "== import Godot project (no .godot/ yet)"
  import_log="$work_dir/import.log"
  run_with_timeout "$import_log" --headless --path "$CLIENT_DIR" --import
  if [[ "$timed_out" -eq 1 || "$godot_exit" -ne 0 ]]; then
    keep_work_dir=1
    echo "== last $FAILURE_LOG_TAIL_LINES import log lines"
    tail -n "$FAILURE_LOG_TAIL_LINES" "$import_log"
    if [[ "$timed_out" -eq 1 ]]; then
      echo "smoke.sh: FAILED: Godot import timed out after ${TIMEOUT_SECONDS} s" >&2
    else
      echo "smoke.sh: FAILED: Godot import exited with code $godot_exit" >&2
    fi
    echo "smoke.sh: import log kept at $import_log" >&2
    exit 1
  fi
fi

godot_args=(--path "$CLIENT_DIR")
user_args=(--smoke-test)
if [[ -n "$screenshot_dir" ]]; then
  mkdir -p "$screenshot_dir"
  screenshot_dir="$(cd "$screenshot_dir" && pwd)"
  user_args+=("--smoke-screenshots=$screenshot_dir")
else
  godot_args=(--headless "${godot_args[@]}")
fi
if [[ -n "$seed" ]]; then
  user_args+=("--smoke-seed=$seed")
fi

echo "== run smoke test ($([[ -n "$screenshot_dir" ]] && echo windowed || echo headless))"
run_with_timeout "$log" "${godot_args[@]}" -- "${user_args[@]}"

grep -E '^SMOKE ' "$log" || true

failures=()
if [[ "$timed_out" -eq 1 ]]; then failures+=("Godot was still running after ${TIMEOUT_SECONDS} s and was killed"); fi
if [[ "$godot_exit" -ne 0 ]]; then failures+=("Godot exited with code $godot_exit"); fi
if grep -q 'SMOKE FAIL' "$log"; then failures+=("the driver reported SMOKE FAIL"); fi
if grep -q 'ERROR' "$log"; then failures+=("the log contains ERROR"); fi
if grep -q 'Unhandled exception' "$log"; then failures+=("the log contains an unhandled exception"); fi
if ! grep -q '^SMOKE PASS' "$log"; then failures+=("SMOKE PASS is missing"); fi

total_seconds=$(( $(date +%s) - started_at ))
if [[ ${#failures[@]} -gt 0 ]]; then
  keep_work_dir=1
  echo "== last $FAILURE_LOG_TAIL_LINES log lines"
  tail -n "$FAILURE_LOG_TAIL_LINES" "$log"
  printf 'smoke.sh: FAILED: %s\n' "${failures[@]}" >&2
  echo "smoke.sh: full log kept at $log (game ${godot_seconds} s, total ${total_seconds} s)" >&2
  exit 1
fi

echo "== smoke test passed (game ${godot_seconds} s, total ${total_seconds} s)"
