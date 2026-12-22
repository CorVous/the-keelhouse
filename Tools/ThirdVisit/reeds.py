"""Check changed instrument surfaces after Unity's world-space float rounding."""
from pathlib import Path
import sys, numpy as np
d=Path(__file__).parent/'Output'/sys.argv[1]
def facing(a):
 n=np.cross(a[:,1]-a[:,0],a[:,2]-a[:,0])
 mag=np.linalg.norm(n,axis=1)
 return n/np.maximum(mag[:,None],1e-15),mag
def pairs(a,b,eps=.00055):
 amin=a.min(1);amax=a.max(1);blo=b.min(1);bhi=b.max(1)
 for off in range(0,len(a),80):
  i,j=np.where(((amax[off:off+80,None,0]+eps>=blo[:,0])&(amin[off:off+80,None,0]-eps<=bhi[:,0]))&
     ((amax[off:off+80,None,1]+eps>=blo[:,1])&(amin[off:off+80,None,1]-eps<=bhi[:,1]))&
     ((amax[off:off+80,None,2]+eps>=blo[:,2])&(amin[off:off+80,None,2]-eps<=bhi[:,2])))
  yield i+off,j
def close(a,b,selftest=False):
 na,_=facing(a);nb,_=facing(b);out=[]
 for i,j in pairs(a,b):
  keep=(i<j if selftest else True)&(abs((na[i]*nb[j]).sum(1))>.99999)
  i=i[keep];j=j[keep]
  good=(abs(((b[j]-a[i,:1])*na[i,None]).sum(2)).max(1)<.00055)
  i=i[good];j=j[good]
  outmask=np.ones(len(i),bool)
  for p in [a[i],b[j]]:
   vec=np.cross(p[:,[1,2,0]]-p,na[i,None])
   vec/=np.maximum(np.linalg.norm(vec,axis=2)[:,:,None],1e-13)
   r=a[i]@vec.transpose(0,2,1);s=b[j]@vec.transpose(0,2,1)
   sat=(np.minimum(r.max(1),s.max(1))-np.maximum(r.min(1),s.min(1))).min(1)>.00008
   outmask&=sat
  out.extend(zip(i[outmask].tolist(),j[outmask].tolist()))
  del outmask
 return out
def load(s):return np.fromfile(d/(s+'.bin'),'<f4').reshape(-1,3,3).astype(float)
def run():
 report=['id\tnew_faces\tunchanged_faces\tmin_twice_area\tself_pairs\tother_pairs\tbench_pairs']
 for row in (d/'Views.tsv').read_text().splitlines():
  if not row.startswith('Mesh\t'):continue
  _,n,name,_,_,pipes,ivory,dark,_,size,cut,path=row.split('\t')
  base=load('Original'+n);q=load('Final'+n);bench=load('Bench'+n)
  assert len(q)==int(size) and len(base)-int(cut)==568
  assert (pipes,ivory,dark)==('352','132','84')
  old=q[:int(cut)];added=q[int(cut):]
  # All surviving triangles stay byte-identical and in the same order.
  p=iter(base)
  for x in old:assert any(np.array_equal(t,x) for t in p)
  assert np.isfinite(q).all() and facing(added)[1].min()>1e-7
  assert (added.min((0,1))>=[-1.46,-.006,-.515]).all() and (added.max((0,1))<=[1.01,2.67,.53]).all()
  counts=[]
  for other in (added,old,bench):
   hits=close(added,other,added is other)
   if hits:
    for i,j in hits[:3]: print(n,i,j,added[i].mean(0).round(5),other[j].mean(0).round(5))
   counts.append(len(hits))
  report.append('\t'.join(map(str,[n,len(added),len(old),round(facing(added)[1].min(),9),*counts])))
 print('\n'.join(report))
 assert len(report)==5 and all(r.endswith('\t0\t0\t0') for r in report[1:])
 (d/'Check.tsv').write_text('\n'.join(report)+'\n')
if __name__=='__main__':run()

