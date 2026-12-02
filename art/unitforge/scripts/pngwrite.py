"""Writes an 8-bit RGBA PNG with nothing beyond the standard library: save(path, width, rows), each row the pixels' RGBA
bytes, as pngread.load gives them. Shared by lookpage.py."""
import struct
import zlib


def save(path, width, rows):
    """Writes the rows as an RGBA PNG."""
    def chunk(kind, body):
        return struct.pack('>I', len(body)) + kind + body + struct.pack('>I', zlib.crc32(kind + body) & 0xffffffff)
    raw = b''.join(b'\x00' + bytes(r) for r in rows)
    head = struct.pack('>IIBBBBB', width, len(rows), 8, 6, 0, 0, 0)
    with open(path, 'wb') as f:
        f.write(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', head) + chunk(b'IDAT', zlib.compress(raw, 6)) + chunk(b'IEND', b''))
