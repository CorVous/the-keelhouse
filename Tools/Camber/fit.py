from common import *
from math import hypot
def pos(q):return V(*q[:3])
def lerp(a,b,t):
 c=bytes(round(x+(y-x)*t)for x,y in zip(a[6],b[6]))
 return tuple(x+(y-x)*t for x,y in zip(a[:6],b[:6]))+(c,)+tuple(x+(y-x)*t for x,y in zip(a[7:],b[7:]))
def split(poly,axis):
 left=[];right=[]
 for j,q in enumerate(poly):
  p=poly[j-1];a,b=axis(p),axis(q)
  if abs(a)<.00002:a=0.
  if abs(b)<.00002:b=0.
  if a*b<0:
   u=lerp(p,q,a/(a-b))
   left.append(u);right.append(u)
  if b<=0:left.append(q)
  if b>=0:right.append(q)
 return left,right
def append(body,poly):
 if len(poly)<3:return
 k=len(body.v)
 body.v.extend(poly)
 for j in range(1,len(poly)-1):
  a,b,c=map(pos,(poly[0],poly[j],poly[j+1]))
  n=(b-a).cross(c-a)
  if n.dot(n)>1e-13:body.t.append((k,k+j,k+j+1))
def orchard(i):
 # Cut the tile surface along the two quads in the lower landing.
 v,t=raw(i);b=Body();b.v=v.copy()
 w,u=raw(i//10*10)
 y=w[u[28][0]][1]
 cuts=[]
 for a in (28,29,36,37):
  pts=[pos(w[k])for k in u[a]]
  for k,p in enumerate(pts):
   if abs(p[0]-(-269.65-(i//10-10)*10))<.001:
    pts[k]=V(p[0],y,p[2])
  cuts.append(pts)
 area=0
 for tri in t:
  pts=[v[j]for j in tri]
  if max(abs(p[1]-y)for p in pts)>.0001:
   b.t.append(tri);continue
  stack=[pts]
  for cut in cuts:
   remain=[]
   for poly in stack:
    trial=poly;rest=[]
    for k,p in enumerate(cut):
     n=(p-cut[k-1]).cross(Y).unit()
     if n.dot(cut[(k+1)%3]-p)>0:n=n*-1
     trial,other=split(trial,lambda q:n.dot(pos(q)-p))
     if len(other)>=3:rest.append(other)
     if len(trial)<3:break
    if len(trial)>=3:
     remain.extend(rest)
     for l in range(2,len(trial)):area+=abs((pos(trial[l-1])-pos(trial[0])).cross(pos(trial[l])-pos(trial[0]))[1])*.5
    else:remain.append(poly)
   stack=remain
  for poly in stack:append(b,poly)
 print('Inlaid area',i,area)
 assert 11<area<18
 b.save(i)
def fit(i):
 if i in [103,105,113,115]:return orchard(i)
 v,t=raw(i)
 fruit=i//10 in (10,11)
 # Seat the lower landing on the tile level. Trim the upper timber at the stone edge.
 if fruit:
  x=-269.65-10*(i//10-10);y=60.088+4.25*(i//10-10)
  def level(q):
   if abs(q[0]-x)<.001 and abs(q[2]+1110)<1.41:
    return (q[0],q[1]-.033,*q[2:])
   if abs(q[0]-x+4.436)<.001 and q[1]>y+3:return (round(x-4.35),*q[1:])
   return q
  v=[level(q)for q in v]
  if i%10==0:t=[a for k,a in enumerate(t)if k not in (36,37)]
 b=Body()
 # A change of slope dh is spread symmetrically over a length 2r.
 # Integral of the linear change in slope gives a quadratic offset.
 regions=[]
 for j,a,l,A,B,C,E,d,g,h in patches(i):
  if j in (31,32):continue
  m=(A+B)*.5
  R=min(.70,.236/abs(h-g))
  if 140<=i<170:R=.42
  if j==0:R=.92
  regions.append((m,d,g,h,R,math.dist(A,B)*.5))
 def warp(q):
  x,y,z=q[:3]
  for m,d,g,h,R,w in regions:
   dx=x-m[0];dz=z-m[2]
   u=dx*d[0]+dz*d[2]
   if abs(u)>=R or abs(dx*d[2]-dz*d[0])>w+.62:continue
   depth=y-m[1]-u*(g if u<0 else h)
   if abs(depth)>.24:continue
   change=(h-g)*(R-abs(u))**2/(4*R)
   # At the South draw the gallery already occupies the flat side.
   # Complete the grade change on the approach so its boards stay above the crossing.
   if i<10:
    t=max(0,min(1,1+u/R))
    change=g*R*t*t*(1-t)
   y+=change
   # Shear normals by the derivative of the offset, retaining authored splits.
   if abs(u)>.0001 and abs(q[4])>.5:
    deriv=-(1 if u>0 else -1)*(h-g)*(R-abs(u))/(2*R)
    if i<10:deriv=g*t*(2-3*t) if u<0 else 0
    n=(V(*q[3:6])-d*(q[4]*deriv)).unit()
    return (x,y,z,*n,*q[6:])
   return (x,y,z,*q[3:])
  return q
 b.v=list(map(warp,v))
 for indices in t:
  pts=[v[k]for k in indices]
  stack=[pts]
  for m,d,g,h,R,w in regions:
   if all(abs(q[1]-m[1])>.65 for q in pts):continue
   if all(abs(q[0]-m[0])>w+1 for q in pts)or all(abs(q[2]-m[2])>w+1 for q in pts):continue
   dist=lambda q:(q[0]-m[0])*d[0]+(q[2]-m[2])*d[2]
   vals=[dist(q)for q in pts]
   if min(vals)>=R or max(vals)<=-R or max(vals)-min(vals)<.115:continue
   if not any(abs(dist(q))<R+.22 and abs(q[1]-m[1]-dist(q)*(g if dist(q)<0 else h))<.23 for q in pts):continue
   if i%10==3 and max(vals)-min(vals)<.44:continue
   count=15 if i<10 else 6
   for s in range(-count,count+1):
    u=R*s/count
    if min(vals)+.0002>=u or max(vals)-.0002<=u:continue
    nxt=[]
    for poly in stack:
     if min(map(dist,poly))<u-.0002 and max(map(dist,poly))>u+.0002:
      nxt.extend(split(poly,lambda p:dist(p)-u))
     else:nxt.append(poly)
    stack=nxt
  if len(stack)==1:b.t.append(indices)
  else:
   for poly in stack:append(b,list(map(warp,poly)))
 b.save(i)
if __name__=='__main__':
 for i in range(0,180,10):
  for k in [i,i+1,i+3,i+5]:
   if (D/f'{k}.raw').exists():fit(k)
