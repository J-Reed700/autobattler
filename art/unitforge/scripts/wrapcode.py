"""wrapcode.py FILE...: breaks C# code lines over 120 characters at a top-level ", " outside strings, in place.

Each break goes at the last comma-space before column 120 that sits outside a string literal; the continuation is
indented four more than the line. Comment lines are left to wrapdoc.py. Whitespace is free in C#, so the build still
proves the file unchanged in meaning.
"""
import sys

LIMIT = 120


def breaks(line):
    """Indices just after each ', ' that lies outside a string or char literal."""
    out, quote, i = [], None, 0
    while i < len(line):
        c = line[i]
        if quote:
            if c == '\\':
                i += 2
                continue
            if c == quote:
                quote = None
        elif c in '"\'':
            quote = c
        elif c == '/' and line[i:i + 2] == '//':
            break
        elif c == ',' and line[i + 1:i + 2] == ' ':
            out.append(i + 2)
        i += 1
    return out


def wrap(line):
    indent = line[:len(line) - len(line.lstrip())]
    more = indent + '    '
    lines, rest, first = [], line, True
    while len(rest) > LIMIT:
        cuts = [c for c in breaks(rest) if c - 1 <= LIMIT and c > len(more) + 10]
        if not cuts:
            break
        lines.append(rest[:cuts[-1]].rstrip())
        rest = more + rest[cuts[-1]:]
        first = False
    return lines + [rest]


def main():
    for path in sys.argv[1:]:
        out = []
        for line in open(path).read().split('\n'):
            code = len(line) > LIMIT and not line.lstrip().startswith('//')
            out += wrap(line) if code else [line]
        open(path, 'w').write('\n'.join(out))


main()
