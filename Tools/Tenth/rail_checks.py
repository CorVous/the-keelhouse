"""Compare full-route state checksums and write counts for each controller."""
from pathlib import Path

root = Path("Tools/Tenth")
rows = ["Version\tLine\tFrames\tCars\tPeriod\tChecksum\tRiderMoves\tCarWrites\tChords\tVolumeWrites\tPitchWrites\tGateWrites"]
prior = {}
for stage in ("Before", "After"):
    data = (root / "Output" / ("Rail" + stage + ".tsv")).read_text().splitlines()
    assert len(data) == 3
    for line in data:
        fields = line.split("\t")
        assert len(fields) == 11
        key = fields[0]
        if stage == "Before":
            assert key not in prior
            prior[key] = fields
        else:
            old = prior.pop(key)
            assert fields[:6] == old[:6], key
            assert all(0 < int(a) <= int(b) for a, b in zip(fields[6:], old[6:])), key
        rows.append(stage + "\t" + line)
assert not prior
(root / "RailChecks.tsv").write_text("\n".join(rows)+"\n", newline="\n")
print("Route checksums match and no write count increased.")
