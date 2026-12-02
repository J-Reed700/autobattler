"""lookpage.py DIR UNIT [BASELINE]: composes DIR/look.png from look.sh's renders in DIR, the one image to read after each
change. Top: the ladder row now at 2x, with the board token at 3x beside it. Under it, when BASELINE (a regress dir)
is given, the same row there. Then each tier's upper body, from the top of the figure to just below the belt, at 4x.
Last, each tier's face at 8x, each face stamp's box drawn in magenta just outside it, so where a stamp
sits on the head shows, and a magenta dot on each of the stamp's ink pixels that does not land. Run from the forge root, where units.txt lives. Needs nothing beyond the standard library."""
import os
import sys

from lint import faces
from pngread import load
from pngwrite import save

GUTTER = 2
KEY = bytes((255, 0, 255))
MARK = bytes((255, 0, 255, 255))
TILE = 150
CELL2 = 302
GAP = 6
BACK = bytes((12, 12, 16, 255))


def crop(rows, x, y, w, h):
    return [bytes(r[x * 4:(x + w) * 4]) for r in rows[y:y + h]]


def scale(rows, k):
    return [line for r in rows for line in [b''.join(r[i:i + 4] * k for i in range(0, len(r), 4))] * k]


def width(rows):
    return len(rows[0]) // 4 if rows else 0


def beside(*blocks):
    """Blocks side by side, top-aligned, GAP apart."""
    h = max(len(b) for b in blocks)
    out = []
    for y in range(h):
        parts = [b[y] if y < len(b) else BACK * width(b) for b in blocks]
        out.append((BACK * GAP).join(parts))
    return out


def stacked(*blocks):
    """Blocks one under another, left-aligned, GAP apart."""
    w = max(width(b) for b in blocks)
    out = []
    for b in blocks:
        out += [r + BACK * (w - width(b)) for r in b] + [BACK * w] * GAP
    return out[:-GAP]


def boxes(path):
    """Each tier's figure bounds (x0, y0, x1, y1) in 1x art pixels, from the cutout."""
    w, _, rows = load(path)
    t, out = (w - GUTTER) // 3 - GUTTER, []
    for i in range(3):
        x0 = GUTTER + i * (t + GUTTER)
        pts = [(x, y) for y in range(t) for x in range(t) if rows[GUTTER + y][(x0 + x) * 4:(x0 + x) * 4 + 3] != KEY]
        out.append((min(p[0] for p in pts), min(p[1] for p in pts), max(p[0] for p in pts), max(p[1] for p in pts)))
    return out


def upper_bodies(ladder, cutout):
    """Each tier from the top of its figure to just past halfway down, at 4x, cut from the 2x ladder."""
    crops = []
    for i, (x0, y0, x1, y1) in enumerate(boxes(cutout)):
        mid = (x0 + x1) // 2
        x0, x1 = max(x0 - 2, mid - 60), min(x1 + 2, mid + 60)
        h = int((y1 - y0) * 0.55) + 4
        crops.append(scale(crop(ladder, GUTTER + i * CELL2 + 2 * x0, GUTTER + 2 * max(y0 - 2, 0), 2 * (x1 - x0), 2 * h), 2))
    return beside(*crops)


def heads(ladder, tiers):
    """Each tier's face at 8x: its stamps' boxes with a margin round them, cut from the 2x ladder, with the boxes and
    the dropped ink pixels drawn."""
    crops = []
    for i, marks in enumerate(tiers):
        boxes = [m[2] for m in marks]
        x0, y0 = max(min(b[0] for b in boxes) - 8, 0), max(min(b[1] for b in boxes) - 8, 0)
        x1 = min(max(b[0] + b[2] for b in boxes) + 8, TILE)
        y1 = min(max(b[1] + b[3] for b in boxes) + 6, TILE)
        face = scale(crop(ladder, GUTTER + i * CELL2 + 2 * x0, GUTTER + 2 * y0, 2 * (x1 - x0), 2 * (y1 - y0)), 4)
        dots = [(x - x0, y - y0) for m in marks for x, y in m[3]]
        crops.append(drawn(face, [(x - x0, y - y0, w, h) for x, y, w, h in boxes], dots, 8))
    return beside(*crops)


def drawn(rows, boxes, dots, k):
    """The rows, k screen pixels to the art pixel, with each box drawn two screen pixels thick just outside its edge and
    a dot in the middle of each art pixel in dots."""
    out = [bytearray(r) for r in rows]
    for x, y, w, h in boxes:
        for t in (1, 2):
            for s in range(-t, k * w + t):
                put(out, k * x + s, k * y - t)
                put(out, k * x + s, k * (y + h) + t - 1)
            for s in range(-t, k * h + t):
                put(out, k * x - t, k * y + s)
                put(out, k * (x + w) + t - 1, k * y + s)
    for x, y in dots:
        for dx in range(k // 4, k - k // 4):
            for dy in range(k // 4, k - k // 4):
                put(out, k * x + dx, k * y + dy)
    return [bytes(r) for r in out]


def put(rows, x, y):
    """Sets one screen pixel to the mark colour, if it is on the image."""
    if 0 <= y < len(rows) and 0 <= x < len(rows[y]) // 4:
        rows[y][x * 4:x * 4 + 4] = MARK


def baseline_row(base, unit):
    """The unit's row of the 2x ladder sheet in a regress dir, found by its place in units.txt."""
    specs = [s.strip() for s in open('units.txt') if s.strip() and not s.strip().startswith('#')]
    i = next(k for k, s in enumerate(specs) if s.split(':')[1] == unit)
    w, _, rows = load(os.path.join(base, f'ladder_{i // 8 + 1}.png'))
    return crop(rows, 0, (i % 8) * CELL2, w, CELL2 + GUTTER)


def main():
    out_dir, unit = sys.argv[1], sys.argv[2]
    _, _, ladder = load(os.path.join(out_dir, 'ladder.png'))
    _, _, board = load(os.path.join(out_dir, 'board.png'))
    blocks = [beside(ladder, scale(board, 3))]
    if len(sys.argv) > 3 and sys.argv[3]:
        blocks.append(baseline_row(sys.argv[3], unit))
    blocks.append(upper_bodies(ladder, os.path.join(out_dir, 'cutout.png')))
    _, cells = faces(open(os.path.join(out_dir, 'faces.txt')).read())
    marks = cells[:3]
    if all(marks):
        blocks.append(heads(ladder, marks))
    page = stacked(*blocks)
    save(os.path.join(out_dir, 'look.png'), width(page), page)


main()
