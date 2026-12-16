from datum import *
from math import hypot
@lru_cache(None)
def mount(n):
 v,t=raw(n+1)
 return local(n,pt(v[8]))[0]
@lru_cache(None)
def seam(n):
 # Subdivide the edge until the actual pier corner and any clipping
 # from the adjacent lane are reproduced within a millimetre.
 def rec(a,b):
  mid=(a+b)/2
  pa=edge(n,a);pb=edge(n,b);pm=edge(n,mid)
  if b-a<.002 or (b-a<.30 and abs(pa[0]+pb[0]-2*pm[0])<.0015 and abs(pa[1]+pb[1]-2*pm[1])<.001):return [a]
  return rec(a,mid)+rec(mid,b)
 return rec(-1.14,1.14)+[1.14]
@lru_cache(None)
def crest(n):return max(mount(n),max(edge(n,k)[0] for k in seam(n))+.95)
@lru_cache(None)
def height(n):return edge(n,0)[1]+(.003 if n in road else 0)
def h(n,x,k=0):
 a=crest(n);y=height(n)
 if x<a:
  start,dy=edge(n,k)
  t=min(1,max(0,(x-start)/(a-start)))
  return y+(dy-y)*(1-t*t*(3-2*t))
 return y-(y+2.931)*ease(x-a,mount(n)+10.6-a,.62)
def floor(n,x,k,y=0):
 o,d,u=axes(n)
 return flat(o)+d*x+u*k+Y*(h(n,x,k)+y)
def clean_kerbs(i):
 m=Body();v,t=raw(i)
 j0=i if i in road.values()else i-1 if i-1 in road.values()else i-2
 if i==j0+1:
  v0,t0=raw(j0)
  assert t0==t
 else:v0=v
 m.v=v.copy()
 targets=[n for n,k in road.items()if k==j0]
 if j0==326:targets+=[242]
 removed=Counter();ends={}
 for tri in t:
  c=v0[tri[0]][6].hex()[:6]
  clip=False
  if c in ('d59141','fff8db','2a6661'):
   for n in targets:
    pts=[local(n,pt(v[a]))for a in tri]
    if min(q[1]for q in pts)>1.225 or max(q[1]for q in pts)<-1.225:continue
    x=sum(q[0]for q in pts)/3
    if n==242:
     if not 1.4<x<4.8:continue
    elif not -.52<x<3.4:continue
    if c!='d59141'and n!=260:continue
    removed[n,c]+=1
    clip=True
    if c!='d59141':break
    for sign in (-1,1):
     poly=[]
     for a,b in zip(pts[-1:]+pts[:-1],pts):
      ia=a[1]*sign>=1.225;ib=b[1]*sign>=1.225
      if ia!=ib:poly.append(a+(b-a)*((sign*1.225-a[1])/(b[1]-a[1])))
      if ib:poly.append(b)
     if i==j0 and len(poly)>2:
      for q in poly:
       if abs(q[1]-1.225*sign)<.0001:ends.setdefault((n,sign),[]).append(q)
     poly=[pos(n,x,k,y-axes(n)[0][1])for x,k,y in poly]
     if len(poly)>2:m.face(poly,c)
    break
  if not clip:m.t.append(tri)
 # Caps close both cut ends of each hand-width kerb.
 for (n,sign),points in ends.items():
  o,d,u=axes(n)
  p=centre(points)
  w,_,z=dims(points)
  a=pos(n,p[0],p[1],p[2]-o[1])
  m.box(a,d*(w*.5+.012),Y*(z*.5+.013),u*.024,'225d5c')
  m.box(a-u*(sign*.025),d*(w*.31),Y*(z*.395),u*.009,gold)
 print(i,removed)
 if removed:m.save(i)
 else:print('skip',i)
def pier(i):
 m=Body();v,t=raw(i);m.v=v.copy();m.t=t
 for n in deck:
  if deck[n]!=i:continue
  o,d,u=axes(n)
  count=0
  for j,p in enumerate(v):
   if abs(p[1]-height(n)+.011)>.0002:continue
   if math.dist(flat(o),flat(pt(p)))>(4 if n==215 else 9.8):continue
   m.v[j]=(p[0],height(n),p[2],*p[3:]);count+=1
  print(n,count)
  assert count==14,(n,count)
 m.save(i)
if __name__=='__main__':
 for n in ids:print(n,round(height(n),4),round(crest(n),3),len(seam(n)))
 for i in set(deck.values()):pier(i)
 for j in sorted(set(road.values())):
  for i in range(j,j+3):clean_kerbs(i)
