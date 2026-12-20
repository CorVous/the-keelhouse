"""Validate both timber levels, occupancy, walks, and the bearing of each steel collar."""
from pathlib import Path
import csv,sys,shutil
import numpy as np
from PIL import Image
from perches import D,O,read
from perchfaces import check
def table(f):return list(csv.reader(Path(f).open(),delimiter='\t'))
def write(f,lines):
 with Path(f).open('w',newline='') as fp:csv.writer(fp,delimiter='\t',lineterminator='\n').writerows(lines)
def seat(row):
 # Independent of PhysX winding. Check four horizontal rays against actual leg faces.
 v,_,_,colors,tri=read(row[0].rsplit(' ',1)[0]+' legs near')
 anchor=np.array(row[13:16],float)
 # The return diagonal behind the post crosses the same ray twice.
 # Restrict to tall teal pile faces. No proximity filtering by expected radius.
 tri=tri[(colors[tri[:,0],0]==74)&(np.ptp(v[tri,1],axis=1)>5)]
 pos=v.astype(float)[tri]-anchor
 A=pos[:,0];E=pos[:,1]-A;F=pos[:,2]-A
 hits=[]
 for d in [np.array(row[j:j+3],float)*s for j in (4,7) for s in (-1,1)]:
  H=np.cross(d,F);Q=np.cross(-A,E)
  dot=lambda a,b:np.sum(a*b,axis=1)
  det=dot(H,E)
  with np.errstate(invalid='ignore',divide='ignore'):
   u=dot(-A,H)/det;w=dot(Q,d)/det;t=dot(Q,F)/det
   dist=t[(abs(det)>1e-8)&(u>=-1e-6)&(w>=-1e-6)&(u+w<=1.000001)&(t>.001)]
  assert len(dist)>0
  hits.append(round(float(min(dist)),5))
 R=float(row[16])
 assert max(hits)<R+.012 and min(hits)>R-.065,(row[0],hits,R)
 return [row[0],round(R,5),*hits]
def audit(saved):
 P=O/('PerchSaved' if saved else 'PerchTrial')
 sites=table(D/'Cases.tsv')
 meshes=table(P/'Mesh.tsv')
 checks=table(P/'Checks.tsv')
 plan=table(D/'Plan.tsv')
 assert len(meshes)==len(plan)==18 and len(checks)==len(sites)==9
 result=[['bay','collar_reference_m','minusX','plusX','minusZ','plusZ']]
 for row in sites:result.append(seat(row))
 write(P/'Bearing.tsv',result)
 contacts=[['profile','overlapping_pairs']]
 for row,mesh in zip(plan,meshes):
  assert row[0]==mesh[0] and row[5]==mesh[5]
  pairs=check(row)
  assert not pairs,pairs[:3]
  contacts.append([row[0],len(pairs)])
 write(P/'Planes.tsv',contacts)
 for row in checks:
  n,miss,block,drift,lip,flat,slope,knees,seatCount,rail=map(float,row[1:])
  assert n>3200 and miss==block==0 and drift<.008 and lip<.006 and flat<.00001 and slope<19 and knees>=3 and seatCount==15 and rail==14,row
 walks=table(P/'Walk.tsv')
 assert len(walks)==len(set(tuple(x[:5]) for x in walks))==540
 stats=np.array([x[5:] for x in walks],float)
 assert stats[:,1].sum()==0 and stats[:,2].max()<.018 and stats[:,3].max()<.002
 print('rays / moves / max rise',sum(int(x[1]) for x in checks),stats[:,0].sum(),stats[:,2].max())
 print('triangle increase',sum(int(x[3])-int(x[1]) for x in plan))
 views=[['bay','mean_delta','over32']]
 for key,*_ in checks:
  def img(label):return np.array(Image.open(P/(key+label+'.jpg')),np.int16)
  diff=np.abs(img('Entry')-img('Middle'))
  views.append([key,round(float(diff.mean()),4),int((diff.max(2)>32).sum())])
  assert diff.mean()<3,views[-1]
 write(P/'Views.tsv',views)
 if not saved:
  (P/'Passed.txt').write_text('9 signed bearings / 18 buffers / 540 walks')
  return
 e=O.parent/'Evidence'/'Perches'
 e.mkdir(exist_ok=True)
 for name in ('Mesh','Checks','Walk','Planes','Bearing','Views'):
  f=P/(name+'.tsv')
  if name!='Views':assert f.read_bytes()==(O/'PerchTrial'/f.name).read_bytes(),name
  shutil.copyfile(f,e/f.name)
 # Preserve the historical pilot and first family failures from before the repair.
 for name in ('Cases','Plan'):shutil.copyfile(D/(name+'.tsv'),e/(name+'.tsv'))
 for pic in ('Southbend2Brace','Southbend2Seat','Stationdescent2Entry','Stationdescent2Middle','Southbend3Out','Northbend5Approach'):
  shutil.copyfile(P/(pic+'.jpg'),e/(pic+'.jpg'))
if __name__=='__main__':
 assert sys.argv[1] in ('trial','saved')
 audit(sys.argv[1]=='saved')
