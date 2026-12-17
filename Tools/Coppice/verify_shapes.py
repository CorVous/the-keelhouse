"""Independent connectivity and surface checks against exported Unity coordinates."""
from pathlib import Path
from collections import Counter
import struct
here=Path(__file__).resolve().parent
data=here/'Output'
def rows(f):return [s.split('\t')for s in f.read_text(encoding='utf-8-sig').splitlines()]
def shape(tri):
 leader={}
 edges=Counter()
 def find(k):
  while leader[k]!=k:
   leader[k]=leader[leader[k]]
   k=leader[k]
  return k
 for a,b,c in tri:
  for p in (a,b,c):leader.setdefault(p,p)
  for x,y in [(a,b),(b,c),(c,a)]:
   leader[find(x)]=find(y)
   edges[min(x,y),max(x,y)]+=1
 groups={}
 for p in leader:groups.setdefault(find(p),[]).append(p)
 return groups, len(leader)-len(edges)+len(tri),{e:n for e,n in edges.items() if n!=2}
def test(key):
 raw=(data/(key+'.raw')).read_bytes()
 n,m=struct.unpack_from('<ii',raw)
 pos=list(struct.iter_unpack('<3f',raw[8:8+12*n]))
 pts={}
 orig=[pts.setdefault(p,j) for j,p in enumerate(pos)]
 q=struct.unpack_from(f'<{m}i',raw,8+12*n)
 ids=struct.unpack(f'<{n}i',(data/(key+'.map')).read_bytes())
 def triangles(indices):
  t=[indices[i]for i in q]
  return [(a,b,c)for a,b,c in zip(t[::3],t[1::3],t[2::3])if a!=b and a!=c and b!=c]
 near=triangles(orig);far=triangles(ids)
 before,e0,b0=shape(near);after,e1,b1=shape(far)
 assert e0==e1 and b0==b1 and len(before)==len(after), (key,e0,e1,len(b0),len(b1),len(before),len(after))
 g={frozenset(v)for v in after.values()}
 for part in before.values():
  assert frozenset(ids[p]for p in part)in g
  for axis in range(3):
   left=[pos[p][axis]for p in part]
   right=[pos[ids[p]][axis]for p in part]
   assert min(left)==min(right) and max(left)==max(right)
 pads=0
 if int(key)>=4896:
  for face in near:
   a,b,c=face
   if pos[a][1]<-2 and pos[a][1]==pos[b][1]==pos[c][1]:
    assert all(ids[p]==p for p in face)
    pads+=1
 print(key,len(near),len(far),len(before),e1,len(b1),pads,sep='\t')
for row in rows(here/'Choices.tsv'):test(row[0])
