"""Fit Tail Walk into its northern landing. Retain the indexed copper threshold at the lookout.
Input HeelFresh on 040d483a. Keep previous PliesData station profiles for route regression."""
from pathlib import Path
import numpy as np
O=Path("Tools/ThirdVisit/Output")
D=O/"HeelData"
D.mkdir(exist_ok=True)
def get(i):
 with open(O/'HeelFresh'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

A,B=np.split(np.loadtxt(O/'PliesData/2.tsv'),2)



F=np.stack((A[:,2:5],B[:,2:5]),axis=1).astype('f4').astype(float)
def edge(p):
 dist=np.full(len(p),np.inf);ix=np.zeros(len(p),int)
 for k,e in enumerate(F.reshape(-1,3)):
  d=np.linalg.norm((p-e)[:,[0,2]],axis=1)
  mask=(d<dist)&(p[:,1]>=e[1]-1.48)&(p[:,1]<e[1]+1.64)
  dist[mask]=d[mask];ix[mask]=k
 return dist,ix

def save(i,p,n,q,c,t):
 v,inv=np.unique(t,return_inverse=True)
 x=np.hstack((p[v],n[v],q[v],c[v].copy().view('<f4'))).astype('<f4')
 assert np.isfinite(x[:,:10]).all()
 with (D/f'{i}.bin').open('wb') as f:
  f.write(np.array([len(v),t.size],'<i4').tobytes());f.write(x.tobytes());f.write(inv.astype('<i4').tobytes())
 print(i,len(v),len(t))

G=F.copy()
r=np.stack([A[:,10:13],B[:,10:13]],axis=1)
G[:-1]+=r[:-1]*.195
G[0]=[[438.235,154,-1520],[441.765,154,-1520]]
G=G.astype("f4").astype(float)
offset=G-F
for side,arr in enumerate((A,B)):
 arr[:,2:5]=G[:,side];arr[:,5:8]=G[:,side]-[0,.48,0]
 arr[:,9]=np.r_[0,np.linalg.norm(np.diff(G[:,side],axis=0),axis=1).cumsum()]
np.savetxt(D/'2.tsv',np.vstack((A,B)),fmt="%.10g",delimiter="\t")
grids=[]
for i in [1,5,6,7,12,13]:
 p,n,q,c,t=get(i);start=p.copy()
 d,ix=edge(p)
 near=d<.39
 if i==1:near[32640:]=False
 p[near]+=offset.reshape(-1,3)[ix[near]]
 # One extra upright interrupts the longest outside span halfway between sections.
 if i in (1,5,6,7):
  mid=(F[4,0]+F[5,0])*.5
  post=(np.linalg.norm((start-mid)[:,[0,2]],axis=1)<.08)&(start[:,1]>mid[1]-.17)
  if i==1:post[32640:]=False
  assert post.any() and not (post[t].any(1)&~post[t].all(1)).any()
  p[post]+=(offset[4,0]+offset[5,0])*.5
 # Surveyed collision decks include 49 bilinear subdivisions, the other 27 use two triangles.
 if i==1:
  top=np.where((t>=32640).all(1))[0]
  pieces=np.split(top,np.where(np.diff(top)>1)[0]+1)
  assert len(pieces)==49
  for g in pieces:
   ids=np.unique(t[g])
   l=round(np.sqrt(len(ids)))
   u=np.linspace(0,1,l)
   j=np.linalg.norm(F[:,0]-start[ids[0]],axis=1).argmin()
   def build(a):
    rows=(1-u[:,None,None])*a[j]+u[:,None,None]*a[j+1]
    return (rows[:,0:1]*(1-u[None,:,None])+rows[:,1:2]*u[None,:,None]).reshape(-1,3)
   assert np.max(abs(build(F)-start[ids]))<.0004
   p[ids]=build(G)
   grids.append((j,l,p[ids].copy(),t[g]-ids[0]))
 else:
  top=np.where(near&(q[:,3]==42))[0]
  assert len(top)==304
  w=np.linalg.norm(G[:,0]-G[:,1],axis=1)[ix[top]//2]
  q[top,0]=np.where(q[top,0]>.2,w,0);q[top,2]=w
  side=np.where(near&(q[:,3]==-61))[0]
  if i==5:
   assert len(side)>0
   q[side,0]=np.stack((A[:,9],B[:,9]),1).reshape(-1)[ix[side]]
 # Eliminate the old cap within the solid landing wall. The stepped fitting at the far end stays.
 cap=np.linalg.norm(start-[440,153.76,-1519.96],axis=1)<.002
 drop=cap[t].any(1)
 assert drop.sum()==4,(i,drop.sum())
 if i in (1,5,6,7):
  # North end belongs to the landing on the east side. Only one post per corner.
  if i!=7:
   skip={1:(38,78),5:(4,44),6:(8,24)}[i]
   ids=t[slice(*skip)]
   assert (ix[ids]==1).all() and (d[ids]<.08).all()
   drop[slice(*skip)]=True
  j0=near&(ix<2)&(start[:,1]>153.8)
  p[j0,2]+=np.where(ix[j0]==1,.052,.022)
  tip=near&(ix>=152)&(start[:,1]>141.3)
  p[tip,0]+=.153*np.sign(p[tip,0]-456)
 keep=t[~drop]
 def cross(v):
  a,b,d=v[keep].transpose(1,0,2)
  return np.cross(b-a,d-a)
 orig=cross(start);new=cross(p)
 flip=(orig*new).sum(1)<=0
 print(i,'flipped',flip.sum(),np.where(flip)[0][:8])
 if flip.any():
  for k in np.where(flip)[0][:2]:print('old',start[keep[k]],'new',p[keep[k]])
 # Rotate only normals that were originally aligned with a flat triangle.
 if i!=1:
  a=orig/np.maximum(np.linalg.norm(orig,axis=1,keepdims=True),1e-10)
  b=new/np.maximum(np.linalg.norm(new,axis=1,keepdims=True),1e-10)
  for k in np.where(((a*b).sum(1)<.999999)&~flip)[0]:
   v=keep[k]
   n[v[(n[v]*a[k]).sum(1)>.99995]]=b[k]
 assert not flip.any()
 if i==5:
  # Match the real bilinear grade in the close model, retain the authored UV phase across cuts.
  omit=np.zeros(len(keep),bool)
  added=[]
  extraPos=[];extraNormals=[];extraUV=[]
  size=len(p)
  for j,l,surface,indices in grids:
   match=(q[keep,3]==42).all(1)&(ix[keep].min(1)//2==j)
   assert match.sum()==2
   omit|=match
   u=np.linspace(0,1,l)
   width=np.linalg.norm(surface.reshape(l,l,3)[:,0]-surface.reshape(l,l,3)[:,-1],axis=1)
   phase=A[j,8]+u*(A[j+1,8]-A[j,8])
   normals=np.zeros_like(surface)
   x,y,z=surface[indices].transpose(1,0,2)
   fn=np.cross(y-x,z-x)
   assert (fn[:,1]>0).all()
   for tri in indices.T:np.add.at(normals,tri,fn)
   normals/=np.linalg.norm(normals,axis=1,keepdims=True)
   extraNormals.extend(normals);extraPos.extend(surface)
   extraUV.extend([(width[r]*u[s],phase[r],width[r],42) for r in range(l) for s in range(l)])
   added.extend(indices+size)
   size+=l*l
  p=np.vstack([p,extraPos])
  n=np.vstack([n,extraNormals]);q=np.vstack([q,extraUV])
  c=np.vstack([c,np.tile(np.array([191,141,97,255],dtype='u1'),(len(extraPos),1))])
  keep=np.vstack([keep[~omit],added])
 save(i,p,n,q,c,keep)
# Cast shoes on the lookout deck. Move the collars outboard leaving the inlaid plate untouched.
def fitting(i):
 with open(O/'SocketSite'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t


for i,lo in [(2,999),(3,572)]:
 p,n,q,c,t=fitting(i)
 ids=np.unique(t[lo:])
 assert not np.isin(t[:lo],ids).any()
 assert len(t)-lo==464 and (np.abs(p[ids,0]-456)>1.44).all()
 p[ids,0]+=.145*np.sign(p[ids,0]-456)
 save(14+i,p,n,q,c,t)

