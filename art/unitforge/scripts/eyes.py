"""eyes.py LADDER BLOCK ROW HEX[,HEX...] : proves a unit keeps the same eyes on every tier. For each tier cell of one row
of a `ladder` sheet, prints how many pixels hold the given eye inks, their columns and rows within the cell, and a map of
them: @ an eye pixel, # near black, . anything else. BLOCK is the ladder's scale argument and ROW counts from 0. Every
tier of one helm or mask must print the same count and the same map. Needs nothing beyond the standard library."""
import sys

from pngread import load


TIERS = ('standard', 'elite', 'champion')


def report(rows, block, cell, row, tier, inks):
    """Prints one tier cell's eye pixels and the map round them."""
    def ink(x, y):
        line = rows[y * block + block // 2]; i = (x * block + block // 2) * 4
        return tuple(line[i:i + 3])
    x0, y0 = TIERS.index(tier) * cell, row * cell
    hits = [(x, y) for y in range(y0, y0 + cell) for x in range(x0, x0 + cell) if ink(x, y) in inks]
    if not hits:
        print(f'{tier}: no eye pixels')
        return
    xs, ys = [x for x, _ in hits], sorted({y for _, y in hits})
    print(f'{tier}: {len(hits)} eye px, x {min(xs) - x0}..{max(xs) - x0}, rows {[y - y0 for y in ys]}')
    for y in range(ys[0] - 1, ys[-1] + 2):
        print('    ' + ''.join('@' if ink(x, y) in inks else '#' if sum(ink(x, y)) < 60 else '.'
                               for x in range(max(min(xs) - 3, x0), min(max(xs) + 4, x0 + cell))))


width, _, rows = load(sys.argv[1]); block, row = int(sys.argv[2]), int(sys.argv[3])
inks = {tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in sys.argv[4].split(',')}
for tier in TIERS:
    report(rows, block, width // block // len(TIERS), row, tier, inks)
