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

dest=o/'ScarfTrial'
dest.mkdir(exist_ok=True)
X,Y,Z=np.eye(3)
def unit(d):return d/np.linalg.norm(d)
side=unit(a-b)
length=40
def frame(t):
 # Hermite, tangent to the doorway at entry and perpendicular to the first retained cross section.
 c=(3*t*t-2*t**3)*origin+(t**3-2*t*t+t)*Z*8.85+(t**3-t*t)*along*9.36
 d=(6*t-6*t*t)*origin+(3*t*t-4*t+1)*Z*8.85+(3*t*t-2*t)*along*9.36
 right=unit(np.cross(Y,d))
 return c,right,1.99+.20*(1-t)**4
def at(t,s):
 c,r,w=frame(t)
 return c+r*s*w
def ring(t,s,w,lo,hi):
 c,r,e=frame(t);d=np.cross(r,Y)
 p=c+s*e*r
 return [p+w*x*r+h*Y for x,h in [(-1,lo),(1,lo),(1,hi),(-1,hi)]]
def quad(pa,pb,pc,pd,col,uv=None,norm=None):
 k=len(V)
 pts=[pa,pb,pc,pd]
 if norm is None:norm=unit(np.cross(pb-pa,pc-pa))
 V.extend(pts);C.extend([tuple(bytes.fromhex(col+'ff'))]*4);N.extend([norm]*4)
 T.extend([(k,k+1,k+2),(k,k+2,k+3)])
 U.extend(uv if uv is not None else [[0,0,0,0]]*4)
def sweep(p,q,col,cap=False):
 for j in range(len(p)):quad(p[j-1],p[j],q[j],q[j-1],col)
 if cap:quad(*q,col)
def upright(t,s,w,lo,hi,col,n=8):
 def row(y):
  c,r,e=frame(t);d=np.cross(r,Y)
  return [c+s*e*r+w*(np.cos(j*2*np.pi/n)*r+np.sin(j*2*np.pi/n)*d)+y*Y for j in range(n)]
 bot=row(lo);top=row(hi)
 sweep(top,bot,col)
 if n==8:
  for j in range(0,8,2):quad(top[j],top[(j+1)%8],top[(j+2)%8],at(t,s)+Y*hi,col)
 else:quad(*top,col)
def fit(i):
 global V,C,N,T,U
 v,n,t,c,u=get(i)
 mid=v[t].mean(1)
 x=(mid-origin)@along
 near=(abs(mid[:,0])<7)&(abs(mid[:,2]-4)<8)
 # Segment end caps which would otherwise remain inside continuous handrails.
 cut=near&(x<-.12)
 if i in (0,1,2,6):
  p=v[t]
  cap=near&(abs(x)<.12)&(np.ptp((p-origin)@along,axis=1)<.006)&(np.ptp(p[:,:,1],axis=1)<.35)
  cut|=cap
 if i==5:cut[:]=True
 ids,inv=np.unique(t[~cut].ravel(),return_inverse=True)
 V=list(v[ids]);C=list(c[ids]);N=list(n[ids]);T=list(inv.reshape(-1,3))
 U=list(u[ids]) if len(u) else []
 start=len(T)
 if i!=5:
  stations=np.linspace(0,1,9)
  for j in range(8):
   r,s=stations[j:j+2]
   p,q=at(r,1),at(r,-1)
   h,k=at(s,1),at(s,-1)
   gap=Y*.48
   quad(p,q,k,h,'bf8d61',[[0,8+j*4,3.98,42],[3.98,8+j*4,3.98,42],[3.98,12+j*4,3.98,42],[0,12+j*4,3.98,42]],Y)
   quad(p-gap,h-gap,k-gap,q-gap,'435962')
   quad(p,h,h-gap,p-gap,'644238')
   quad(k,q,q-gap,k-gap,'644238')
   if i in (3,4):continue
   for sign in (-1,1):
    for w,lo,hi,col in [(.043,1.021,1.099,'bf7948'),(.024,.469,.511,'354e52'),(.12,-.7185,-.4015,'925135')]:
     sweep(ring(r,sign,w,lo,hi),ring(s,sign,w,lo,hi),col)
  for sign in (-1,1):
   if i in (3,4):continue
   for j in (1,2,3,4,5,6,7):
    t=j/8
    upright(t,sign,.041,-.108,1.074,'354e52',4)
    upright(t,sign,.059,.837,.949,'f1bb6a',8 if i in (0,6) else 4)
   if i==2:upright(1,sign,.046,-.11,1.076,'354e52',4)
 else:
  # Turn the old raised saddle into a load bearer and paired corner sockets. Never stack a second floor over the fitted planks.
  for lo,hi,w,col in [(-.848,-.506,2.35,'303f41'),(-.889,-.848,2.381,'c99653')]:
   def edge(z):return [x*X+h*Y+z*Z for x,h in [(-w,lo),(w,lo),(w,hi),(-w,hi)]]
   sweep(edge(-.465),edge(.31),col,True)
   quad(*edge(-.465)[::-1],col)
  for s in [-1,1]:
   def row(w,y,wide):
    center=s*2.19*X+Y*y
    return [center+X*x+Z*z for x,z in [(w,wide*.68),(.71*w,wide),(-.71*w,wide),(-w,wide*.68),(-w,-.68*wide),(-.71*w,-wide),(.71*w,-wide),(w,-.68*wide)]]
   low=row(.124,-.76,.168)
   for y,w,wide,col in [(.057,.124,.168,'303f41'),(.083,.113,.15,'c99653'),(.113,.073,.113,'51635e'),(.422,.073,.113,'51635e'),(.452,.106,.123,'c99653'),(.546,.106,.123,'303f41'),(.567,.073,.113,'c99653'),(.934,.073,.113,'51635e'),(.966,.135,.16,'c99653'),(1.123,.135,.16,'303f41'),(1.157,.113,.14,'c99653'),(1.171,.102,.124,'925135')]:
    high=row(w,y,wide);sweep(high,low,col);low=high
   for j in range(0,8,2):quad(high[j],high[(j+1)%8],high[(j+2)%8],s*2.19*X+Y*1.171,'925135')
 print(i,'removed',int(sum(cut)),'added',len(T)-start)
 with (dest/f'Fit{i}.bin').open('wb') as f:
  for arr,typ in [([len(V),3*len(T)],'<i'),(np.array(V)-pivot(i),'<f'),(N,'<f'),(C,'u1'),(T,'<i')]+([(U,'<f')] if len(u) else []):
   f.write(np.asarray(arr,typ).tobytes())
 return start
starts=[fit(i) for i in range(7)]
(dest/'Starts.tsv').write_text('\n'.join(map(str,starts))+'\n')

