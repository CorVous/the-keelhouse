"""Look for same-plane triangles on the installed compass faces, both LODs."""
from pathlib import Path
from collections import Counter
import sys,struct,math
import meshdata as inv
base=Path('Assets/Nightjar/Keelhouse')
def side(a,b,p):
 return (b[0]-a[0])*(p[1]-a[1])-(b[1]-a[1])*(p[0]-a[0])
def hit(a,b):
 for s,t in [(a,b),(b,a)]:
  for i in range(3):
   u,v=s[i-1],s[i]
   if all(side(u,v,j)<=2e-6*math.dist(u,v) for j in t):return False
 return True
def verify(d,which):
 n,stride,fmt,idx,raw,*_=inv.parse(d)
 p=[struct.unpack_from('<3f',raw,i*stride) for i in range(n)]
 faces=[];clashes=[]
 for ids in struct.iter_unpack('<3I' if fmt else '<3H',idx):
  vs=[p[i] for i in ids]
  if max(v[1]for v in vs)-min(v[1]for v in vs)>1e-6:continue
  y=vs[0][1]
  if which=='rose' and abs(y-.009)>1e-6:continue
  if which=='market' and (abs(y)>1e-5 or any(abs(v[2]-2)>1.0001 for v in vs)):continue
  t=[(x,z)for x,_,z in vs]
  if abs(side(*t))<1e-10:continue
  if side(*t)<0:t.reverse()
  x,z=zip(*t)
  faces.append((min(x),max(x),min(z),max(z),y,t))
 active=[]
 for a,b,c,e,y,t in sorted(faces):
  active=[r for r in active if r[0]>a+1e-6]
  for _,u,v,w,s in active:
   if u<e-1e-6 and v>c+1e-6 and abs(y-w)<1e-6 and hit(s,t):clashes.append((s,t))
  active.append((b,c,e,y,t))
 return len(faces),len(clashes),clashes[:1]
counts=Counter()
paths=list((base/'Tidewalk').glob('*.asset'))+list((base/'Lockwater').glob('*.asset'))+[base/'Across'/('Distance 0'+i+'.asset')for i in ['1','2']]
for path in paths:
 for k,d in inv.bodies(path):
  name=d.split(b'm_Name: ')[1].splitlines()[0].decode()
  if path.parent.name=='Tidewalk':mode='soil'
  elif 'Vela - shell walk and quays' in name:mode='market'
  elif 'Yera - compass pier' in name or 'Pilo - folded crossing' in name:mode='rose'
  else:continue
  n,collisions,pair=verify(d,mode)
  if collisions or mode!='soil':print(name,n,collisions,pair)
  counts[mode]+=1;counts[mode+' triangles']+=n;counts['overlaps']+=collisions
print(counts)
assert counts['soil']==40 and counts['market']==2 and counts['rose']==4 and not counts['overlaps']
