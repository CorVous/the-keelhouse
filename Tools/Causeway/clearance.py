"""Vertical gap under the cabin swept envelope over both directions of Sound."""
import sys,ast,struct,math,collections
from pathlib import Path
from itertools import pairwise
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
from Transit.Replay.replay import lines
out=here/'Output'
def rows(name):
 return [line.split('\t')for line in (out/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
samples=rows('Clearance')
assert len(samples)>=2
radius=max(float(a[3]) for a in samples)+.1
drop=min(float(a[2]) for a in samples)-.1
route=next(r['route'] for r in lines('Keelhouse') if r['title']=='Keelhouse Sound')
windows=[]
for a,b in pairwise(route):
 (x,X),(y,Y),(z,Z)=[sorted(pair) for pair in zip(a,b)]
 if X+radius<191 or x-radius>370 or Z+radius<-595 or z-radius>-541:continue
 windows.append((x-radius,X+radius,z-radius,Z+radius,y+drop))
assert windows
gaps=[]
for name,_,x,y,z,n,k,digest in rows('Specs'):
 raw=(out/(name+'.bin')).read_bytes()
 p=[(float(x)+a,float(y)+b,float(z)+c)for a,b,c in struct.iter_unpack('<3f16x',raw[:28*int(n)])]
 if min(v[0] for v in p)>max(t[1]for t in windows):continue
 for i,j,k in struct.iter_unpack('<3H',raw[28*int(n):]):
  u,h,v=zip(p[i],p[j],p[k])
  for l,r,s,t,base in windows:
   if max(u)>=l and min(u)<=r and max(v)>=s and min(v)<=t:gaps.append((base-max(h),name))
assert min(gaps)[0]>3
walk=rows('Walk')
center=[tuple(map(float,a[1:])) for a in walk if a[0]=='Crossing'][1::3]
length=sum(math.dist(a,b)for a,b in pairwise(center))
print('Minimum vertical clearance with 0.10 m margin',min(gaps),'along',len(windows),'segments')
print(round(length,2),'m including approach samples',collections.Counter(row[0]for row in walk))
print('Triangles',sum(int(a[6]) for a in rows('Specs')[:7]),sum(int(a[6]) for a in rows('Specs')[7:]))

