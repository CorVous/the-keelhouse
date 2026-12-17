"""Summarize the four-way sweep, then separate queued timing from forced readbacks."""
from pathlib import Path
from statistics import median
from collections import defaultdict
from math import ceil
import sys
prefix = "Lantern" if "--lantern" in sys.argv else ""

root = Path('Tools/Tenth')
out = root / 'Output'
directions = defaultdict(dict)
for line in (out / (prefix+'Compass.tsv')).read_text().splitlines():
    name, axis, repeat, n, submit, ms = line.split()
    assert axis in 'NESW' and axis not in directions[name] and n == '10'
    directions[name][axis] = float(ms)
views = {line.split()[0] for line in (root / 'Traverse.tsv').read_text().splitlines()}
assert views == directions.keys() and len(views) == 111
all_ms = [t for d in directions.values() for t in d.values()]
print('Compass', sum(t <= 10 for t in all_ms), len(all_ms), median(all_ms), max(all_ms))
lines = ['View\tNorth\tEast\tSouth\tWest']
for name in sorted(views, key=lambda k: -max(directions[k].values())):
    lines.append(name + ''.join(f'\t{directions[name][a]:.4f}' for a in 'NESW'))
(root / (prefix+'CompassTimes.tsv')).write_text('\n'.join(lines)+'\n', newline='\n')

data = defaultdict(list)
for line in (out / (prefix+'Pace.tsv')).read_text().splitlines():
    key, repeat, mode, frame, submit, through, extra, collections = line.split()
    values = data[key, mode]
    assert int(frame) == len(values) % 36 and int(repeat) == len(values) // 36
    values.append((float(submit), float(through), float(extra)))
assert len(data) == 32 and all(len(x) == 108 for x in data.values())

def stats(rows, col):
    v = sorted(r[col] for r in rows)
    return median(v), v[ceil(.95*len(v))-1], max(v), sum(x > 10 for x in v)

lines = ['View\tDrainMedianMs\tDrainP95Ms\tDrainMaxMs\tDrainOver\tSecondReadMedianMs\tSubmitMedianMs\tSubmitP95Ms\tSubmitMaxMs\tSubmitOver\tStreamMeanMs']
totals = [[], []]
for k in sorted({k for k, _ in data}):
    sync = data[k, 'Drain']
    stream = data[k, 'Stream']
    avg = sum(r[1] for r in stream) / len(stream)
    values = [*stats(sync, 1), stats(sync, 2)[0], *stats(stream, 0), avg]
    lines.append(k+'\t'+'\t'.join(f'{x:.4f}' if isinstance(x, float) else str(x) for x in values))
    totals[0].extend(sync)
    totals[1].extend(stream)
(root / (prefix+'PaceTimes.tsv')).write_text('\n'.join(lines)+'\n', newline='\n')
print('Forced readback', stats(totals[0], 1), 'second read', stats(totals[0], 2))
print('Queued submit', stats(totals[1], 0))
