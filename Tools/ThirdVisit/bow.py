"""Fit the turn off the winding walk. Inputs are the original BowSite geometry on 21219068."""
from pathlib import Path
import numpy as np
O=Path("Tools/ThirdVisit/Output")
D=O/"BowData"
D.mkdir(exist_ok=True)
def get(i):
 with open(O/'BowSite'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

A,B=np.split(np.loadtxt(O/'PliesData/3.tsv'),2)

X,Y,Z=np.eye(3)
def unit(v):return v/np.linalg.norm(v)
def frame(x,y,z,r,s=1.81):return [np.array((x,y,z))+sign*s*r for sign in (1,-1)]
def shape():
 # Transfer most of the climb to the straight run. The last part of the turn levels at the gate.
 frames=[np.stack([A[26,2:5],B[26,2:5]]).astype('f4').astype(float)]
 levels=[164.06,164.25,164.44,164.62,164.80,164.94,165.]
 phase=[190]
 for k in range(7):
  t=np.pi*k/12
  radial=X*np.sin(t)+Z*np.cos(t)
  x,y,z=np.array([441.10,levels[k],-1457.60])-4.1*radial
  frames.append(frame(x,y,z,radial))
  phase.append(phase[-1]+(11 if k==0 else 4))
 frames.append(frame(437,165,-1457,X,1.97))
 phase.append(phase[-1]+2)
 return np.array(frames),np.array(phase)
F,Q=shape()
R=np.array([[unit(i-j),unit(j-i)] for i,j in F])
R[0]=np.stack((A[26,10:13],B[26,10:13]))
arc=np.vstack(([A[26,9],B[26,9]],np.linalg.norm(np.diff(F,axis=0),axis=2))).cumsum(0)
stride=[]
for k,data in enumerate((A,B)):
 for r in data[:26]:stride.append(r)
 for j in range(len(F)):
  pt=F[j,k]
  stride.append([k,26+j,*pt,*(pt-Y*.48),Q[j],arc[j,k],*R[j,k]])
np.savetxt(D/"3.tsv",stride,fmt="%.10g",delimiter="\t")
def quad(a,b,d,e,paint,uv=None):
 h=len(V);face=np.array([a,b,d,e]);normal=unit(np.cross(b-a,d-a))
 assert np.dot(np.cross(d-a,e-a),normal)>1e-7
 V.extend(face);N.extend([normal]*4);C.extend([list(bytes.fromhex(paint+'ff' if len(paint)==6 else paint))]*4)
 U.extend(uv if uv is not None else np.zeros((4,4)))
 T.extend([[h,h+1,h+2],[h,h+2,h+3]])
def sweep(a,b,paint,caps=False):
 for j in range(4):quad(a[j-1],a[j],b[j],b[j-1],paint)
 if caps:quad(*a[::-1],paint);quad(*b,paint)
def ring(at,r,w,lo,hi):
 return [at+r*dx+dy*Y for dx,dy in ((-w,lo),(w,lo),(w,hi),(-w,hi))]
def post(j,k,w,lo,hi,paint,offset=0):
 r=R[j,k].copy();r[1]=0;r=unit(r)
 a=F[j,k]+r*offset;b=np.cross(r,Y)*w
 sweep(ring(a-b,r,w,lo,hi),ring(a+b,r,w,lo,hi),paint,True)
def bearing(a,b):
 axis=unit(np.cross(a-b,Y))
 sweep(ring(a,axis,.26,-.30,.30),ring(b,axis,.26,-.30,.30),'bf7948',True)
def panel(j,k,d,h):
 # At the first station, join the five existing cuts exactly.
 u=F[j,k].copy()-d*Y
 if j==len(F)-1:u-=Z*.003*min(1,d/.05)
 elif k>=0:u-=R[j,k]*h
 return u,[arc[j,k],Q[j],d,-61]
# Verified original triangle boundaries, excluding the two long hull anchors at the gate.
slices={0:[(5400,6648),(6756,6760)],3:[(5296,6520),(6628,6632),(6840,6888),(7096,7144)],
 4:[(2788,3408),(3476,3480)],5:[(790,919),(975,979),(1137,1171)],
 7:[(352,416),(452,456)],8:[(608,672),(708,712)]}
for i,omit in slices.items():
 p,n,q,c,t=get(i)
 mask=np.ones(len(t),bool)
 for lo,hi in omit:mask[lo:hi]=False
 assert (p[t[~mask],1]>161).all() and (p[t[~mask],0]<445).all()
 assert len(t)=={0:6760,3:7144,4:3480,5:1171,7:2616,8:4492}[i]
 ids,inv=np.unique(t[mask].reshape(-1),return_inverse=True)
 # Both lamp hoods overhang the walking lane. Place them on a short cast socket.
 pts=p.copy()
 if i in (0,3,4):
  for station in [9,18]:
   for rail in [A,B]:
    base=rail[station,2:5];normal=rail[station,10:13]
    near=(np.linalg.norm((p-base)[:,[0,2]],axis=1)<.18)
    lamps=near&((c[:,3]==5)|((p[:,1]-base[1]>1.39)&(p[:,1]-base[1]<1.48)))
    assert lamps.any() and not (lamps[t].any(1)&(~lamps[t]).any(1)).any()
    pts[lamps]+=.061*normal
 V,N,C,U,T=list(pts[ids]),list(n[ids]),list(c[ids]),list(q[ids]),list(inv.reshape(-1,3))
 if i in (0,3,4):
  for station in [9,18]:
   for rail in (A,B):
    r=rail[station,10:13]
    b=np.cross(r,Y)*.069
    h=rail[station,2:5]+.042*r
    sweep(ring(h-b,r,.092,1.077,1.133),ring(h+b,r,.092,1.077,1.133),'bf7948',True)
 start=len(inv)//3
 for j in range(len(F)-1):
  # Split at every joint so that a diagonal of a broad trapezoid cannot bend a plank.
  count=int(Q[j+1]-Q[j])
  for l in range(count):
   m=l/count;v1=(l+1)/count
   def lerp(a,b,t):return a+(b-a)*t
   a,b=lerp(F[j],F[j+1],m);e,d=lerp(F[j],F[j+1],v1)
   w0=np.linalg.norm(a-b);w1=np.linalg.norm(d-e);phase=Q[j]+l
   quad(a,b,d,e,'bf8d61',[[0,phase,w0,42],[w0,phase,w0,42],[w1,phase+1,w1,42],[0,phase+1,w1,42]])
   off=Y*.48
   lip=Z*.003 if j==len(F)-2 else Z*0
   quad(a-off-lip*m,e-off-lip*v1,d-off-lip*v1,b-off-lip*m,'435962')
   for k in range(2):
    shape1=[(0,0),(.051,0),(.058,.006),(.066,.018),(.48,0)] if i==3 else [(0,0),(.48,0)]
    def cp(t,edge):
     x,u=panel(j,k,*edge);z,w=panel(j+1,k,*edge)
     return lerp(x,z,t),lerp(np.array(u),np.array(w),t)
    for s,r in zip(shape1,shape1[1:]):
     vertices=[cp(m,s),cp(v1,s),cp(v1,r),cp(m,r)]
     if k:vertices.reverse()
     pts1,uv=zip(*vertices)
     quad(*pts1,'bf8d61' if i==3 else '644238',uv if i==3 else None)
  for k in range(2):
   if i in (7,8):continue
   for width,lo,hi,paint in ((.043,1.021,1.099,'bf7948'),(.024,.469,.511,'354e52'),(.12,-.7185,-.4015,'925135')):
    if i==5 and lo==.469:continue
    # Travel direction is reversed relative to the inboard rail frame.
    u,v=(j+1,j) if k else (j,j+1)
    assert np.cross(R[u,k],Y)@(F[v,k]-F[u,k])>0
    sweep(ring(F[u,k],R[u,k],width,lo,hi),ring(F[v,k],R[v,k],width,lo,hi),paint)
 if i not in (7,8):
  for k in range(2):
   for j in range(len(F)):
    if i==5 and j not in (0,1,4,7,8):continue
    if j==len(F)-2:continue
    w=.077 if j==len(F)-1 else .053
    post(j,k,w,-.206,1.112,'354e52')
    if i==3 or i==4:post(j,k,w+.008,.826,.915,'f1bb6a')
    if j==1:
     post(j,k,.088,1.075,1.134,'bf7948',.042)
     post(j,k,.062,1.133,1.405,'ffc95c05',.061)
     post(j,k,.082,1.405,1.465,'354e52',.061)
 # The original anchors remain seated in the shell. Bridge their heads to the new deck.
 bearing(np.array([435.1,164.24,-1456.47]),np.array([438.95,164.24,-1457.39]))
 a,b=F[-1];off=Y*.48+Z*.003
 quad(b,b-off,a-off,a,'644238')
 v=np.asarray(V,dtype='<f4');tri=np.asarray(T,dtype='<i4')
 assert np.allclose(v[tri[:start]],pts[t[mask]],atol=.0001,rtol=0)
 attrs=np.hstack((v,np.array(N,'<f4'),np.array(U,'<f4'),np.array(C,'u1').view('<f4'))).astype('<f4')
 assert np.isfinite(attrs[:,:10]).all()
 with (D/f'{i}.bin').open('wb') as out:
  out.write(np.array([len(v),tri.size],'<i4').tobytes());out.write(attrs.tobytes());out.write(tri.tobytes())
 print(i,len(t),len(T),start,len(v))
