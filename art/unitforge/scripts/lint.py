"""lint.py CUTOUT [FACES]: mechanical checks on each unit's three tiers, so a defect is found by a script before anyone
looks. CUTOUT is a 1x `cutout` render of ladder rows (forge.sh <out> 150 1 cutout <specs>): the figures alone on a
magenta ground. FACES holds the same units' `facecheck` lines, in the same order. Per unit and tier it reports:
- area: the figure's pixels, and for the elite and champion how much outline they add beyond their size alone (the
  tiers stand 1.1 and 1.22 times the standard), so an upgrade that only scales or recolours shows;
- detached: pieces touching nothing else (a floating shield, an orb, a chip), with size, box and whether they glow;
- bridged: solid pieces joined to the body only through a bridge one or two pixels thin (a shield touching the arm at
  one corner, but also an axe head on its haft or a skull on its neck);
- isolated: pixels unlike all eight neighbours outside the face stamps, the speckle that makes a helm read as rock;
- thin: one-pixel-wide runs of six or more pixels, lines with no outline round them (a stray or bleeding line);
- edge: the figure touching its cell's edge, where it may be cut off;
- faces: face marks whose ink pixels do not all land (hidden by a brim, off the head, or dropped with a twin across
  the face's centre), and marks that land differently on different tiers of one face.
Then FLAGS lists what needs a look. With one unit it prints the whole report; with many, only each unit's flags.
Coordinates are art pixels in the tier's cell, as on the 1x ladder. Needs nothing beyond the standard library; its
facecheck parser serves lookpage.py too."""
import sys

from pngread import load

TIERS = ('standard', 'elite', 'champion')
SIZES = (1.0, 1.1, 1.22)
GUTTER = 2
KEY = (255, 0, 255)
EIGHT = [(dx, dy) for dx in (-1, 0, 1) for dy in (-1, 0, 1) if dx or dy]


def tiles(path):
    """The tile size, and each row's three tiers' figure pixels, each a dict (x, y) -> (r, g, b)."""
    w, h, rows = load(path)
    t = (w - GUTTER) // 3 - GUTTER
    return t, [[tile(rows, t, i, r) for i in range(3)] for r in range((h - GUTTER) // (t + GUTTER))]


def tile(rows, t, i, r):
    """One tile's figure pixels."""
    x0, y0, px = GUTTER + i * (t + GUTTER), GUTTER + r * (t + GUTTER), {}
    for y in range(t):
        line = rows[y0 + y]
        for x in range(t):
            c = tuple(line[(x0 + x) * 4:(x0 + x) * 4 + 3])
            if c != KEY:
                px[(x, y)] = c
    return px


def pieces(px):
    """The figure's 8-connected pieces, largest first."""
    seen, out = set(), []
    for p in px:
        if p in seen:
            continue
        seen.add(p)
        stack, piece = [p], []
        while stack:
            x, y = stack.pop()
            piece.append((x, y))
            for dx, dy in EIGHT:
                q = (x + dx, y + dy)
                if q in px and q not in seen:
                    seen.add(q)
                    stack.append(q)
        out.append(piece)
    return sorted(out, key=len, reverse=True)


def box(points):
    xs, ys = [x for x, _ in points], [y for _, y in points]
    return f'x{min(xs)}-{max(xs)} y{min(ys)}-{max(ys)}'


def glows(px, piece):
    """Whether a piece is mostly light: an orb, a lens or a hover plate rather than a held solid."""
    return sum(1 for p in piece if sum(px[p]) > 480 or max(px[p]) > 230) * 2 > len(piece)


def bridged(px):
    """Solid pieces that split from the body when the figure is thinned by a pixel all round."""
    core = {p for p in px if all((p[0] + dx, p[1] + dy) in px for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))}
    return [p for p in pieces(core)[1:] if len(p) >= 30 and not glows(px, p)]


def isolated(px, stamps):
    """Interior pixels unlike every one of their eight neighbours, outside the face stamps' boxes."""
    out = []
    for (x, y), c in px.items():
        if any(sx <= x < sx + w and sy <= y < sy + h for sx, sy, w, h in stamps):
            continue
        near = [px.get((x + dx, y + dy)) for dx, dy in EIGHT]
        if all(near) and min(sum(abs(a - b) for a, b in zip(c, n)) for n in near) > 96:
            out.append((x, y))
    return out


def densest(points, size=12):
    """The size-by-size window holding the most points, and how many it holds."""
    best = (0, None)
    for x, y in points:
        n = sum(1 for u, v in points if x - size < u <= x and y - size < v <= y)
        best = max(best, (n, (x - size + 1, y - size + 1)))
    return best


def run(px, p, d):
    """How many figure pixels in a row run through p along direction d."""
    n = 1
    for s in (1, -1):
        x, y = p[0] + s * d[0], p[1] + s * d[1]
        while (x, y) in px:
            n, x, y = n + 1, x + s * d[0], y + s * d[1]
    return n


def thin(px):
    """Pieces of one-pixel-wide runs six or more pixels long."""
    pairs = (((1, 0), (0, 1)), ((0, 1), (1, 0)), ((1, 1), (1, -1)), ((1, -1), (1, 1)))
    lines = {p: px[p] for p in px if any(run(px, p, a) >= 5 and run(px, p, b) == 1 for a, b in pairs)}
    return [piece for piece in pieces(lines) if len(piece) >= 6]


def mark(text):
    """One facecheck mark, "landed/inks@x,y,wxh[~x,y;x,y...]", as (landed, inks, (x, y, w, h), dropped pixels)."""
    text, _, lost = text.partition('~')
    counts, at = text.split('@')
    x, y, size = at.split(',')
    dropped = [tuple(map(int, p.split(','))) for p in lost.split(';')] if lost else []
    return (*map(int, counts.split('/')), (int(x), int(y), *map(int, size.split('x'))), dropped)


def faces(line):
    """A facecheck line as the unit and its marks per cell: standard, elite, champion and board."""
    unit, cells = line.strip().split(': ', 1)
    return unit, [[mark(m) for m in c.split()] if c != '-' else [] for c in cells.split(' | ')]


def face_flags(cells):
    """Face marks that drop pixels, or land differently on different tiers."""
    flags = []
    for name, marks in zip(TIERS + ('board',), cells):
        for i, (landed, inks, _, dropped) in enumerate(marks):
            if landed < inks:
                at = ' '.join(f'x{x},y{y}' for x, y in dropped[:6]) + (' ...' if len(dropped) > 6 else '')
                flags.append(f'{name}: face mark {i} lands {landed} of its {inks} ink px; dropped at {at}')
    ladder = cells[:3]
    if len({len(m) for m in ladder}) == 1:
        for i in range(len(ladder[0])):
            landed = [m[i][0] for m in ladder]
            if len(set(landed)) > 1:
                flags.append(f'face mark {i} differs between tiers: {"/".join(map(str, landed))} px land')
    return flags


def tier_report(name, px, t, stamps):
    """One tier's line, and its flags."""
    parts = pieces(px)
    flags, notes = [], [f'area {len(px)}']
    for p in [p for p in parts[1:] if len(p) >= 3]:
        kind = 'glow' if glows(px, p) else 'solid'
        notes.append(f'detached {kind} {len(p)}px {box(p)}')
        if kind == 'solid' and len(p) >= 12:
            flags.append(f'{name}: a {len(p)}px solid piece floats free at {box(p)}: is a held item clear of its hand?')
    for p in bridged(px):
        notes.append(f'bridged {len(p)}px {box(p)}')
        flags.append(f'{name}: a solid piece at {box(p)} hangs on a 1-2px bridge: a held item clear of its hand, or a haft?')
    chips = [p for p in parts[1:] if len(p) < 3]
    if chips:
        flags.append(f'{name}: {len(chips)} speck(s) of 1-2px clear of the figure at {", ".join(box(p) for p in chips[:4])}')
    lone = isolated(px, stamps)
    n, at = densest(lone)
    notes.append(f'isolated {len(lone)}' + (f' (densest {n} near x{at[0]} y{at[1]})' if lone else ''))
    if n >= 6:
        flags.append(f'{name}: {n} isolated pixels in one 12px window near x{at[0]} y{at[1]}: speckle or noise')
    for p in thin(px):
        notes.append(f'thin {len(p)}px {box(p)}')
        flags.append(f'{name}: a one-pixel-wide line of {len(p)}px at {box(p)}: a stray or bleeding line?')
    if any(x in (0, t - 1) or y == 0 for x, y in px):
        flags.append(f'{name}: the figure touches its cell edge and may be cut off')
    return f'{name}: ' + '; '.join(notes), flags


def upgrade_flags(areas):
    """Tiers that add little outline beyond their size."""
    flags, lines = [], []
    for i, (lo, hi) in enumerate(((0, 1), (1, 2), (0, 2))):
        if not areas[lo]:
            continue
        extra = areas[hi] / (areas[lo] * (SIZES[hi] / SIZES[lo]) ** 2) - 1
        lines.append(f'{TIERS[hi]} over {TIERS[lo]}: {extra:+.0%} outline beyond size')
        if i < 2 and extra < 0.06:
            flags.append(f'{TIERS[hi]} adds only {extra:+.0%} outline over the {TIERS[lo]}: an upgrade that barely shows from shape')
    return lines, flags


def unit_report(cells, t, marks):
    """One unit's report lines and its flags."""
    lines, flags = [], []
    for name, px, tier_marks in zip(TIERS, cells, marks):
        line, more = tier_report(name, px, t, [m[2] for m in tier_marks])
        lines.append(line)
        flags += more
    growth, more = upgrade_flags([len(px) for px in cells])
    return lines + ['; '.join(growth)], flags + more + face_flags(marks)


def main():
    t, rows = tiles(sys.argv[1])
    checks = [c for c in open(sys.argv[2]).read().split('\n') if c.strip()] if len(sys.argv) > 2 else []
    for r, cells in enumerate(rows):
        unit, marks = faces(checks[r]) if r < len(checks) else (f'row {r + 1}', [[]] * 4)
        lines, flags = unit_report(cells, t, marks)
        print(f'== {unit}: {len(flags)} flag(s)')
        for line in lines if len(rows) == 1 else []:
            print(f'  {line}')
        for f in flags:
            print(f'  - {f}')


if __name__ == '__main__':
    main()
