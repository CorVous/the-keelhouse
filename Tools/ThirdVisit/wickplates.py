"""Survey projected tie centres on the two installed caisson meshes, then read the GPU masks."""
from pathlib import Path
import sys,csv,shutil
import numpy as np
T=Path(__file__).resolve().parent
W=T/'Output/Wick'
def input_samples():
 plates=np.loadtxt(W/'Plates.tsv')
 samples=[]
 # Alternate course offset and corner stations taken from panel dimensions.
 for row in plates:
  v=row[2:].reshape(3,3)
  n=np.cross(v[1]-v[0],v[2]-v[0])
  z=0 if abs(n[0])>=abs(n[2]) else 2
  h=2-z
  if abs(n[1])>=abs(n[z]): continue
  a=v[:,[h,1]]
  lo=a.min(axis=0);hi=a.max(axis=0)
  inv=np.linalg.inv((a[1:]-a[0]).T)
  for j in range(int(np.floor(lo[1]/10.98)),int(np.floor(hi[1]/10.98))+1):
   for top in [0,1]:
    y=10.98*j+(9.74 if top else 1.24)
    if y<lo[1] or y>hi[1]:continue
    for i in range(int(np.floor(lo[0]/29.28+.375*j)),int(np.floor(hi[0]/29.28+.375*j))+1):
     for x in [1.44,27.84]:
      u=(i-.375*j)*29.28+x
      if u<lo[0] or u>hi[0]: continue
      b=inv@([u,y]-a[0])
      if min(*b,1-b.sum())<0:continue
      p=v[0]+b@(v[1:]-v[0])
      samples.append([*p,z,top,row[0],row[1],-n[1]/n[z],-n[h]/n[z]])
 m=np.array(samples)
 np.save(W/'Centres.npy',m)
 points=np.zeros((1024*1024,4),np.float32)
 assert len(m)*4<=len(points)
 for k,(vertical,across) in enumerate([(-.49,0),(.5,0),(-.49,.71),(-.97,0)]):
  p=points[k:len(m)*4:4]
  p[:,:3]=m[:,:3];p[:,3]=m[:,3]
  p[:,1]+=vertical
  ix=np.arange(len(m));axis=m[:,3].astype(int)
  p[ix,axis]+=vertical*m[:,7]+across*m[:,8]
  p[ix,2-axis]+=across
 points.tofile(W/'UV.bin')
 print(len(m),np.unique(m[:,5],return_counts=True))
def read(stage):
 m=np.load(W/'Centres.npy')
 a=np.fromfile(W/(stage+'Mask.bin'),dtype='f4').reshape(-1,4,4)[:len(m)]
 assert np.isfinite(a).all()
 tail,rain,dye,old=a.transpose(2,0,1)
 print('gpu extremes',a.min((0,1)),a.max((0,1)))
 rows=[['wall','row','projected','exposed','prior_with_run','new_with_run','dry','dry_marked','above','aside','underwater_marked']]
 for side in [0,1]:
  for top in [0,1]:
   active=(m[:,4]==top)&(m[:,5]==side)
   wet=active&(rain[:,0]>.95)
   dry=active&(rain[:,0]<=0)
   count=np.count_nonzero
   rows.append([['port','starboard'][side],['bottom','top'][top],count(active),count(wet),count(wet&(old[:,0]>.05)),count(wet&(dye[:,0]>.05)),count(dry),count(dry&(dye[:,0]>0)),count(active&(tail[:,1]>0)),count(active&(tail[:,2]>0)),count(active&(m[:,1]<-2)&(dye[:,0]>0))])
   print(rows[-1])
 print('mask failures',np.where((rain[:,0]>.95)&(dye[:,0]<=.05))[0][:10])
 with (W/(stage+'Count.tsv')).open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 assert all(r[3]>0 and r[3]==r[5] and not any(r[7:]) for r in rows[1:])
 assert (tail[:,0]>.05).all() and (rain[:,0]>0).any() and (rain[:,0]==0).any()
 if stage=='Saved':
  from PIL import Image
  assert (W/'SavedMask.bin').read_bytes()==(W/'HeldMask.bin').read_bytes()
  e=T/'Evidence/Wick'
  e.mkdir(exist_ok=True)
  for a in ['Walls.tsv','SavedCount.tsv','SavedViews.tsv']:shutil.copyfile(W/a,e/a)
  for view in (W/'SavedViews.tsv').read_text().splitlines():
   key=view.split('\t')[0]
   src='Pilot' if key in ['Panel','Between','Tie','Walk'] else 'Held'
   for state in 'AB':
    path=W/('Saved'+key+state+'.png')
    now=Image.open(path)
    mean=np.abs(np.array(now,dtype=int)-np.array(Image.open(W/(src+key+state+'.png')))).mean()
    print(key,state,round(mean,4))
    if key in ['Panel','Tie','Port','Throat','FromDeck','Sea']:now.save(e/(key+state+'.jpg'),quality=95)
if __name__=='__main__':
 if sys.argv[1]=='input':input_samples()
 else:read(sys.argv[1])
