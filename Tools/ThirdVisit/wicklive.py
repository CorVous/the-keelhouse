"""Inspect the post and lamp faces that survived production batching and culling."""
from pathlib import Path
import numpy as np,csv,shutil,sys
from PIL import Image
from wickcheck import T,W,read
def audit(source):
 p=T/'Output'/source
 geometry={}
 for key,tag,j,r,g,b,a,*points in read(p/'Parts.tsv'):
  geometry.setdefault((key,tag),[]).append([float(s) for s in points]+[int(a)])
 records=[]
 for key,tag,side,chain,*_ in read(W/'Saved/Contacts.tsv'):
  row=next(x for x in read(W/'Sockets.tsv') if x[:3]==[tag,side,chain])
  x=float(row[3]);z=int(side)*2.095
  rows=np.asarray(geometry[key,tag])
  faces=rows[:,:9].reshape(-1,3,3)
  cell=(np.abs(faces[:,:,0]-x).max(1)<.101)&(np.abs(faces[:,:,2]-z).max(1)<.101)
  f=faces[cell]
  col=rows[cell,-1]
  post=key in ('644','645','646','657','658','-37')
  if post:
   sides=f[np.ptp(f[:,:,1],axis=1)>1]
   assert len(sides)>=6 and f[:,:,1].min()<-.12 and f[:,:,1].max()>1.074
   top=f[f[:,:,1]>1.07]
  else:
   assert len(f)==16 and len(f[col==6])==8 and abs(f[:,:,1].min()-1.06)<.0002
   top=f[col==6].reshape(-1,3)
  pts=np.unique(top[:,[0,2]],axis=0)
  error=float(np.linalg.norm(pts.mean(0)-[x,z]))
  assert len(pts)==3 and error<.00035,(key,tag,side,chain,pts,error)
  records.append([key,tag,side,chain,len(f),round(error*1000,5)])
 print(len(records),'max deviation mm',max(r[-1] for r in records))
 shots=[]
 for i in range(3):
  for name in ['Close','Far']:
   a=np.asarray(Image.open(p/(name+str(i)+'.jpg')),dtype=int)
   h,w=a.shape[:2]
   r,g,b=a[h//2-48:h//2+20,w//2-20:w//2+20].transpose(2,0,1)
   cyan=(g-r>33)&(b-r>33)&(g>145)
   shots.append((name+str(i),int(cyan.sum())))
 print(shots)
 assert min(r[1] for r in shots)>40
 e=T/'Evidence'/'WickPost'
 with (e/'Production.tsv').open('w',newline='') as out:
  writer=csv.writer(out,delimiter='\t',lineterminator='\n')
  writer.writerow(['mesh','walk','side','station','sampled_faces','offset_mm'])
  writer.writerows(records)
 for name in ('Views.tsv','Owners.tsv'):shutil.copyfile(p/name,e/name)
 for name in ['Close0','Far0','Far1','Far2','View00','View03','View05']:
  im=Image.open(p/(name+'.jpg'))
  im.resize((960,540),Image.Resampling.LANCZOS).save(e/(name+'.jpg'),quality=93)
if __name__=='__main__':audit(sys.argv[1])
