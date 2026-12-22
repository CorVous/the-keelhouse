"""Flare the four tower legs at the bottom, bearing on a transverse seat under the timber."""
from pathlib import Path
import numpy as np
O=Path('Tools/ThirdVisit/Output')
def get(i):
 with open(O/'StaysSite'/f'{i}.bin','rb') as f:
  n,l=np.fromfile(f,'<i4',2)
  a=np.fromfile(f,'<f4',11*n).reshape(-1,11)
  c=a[:,10].copy().view('uint8').reshape(n,4)
  t=np.fromfile(f,'<i4',l).reshape(-1,3)
 return a[:,:3].astype(float),a[:,3:6],a[:,6:10],c,t

A,B=np.split(np.loadtxt(O/'PliesData/1.tsv'),2)


D=O/"StaysData"
D.mkdir(exist_ok=True)
Y=np.array([0.,1,0])
def unit(d):return d/np.linalg.norm(d)
def face(points,color):
 a,b,d,e=points
 normal=unit(np.cross(b-a,d-a))
 k=len(V)
 V.extend(points);N.extend([normal]*4);C.extend([list(bytes.fromhex(color+"ff"))]*4)
 T.extend([(k,k+1,k+2),(k,k+2,k+3)])
def block(at,r,u,v,w,col):
 s=np.cross(r,Y)
 ab=[]
 for side in [-1,1]:
  ab.append([at+r*u*a+Y*v*b+s*w*side for a,b in ((-1,-1),(1,-1),(1,1),(-1,1))])
 a,b=ab
 for j in range(4):face([a[j-1],a[j],b[j],b[j-1]],col)
 face(a[::-1],col);face(b,col)
for i,starts,l in [(5,[84,256,444,616],16),(6,[68,184,312,428],12)]:
 p,n,q,c,t=get(i)
 V,N,C,T=list(p),list(n),list(c),list(t)
 for k,base in enumerate(starts):
  station=[14,126][k//2]
  deck=(A[station,2:5]+B[station,2:5])/2
  post=t[base:base+l]
  ids=np.unique(post)
  assert np.all(c[ids]==[187,98,56,255])
  assert not np.isin(np.delete(t,range(base,base+l),axis=0),ids).any()
  centre=(p[ids].min(0)+p[ids].max(0))*.5;r=centre-deck;r[1]=0;r=unit(r)
  assert abs(np.dot(centre-deck,r)-2.31)<.001
  lo,hi=p[ids,1].min(),p[ids,1].max()
  def offset(y):return (.46*(hi-y)/(hi-lo))
  for idx in ids:
   V[idx]=p[idx]+offset(p[idx,1])*r
  for tri in post:
   a,b,d=[V[g] for g in tri]
   norm=unit(np.cross(b-a,d-a))
   assert norm@n[tri[0]]>.99
   for g in tri:N[g]=norm
  toe=deck+r*2.77
  if k%2==0:
   block(deck-Y*1.385,r,3.60,.225,.53,"354e52")
   block(deck-Y*1.644,r,3.675,.052,.575,"bb6238")
  block(toe-Y*1.09,r,.75,.116,.739,"bf7948")
  block(toe-Y*.88,r,.712,.105,.724,"354e52")
  if i==5:
   # Square collars sit normal to the original tower axes at the two rail heights.
   for h,w,paint in [(1.06,.065,"354e52"),(1.134,.018,"f1bb6a"),(2.96,.102,"354e52"),(3.08,.027,"bf7948")]:
    b=deck+Y*h+r*(2.31+offset(deck[1]+h))
    block(b,np.array([1.,0,0]),.535,w,.578,paint)
   for side in [-1,1]:
    s=np.cross(r,Y)
    block(toe+r*.51+side*.41*s-Y*.735,r,.071,.073,.071,"f1bb6a")
  clearance=min((V[g]-deck)@r for g in ids if V[g][1]<hi)-1.93
  assert clearance>.14
  assert all(np.array_equal(V[g],p[g]) for g in ids if p[g,1]==hi)
  print(i,station,round(clearance,3))
 v=np.asarray(V,dtype='<f4');tri=np.asarray(T,dtype='<i4')
 attrs=np.hstack((v,np.array(N,'<f4'),np.zeros((len(v),4),'<f4'),np.array(C,'u1').view('<f4'))).astype('<f4')
 assert np.isfinite(attrs[:,:10]).all()
 with (D/f'{i}.bin').open('wb') as out:
  out.write(np.array([len(v),tri.size],'<i4').tobytes());out.write(attrs.tobytes());out.write(tri.tobytes())
