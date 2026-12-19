"""Revisit revised meshes and look over the far side of five obstructed samples."""
from pathlib import Path
out=Path(__file__).parent/'Output'
with open(out/'recheck.tsv','w') as f:
 for line in (out/'camera.tsv').read_text().splitlines():
  name,*fields=line.split('\t')
  if name.startswith(('Visit','Mending')): print(line,file=f)
  if name in ('Visit239','KeeperVisit016','KeeperVisit020','KeeperVisit024','UpperVisit042'):
   t=list(map(float,fields[3:6]))
   for tag,offset in [('A',(.72,.52,.53)),('B',(-.76,.54,-.36))]:
    print('Detail'+tag+name,*[round(v+d,4) for v,d in zip(t,offset)],*t,58,sep='\t',file=f)

