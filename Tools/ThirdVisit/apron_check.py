"""Compare the first four metres, deck continuity, grain and collision across all platform tops."""
from pathlib import Path
import csv,re,sys,hashlib,subprocess
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
tr=o/'ApronTrial'
d=o/sys.argv[1]
def rows(p,name):
 return list(csv.reader((p/(name+'.tsv')).open(encoding='utf-8-sig'),delimiter='\t'))
def pt(a):
 return np.array(list(map(float,re.findall(r'-?\d+\.\d+',a))))
def read(f):
 b=f.read_bytes()
 n,k=map(int,np.frombuffer(b,'<i',2))
 uv=np.frombuffer(b,"<f",-1,8+n*28+k*4).reshape(-1,4)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 normal=np.frombuffer(b,'<f',3*n,8+n*12).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 idx=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 return v,normal,c,idx,uv

before=o/'ApronBefore'
names={line+stop for line,stop,_ in rows(t,'StationCases')[1:]}
lanes={-.86,-.38,0,.38,.86}
def stats(where):
 rays={}
 for key,lane,i,h,s in rows(where,'Rays'):
  values=[float(v) for v in (h,s) if float(v)!=-1]
  rays[key,float(lane),int(i)]=min(values,default=float('nan'))
 assert rays.keys()=={(k,j,i) for k in names for j in lanes for i in range(-6,29)}
 paths={(k,float(j),int(direction)):np.array(line,dtype=float) for k,j,direction,*line in rows(where,'Walk')}
 assert paths.keys()=={(k,j,i) for k in names for j in lanes for i in (1,-1)}
 return paths,rays
x,r0=stats(before)
y,r=stats(d)
assert all(np.isfinite(list(r.values())))
assert rows(tr,'Walk')==rows(d,'Walk') and rows(tr,'Rays')==rows(d,'Rays') and not rows(d,'Drifts')
assert max(v[4] for v in y.values())<.025 and max(v[1:4].max() for v in y.values())==0
assert max(y[k][4]-x[k][4] for k in y)<.002
out=['Stop\tRaysMissingBefore\tRaysMissingAfter\tMaxSurfaceStepBefore_mm\tMaxSurfaceStepAfter_mm\tMaxMoveBefore_mm\tMaxMoveAfter_mm\tIncreasesOver1mm']
for k in sorted(names):
 def prof(rays):
  grid=np.array([[rays[k,j,i] for i in range(-6,29)] for j in lanes])
  return np.isnan(grid).sum(),np.nanmax(np.abs(np.diff(grid)))*1000
 missing,step=prof(r0)
 post,now=prof(r)
 assert now<2.6
 paths=[i for i in y if i[0]==k]
 out.append(f'{k}\t{missing}\t{post}\t{step:.3f}\t{now:.3f}\t{1000*max(x[i][4] for i in paths):.3f}\t{1000*max(y[i][4] for i in paths):.3f}\t{sum(y[i][4]-x[i][4]>.001 for i in paths)}')
 for suffix in ('Foot','Wood'):
  base=tr/('Base'+k+suffix+'.bin')
  final=d/('Final'+k+suffix+'.bin')
  assert base.read_bytes()==(before/base.name).read_bytes()
  assert final.read_bytes()==(tr/final.name).read_bytes()
  v0,n0,c0,t0,uv0=read(base)
  v,n,c,idx,uv=read(final)
  assert len(v)==96 and len(idx)==40 and np.array_equal(idx[-8:],t0[-8:]+48)
  assert np.array_equal(v[-16:],v0[-16:]) and np.array_equal(c,np.vstack((np.tile(c0[:16],(4,1)),c0[16:])))
  assert np.allclose(v[48:64].reshape(-1,4,3)[:,2:],v0[:16].reshape(-1,4,3)[:,2:],rtol=0,atol=.0001)
  assert np.allclose(v[48:64].reshape(-1,4,3)[:,:2],v0[:16].reshape(-1,4,3)[:,:2]*(1-4/35)+v0[:16].reshape(-1,4,3)[:,[3,2]]*(4/35),atol=.0005,rtol=0)
  pts=v[idx].astype(float)
  cross=np.cross(pts[:,1]-pts[:,0],pts[:,2]-pts[:,0])
  magnitude=np.linalg.norm(cross,axis=1)
  assert magnitude.min()>.001
  dot=np.sum(n[idx[:,0]]*cross/magnitude[:,None],axis=1)
  assert dot.min()>.998,(k,dot.min())
  if suffix=='Foot':geo=(v,n,idx)
  else:
   assert all(np.array_equal(i,j) for i,j in zip(geo,(v,n,idx)))
   assert uv.shape==(96,4) and np.isfinite(uv).all() and np.array_equal(uv[-32:],uv0[-32:])
   for j in range(3):
    assert np.array_equal(uv[16*j:16*j+16].reshape(-1,4,4)[:,[3,2]],uv[16*j+16:16*j+32].reshape(-1,4,4)[:,:2])
   assert np.allclose(uv[[8,9,58,59]],uv0[[8,9,10,11]])
print('moves',sum(v[0] for v in y.values()),'gaps before',sum(np.isnan(list(r0.values()))),'after',sum(np.isnan(list(r.values()))),'max increase',max(y[k][4]-x[k][4] for k in y))
(d/'Checked.tsv').write_text('\n'.join(out)+'\n')

