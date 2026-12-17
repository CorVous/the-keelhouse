# Rebuild only the affected pieces of the existing near and distant meshes.
import sys
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z
import struct
import math
from pathlib import Path
from collections import Counter,defaultdict
R=Path('Tools/Loquat')
D=R/'Output'
def rows(p):return [r.split('\t')for r in p.read_text(encoding='utf-8-sig').splitlines()]
def geo(i):
 b=(D/(str(i)+'.bin')).read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f4s',b[8:8+16*n])),list(struct.iter_unpack('<3i',b[8+16*n:]))
def parts(v,t):
 labels={}
 groups=list(range(len(t)))
 def find(i):
  while groups[i]!=i:
   groups[i]=groups[groups[i]]
   i=groups[i]
  return i
 for k,tri in enumerate(t):
  for j in tri:groups[find(k)]=find(labels.setdefault(v[j][:3],k))
 blocks=defaultdict(list)
 for k,tri in enumerate(t):blocks[find(k)].append(tri)
 return list(blocks.values())


paths={}
for a in rows(R/'Routes.tsv'):
 if a[1] in ('North','South'):
  for k in (3,6):paths.setdefault(a[1],{})[int(a[k])]=float(a[k+2])
def tow(x,side):
 u=min(max(int((x-1000)//4)*4+1000,1000),1460)
 return paths[side][u]+(paths[side][u+4]-paths[side][u])*max(0,min(1,(x-u)/4))
bridges={1012:1.8,1160:2.5,1240:2.5,1368:1.8,1452:1.8}
def near(x,z):
 return min(paths,key=lambda s:abs(tow(x,s)-z))
def obstacles(x,z):
 b=min(bridges,key=lambda k:abs(x-k))
 tz=tow(x,near(x,z))
 return abs(x-b)<bridges[b]+.23 and tow(b,'South')-.4<z<tow(b,'North')+.4 or abs(z-tz)<1.18
def blocks(vv,tt):
 # The medium fern meshes retain their shared root at the start of each frond.
 mids={min(map(min,b)):len(b) for b in parts(vv[1],tt[1])}
 pos=[0]*3
 counts=[0]*3
 while pos[1]<len(vv[1]):
  start=pos[:];n=mids[pos[1]]
  if n==64:n=28
  strides={14:(56,14,10),36:(342,36,12),28:(370,64,26),1:(9,3,2)}[n]
  counts=[a+b for a,b in zip(counts,strides)]
  pos=[min(tt[k][i]) if i<len(tt[k]) else len(vv[k])for k,i in enumerate(counts)]
  root=vv[1][start[1]][:3]
  assert n in (28,1) or math.dist(root,vv[2][start[2]][:3])<.005
  if n==14:assert math.dist(root,tuple((a+b)/2 for a,b in zip(vv[0][start[0]][:3],vv[0][start[0]+1][:3])))<.002
  yield n,root,start,pos[:]
 assert counts==list(map(len,tt))
sets=[r[0]for r in rows(D/'Plants.tsv') if r[1].startswith('Rills Bank ')or r[1]=='Rain Fern banks']
def forest():
 for off in range(0,len(sets),3):
  ids=sets[off:off+3]
  vv,tt=zip(*(geo(i) for i in ids))
  yield ids,vv,tt,list(blocks(vv,tt))

ground=defaultdict(list)
def heights():
 for i in [234427150,2063702828,1758059183]:
  v,t=geo(i)
  for tri in t:
   a,b,c=[v[j][:3] for j in tri]
   if min(a[1],b[1],c[1])>24:continue
   for k in range(int(min(a[0],b[0],c[0])),1+int(max(a[0],b[0],c[0]))):
    ground[k].append((a,b,c))
def soil(x,z):
 result=-100
 for (a,y,d),(b,u,e),(c,v,f) in ground[int(x)]:
  det=(b-a)*(f-d)-(c-a)*(e-d)
  if abs(det)<1e-7:continue
  i=((x-a)*(f-d)-(c-a)*(z-d))/det
  j=((b-a)*(z-d)-(x-a)*(e-d))/det
  if min(i,j,1-i-j)>=-1e-6:result=max(result,y+i*(u-y)+j*(v-y))
 return result
heights()
def danger(x,z):
 b=round(x/4)*4
 for i in (b-4,b,b+4):
  if i in bridges and abs(x-i)<bridges[i]+.36 and tow(i,'South')-.55<z<tow(i,'North')+.55:return True
 for side in paths:
  a=tow(x,side)
  if abs(z-a)<1.39:return True
 return False
moves=[]
def move(key,l,h,delta):
 moves.append([key,l,h,*delta])
used=[]
for ids,vv,tt,p in forest():
 for n,root,start,end in p:
  x,y,z=root
  if y>19:continue
  pts=[(a-x,b-y,c-z) for a,b,c,_ in vv[0][start[0]:end[0]]]
  if not any(16.43<=y+v<19.2 and danger(x+u,z+w) for u,v,w in pts):continue
  side=near(x,z)
  sign=1 if side=='North' else -1
  opts=[]
  for dx in [0,-.8,.8,-1.65,1.65,-2.8,2.8,-4,4,-5.5,5.5,-7,7]:
   ax=x+dx
   if ax<1000.2 or ax>1463.8:continue
   for shift in [-2.1,-2.65,2.4,3.15,-3.2,4.2,5.3,6.8,8.4,10,13]:
    az=tow(ax,side)+shift*sign
    cost=dx*dx+(az-z)**2
    if any((ax-i)**2+(az-j)**2<.49 for i,j in used):continue
    if opts and cost>min(opts)[0]:continue
    if any(danger(ax+u,az+w)for u,v,w in pts):continue
    if any(abs(ax-i)<bridges[i]+1.1 for i in bridges):continue
    h=soil(ax,az)
    if not 15.77<h<21:continue
    opts.append((cost+(h-y)**2,ax,h,az))
  assert opts,(root,n)
  _,ax,h,az=min(opts)
  used.append((ax,az))
  for key,l,r in zip(ids,start,end):move(key,l,r,(ax-x,h-.075-y,az-z))
print('plants',len(used),'sections',len(set(m[0]for m in moves)))

# Set the exposed stone down into the shingle at both distances.
move('1113768112',83776,83832,(0,-.42,0))
move('1442219281',42034,42046,(0,-.42,0))
move('1113768112',86464,86520,(0,-.4,0))
move('1442219281',42221,42233,(0,-.4,0))
for i in (19488,78120,83720,88760):move('1113768112',i,i+56,(0,-.96,0))
for start,end in ((11277,11299),(41642,41651),(42423,42432)):move('1442219281',start,end,(0,-.96,0))
v,t=geo(1554500727)
for i,(x,y,z,c) in enumerate(v):
 if 1377<x<1384.2 and 16.36<y<16.69 and 803.8<z<811.5:
  d=.072 if z>=809 and (x<1380.39 or x>1381.61 or z>=809.88) else .12
  if y>16.62 and 809.89<z<811.4 and abs(z-810.32)>.01:d=.113
  if 1380.39<x<1381.61 and 809.99<z<810.33:d=.034 if y<16.56 else .113
  move('1554500727',i,i+1,(0,-d,0))
 if 6509<=i<6589 and y<14:move('1554500727',i,i+1,(-.22,0,.38))
for item in ['2020320214','2020320224','c2020320214','c2020320224']:
 move(item,0,len(geo(item)[0]),(0,.535,0))
with (D/'Work.tsv').open('w')as f:
 for row in moves:print(*row,sep='\t',file=f)
