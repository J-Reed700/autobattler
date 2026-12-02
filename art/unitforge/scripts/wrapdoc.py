"""wrapdoc.py FILE...: rewraps XML doc-comment blocks that hold a line over 120 characters, in place.

A block is a run of consecutive `///` lines at one indent. Its text is joined and refilled to 120 columns. A one-line
`/// <summary>...</summary>` is opened into a multi-line summary. Blocks with no long line are left exactly as they are.
"""
import re
import sys
import textwrap

LIMIT = 120


def refill(indent, text):
    width = LIMIT - len(indent) - 4
    return [f'{indent}/// {line}' for line in textwrap.wrap(text, width, break_on_hyphens=False, break_long_words=False)]


def rewrap(block):
    indent = re.match(r'\s*', block[0]).group(0)
    if all(len(line) <= LIMIT for line in block):
        return block
    text = ' '.join(line.strip()[3:].strip() for line in block)
    m = re.fullmatch(r'<summary>(.*)</summary>', text)
    if m:
        return [f'{indent}/// <summary>', *refill(indent, m.group(1).strip()), f'{indent}/// </summary>']
    if text.startswith('<summary>') and text.endswith('</summary>'):
        return [f'{indent}/// <summary>', *refill(indent, text[9:-10].strip()), f'{indent}/// </summary>']
    return refill(indent, text)


def main():
    for path in sys.argv[1:]:
        lines = open(path).read().split('\n')
        out, block = [], []
        for line in lines + ['']:
            if line.strip().startswith('///'):
                block.append(line)
                continue
            if block:
                out += rewrap(block)
                block = []
            out.append(line)
        open(path, 'w').write('\n'.join(out[:-1]))


main()
