from pathlib import Path
from collections import defaultdict
from statistics import median
from math import ceil

root = Path('Tools/Tenth')
values = defaultdict(dict)
for line in (root/'Output'/'Four.tsv').read_text().splitlines():
    name, run, mode, block, sub, ms, logic, work, travel = line.split()
    entry = values[name, int(run), int(block)]
    assert mode not in entry
    entry[mode] = float(ms), int(work), float(travel)
assert len(values) == 720
table = ['Route\tChanges\tMedianMs\tP95Ms\tPass\tMedianChangeVsBefore\tFasterThanBefore']
for route in sorted({key[0] for key in values}) + ['Total']:
    rows = [v for k, v in values.items() if k[0] == route or route == 'Total']
    assert len(rows) == (720 if route == 'Total' else 120)
    for option in ['Before', 'Lamp', 'Finish', 'Both']:
        assert all(r['Before'][1:] == r[option][1:] for r in rows)
        a, b = [[r[t][0] for r in rows] for t in ('Before', option)]
        delta = [y-x for x,y in zip(a,b)]
        idx = ceil(.95*len(a))-1
        table.append(f'{route}\t{option}\t{median(b):.4f}\t{sorted(b)[idx]:.4f}\t{sum(x<=10 for x in b)}\t{median(delta):.4f}\t{sum(x<0 for x in delta)}')
print(*table, sep='\n')
(root/'FourTimes.tsv').write_text('\n'.join(table)+'\n', newline='\n')
