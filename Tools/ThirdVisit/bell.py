from pathlib import Path
import numpy as np
root=Path('Tools/ThirdVisit/Output/BelfrySite')
def load(k):
 d=(root/f'{k}.bin').read_bytes()
 n,t,u=np.frombuffer(d,'<i4',3)
 assert u==0
 v=np.frombuffer(d,'<f4',n*3,12).reshape(-1,3)
 N=np.frombuffer(d,'<f4',n*3,12+12*n).reshape(-1,3)
 c=np.frombuffer(d,'u1',n*4,12+24*n).reshape(-1,4)
 f=np.frombuffer(d,'<i4',t,12+28*n).reshape(-1,3)
 return v,N,c,f
def mask(k,v):
 x,y,z=v.T
 return (abs(x+(1.615 if k<6 else 1.702))<.24)&(abs(y-1.22)<.20)&(abs(abs(z)-(1.358 if k<6 else 1.596))<.20)
# Input is a capture from before this pass. The same bounds apply on both jambs.
def change(k):
 v,N,c,f=load(k)
 drop=mask(k,v)[f].all(1)
 assert drop.sum()==(1828 if k in (0,4) else 16 if k<6 else 1716), (k,drop.sum())
 keep,idx=np.unique(f[~drop],return_inverse=True)
 pts=list(v[keep]); normals=list(N[keep]); colors=list(c[keep]); faces=list(idx.reshape(-1,3))
 def add(p,n,C):
  pts.append(p);normals.append(n);colors.append((*C,255))
 def quad(a,b,c,d):
  for t in ((a,b,c),(a,c,d)):
   i,j,h=t
   q=np.cross(np.subtract(pts[j],pts[i]),np.subtract(pts[h],pts[i]))
   if np.linalg.norm(q)<1e-10:continue
   faces.append(t if np.dot(q,normals[i])>0 else (i,h,j))
 def cuboid(x,y,z,sx,sy,sz,C):
  for i in range(3):
   for side in (-1,1):
    n=np.eye(3)[i]*side
    p=len(pts)
    for a,b in ((-1,-1),(1,-1),(1,1),(-1,1)):
     add([x,y,z]+(n+a*np.eye(3)[(i+1)%3]+b*np.eye(3)[(i+2)%3])*[sx/2,sy/2,sz/2],n,C)
    quad(p,p+1,p+2,p+3)
 def spin(x,z,profile,m):
  for (y,r,C),(h,s,_) in zip(profile,profile[1:]):
   p=len(pts)
   for a in np.arange(m)*2*np.pi/m:
    u,w=np.cos(a),np.sin(a)
    n=np.array([(h-y)*u,r-s,(h-y)*w]);n/=np.linalg.norm(n)
    for Y,R in ((y,r),(h,s)):add((x+R*u,Y,z+R*w),n,C)
   for j in range(m):
    a=p+j*2;b=p+(j+1)%m*2
    quad(a,b,b+1,a+1)
 # Only the cars that actually sound a landing signal get a bell, on the active side.
 if k<6:
  z=1.358 if k<4 else -1.358
  x=-1.362
  gold=(229,163,70);light=(255,217,136);amber=(191,117,47);iron=(54,60,62);dark=(100,54,34);ox=(41,113,105)
  cuboid(-1.516,1.343,z,.044,.154,.118,dark)
  cuboid(-1.421,1.385,z,.218,.034,.046,amber)
  if k in (0,4):
   for d in (-1,1):
    for y in (1.301,1.393):cuboid(-1.491,y,z+.041*d,.012,.019,.019,light)
   cuboid(-1.455,1.355,z,.091,.026,.026,dark)
   # Clockwise section from mouth through crown and back into the hollow.
   spin(x,z,[(1.102,.144,light),(1.11,.146,amber),(1.124,.128,gold),(1.150,.111,amber),
     (1.16,.107,light),(1.167,.106,gold),(1.20,.094,gold),(1.262,.082,ox),(1.28,.080,light),
     (1.29,.078,gold),(1.305,.068,gold),(1.32,.041,amber),(1.322,0,dark),
     (1.302,0,dark),(1.30,.046,dark),(1.277,.062,dark),(1.19,.079,dark),
     (1.14,.099,amber),(1.102,.119,amber),(1.102,.144,None)],20)
   spin(x,z,[(1.32,.019,dark),(1.336,.031,light),(1.345,.031,amber),(1.346,.021,iron),(1.37,.021,None)],10)
   spin(x,z,[(1.008,0,light),(1.02,.029,amber),(1.049,.04,iron),(1.08,.031,amber),
     (1.091,.011,dark),(1.31,.011,None)],12)
  else:
   spin(x,z,[(1.102,0,dark),(1.102,.146,gold),(1.16,.107,gold),(1.29,.078,light),(1.358,.022,iron),(1.37,.022,None)],8)
 out=root.parent/'BelfryInputs';out.mkdir(exist_ok=True)
 with (out/f'{k}.bin').open('wb') as file:
  for a,d in (([len(pts),len(faces)*3,0],'<i4'),(pts,'<f4'),(normals,'<f4'),(colors,'u1'),(faces,'<i4')):
   file.write(np.array(a,dtype=d).tobytes())
 print(k,len(f),len(faces),len(pts))
if __name__=='__main__':
 import sys
 for k in ([0,3,6] if '--pilot' in sys.argv else [0,3,4,5,6,12,18]):change(k)

