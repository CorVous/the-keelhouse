from pathlib import Path
from collections import defaultdict
from statistics import median,mean
from math import ceil
root=Path('Tools/Tenth')
data=defaultdict(list)
for line in (root/'Output'/'Arrival.tsv').read_text().splitlines():
    yaw,mode,n,submit,total,work,far=line.split()
    d=data[yaw,mode]
    assert int(n)==len(d)
    d.append((float(total),float(submit),int(work),int(far)))
assert len(data)==8 and all(len(v)==50 for v in data.values())
table=['Degrees\tMode\tActiveFrames\tMeanMs\tP95Ms\tMaxMs\tFirst100MeanMs\tSubmitMeanMs\tBlocksMet']
for (yaw,mode),v in data.items():
    t=[x[0] for x in v]
    table.append(f'{yaw}\t{mode}\t{sum(x[2] for x in v)}\t{mean(t):.3f}\t{sorted(t)[47]:.3f}\t{max(t):.3f}\t{mean(t[:10]):.3f}\t{mean(x[1] for x in v):.3f}\t{sum(x<=10 for x in t)}')
print(*table,sep='\n')
(root/'ArrivalTimes.tsv').write_text('\n'.join(table)+'\n',newline='\n')
print((root/'Output'/'ArrivalImages.tsv').read_text())
