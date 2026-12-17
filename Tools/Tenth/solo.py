from pathlib import Path
from collections import Counter,defaultdict
import math
out=Path("Tools/Tenth/Output")
def read(file):return [l.split('\t')for l in(out/(file+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
s=read('Models')
gs=read('Groups')
def lods(r):return [(float(a.split('=')[0]),list(map(int,a.split('=')[1].split(','))))for a in r[-1].split('|')]
def pos(r):return tuple(map(float,r[2:5]))

# Existing colliders stay on exactly the same transforms and retain their original meshes.
members=set(i for r in gs for _,ids in lods(r) for i in ids)
def pure(m):
 return (m[11:19]==['Off','Off','False','2000','1','1','False','True'] and m[25]=='True' and m[27]in('Transform,MeshFilter,MeshRenderer','Transform,MeshFilter,MeshRenderer,MeshCollider','Transform,MeshRenderer,MeshFilter,MeshCollider')and m[28]=='0' and int(m[4])<=6800 and m[7] in ('Nightjar/Last Mat','Nightjar/Outer Works','Nightjar/First Soil','Nightjar/Western Salt','Nightjar/White Forest','Nightjar/Walking Wood','Nightjar/Chorus','Nightjar/Galleries','Nightjar/Red Fen','Nightjar/Shell passage','Nightjar/Catchment','Nightjar/Bridle','Nightjar/Almanac'))
buckets=defaultdict(list)
for i,r in enumerate(s):
 if i not in members and pure(r):
  buckets[(r[2],*r[6:11],r[29])].append((tuple(map(float,r[19:22])),r[0],int(r[4])))
groups=[]
for k,z in sorted(buckets.items()):
 z.sort()
 while z:
  t=z.pop()
  pack=[t];n=t[2]
  for y in sorted(z,key=lambda y:math.dist(t[0],y[0])):
   if math.dist(t[0],y[0])>90:break
   if n+y[2]>21000:continue
   pack.append(y);z.remove(y);n+=y[2]
  if len(pack)>1:groups.append((k,pack))
print(len(groups),sum(len(g)for _,g in groups),sum(x[2]for _,g in groups for x in g))
print(Counter(Path(k[1]).stem for k,g in groups for x in g))
(out/'Solo.tsv').write_text(''.join('\t'.join([str(i),','.join(x[1]for x in g),k[0],Path(k[1]).stem])+'\n' for i,(k,g)in enumerate(groups)),encoding='utf8',newline='\n')
