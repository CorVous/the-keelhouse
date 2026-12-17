"""Verify transit state and compare controller work over the same inputs."""
from pathlib import Path

root = Path("Tools/Tenth")


def read(test, suffix):
    path = root / 'Output' / (test + suffix + '.tsv')
    return [line.split('\t') for line in path.read_text(encoding='utf-8-sig').splitlines()]


def verify(test, count, match, fields, strict):
    old = read(test, "Base")
    new = read(test, "Shared")
    assert len(old) == len(new) == count
    assert len({tuple(x[:2]) for x in old}) == count
    header = "Version\t" + fields.replace(" ", "\t")
    rows = [header]
    for a, b in zip(old, new):
        assert len(a) == len(b) == len(fields.split())
        assert a[:match] == b[:match], (a, b)
        for j in range(match, len(a)):
            x, y = int(a[j]), int(b[j])
            assert (0 < y < x if j in strict else x == y), (a, b)
        rows += ["Base\t" + "\t".join(a), "Shared\t" + "\t".join(b)]
    (root / (test + "Transit.tsv")).write_text("\n".join(rows)+"\n", newline="\n")
    print(test, sum(int(x[1 if test == "Rail" else 2]) for x in old), "controller ticks matched")
    for j in strict:
        x = sum(int(r[j]) for r in old)
        y = sum(int(r[j]) for r in new)
        print(fields.split()[j], x, y, f"{1-y/x:.1%} fewer")


verify("Rail", 3, 6, "Line Frames Cars Period Checksum RiderMoves CarWrites Chords VolumeWrites PitchWrites GateWrites", [7])
verify("Crossing", 4, 5, "Practice Boarding Frames Checksum RiderMoves SeatReads GateReads WinchPairs HullMoves", [5, 6, 7, 8])
