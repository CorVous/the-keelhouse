import struct,sys,math,statistics
from pathlib import Path
D=Path(__file__).parent/'Output'
def runs(tag):
 with (D/(tag+'.bin')).open('rb') as f:
  for line in (D/(tag+'.tsv')).read_text(encoding='utf-8-sig').splitlines():
   name,height,direction,peak,worst,n,fail=line.split('\t')
   pts=list(struct.iter_unpack('<6f',f.read(24*int(n))))
   yield name,height,direction,pts,fail
  assert f.read()==b''
def assess(pts):
 v=[(q[4]-p[4], (q[4]-p[4])-(q[1]-p[1])) for p,q in zip(pts,pts[1:])]
 return [(abs(d-b),abs(d),abs(c),i+1)for i,((a,b),(c,d))in enumerate(zip(v,v[1:]))]
if __name__=='__main__':
 runs0=list(runs(sys.argv[1]))
 top=[]
 for name,h,s,pts,fail in runs0:
  scores=assess(pts)
  jump,dev,step,i=max(scores)
  top.append((jump,name,s,h,dev,step,i,pts[i],sum(t[0]>.006 for t in scores)))
 print(len(runs0),sum(len(p)for _,_,_,p,_ in runs0),sum(t[-1]for t in top))
 for jump,name,s,h,dev,step,i,p,bumps in sorted(top,reverse=True)[:int(sys.argv[2])]:
  print(round(jump*1000,1),name,s,h,i,*(round(v,2) for v in p[:3]),bumps)
