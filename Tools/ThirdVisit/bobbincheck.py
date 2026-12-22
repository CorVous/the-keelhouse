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

from collections import Counter
import re
source=o/'BobbinBefore'
meta=[ln.split('\t') for ln in (source/'Mesh.tsv').read_text().splitlines()]
def pivot(i):return np.array(list(map(float,re.findall(r'-?\d+\.\d+',meta[i][6]))))-[427,154,-1497]
def get(i,d=source,name='Mesh'):
 v,t,c,u=read(d/f'{name}{i}.bin')
 n=np.frombuffer((d/f'{name}{i}.bin').read_bytes(),'<f',len(v)*3,8+len(v)*12).reshape(-1,3)
 return v+pivot(i),n,t,c,u


d=o/sys.argv[1]
rows=['mesh\tprobes\tmaxSlope\tendErrorMM']
rng=np.random.default_rng(8391)
z=rng.uniform(-2.998,1.998,16000)
t=(z+3)/5
x=3-6*t+rng.uniform(-1.36,1.36,len(t))
for i in range(4):
 assert (d/f'Mesh{i}.bin').read_bytes()==(o/'BobbinTrial'/f'Fit{i}.bin').read_bytes()
 v,n,f,c,u=get(i,d)
 if i==2:
  v0,n0,f0,c0,u0=get(i)
  assert np.max(abs(v0[f0[56:]]-v[f[:len(f0)-56]]))<1e-5
  f=f[len(f0)-56:]
 tri=v[f[(c[f[:,0]]==[191,141,97,255]).all(1)]]
 assert len(tri)==24
 normal=np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0])
 assert np.min(normal[:,1])>0
 slope=(np.linalg.norm(normal[:,[0,2]],axis=1)/normal[:,1]).max()
 assert slope<.45
 count=np.zeros(len(z),int)
 for a,b,k in tri[:,:,[0,2]]:
  e,h=b-a,k-a
  det=e[0]*h[1]-e[1]*h[0]
  s=(x-a[0],z-a[1])
  r=(s[0]*h[1]-s[1]*h[0])/det
  j=(s[1]*e[0]-s[0]*e[1])/det
  count+=(r>=0)&(j>=0)&(j+r<=1)
 assert np.all(count==1)
 end=np.vstack([tri[0,:2],tri[-1,1:]])
 err=1000*np.max(abs(end-[[4.89,0,-3],[1.11,0,-3],[-4.905,1.6,2],[-1.095,1.6,2]]))
 assert err<.18,err
 if i==0:ref=tri
 assert np.max(abs(ref-tri))<.00018
 rows.append(f'{i}\t{len(x)}\t{slope:.5f}\t{err:.4f}')
a=np.loadtxt(d/'Walk.tsv',usecols=(3,4,5,6,7))
assert len(a)==36 and a[:,1:4].max()<.0005 and a[:,4].max()<.02
b=np.loadtxt(d/'Atlas.tsv',delimiter='\t',usecols=(3,4))
assert len(b)==46 and b[:,1].sum()==0 and b[:,0].sum()>6164
print(rows,a.sum(0),b.sum(0))
(d/'Check.tsv').write_text('\n'.join(rows)+'\n')

