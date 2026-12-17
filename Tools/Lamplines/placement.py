from pathlib import Path
from collections import defaultdict,Counter
import struct, math,itertools
p=Path('Tools/Lamplines/Output')
def field(name):
    return list(struct.iter_unpack('<30f',(p/(name+'.bin')).read_bytes()))
raw=field('Raw')
fine=field('Field')
assert len(raw)==len(fine)==22998
sites=defaultdict(list)
for line in Path('Tools/Beaconfield/Output/Probes.tsv').read_text().splitlines():
    x,y,z,label=line.split('\t')
    v=(float(x),float(y),float(z))
    sites[tuple(map(round,v))].append((v,label))
distances=[]
counts=Counter()
used=set()
for a,b in zip(raw,fine):
    assert a[:3]==b[:3] and all(map(math.isfinite,b))
    key=tuple(map(round,a[:3]))
    choices=sites.get(key,[])
    if len(choices)!=1 or math.dist(a[:3],choices[0][0])>.02:
        choices=[x for k in itertools.product(*(range(v-1,v+2) for v in key)) for x in sites.get(k,[])]
    s,label=min(choices,key=lambda c:math.dist(c[0],a[:3]))
    distances.append(math.dist(s,a[:3]))
    counts[label]+=1
    used.add(s)
print('Sites',len(used),'maximum distance',max(distances))
print(counts)
print('ambient coefficients by channel',[(min(x[i] for x in fine),max(x[i] for x in fine))for i in [3,12,21]])
assert len(used)==22998 and max(distances)<.02
