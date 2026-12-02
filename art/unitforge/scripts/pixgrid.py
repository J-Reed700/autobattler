"""pixgrid.py IMG BLOCK X0 Y0 W H [OX OY] : prints a render's native pixels as a letter grid with a hex legend, to check a
face or a silhouette pixel by pixel (left/right symmetry, which ink landed where). BLOCK is the render's magnification (7 for
`faces` crops, the scale argument for ladders and boards); X0, Y0, W, H are in native pixels counted from output pixel OX, OY
(the top-left corner of one cell). Needs nothing beyond the standard library."""
import sys

from pngread import load


w, h, rows = load(sys.argv[1]); B = int(sys.argv[2]); x0, y0, W, H = map(int, sys.argv[3:7])
OX, OY = map(int, sys.argv[7:9]) if len(sys.argv) > 8 else (0, 0)
sym = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@#$%&*+=?!~^<>/|"
pal = {}
print('    ' + ''.join(str(x % 10) for x in range(x0, x0 + W)))
for y in range(y0, y0 + H):
    line = ''
    for x in range(x0, x0 + W):
        r = rows[OY + y * B + B // 2]; i = (OX + x * B + B // 2) * 4; c = tuple(r[i:i + 3])
        pal.setdefault(c, sym[len(pal) % len(sym)]); line += pal[c]
    print('%3d %s' % (y, line))
print('  '.join('%s #%02x%02x%02x' % (s, *c) for c, s in pal.items()))
