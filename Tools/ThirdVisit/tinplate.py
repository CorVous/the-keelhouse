"""B13. Check exported rail contacts, geometry preservation and inlay faces."""
from pathlib import Path
import sys, csv, hashlib
import numpy as np
O=Path("Tools/ThirdVisit/Output")
d=O/sys.argv[1]
base=O/'TinplateTrial'
def mesh(p):
 data=p.read_bytes()
 n,i=np.frombuffer(data,'<i4',2)
 assert len(data)==8+44*n+4*i
 def vec(start,dim=3,kind='<f4'):
  return np.frombuffer(data,kind,n*dim,8+start*n).reshape(n,dim)
 return vec(0),vec(12),vec(24,4,'u1'),vec(28,4),np.frombuffer(data,'<i4',i,8+44*n).reshape(-1,3)
def cast(t,p):
 a=t[:,0]; b=t[:,1]-a;c=t[:,2]-a
 det=b[:,0]*c[:,2]-b[:,2]*c[:,0]
 good=np.abs(det)>1e-8
 a,b,c,det=[x[good] for x in (a,b,c,det)]
 v=p-a
 x=(v[:,0]*c[:,2]-v[:,2]*c[:,0])/det
 y=(b[:,0]*v[:,2]-b[:,2]*v[:,0])/det
 keep=(x>=-1e-6)&(y>=-1e-6)&(x+y<=1.000001)
 return max((a[:,1]+x*b[:,1]+y*c[:,1])[keep])
def common(tris):
 # Separating axis theorem, positive-area intersection on either sign face.
 bad=[]
 for i,t in enumerate(tris):
  for j,r in enumerate(tris[:i]):
   if np.any(t.min(0)>=r.max(0)) or np.any(r.min(0)>=t.max(0)): continue
   sides=np.vstack((np.roll(t,1,0)-t,np.roll(r,1,0)-r))
   axes=sides[:,::-1]*[1,-1]/np.linalg.norm(sides,axis=1)[:,None]
   a=t@axes.T;b=r@axes.T
   if np.min(np.minimum(a.max(0)-b.min(0),b.max(0)-a.min(0)))>1e-6:bad.append((j,i))
 return bad
out=[['Level','TrianglesAdded','LaneMarginM','FootChecks','MaxAbsGapM','FrontInkTriangles','RearInkTriangles','InkConflicts','SHA256']]
for row in csv.reader((d/'Mesh.tsv').open(),delimiter='\t'):
 level=row[0];offset=np.array(row[2:5],dtype='f')
 old=mesh(base/('Original'+level+'.bin'))
 path=d/('Final'+level+'.bin')
 assert path.read_bytes()==(base/path.name).read_bytes()
 new=mesh(path)
 for src,dst in zip(old,new):
  assert src.tobytes()==dst[:len(src)].tobytes()
 n=len(old[0]);nt=len(old[-1])
 v,norm,color,uv,t=new
 assert t[nt:].min()>=n and t.max()<len(v) and (uv[n:]==0).all()
 p=(v+offset).astype(float)
 rail=p[old[-1]]
 local=p[n:]-[442.73,155.56,-1519.948]
 margin=p[n:,0].min()-441.765
 assert margin>.18
 tri=p[t[nt:]]
 assert np.min(np.linalg.norm(np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0]),axis=1))>.0001
 feet=np.unique(p[n:][local[:,1]<-.40],axis=0)
 assert len(feet)==(12 if level=='1' else 8)
 gaps=[pt[1]-cast(rail,pt) for pt in feet]
 printed=t[nt:][color[t[nt:,0],3]==18]
 xyz=p[printed]-[442.73,155.56,-1519.948]
 assert np.min(np.abs(xyz[:,:,2]))>.0418 and np.max(np.abs(xyz[:,:,2]))<.0422
 counts=[];conflicts=0
 for side in (1,-1):
  plane=xyz[xyz[:,0,2]*side>0,:,:2]
  assert len(plane)>=20
  counts.append(len(plane));conflicts+=len(common(plane))
 out.append([level,len(tri),margin,len(feet),max(map(abs,gaps)),*counts,conflicts,hashlib.sha256(path.read_bytes()).hexdigest()])
 print(out[-1][:-1],gaps)
assert len(out)==4 and all(r[4]<.00025 and not r[7] for r in out[1:])
with (d/'Verified.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t').writerows(out)

