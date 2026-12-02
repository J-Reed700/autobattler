"""Exact, single-occurrence replacements. Usage: rep.py FILE <<< JSON list of [old, new] pairs (all applied or none)."""
import json, sys
path = sys.argv[1]
pairs = json.load(sys.stdin)
s = open(path).read()
for old, new in pairs:
    n = s.count(old)
    if n != 1:
        sys.exit(f"{path}: expected 1 match for {old[:60]!r}, found {n}")
    s = s.replace(old, new)
open(path, "w").write(s)
print(f"{path}: {len(pairs)} edit(s)")
