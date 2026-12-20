"""Widen the Bobbin throat. Original survey on 963f79fa. Keep the spiral centre line, plank heights and landings."""
from pathlib import Path
import numpy as np
O=Path("Tools/ThirdVisit/Output")
D=O/"PortData"
D.mkdir(exist_ok=True)
def get(i):
 with open(O/'PortSite'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

A,B=np.split(np.loadtxt(O/'PliesData/6.tsv'),2)


def save(i,p,n,q,c,t):
 v,inv=np.unique(t,return_inverse=True)
 x=np.hstack((p[v],n[v],q[v],c[v].copy().view('<f4'))).astype('<f4')
 assert np.isfinite(x[:,:10]).all()
 with (D/f'{i}.bin').open('wb') as f:
  f.write(np.array([len(v),t.size],'<i4').tobytes());f.write(x.tobytes());f.write(inv.astype('<i4').tobytes())
 print(i,len(v),len(t))
w=.40
for i in range(7):
 p,n,q,c,t=get(i)
 original=p.copy()
 if i in (0,2,3,6):
  # Each platform has a second, smaller post inside the large end casting on one side.
  # The bending walk remains the owner of the post and both rails terminate in it.
  skip={0:[(744,784),(1712,1752)],2:[(744,784),(1712,1752)],3:[(360,376),(840,856)]}
  keep=np.ones(len(t),bool)
  for lo,hi in skip.get(i,[]):
   assert np.ptp(p[t[lo:hi],0])<.14 and np.ptp(p[t[lo:hi],2])<.15
   keep[lo:hi]=False
  for side,sign in [(A,1),(B,-1)]:
   for x in side[[0,-1]]:
    close=np.linalg.norm((p-x[2:5])[:,[0,2]],axis=1)<.19
    if i==6:close &= np.isin(np.arange(len(p)),np.unique(t[:880]))
    assert set(c[close,0])<={191,53,241}
    p[close,0]+=sign*w
  t=t[keep]
 if i in (1,4,5,6):
  v=np.unique(t[880:]) if i==6 else np.arange(len(p))
  dist=np.linalg.norm((original[v,None]-np.vstack((A[:,2:5],B[:,2:5]))[None])[:,:,[0,2]],axis=2)
  assert np.max(dist.min(1))<.27
  side=dist.argmin(1)//len(A)
  p[v,0]+=w*(1-2*side)
  top=v[q[v,3]==42]
  assert len(top)==(0 if i==1 else 48)
  q[top,2]+=2*w
  q[top[q[top,0]>1],0]+=2*w
  if len(top):
   assert np.max(np.minimum(abs(q[top,0]),abs(q[top,0]-q[top,2])))<1e-4
  tr=t[880:] if i==6 else t
  f=p[tr]
  deck=np.cross(f[:,1]-f[:,0],f[:,2]-f[:,0])
  assert np.all(deck[(c[tr[:,0],0]==191)&(c[tr[:,0],1]==141)&(n[tr[:,0],1]>.8),1]>0)
 # No new face inversions in any material.
 def cross(v):
  a,b,d=v[t].transpose(1,0,2)
  return np.cross(b-a,d-a)
 old=cross(original);new=cross(p)
 assert np.all((old*new).sum(1)>=0)
 save(i,p,n,q,c,t)
for side,s in [(A,1),(B,-1)]:
 side[:,[2,5]]+=s*w
np.savetxt(D/'6.tsv',np.vstack((A,B)),fmt="%.10g",delimiter="\t")
