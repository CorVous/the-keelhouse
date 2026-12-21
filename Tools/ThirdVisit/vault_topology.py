"""Read temporary hull topology. Count closed, coherently wound, positive-volume components."""
from pathlib import Path
import numpy as np,csv,collections
d=Path(__file__).resolve().parent/'Output/VaultFaces'
def forms():
 with (d/'Forms.bin').open('rb') as f:
  for r in csv.DictReader((d/'Forms.tsv').open(encoding='utf-8-sig'),delimiter='\t'):
   p=np.fromfile(f,'<f4',int(r['verts'])*3).reshape(-1,3)
   t=np.fromfile(f,'<i4',int(r['faces'])*3).reshape(-1,3)
   yield r,p,t
  assert not f.read(1)
def audit(p,t):
 ids=np.unique(p,axis=0,return_inverse=True)[1].reshape(-1)[t]
 n=len(t)
 a=ids.ravel().astype(np.int64)
 b=ids[:,[1,2,0]].ravel()
 edge=np.minimum(a,b)*len(p)+np.maximum(a,b)
 order=edge.argsort()
 _,start,count=np.unique(edge[order],return_index=True,return_counts=True)
 i=order[start[count==2]]
 j=order[start[count==2]+1]
 valid=(a[i]==b[j])&(a[i]!=b[i])
 i=i[valid];j=j[valid]
 errors=np.ones(n*3,bool);errors[i]=False;errors[j]=False
 u,v=i//3,j//3
 label=np.arange(n)
 for k in range(100):
  k0=label.copy()
  np.minimum.at(label,u,k0[v]);np.minimum.at(label,v,k0[u])
  label=label[label]
  if np.array_equal(label,k0):break
 else:raise ValueError('connectivity')
 bad=np.zeros(n,bool)
 bad[label[errors.reshape(-1,3).any(1)]]=True
 x,y,z=p[t].astype(float).transpose(1,0,2)
 normals=np.cross(y-x,z-x)
 areas=np.linalg.norm(normals,axis=1)/2
 bad[label[areas<1e-9]]=True
 volumes=np.bincount(label,weights=((x-x[label])*normals).sum(1),minlength=n)/6
 side=np.sign(volumes[label])
 side[bad[label]]=0
 return side,label,areas
if __name__=='__main__':
 with (d/'Closed.tsv').open('w',newline='') as f:
  out=csv.writer(f,delimiter='\t',lineterminator='\n')
  out.writerow('index mesh section source cull faces forward reverse unknown area fArea rArea uArea groups'.split())
  for r,p,t in forms():
   if not len(t):continue
   s,l,a=audit(p,t)
   out.writerow([r['index'],r['mesh'],r['section'],r['pieces'],r['cull'],len(t),*[int(sum((s==k).astype(int))) for k in (1,-1,0)],round(sum(a),1),*[round(a[s==k].sum(),1) for k in (1,-1,0)],len(np.unique(l))])
