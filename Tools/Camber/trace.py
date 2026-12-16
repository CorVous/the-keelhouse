import struct,sys,collections
from pathlib import Path
d=Path('Tools/Camber/Output')
def traces(stage):
 result={}
 with (d/(stage+'.bin')).open('rb') as f:
  for line in (d/(stage+'.tsv')).read_text(encoding='utf-8-sig').splitlines():
   id,height,side,peak,worst,n,fail=line.split('\t')
   pts=list(struct.iter_unpack('<6f',f.read(24*int(n))))
   dy=[b[4]-a[4] for a,b in zip(pts,pts[1:])]
   spike=max([abs(b-a)*1000 for a,b in zip(dy,dy[1:])]+[0])
   result[id,height,side]=(spike,fail,max([abs(p[1]-p[4])for p in pts]+[0]),pts)
  assert not f.read(1)
 return result
for stage in sys.argv[1:]:
 r=traces(stage)
 print(stage,len(r),'failures',sum(bool(t[1])for t in r.values()))
 print(collections.Counter(k[0].split('/')[0] for k,t in r.items()if t[1]))
 values=sorted(a[0] for a in r.values())
 print('max median mean 95th',max(values),values[len(values)//2],sum(values)/len(values),values[int(.95*len(values))])
 print('peak change in rise per 4cm in mm')
 print(' '.join(str(i)+'='+str(round(max(t[0]for k,t in r.items() if int(k[0][:2])==i),1))for i in range(54) if i!=32))
