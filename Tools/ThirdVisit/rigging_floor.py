"""Replay lanes through all eight Slings walks. Measure the nearest triangle in height at each XZ sample."""
from pathlib import Path
import numpy as np,sys
O=Path(__file__).resolve().parent/'Output'
def triangles(name):
 raw=(O/'Rigging'/(name+'.bin')).read_bytes()
 n=int.from_bytes(raw[:4],'little')
 v=np.frombuffer(raw,np.float32,n*3,offset=4).reshape(-1,3)
 tri=np.frombuffer(raw,np.int32,offset=4+n*12).reshape(-1,3)
 return v[tri].astype(float)
def test(mesh,samples):
 t=triangles(mesh)
 a,b,c=t[:,0],t[:,1]-t[:,0],t[:,2]-t[:,0]
 det=b[:,0]*c[:,2]-c[:,0]*b[:,2]
 keep=abs(det)>1.e-9
 a,b,c,det=a[keep],b[keep],c[keep],det[keep]
 inv=np.column_stack((c[:,2],-c[:,0],-b[:,2],b[:,0]))/det[:,None]
 lo=t[keep].min(1)-.0001
 hi=t[keep].max(1)+.0001
 out=np.full(len(samples),np.inf)
 for start in range(0,len(samples),40):
  p=samples[start:start+40]
  which=np.flatnonzero(((p.min(0)-[0,2,0]<=hi)&(p.max(0)+[0,2,0]>=lo)).all(1))
  if not len(which):continue
  x,z=p[:,None,0]-a[which,0],p[:,None,2]-a[which,2]
  s=x*inv[which,0]+z*inv[which,1]
  u=x*inv[which,2]+z*inv[which,3]
  h=abs(a[which,1]+s*b[which,1]+u*c[which,1]-p[:,None,1])
  out[start:start+len(p)]=np.where((s>=-1e-6)&(u>=-1e-6)&(s+u<=1.000001),h,np.inf).min(1)
 return out
def curve(i):
 raw=np.loadtxt(O/({2:'HeelData',3:'BowData'}.get(i,'PliesData'))/f'{i}.tsv')
 return raw[:,2:5].reshape(2,-1,3)
def lanes(i,weights):
 v,w=curve(i)
 for s in weights:
  line=(1-s)*v+s*w
  length=np.r_[0,np.linalg.norm(np.diff(line,axis=0),axis=1).cumsum()]
  p=np.arange(.1,length[-1]-.05,.32)
  yield np.stack([np.interp(p,length,ls) for ls in line.T],axis=1)
keys=[(1368,0),(1366,0),(1365,2),(1365,0),(1367,0),(1367,2),(648,0),(1365,1)]
if __name__=='__main__':
 rows=[]
 for i,(id,j) in enumerate(keys):
  if ('pilot' in sys.argv and i!=0):continue
  names=[f'{id}_{tier}_{j}' for tier in [0,1,2]]+[f'{id}_3_0','Q522' if id in (1368,1366) else 'Q521']
  if id==648:names=names[:3]
  for name in names:
   traces=list(lanes(i,[.5] if 'pilot' in sys.argv else [.5,.12,.88]))
   d=test(name,np.concatenate(traces))
   row=[i,name,len(d),sum(d>.025),sum(d>.12),sum(d>.25),sum(~np.isfinite(d)),round(d.max(),4)]
   line='\t'.join(map(str,row))
   rows.append(line)
   print(line)
 if 'pilot' not in sys.argv:(O/'Rigging/Floor.tsv').write_text('\n'.join(rows)+'\n')

