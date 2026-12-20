"""Join the two radial margins of the transfer; turn the buried ends into exposed side caps."""
from pathlib import Path
import numpy as np
import collections
O=Path(__file__).resolve().parent/'Output'
import struct
d=O/'HeelSurvey'
def get(k):
 with (d/(k+'_0.bin')).open('rb') as f:
  n,m=struct.unpack('<ii',f.read(8))
  v=np.fromfile(f,dtype='<f4',count=3*n).reshape(-1,3).astype(float)
  t=np.fromfile(f,dtype='<i4',count=m).reshape(-1,3)
  return v,t
def polar(v):
 x,y,z=(v-[125,0,-3250]).T
 return np.c_[np.rad2deg(np.arctan2(z,x))%360,y,np.hypot(x,z)]

def panel(run,ang,y):
 v,t=get('Heel'+run+'run')
 deck,dt=get('Heeldeck'+str(y))
 def corners(pts,a,r,Y):
  loc=np.array([125+np.cos(np.radians(a))*r,Y,-3250+np.sin(np.radians(a))*r])
  ii=np.flatnonzero(np.linalg.norm(pts-loc,axis=1)<.001)
  assert len(ii)>0
  return ii
 def tip(pts,a,r,h):
  u=np.unique(pts[corners(pts,a,r,h)],axis=0)
  assert u.shape==(1,3),(run,y,u)
  return u[0]
 before={};target={}
 for s,angle in enumerate((ang,ang+5)):
  for j,r in enumerate((27.54,31.12)):
   for k,h in enumerate((y,y-.451)):
    ii=corners(v,angle,r,h)
    assert len(ii)==2,(ang,y,len(ii))
    for i in ii:before[i]=(s,j,k)
    target[s,j,k]=tip(deck,angle,31,y-.48*k) if j else tip(v,angle,27.55,y-.443*k)
 mask=np.isin(t,list(before))
 faces=t[mask.all(1)]
 assert len(faces)==8 and not (mask.any(1)&~mask.all(1)).any()
 model={}
 for j in (0,1):
  part=[q for q in faces if all(before[x][1]==j for x in q)]
  # The two exposed ends were open. Reuse the no-longer-visible quads.
  assert len(part)==2
  ids=list(dict.fromkeys(np.array(part).flatten()))
  assert len(ids)==4 and np.array_equal(np.array(part),np.array(ids)[[0,1,2,0,2,3]].reshape(2,3))
  dest=[target[j,r,k] for r,k in ((0,0),(1,0),(1,1),(0,1))]
  tangent=np.array([-np.sin(np.radians(ang+5*j)),0,np.cos(np.radians(ang+5*j))])*(2*j-1)
  if np.dot(np.cross(dest[1]-dest[0],dest[2]-dest[0]),tangent)<0:dest.reverse()
  for i,point in zip(ids,dest):model[i]=point
 for i,val in before.items():model.setdefault(i,target[val])
 out=[]
 for q in faces:
  pts=[model[k] for k in q]
  norm=np.cross(pts[1]-pts[0],pts[2]-pts[0])
  norm/=np.linalg.norm(norm)
  out.append(norm)
 assert np.allclose(np.asarray(out).reshape(4,2,3)[:,0],np.asarray(out).reshape(4,2,3)[:,1],atol=.0003)
 # Keep flat normals per quad, including the underside's slight fall.
 changes={}
 for q,n in zip(faces,out):
  for i in q:changes[i]=(*v[i],*model[i],*n)
 assert len(changes)==16
 return changes
results=[]
for run,ang,y in [('Upper',390,45),('Oil',85,25),('Upper',265,25),('Oil',210,5)]:
 changed=panel(run,ang,y)
 for i,data in sorted(changed.items()):results.append('\t'.join([run,str(y),str(i),*map(str,data)]))
(d/'Panel.tsv').write_text('\n'.join(results)+'\n')
print('vertices',len(results))

