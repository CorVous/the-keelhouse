from pathlib import Path
import numpy as np,sys
o=Path('Tools/ThirdVisit/Output')
def read(file):
 b=file.read_bytes()
 n,k=np.frombuffer(b,'<i',2)
 v=np.frombuffer(b,'<f',3*n,8).reshape(-1,3)
 c=np.frombuffer(b,'B',4*n,8+n*24).reshape(-1,4)
 t=np.frombuffer(b,'<i',k,8+n*28).reshape(-1,3)
 uv=np.frombuffer(b,'<f',-1,8+n*28+k*4).reshape(-1,4)
 return v,t,c,uv

import re
d=o/sys.argv[1]
lines=(o/'CoveStart/Joints.tsv').read_text().splitlines()
bridges={}
for line in lines:
 f,m,j,*xyz=line.split('\t')
 if 'awning' in m or 'Flax' in f: continue
 bridges.setdefault(m,[]).append([[float(x) for x in re.findall(r'-?\d+\.\d+',a)] for a in xyz])
assert len(bridges)==5
checks=['tier\tbridge\tsamples\tgaps\tdouble\tendpointMM']
def hits(t,points):
 n=np.zeros(len(points),int)
 for a,b,c in t[:,:,[0,2]]:
  u,v=b-a,c-a
  det=u[0]*v[1]-u[1]*v[0]
  if abs(det)<1e-9: continue
  x,y=(points-a).T
  i=(x*v[1]-y*v[0])/det
  j=(y*u[0]-x*u[1])/det
  n+=(i>=0)&(j>=0)&(i+j<=1)
 return n
rng=np.random.default_rng(4336)
pts=rng.uniform([-1.8,5.45],[1.8,5.99998],(35000,2))
for row in (d/'Mesh.tsv').read_text().splitlines():
 l,x,y,z,*_=row.split('\t')
 fn=f'Final{l}.bin'
 assert (d/fn).read_bytes()==(o/'CoveTrial'/fn).read_bytes()
 v,t,c,uv=read(d/fn)
 pp=v.astype(float)-[float(x),float(y),float(z)]
 tri=pp[t]
 top=(np.abs(tri[:,:,1])<.0001).all(1)
 plate=tri[top]
 grain=uv[:,3]>40
 assert np.max(abs(uv[grain,1]%100-(pp[grain,2]+6)*4))<.002
 for item in t[grain[t].all(axis=1)]:
  assert np.ptp(uv[item,0]-pp[item,0])<.0001
 if l!='2':
  for s in (-1,1):
   for height in (.49,1.06):
    for end in [(1.77,5.948),(1.56921,5.87024 if s==1 else 5.96985)]:
     z0=5.909 if s==1 else 5.945
     widths=(.165,.113) if height==.49 else (.191,.126)
     support=tri[(abs(tri.mean(1)[:,0]-s*1.661)<.21)&(tri[:,:,1].min(1)<height)&(tri[:,:,1].max(1)>height)&(abs(tri.mean(1)[:,2]-z0)<.15)]
     # Cross section of a closed socket must enclose the rail centre on all four axes
     for axis in (0,2):
      mask=(support[:,:,axis].min(1)<s*end[0] if axis==0 else support[:,:,axis].min(1)<end[1]) & (support[:,:,axis].max(1)>s*end[0] if axis==0 else support[:,:,axis].max(1)>end[1])
      p=support[mask,:,2-axis]
      assert p.min()<(s*end[0] if axis==2 else end[1])<p.max()
 counts=hits(plate,pts)
 for name,data in bridges.items():
  tri=np.array(data); corners=tri[tri[:,:,1]==0]
  error=max(np.linalg.norm(plate.reshape(-1,3)-p,axis=1).min() for p in corners)
  k=counts+hits(tri,pts)
  gaps=(k==0).sum();double=(k>1).sum()
  checks.append(f'{l}\t{name}\t{len(k)}\t{gaps}\t{double}\t{error*1000:.4f}')
  assert gaps==double==0 and error<.0001,checks[-1]
walk=(d/'Walk.tsv').read_text().splitlines()
assert len(walk)==13
for r in walk:
 a=r.split('\t')
 if a[0]=='walk':assert a[3:5]==['0','0'] and float(a[5])<.005 and float(a[6])<.001
 else: assert a[2]=='0' and float(a[3])<.0001
(d/'Check.tsv').write_text('\n'.join(checks)+'\n')
print('15 pairings passed, 10 walks clear')

