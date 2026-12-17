"""Compare index locality on the Red Fen shelf without editing a Unity asset."""
from array import array
from collections import Counter
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Assets/Nightjar/Keelhouse/Outer Works/Fen Intertidal shelf.asset"
WIDTH, HEIGHT = 200, 296


def indices():
    data = SOURCE.read_bytes()
    if sys.byteorder != 'little' or b'm_IndexFormat: 0' not in data or data.count(b'firstByte:') != 1:
        raise ValueError("Expected one 16-bit submesh on a little-endian host")
    raw = re.search(rb'm_IndexBuffer: (\w+)', data)[1]
    result = array("H", bytes.fromhex(raw.decode("ascii")))
    if len(result) != 6 * WIDTH * HEIGHT:
        raise ValueError("Unexpected shelf dimensions")
    for y in range(HEIGHT):
        for x in range(WIDTH):
            offset = (y * WIDTH + x) * 6
            i = y * (WIDTH + 1) + x
            j = i + WIDTH + 1
            if list(result[offset:offset+6]) != [i, i+1, j, j, i+1, j+1]:
                raise ValueError(f"Unexpected shelf grid at {x}, {y}")
    return result


def tiled(source, width, height):
    dest = array("H")
    for y in range(0, HEIGHT, height):
        for x in range(0, WIDTH, width):
            for row in range(y, min(y + height, HEIGHT)):
                i = (row * WIDTH + x) * 6
                dest.extend(source[i:i+min(width, WIDTH-x)*6])
    return dest


def triangles(source):
    return Counter(zip(*[iter(source)] * 3))


def measure(source):
    # Count distinct indices in disjoint batches. This is a locality proxy.
    for step in (48, 96, 192, 384):
        yield sum(len(set(source[i:i+step])) for i in range(0, len(source), step))


if __name__ == "__main__":
    original = indices()
    before = triangles(original)
    print("Layout", "16tri", "32tri", "64tri", "128tri", sep="\t")
    print("Source", *measure(original), sep="\t")
    for width, height in ((4, 4), (4, 8), (8, 8), (16, 8)):
        test = tiled(original, width, height)
        if triangles(test) != before or len(test) != len(original):
            raise ValueError("Triangle order within a face or coverage changed")
        print(f"{width}x{height}", *measure(test), sep="\t")
