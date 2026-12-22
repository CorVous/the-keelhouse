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
source=o/'ScarfBefore'
meta=[ln.split('\t') for ln in (source/'Mesh.tsv').read_text().splitlines()]
def pivot(i):return np.array(list(map(float,re.findall(r'-?\d+\.\d+',meta[i][6]))))-[632,104,-936]
def get(i,d=source,name='Mesh'):
 v,t,c,u=read(d/f'{name}{i}.bin')
 n=np.frombuffer((d/f'{name}{i}.bin').read_bytes(),'<f',len(v)*3,8+len(v)*12).reshape(-1,3)
 return v+pivot(i),n,t,c,u

vv,nn,tt,cc,uu=get(0)
a,b=vv[tt[1124,:2]]
origin=(a+b)/2
along=np.cross((a-b)/3.98,[0,1,0])

d=o/sys.argv[1]
starts=list(map(int,(o/'ScarfTrial/Starts.tsv').read_text().splitlines()))
assert len(starts)==7
report=['mesh\tfoldBefore\tfoldAfter\tcovered\tmaxEndMM\tminWidth\tmaxWidth']
for j in range(7):
 out=d/f'Mesh{j}.bin'
 assert out.read_bytes()==(o/f'ScarfTrial/Fit{j}.bin').read_bytes()
 if j==5:continue
 def decks(loc):
  v,n,t,c,u=get(j,loc)
  if len(u):return v[t[np.all(u[t,3]==42,axis=1)]]
  return v[t[(c[t[:,0]]==[191,141,97,255]).all(1)]]
 def folded(tri):
  return sum(np.cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0])[:,1]<=1.e-6)
 tri=decks(d)
 assert folded(tri)==0
 front=tri[-16::2,:2]
 rear=tri[-16::2,2]
 ends=tri[-15::2,2]
 stations=np.vstack([front,np.array([[ends[-1],rear[-1]]])])
 assert np.all(np.diff(stations[:,:,2],axis=0)>0)
 w=np.linalg.norm(stations[:,0]-stations[:,1],axis=1)
 assert w.min()>3.97 and w.max()<4.4
 error=max(np.linalg.norm(stations[-1]-[a,b],axis=1).max(),np.max(abs(stations[0,:,1:])))
 assert error<.00019
 if j==0:ref=stations
 assert abs(ref-stations).max()<.00019
 # Probe the mapped path up to and across the unmodified first retained seam
 p=np.random.default_rng(710).uniform([-1.47,.00012],[1.47,1.09],(8192,2))
 t=p[:,1,None]
 middle=(3*t*t-2*t**3)*origin+(t**3-2*t*t+t)*np.array([0,0,8.85])+(t**3-t*t)*along*9.36
 pts=middle[:,[0,2]];pts[:,0]+=p[:,0]
 count=np.zeros(len(p),int)
 for r,q,h in tri[:,:,[0,2]]:
  if max(r[1],q[1],h[1])<0 or min(r[1],q[1],h[1])>11:continue
  u,v=q-r,h-r
  den=u[0]*v[1]-u[1]*v[0]
  x,y=(pts-r).T
  i=(x*v[1]-y*v[0])/den;k=(y*u[0]-x*u[1])/den
  count+=(i>=0)&(k>=0)&(i+k<=1)
 assert (count==1).all(),(j,Counter(count))
 report.append(f'{j}\t{folded(decks(source))}\t{folded(tri)}\t{len(p)}\t{error*1000:.4f}\t{min(w):.4f}\t{max(w):.4f}')
moves=np.array([list(map(float,row.split('\t')[3:])) for row in (d/'Walk.tsv').read_text().splitlines()])
assert len(moves)==48 and np.max(moves[:,1:4])<.0005 and moves[:,4].max()<.015
print(int(moves[:,0].sum()),'moves max rise',moves[:,4].max(),'exit',moves[-18:,4].max())
atlas=[r.split('\t') for r in (d/'Atlas.tsv').read_text().splitlines()]
print('elm',len(atlas),sum(int(x[3]) for x in atlas),[x for x in atlas if int(x[4])][:8])
# Freeze the other outstanding site independently. Repair and recheck in Bobbin.
base=[r.split('\t') for r in (o/'ScarfControl/Atlas.tsv').read_text().splitlines()]
expected={x[1]:int(x[4]) for x in base if int(x[4])==2}
assert set(expected)=={'90a8df2a817670b418c454ad98e8c064','c460e118d108e6e4ca131a00d468cb8f','Long view 648'}
assert len(atlas)==len(base)==46 and sum(int(x[4]) for x in base)==11
assert {x[1]:int(x[4]) for x in atlas if int(x[4])}==expected
(d/'Check.tsv').write_text('\n'.join(report)+'\n')

