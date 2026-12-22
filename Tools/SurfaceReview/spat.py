"""Fit the Menders Loft descent through both surfaces of the Spat inlet.
Run on the unmodified Bloom export, once before reducing the distant mesh."""
import sys
import numpy as np
from pathlib import Path
from frame_mesh import field,replace,scene
def read(i):
 global raw,packed
 raw=Path(scene[i]['asset']).read_bytes()
 packed=np.frombuffer(bytes.fromhex(field(raw,b'_typelessdata').decode()),'<f4').reshape(-1,9)
 ix=np.frombuffer(bytes.fromhex(field(raw,b'm_IndexBuffer').decode()),'<u2').reshape(-1,3)
 assert len(packed) in (14400,2560) and ix.max()<len(packed)
 return packed[:,:3],ix
def setup(i):
 v,ix=read(i)
 o=np.array([688.,106.5,-837.35]);f=np.array([1.,-.356,-.608]); f/=np.linalg.norm(f);h=np.cross(f,[0,1,0]);h/=np.linalg.norm(h);up=np.cross(h,f);mat=np.array([h/4.,up/3.65,f]).T
 return (v-o)@mat,ix,mat,o

def fit(i,n):
 v,t,mat,o=setup(i)
 a=packed.astype(float)
 a[:,:3]=v
 a=np.c_[a[:,:6],packed.view('u1').reshape(-1,36)[:,24:28],a[:,7:]]
 slices=np.arange(n)*2*np.pi/n
 planes=np.c_[np.cos(slices),np.sin(slices)]
 points=v[t]
 sel=((points[:,:,:2].min(1)<1.1)&(points[:,:,:2].max(1)>-1.1)).all(1)
 new=[];faces=[];lip=[{},{}]
 def poly(rows,inner=False):
  start=len(new)+len(v)
  new.extend(rows)
  for j in range(2,len(rows)):
   q=np.array([0,j-1,j])
   tri=np.array(rows)[q]
   cr=np.cross(tri[1,:3]-tri[0,:3],tri[2,:3]-tri[0,:3])
   if np.linalg.norm(cr)<1e-7:continue
   if inner and cr[:2]@tri[0,:2]<0:q=q[::-1] # local axes are left-handed
   faces.append(q+start)
 for tri in t[sel]:
  src=a[tri]
  if ((src[:,:2]@planes.T>1).all(0)).any():
   faces.append(tri)
   continue
  for plane in planes:
   ds=src[:,:2]@plane-1
   if ds.max()<=0:continue
   if ds.min()>=0:poly(src);src=[];break
   keep=[];discard=[]
   for k in range(len(src)):
    if (ds[k]>0)!=(ds[k-1]>0):
     pt=src[k-1]+(src[k]-src[k-1])*(ds[k-1]/(ds[k-1]-ds[k]))
     keep.append(pt);discard.append(pt)
    (keep if ds[k]>0 else discard).append(src[k])
   poly(keep)
   src=np.array(discard)
  for pt in src:
   if max(pt[:2]@planes.T)<1-1e-7:continue
   angle=round(np.arctan2(pt[1],pt[0]),8)
   lip[int(pt[2]>0)][angle]=pt
 inv=np.linalg.inv(mat)
 for side in range(2):
  ring=[lip[side][k] for k in sorted(lip[side])]
  assert len(ring)>=n
  def rim(p,b):
   x,y,z=p[:3]
   # Roll the edge toward the throat, leaving the depression open below the planks.
   q=p.copy();r,frac,shade=b
   q[:3]=[x*r,y*r,z*frac]
   norm=np.array([-x,-y,0.])@mat.T
   q[3:6]=norm/np.linalg.norm(norm)
   q[6:9]=np.clip(p[6:9]*shade,0,255)
   q[10:12]=[np.arctan2(y,x)*.65,frac]
   return q
  layers=[(1,1,1),(.972,1.016,1.15),(.925,.975,1.08),(.89,.82,.98),(.89,.76,1.15),(.874,.73,.97),(.863,.27,.88),(.85,0,.83)]
  for idx,p in enumerate(ring):
   q=ring[idx-1]
   assert np.linalg.norm(p[:2]-q[:2])<7/n
   for c,b in zip(layers,layers[1:]):
    poly([rim(p,c),rim(q,c),rim(q,b),rim(p,b)],True)
  lip[side]=ring
 # Remove T junctions between the two halves at the middle by using common
 # polygon corners on both sides. Intermediate points lie on those same flats.
 a=np.vstack([a,new]);a[:,:3]=a[:,:3]@inv+o
 a[:,3:6]/=np.maximum(1e-10,np.linalg.norm(a[:,3:6],axis=1))[:,None]
 q=np.ascontiguousarray(np.c_[a[:,:6],a[:,6],a[:,10:]],'<f4')
 q.view('u1').reshape(-1,36)[:,24:28]=a[:,6:10].round()
 q[:len(v)]=packed
 ix=np.vstack([t[~sel],faces]);used,order=np.unique(ix,return_inverse=True)
 q=q[used];ix=order.astype('<u2').reshape(-1,3)
 assert len(q)<65535
 print(i,len(q),len(ix),list(map(len,lip)),q[:,0:3].min(0),q[:,0:3].max(0))
 b=raw
 for key,val in [(b'm_VertexCount',len(q)),(b'vertexCount',len(q)),(b'indexCount',ix.size),(b'm_DataSize',q.nbytes)]:
  b=replace(b,key,str(val).encode())
 b=replace(b,b'_typelessdata',q.tobytes().hex().encode())
 return replace(b,b'm_IndexBuffer',ix.tobytes().hex().encode())
if __name__=='__main__':
 jobs={Path(scene[i]['asset']):fit(i,n) for i,n in [(1943476317,36),(2130517259,20)]}
 if '--apply' in sys.argv:
  for path,content in jobs.items():path.write_bytes(content)
