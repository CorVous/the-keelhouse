"""Check changed silk rack surfaces after Unity's world-space float rounding."""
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

# Test both sets of edges against opposite faces, including the coarse district triangles.
def cuts(a,b):
 p=a[:,[0,1,2]];q=a[:,[1,2,0]]
 v=q-p
 f,g,h=b.transpose(1,0,2)
 e=g-f;w=h-f
 r=np.cross(v,w[:,None,:])
 det=(e[:,None,:]*r).sum(2)
 diff=p-f[:,None,:];u=(diff*r).sum(2)
 s=np.cross(diff,e[:,None,:])
 z=(v*s).sum(2);t=(w[:,None,:]*s).sum(2)
 sign=np.sign(det);det=abs(det)
 return ((det>1e-10)&(u*sign>=0)&(z*sign>=0)&((u+z)*sign<=det)&(t*sign>=0)&(t*sign<=det)).any(1)

def cut(a,b):
 result=[]
 for i,j in pairs(a,b,0):
  ok=cuts(a[i],b[j])|cuts(b[j],a[i])
  result.extend(zip(i[ok].tolist(),j[ok].tolist()))
 return result
def contacts(base,added,bench,count,span,h):
 bands=count*200
 ties,hooks,tally,shelf,spools=np.split(added,[bands,bands+598,bands+766,bands+826])
 assert len(spools)==1152
 for j,part in enumerate(np.split(ties,count)):
  hits=cut(part,base)
  assert hits,('Unattached',j)
  assert not cut(part,bench)
  xx=.65+j*(span-1.3)/(count-1)
  assert all(abs(base[k,:,0].mean()-xx)<.2 for _,k in hits)
 # Reject interference with the drivetrain, counterweight, and the hanging load.
 for name,part in [('hooks',hooks),('tally',tally),('shelf',shelf),('spools',spools)]:
  hit=cut(part,base)
  if name in ('hooks','tally'):
   assert hit and all(abs(base[k,:,1]-h).max()<.131 for _,k in hit)
   if name=='hooks':
    ids=[i for i,_ in hit]
    assert min(ids)<224 and max(ids)>=224
  else:assert not hit,('drum or counterweight obstruction',name,len(hit))
  hb=cut(part,bench)
  assert bool(hb)==(name in ('tally','shelf'))
 assert not cut(ties,hooks) and not cut(shelf,ties) and not cut(spools,ties)
 seated=cut(shelf,spools)
 for j in range(3):
  assert any(abs(spools[k,:,0].mean()-(span-.464+.274*j))<.127 for _,k in seated)
 print(count,'bindings in contact, hooks on lifting pole, drive and weight clear, 3 spools seated')

def run():
 report=['id\tnew_faces\tunchanged_faces\tmin_twice_area\tself_pairs\tother_pairs\tbench_pairs']
 for row in (d/'Views.tsv').read_text().splitlines():
  if not row.startswith('Mesh\t'):continue
  _,n,name,_,_,pipes,ivory,dark,_,size,cut,path=row.split('\t')
  base=load('Original'+n);q=load('Final'+n);bench=load('Bench'+n)
  assert len(q)==int(size) and len(base)-int(cut)==0
  assert (int(pipes)*800,int(pipes)*5)==(int(ivory),int(dark))
  old=q[:int(cut)];added=q[int(cut):]
  # All surviving triangles stay byte-identical and in the same order.
  p=iter(base)
  for x in old:assert any(np.array_equal(t,x) for t in p)
  assert np.isfinite(q).all() and facing(added)[1].min()>1e-7
  span=7.35 if n=='2' else 4.5;h=[2.86,3.61,4.18][int(n)]
  assert (added.min((0,1))>=[.3,.34,-.13]).all() and (added.max((0,1))<=[span+.32,h+.13,.92]).all()
  print('reach',n,added.min((0,1)),added.max((0,1)))
  contacts(old,added,bench,int(pipes),span,h)
  counts=[]
  for other in (added,old,bench):
   hits=close(added,other,added is other)
   if hits:
    for i,j in hits[:1]: print(n,i,j,added[i].mean(0).round(5),other[j].mean(0).round(5))
   counts.append(len(hits))
  report.append('\t'.join(map(str,[n,len(added),len(old),round(facing(added)[1].min(),9),*counts])))
 print('\n'.join(report))
 assert len(report)==4 and all(r.endswith('\t0\t0\t0') for r in report[1:])
 (d/'Check.tsv').write_text('\n'.join(report)+'\n')
if __name__=='__main__':run()

