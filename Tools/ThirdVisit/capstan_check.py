"""Verify Cape's crossfall, road and apron seats, deck, handrail sockets and sign clearance."""
from pathlib import Path
import csv,re,sys,hashlib,subprocess
import numpy as np
t=Path(__file__).resolve().parent
o=t/'Output'
tr=o/'CapstanTrial'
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

before=o/'CapstanBefore'

base=Path.cwd()
names=rows(d,"Mesh")
assert len(names)==7
if d==tr:
 for name,_,__,___,path,*rest in names:
  lfs=subprocess.check_output(['git','show','8d4de5b4:'+path]).decode()
  assert hashlib.sha256(Path(path).read_bytes()).hexdigest() in lfs,path
for log in ['Walk','Rays']:
 assert rows(d,log)==rows(tr,log)
def lanes(p):
 w=rows(p,'Walk')
 vals={(key,float(x),int(dir)):list(map(float,v)) for key,x,dir,*v in w}
 assert len(vals)==len(w)==90
 return vals
old=lanes(before)
paths=lanes(d)
assert paths.keys()==old.keys() and max(max(v[1:4]) for v in paths.values())==0 and max(v[4] for v in paths.values())<.024
assert not rows(d,'Drifts')
def grid(p):
 a=np.loadtxt(p/'Rays.tsv').reshape(61,701,5)
 assert a[:,:,2].min()>50.79 and a[:,:,2].max()<53.31 and np.min(a[:,:,3]+a[:,:,4])>=1
 return a[:,:,2]
a=grid(d)
assert np.abs(np.diff(a)).max()<.0045
assert np.max(np.abs(a[:,15]-np.linspace(52.7,53.3,61)))<.0001 and np.max(np.abs(a[:,685]-50.8))<.0001
out=['Profile\tBeforeTriangles\tAfterTriangles\tRampQuads\tJointChecks\tMinTopNormalY']
for key,*_ in names:
 b='Base'+key+'.bin'
 assert (tr/b).read_bytes()==(before/b).read_bytes()
 v0,n0,c0,i0,_=read(tr/b)
 f='Final'+key+'.bin'
 assert (tr/f).read_bytes()==(d/f).read_bytes()
 v,n,c,i,uv=read(d/f)
 assert v.shape==n.shape and len(c)==len(v) and len(uv)==0 and np.all(np.isfinite(v))
 if key.startswith("Board"):
  split=len(v)-[124,100,35,148][int(key[-1])]
  assert all(np.array_equal(x,y) for x,y in zip((n,c,i,v[:split]),(n0,c0,i0,v0[:split])))
  assert np.max(np.abs((v[split:]-v0[split:])-[-1.03,0,-.28]))<.00015
  assert v[split:,0].max()<1156.4 and v[split:,2].max()<-3427.09
  assert 50.796<v[split:,1].min()<=50.801
  out.append(f'{key}\t{len(i0)}\t{len(i)}\t0\t0\t-')
  continue
 start,faces=(202,98) if key=='2' else (160,80)
 cut=len(v0)-start
 tri=len(i0)-faces
 for new,oldarray in [(v,v0),(c,c0),(n,n0)]:
  assert np.array_equal(new[:cut],oldarray[start:])
 assert np.array_equal(i[:tri],i0[faces:]-start)
 new=v[cut:].astype(float)
 points=v[i[tri:]].astype(float)
 normals=np.cross(points[:,1]-points[:,0],points[:,2]-points[:,0])
 areas=np.linalg.norm(normals,axis=1)
 assert areas.min()>.000025
 dot=(normals*n[i[tri:,0]]).sum(axis=1)/areas
 assert dot.min()>.996,(key,dot.min())
 if key=='0': surface=new[:400]
 else: assert np.array_equal(new[:400],surface)
 top=surface.reshape(10,10,4,3)[:,:8:2]
 assert np.array_equal(top[:-1,:,[3,2]],top[1:,:,[0,1]])
 assert np.array_equal(top[:,:-1,[1,2]],top[:,1:,[0,3]])
 assert np.max(np.abs(top[0,:,:2,2]+3420.3))<.0002 and np.max(np.abs(top[-1,:,2:,2]+3427))<.0002
 assert np.max(np.abs(top[0,:,:2,1]-53-.1*(top[0,:,:2,0]-1160)))<.0001
 assert np.max(np.abs(top[-1,:,2:,1]-50.8))<.00001
 lowY=n[cut:cut+400].reshape(10,10,4,3)[:,:8:2,:,1].min()
 assert lowY>.915
 tested=0
 if key!='2':
  for idx,(side,upper) in enumerate([(-1,True),(-1,False),(1,True),(1,False)]):
   topY=53+side*.32 if upper else 50.8
   first=cut+400+idx*(408 if key=='0' else 280)
   for tier,offset in [(2,.49),(3,1.06)]:
    span=slice(first+tier*56,first+(tier+1)*56)
    hull=v[span]
    # Inside the convex sleeve on the actual beam and rail cut centrelines.
    for x,z in ([(3.2,3.23),(3.23,3.30)] if upper else [(3.2,10.06),(3.2,10)]):
     p=np.array([1160+x*side,topY+offset,-3417-z])
     assert np.max(((p-hull)*n[span]).sum(axis=1))<-.005
     tested+=1
   seat=v[first:first+56]
   assert seat[:,1].min()<topY-.02 and seat[:,1].max()>topY+.05
   tested+=1
 else:
  assert len(new)==400+12*24
 out.append(f'{key}\t{len(i0)}\t{len(i)}\t100\t{tested}\t{lowY:.5f}')
print('Walk moves',sum(v[0] for v in paths.values()),'max before/after',*[max(v[4] for v in w.values()) for w in [old,paths]],'floor',np.max(abs(np.diff(grid(before)))),np.max(abs(np.diff(a))))
(d/'Checked.tsv').write_text('\n'.join(out)+'\n')
