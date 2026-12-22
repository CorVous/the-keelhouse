"""Normalize eye positions, preserving the individual references behind each decision."""
from pathlib import Path
import csv,sys
base=Path('Tools/Visit')
def lines(path):
 return list(csv.reader(open(path,encoding='utf-8-sig'),delimiter='\t'))
rows=[]
for sub in ['Visit','HarbourVisit','InlayVisit','BelowWorks','PierVisit','UpperVisit','FleeceVisit','SiltReturn','KeeperVisit','FoundVisit','Mending','EndsLife','HeightLife','ShoreLife','LinesLife']:
 for name in ['Views.tsv','Sites.tsv']:
  src=Path('Tools')/sub/name
  if sub=='Mending' and name=='Views.tsv':src=base/'Mending.tsv'
  if not src.exists():continue
  for i,r in enumerate(lines(src)):
   if len(r)<7:continue
   try:float(r[2])
   except ValueError:continue
   site=r[0] if name=='Views.tsv' else r[0]+' - '+r[1]
   v=r[1:7] if name=='Views.tsv' else r[2:8]
   angle=r[7] if name=='Views.tsv' and len(r)>7 else '51'
   if sub=='HeightLife' and i==100:v=['244.1218','535.300','-198.4968',*v[3:]];angle='54'
   note=r[-1] if len(r)>8 else ''
   rows.append([sub+str(i).zfill(3),sub,site,*v,angle,note])
with open(base/'Sites.tsv','w',encoding='utf8',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('id group site eyeX eyeY eyeZ targetX targetY targetZ fov detail'.split())
 w.writerows(rows)
with open(base/'Output/camera.tsv','w',encoding='utf8',newline='') as f:
 for r in rows:print(r[0],*r[3:10],sep='\t',file=f)
print(len(rows))



