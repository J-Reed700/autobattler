"""pixdiff.py BEFORE AFTER [CELL] : counts the pixels that differ between two renders of the same size. With CELL, the
size of one cell of a sheet in output pixels (302 for a `150 2` ladder, 98 for a `96 1 mesh` board), it also says
which cells changed and where, as (column, row) from the top left. Needs nothing beyond the standard library."""
import sys

from pngread import load

(wa, ha, before), (wb, hb, after) = load(sys.argv[1]), load(sys.argv[2])
if (wa, ha) != (wb, hb):
    raise SystemExit(f"sizes differ: {wa}x{ha} against {wb}x{hb}")
cell = int(sys.argv[3]) if len(sys.argv) > 3 else 0
changed = [(x, y) for y in range(ha) if before[y] != after[y] for x in range(wa) if before[y][x * 4:x * 4 + 4] != after[y][x * 4:x * 4 + 4]]
print(f"{len(changed)} pixels differ")
cells = {}
for x, y in changed:
    if cell:
        cells.setdefault((x // cell, y // cell), []).append((x, y))
for (cx, cy), points in sorted(cells.items()):
    xs, ys = [p[0] for p in points], [p[1] for p in points]
    print(f"  cell ({cx}, {cy}): {len(points)} px, x {min(xs)}-{max(xs)}, y {min(ys)}-{max(ys)}")
