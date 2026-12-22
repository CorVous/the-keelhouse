"""Check the footprint selection independently using all three colours on every face."""
from pathlib import Path
import numpy as np
O=Path(__file__).resolve().parent/'Output'
import csv,struct
p=O/'PrismFamily'

def raw(i):
 buf=(p/f'{i}.bin').read_bytes()
 n,m=struct.unpack_from('<ii',buf)
 v=np.frombuffer(buf,'<f4',n*3,8).reshape((-1,3)).astype(np.float64)
 t=np.frombuffer(buf,'<i4',m,8+n*12).reshape((-1,3))
 return v,t,np.frombuffer(buf,np.uint8,offset=8+n*12+m*4).reshape(-1,4)

sites=np.array([[120,25],[133,62],[222,7],[275,57],[301,95],[113,104],[228,103],[296,-39],[162,142]])
def clusters(z):
 return np.linalg.norm(z.mean(axis=1)[:,None,[0,2]]-sites[None,:,:],axis=-1)

v,f,c=raw('Bloom Tuning forks')
q=v[f].reshape(9,3384,3,3)
first=q[:,:56,:][:,:,:,[0,2]]
base=.5*(first.min((1,2))+first.max((1,2)))
assert np.allclose(sites,base,atol=.00001,rtol=0)
assert np.all(c[f[:,0],0].reshape(9,-1)==c[f[:3384,0],0])
# Test the caps removed in the repeated sections. Every section must
# keep two triangles on each side and both end caps must be small.
for offset in [72,1352]:
 for start,n in [(offset,44),(offset+768,32)]:
  blocks=q[:,start:start+16*n].reshape(9,n,16,3,3)
  a=blocks[:,:,:,1]-blocks[:,:,:,0]
  b=blocks[:,:,:,2]-blocks[:,:,:,0]
  area=np.linalg.norm(np.cross(a,b),axis=3)
  assert np.all(area[:,:,8:].max(2)<area[:,:,:8].min(2))
v,f,c=raw('Long view 969')
dist=clusters(v[f])
under=dist.min(1)<17
rgb=c[f,0]
wood=np.isin(rgb,[100,144]).all(1)
parts=np.isin(rgb,[52,53,67,168,174,191,241]).all(1)
assert np.all((parts|wood)[under])
assert sum(parts&under)==310 and sum(wood&under)==27
assert np.all((parts&under)==(under&~np.isin(rgb[:,0],[100,144])))
rows=['tower\tx\tz\tfragments_replaced\ttimber_kept\tmax_radius_m']
for i,(x,z) in enumerate(sites):
 a=under&(dist.argmin(1)==i)
 rows.append(f'{i}\t{x}\t{z}\t{sum(parts&a)}\t{sum(wood&a)}\t{dist[a&parts,i].max():.3f}')
(O.parent/'Evidence/Prism/Footprints.tsv').write_text('\n'.join(rows)+'\n')
print('\n'.join(rows))

