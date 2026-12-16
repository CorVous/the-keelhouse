from shop import *
def blend(a,b,t):return a+(b-a)*t
def smooth(t):
 t=min(1,max(0,t))
 return t*t*(3-2*t)
def flat(a):return V(a[0],0,a[2])
def front(a):return flat(a).unit()
def dist(a,b):return math.dist(flat(a),flat(b))
def atv(v,j):return V(*v[j][:3])
def profile(num,ids):
 v,t=raw(num)
 return [atv(v,t[j][k])for j,k in ids]
# Measure along the actual changing camber of the through walks.
south=profile(75,[(344,0),(344,1),(522,1)])
east=profile(80,[(629,2),(629,1),(783,1)])
north=profile(80,[(562,0),(628,0),(628,1),(782,1)])
def interp(edge,x):
 for a,b in zip(edge,edge[1:]):
  if a[0]-.0001<=x<=b[0]+.0001:return blend(a,b,(x-a[0])/(b[0]-a[0]))
 raise ValueError((x,edge))
def wharf(num,t):
 edge,x,u={17:(south,south[1][0],1.32),20:(east,east[1][0],1.27),23:(north,144.7,-1.27)}[num]
 return interp(edge,x+u*t)
centre=V(108,.62,75)
def bath(num,t,steps=64):
 d={17:Z*-1,20:X,23:Z}[num]
 u=Y.cross(d)*(-1 if num==17 else 1)
 delta=math.tau/steps
 theta=math.asin(abs(t)*1.22/7.52)
 a=math.floor(theta/delta)*delta
 r=7.52*math.cos(delta*.5)/math.cos(theta-a-delta*.5)
 return centre+d*math.sqrt(r*r-(1.22*t)**2)+u*(t*1.22)
slips={17:41,20:47,23:44}
def approach(num):
 v,t=raw(slips[num]+1)
 a=atv(v,0);b=atv(v,2)
 d=front(atv(v,3)-a)
 p=(a+b)*.5+d*.58-Y*.019
 u=Y.cross(d)
 return p,d,u
loom=V(134,.525,106);dx=V(5,0,6).unit();side=Y.cross(dx)
def points(num):
 p,d,u=approach(num)
 g=u*(-1 if num==20 else 1)
 R=[p-g*1.42,p+g*1.42]
 a=wharf(num,0);b=bath(num,0)
 if num==17:
  return [a,V(101.32,.525,51.25),*R,V(107.87,.62,63.76),b],2
 if num==20:
  return [b,V(119,.62,75),V(124,.59,72),V(129,.59,69),*R,V(145,.69,73),V(148.03,.655,78.54),a],4
 return [b,V(108,.62,86.55),V(102.15,.64,95),*R,V(105,.72,111),V(116,.56,114),V(126,.52,111.5),loom-side*3.93,loom+side*3.93,V(141,.42,99),V(144.42,.54,92),a],3
def tangent(P,k,i):
 if len(P)>12 and i in (8,9):return side
 if i in [k,k+1]:return front(P[k+1]-P[k])
 if i in [0,len(P)-1]:return front(P[min(i+1,len(P)-1)]-P[max(0,i-1)])
 return front(front(P[i]-P[i-1])+front(P[i+1]-P[i]))
def sampled(num):
 P,k=points(num);seq=[]
 for i,(a,b) in enumerate(zip(P,P[1:])):
  span=dist(a,b)
  u=tangent(P,k,i);v=tangent(P,k,i+1)
  n=round(span/.296)
  if i==k:n=10
  for j in range(n+int(i==len(P)-2)):
   t=j/n
   q=blend(a,b,smooth(t))+(u*(1-t)-v*t)*(t*(1-t)*span)
   r=flat(b-a)*(6*t*(1-t))+(u*(3*t*t-4*t+1)+v*(3*t*t-2*t))*span
   right=Y.cross(r).unit()*1.22
   seq.append((q,right,i+t))
 return seq
def section(num,j,t,far=False):
 seq=lines[num]
 p,u,q=seq[j]
 base=p+u*t
 first,last=(wharf,bath)if num==17 else(bath,wharf)
 for ix,fn in [(0,first),(-1,last)]:
  o,d,_=seq[ix];radius=dist(o,p)
  if radius>3.8:continue
  if fn==bath:
   if j in (0,len(seq)-1):return bath(num,t,32 if far else 64)
   continue
  offset=fn(num,t)-(o+d*t)
  return base+offset*(1-smooth(radius/3.8))
 return base
lines={i:sampled(i)for i in slips}
if __name__=='__main__':
 for i,S in lines.items():
  print(i,len(S),round(sum(dist(a[0],b[0])for a,b in zip(S,S[1:])),1),approach(i)[0])
  for t in [-1,0,1]:
   pts=[section(i,j,t) for j in range(len(S))]
   print(min(round(dist(p,q),3)for p,q in zip(pts,pts[1:])),round(max(abs(p[1]-q[1])/dist(p,q) for p,q in zip(pts,pts[1:])),3))
