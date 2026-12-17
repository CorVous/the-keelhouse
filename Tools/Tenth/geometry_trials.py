from pathlib import Path
from statistics import median
from collections import defaultdict
root=Path('Tools/Tenth')
out=root/'Output'
def pairs(stem):
 data=defaultdict(dict)
 for line in (out/(stem+'Time.tsv')).read_text(encoding='utf8').splitlines():
  cam,mode,j,n,sub,ms=line.split()
  if int(j)>=0:
   assert int(n)==10 and mode in ['Authored','Variant']
   assert mode not in data[cam,int(j)]
   data[cam,int(j)][mode]=float(ms)
 cams=sorted({k for k,j in data})
 assert len(cams)==23 and len(data)==115 and all(len(r)==2 for r in data.values())
 diff=lambda r:r['Variant']-r['Authored']
 pixels=[r.split()for r in(out/(stem+'Pixels.tsv')).read_text().splitlines()]
 assert len(pixels)==111 and all(int(r[-1])==0 for r in pixels)
 print(stem,round(median(map(diff,data.values())),4),sum(diff(r)<0 for r in data.values()),sum(int(r[3])for r in pixels))
 for k in cams:
  a=[data[k,i]for i in range(5)]
  yield '\t'.join([stem,k,*[f'{median(r[m]for r in a):.4f}'for m in ('Authored','Variant')],f'{median(map(diff,a)):.4f}',str(sum(diff(r)<0 for r in a))])
lines=['Trial\tView\tAuthoredMs\tVariantMs\tMedianDeltaMs\tFasterBlocksOfFive']
for trial in ('Solid','Union','Tight','Span'):
 lines.extend(pairs(trial))
(root/'GeometryTrials.tsv').write_text('\n'.join(lines)+'\n',newline='\n')
