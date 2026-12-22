"""Repair the world signage on the three later track and walkway revisions."""
import sys
from lettering import *
targets={'Pennant':2876694487994925532,'Pinion':-3334940327719514815,'Companion':6138608613013959325}
for name,k in targets.items():
 path=Path('Assets/Nightjar/Keelhouse/Evenfall')/(name+'.asset')
 b=next(d for key,d in inv.bodies(path) if key==k)
 labels=[]
 for run in runs(scan(b)):
  if len(run)<4:continue
  a=read(run)
  if not a:continue
  if a[0]=='MENDERS L':
   # SlingsWays.cs spells MENDERS LOFT. The scanner misses the first
   # strokes of O on this large coordinate mesh. Verify the trailing span.
   _,p,R,U,h,i,j=a
   assert name=='Pennant' and i==2928 and j==3144
   end=j+6*sum(len(dict(alphabet)[c])//2 for c in 'OFT')
   assert end==3210 and any(t[0]==end for t in scan(b))
   a=('MENDERS LOFT',(p[0],p[1],-1510.),R,U,.427,i,end)
  labels.append(a)
 if not labels:
  print(name,'already converted');continue
 assert len(labels)==(4 if name=='Pennant' else 20)
 out=rebuild(b,labels)
 assert not any(read(run) for run in runs(scan(out)) if len(run)>3)
 print(name,len(labels),sorted(set((a[0],translate(a[0],a[4]))for a in labels)))
 if '--apply' in sys.argv:
  blob=path.read_bytes()
  assert blob.count(b)==1
  path.write_bytes(blob.replace(b,out))
