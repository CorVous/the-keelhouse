from pathlib import Path
from collections import defaultdict,Counter
import struct, math,itertools
p=Path('Tools/Lamplines/Output/Bound')
def field(name):
    return list(struct.iter_unpack('<30f',(p/(name+'.bin')).read_bytes()))
raw=field('Raw')
fine=field('Field')
assert len(raw)==len(fine)==25371
sites=defaultdict(list)
for line in (p/'Sites.tsv').read_text().splitlines():
    x,y,z=line.split('\t'); label='Probes'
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
assert len(used)==25371 and max(distances)<.02

from pathlib import Path
p=Path('Tools/Lamplines/Output')
s=Path('Assets/Scenes/Keelhouse/LightingData.asset').read_bytes()
d=(p/'Bound/Field.bin').read_bytes()
x=b''.join(d[i+12:i+120]for i in range(0,len(d),120))
print('Persistent SH array',len(x),s.find(x))
assert len(x)==25371*108 and x in s
for asset in ['Assets/Scenes/Nightjar/LightingData.asset','Assets/Nightjar/Lockwater.lighting']:
 for ext in ('','.meta'):
  f=Path(asset+ext)
  assert f.read_bytes()==(p/f.name).read_bytes()
print('Shared assets unchanged')
assert (p/'Bound/Review.bin').read_bytes()==d
assert (p/'Bound/Raw.unity').read_bytes()==(p/'Bound/Review.unity').read_bytes()
