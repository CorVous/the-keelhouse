from pathlib import Path
import numpy as np,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
old=t/'Evidence'/'Tuning'/'BedQuarter'
new=o/'BedDistrict'
def views(where):
 rows=[s.split('\t') for s in (where/'Edges.tsv').read_text().splitlines()]
 assert len(rows)==24 and all(v[5:]==['0','0'] for v in rows)
 return {v[0]:tuple(map(int,v[2:5])) for v in rows}
a,b=views(old),views(new)
assert list(a)==list(b)
assert 'Quarter 009 rolled lips' in (new/'List.tsv').read_text().splitlines()[0]
def read(key):
 with (new/(key+'.bin')).open('rb') as f:
  n,m=np.fromfile(f,dtype='<i4',count=2)
  p=np.fromfile(f,dtype='<f4',count=n*3).reshape(-1,3).astype(float)
  tt=np.fromfile(f,dtype='<i4',count=m).reshape(-1,3)
  assert not f.read()
  return p[tt]
from collections import defaultdict
from itertools import product
def compare(x,y):
 assert len(x)==len(y)
 # Find a bijective pairing with the same winding and sub-mm equivalent positions.
 index=defaultdict(list)
 for j,q in enumerate(y):index[tuple(np.floor(q[0]*100).astype(int))].append(j)
 used=set();worst=0
 for v in x:
  key=np.floor(v[0]*100).astype(int)
  def find(t):
   nonlocal worst
   for j in index.get(t,[]):
    if j in used:continue
    err=np.abs(v-y[j]).max()
    if err<.00025:
     used.add(j);worst=max(worst,err);return True
   return False
  if not find(tuple(key)):
   assert any(find(tuple(key+delta)) for delta in product((-1,0,1),repeat=3)),v
 assert len(used)==len(x)
 return worst
merged=read('Active')
parts=np.concatenate([read('Part'+str(j)) for j in [1,3,5,7,9,11,13,15,20,23]])
error=compare(merged,parts)
print('triangles',len(parts),'position',error)
lines=['name\toldChange\tnewChange\toldLocal\tnewLocal\toldProxy\tnewProxy']
for k in a:lines.append('\t'.join(map(str,[k,a[k][0],b[k][0],a[k][1],b[k][1],a[k][2],b[k][2]])))
(new/'Delta.tsv').write_text('\n'.join(lines)+'\n')
for start in ['Edge0','Edge1','Edge']:
 keys=[k for k in a if k.startswith(start)]
 print(start,sum(a[k][0] for k in keys),sum(b[k][0] for k in keys),max((b[k][0]-a[k][0],k) for k in keys),sum(a[k][0]>b[k][0] for k in keys))
(new/'Match.tsv').write_text(f'faces\tmaxAxisErrorMetres\n{len(parts)}\t{error}\n')
for source in [new]:
 dst=t/'Evidence'/'Tuning'/source.name
 dst.mkdir(exist_ok=True,parents=True)
 for pattern in ['*.tsv','Edge0A3*.jpg','Edge0A5*.jpg','Edge1A1*.jpg','Edge1A4*.jpg']:
  for src in source.glob(pattern):shutil.copy2(src,dst)
 shutil.copy2(o/(source.name+'.txt'),dst.parent)

