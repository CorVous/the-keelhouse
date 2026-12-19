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


dest=o/'BobbinTrial'
dest.mkdir(exist_ok=True)
X,Y,Z=np.eye(3)
def unit(d):return d/np.linalg.norm(d)
def frame(t):
 # Keep the deck monotone across the short axis. Flare at midspan for the diagonal.
 c=(3-6*t*t*(3-2*t))*X+(t-.35*np.sin(2*np.pi*t)/(2*np.pi))*1.6*Y+(5*t-3)*Z
 return c,X,1.89+.015*t+1.16*np.sin(t*np.pi)
def at(t,s):
 c,r,w=frame(t)
 return c+r*s*w
def ring(t,s,w,lo,hi):
 c,r,e=frame(t);d=np.cross(r,Y)
 p=c+s*e*r
 return [p+w*x*r*np.sqrt(1+((-36*t*(1-t)+s*(.015+1.16*np.pi*np.cos(t*np.pi)))/5)**2)+h*Y for x,h in [(-1,lo),(1,lo),(1,hi),(-1,hi)]]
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
 top.reverse()
 if n==8:
  for j in range(0,8,2):quad(top[j],top[(j+1)%8],top[(j+2)%8],at(t,s)+Y*hi,col)
 else:quad(*top,col)
def fit(i):
 global V,C,N,T,U
 v,n,t,c,u=get(i)

 keep=t[56:] if i==2 else t[:0]
 ids,inv=np.unique(keep.ravel(),return_inverse=True)
 V=list(v[ids]);C=list(c[ids]);N=list(n[ids]);T=list(inv.reshape(-1,3));U=list(u[ids]) if len(u) else []
 start=len(T)
 for j in range(12):
  r,s=j/12,(j+1)/12
  p,q=at(r,1),at(r,-1)
  h,k=at(s,1),at(s,-1)
  gap=Y*.48
  a=2*frame(r)[-1];b=2*frame(s)[-1]
  quad(p,q,k,h,'bf8d61',[[0,j*2,a,42],[a,j*2,a,42],[b,2+j*2,b,42],[0,2+j*2,b,42]])
  quad(p-gap,h-gap,k-gap,q-gap,'435962')
  quad(p,h,h-gap,p-gap,'644238')
  quad(k,q,q-gap,k-gap,'644238')
  if i==2:continue
  for sign in (-1,1):
   for w,lo,hi,col in [(.043,1.021,1.099,'bf7948'),(.024,.469,.511,'354e52'),(.12,-.7185,-.4015,'925135')]:
    sweep(ring(r,sign,w,lo,hi),ring(s,sign,w,lo,hi),col)
 if i!=2:
  for sign in [-1,1]:
   for j in range(0,13,2):
    t=j/12
    if j in (0,12):
     upright(t,sign,.097,-.41,1.123,'354e52')
     upright(t,sign,.109,.884,.94,'f1bb6a')
    else:
     upright(t,sign,.052,-.12,1.07,'354e52',4)
     upright(t,sign,.063,.85,.944,'f1bb6a',8 if i in (0,3) else 4)
 with (dest/f'Fit{i}.bin').open('wb') as f:
  for arr,typ in [([len(V),3*len(T)],'<i'),(np.array(V)-pivot(i),'<f'),(N,'<f'),(C,'u1'),(T,'<i')]+([(U,'<f')] if len(u) else []):
   f.write(np.asarray(arr,typ).tobytes())
 return start
starts=[fit(i) for i in range(4)]
(dest/'Starts.tsv').write_text('\n'.join(map(str,starts))+'\n')

