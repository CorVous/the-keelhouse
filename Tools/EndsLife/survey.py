from pathlib import Path
import numpy as np,struct,json
folder=Path(__file__).resolve().parent.parent/'SurfaceReview'/'Output'/'current'
rows={r['path']:r for r in map(json.loads,open(folder/'renderers.jsonl')) if not any(l[1] for l in r['lod'])}
idx={i:r for r in map(json.loads,open(folder/'source.jsonl')) for i in r['ids']}
def mesh(name):
 r=rows[name]
 with open(folder/'source.bin','rb') as f:
  f.seek(idx[r['id']]['offset'])
  k,n,m=struct.unpack('<iii',f.read(12))
  v=np.fromfile(f,'<f4',n*3).reshape(n,3)
  t=np.fromfile(f,'<u4',m).reshape(-1,3)
  mat=np.array(r['matrix']).reshape(3,4)
  return v@mat[:,:3].T+mat[:,3],t
def heights(tri,x,z):
 a,b,c=tri.transpose(1,0,2)
 u=b-a;v=c-a;w=[x,0,z]-a
 d=u[:,0]*v[:,2]-v[:,0]*u[:,2]
 d[np.abs(d)<1e-8]=np.nan
 i=(w[:,0]*v[:,2]-v[:,0]*w[:,2])/d
 j=(u[:,0]*w[:,2]-w[:,0]*u[:,2])/d
 return np.sort((a[:,1]+i*u[:,1]+j*v[:,1])[(i>=0)&(j>=0)&(i+j<=1)])
def tri(name):
 v,t=mesh(name)
 return v[t]

