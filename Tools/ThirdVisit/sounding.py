"""Lockwater sounding beds. Receiver centres follow BloomBanks.ForkBl in metres."""
from pathlib import Path
from math import sin,cos,pi,sqrt
import numpy as np
import sys
O=Path('Tools/ThirdVisit/Output')
home=O/'PitchData'
home.mkdir(exist_ok=True)
X,Y,Z=np.eye(3)
def p(x,y,z):return np.array([x,y,z],float)
def unit(a):return a/np.linalg.norm(a)
def color(a,g=1.):
 if isinstance(a,str):a=list(bytes.fromhex(a))
 return np.clip(np.array(a[:3])*g,1,255).astype(np.uint8).tolist()+[255]
red='b4532f';ox='8c3829';bronze='a4683d';yellow='eea961';steel='364749';ink='233037';green='336968';sand='f8d893'
def reset():
 global V,T,C,N,U
 V=[];T=[];C=[];N=[];U=[]
def mesh(name):
 fn=home/f'{name}{L}.bin'
 v=np.asarray(V);n=np.asarray(N)
 assert len(v)<65535 and len(n)==len(v) and np.isfinite(n).all()
 t=np.array(T)
 a,b,c=v[t].transpose(1,0,2)
 ar=np.linalg.norm(np.cross(b-a,c-a),axis=1)
 assert min(ar)>1e-7,(name,len(ar[ar<1.e-7]),np.where(ar<1e-7)[0][:5])
 with fn.open('wb') as f:
  for k,ty in [([len(V),3*len(t)],'<i'),(V,'<f'),(N,'<f'),(C,'B'),(T,'<i')]:f.write(np.asarray(k,ty).tobytes())
  if U:
   assert len(U)==len(v)
   f.write(np.asarray(U,'<f').tobytes())
 print(fn.stem,len(v),len(t))
def face(points,col):
 k=len(V);d=unit(np.cross(points[1]-points[0],points[-1]-points[0]))
 for v in points:V.append(v);N.append(d);C.append(color(col))
 for i in range(1,len(points)-1):T.append((k,k+i,k+i+1))
def wrap(a,b,col):
 for k in range(len(a)):face([a[k-1],a[k],b[k],b[k-1]],col if not callable(col) else col(k))
def box(o,a,b,c,col,end=True):
 if np.cross(a,b)@c<0:c=-c
 row=[o-a-b,o+a-b,o+a+b,o-a+b]
 u=np.array(row)-c;v=np.array(row)+c;wrap(u,v,col)
 if end:face(u[::-1],col);face(v,col)
def basis(d,r):
 d=unit(d);s=np.cross(d,r)
 if np.linalg.norm(s)<.0001:s=np.cross(d,Z if abs(d[2])<.99 else X)
 s=unit(s)
 return np.cross(s,d),s
def bar(a,b,w,h,col,ref=Y,cap=True):
 r,s=basis(b-a,ref)
 box((a+b)*.5,r*(w/2),s*(h/2),(b-a)*.5,col,cap)
def pipe(a,b,r,col,k=8,r1=None,cap=True,ref=X):
 i,j=basis(b-a,ref)
 rays=np.array([i*cos(t*2*pi/k)+j*sin(t*2*pi/k) for t in range(k)])
 u=a+r*rays;v=b+(r if r1 is None else r1)*rays
 wrap(u,v,col)
 if cap:face(u[::-1],col);face(v,col)
def loop(o,u,v,r,col,steps=14,sides=5):
 n=unit(np.cross(u,v))
 def ring(t):
  angle=t*2*pi/steps;q=o+u*cos(angle)+v*sin(angle)
  w=unit(np.cross(-u*sin(angle)+v*cos(angle),n))
  return [q+r*(n*cos(j*2*pi/sides)+w*sin(j*2*pi/sides)) for j in range(sides)]
 a=ring(0)
 for j in range(1,steps+1):
  b=ring(j%steps);wrap(a,b,col);a=b

piv=[(120,25),(133,62),(222,7),(275,57),(301,95),(113,104),(228,103),(296,-39),(162,142)]
sites=[[0,1,5,8],[2,7],[3,4,6]]
pilot='pilot' in sys.argv
base=-1.22
def rig(j,silk):
 x,z=piv[j];a=.44*sin(j*4.12)
 A=p(cos(a),0,sin(a));B=np.cross(A,Y);q=p(x,0,z)+11*A
 # The second bed is hauled out of line to leave the submerged stairs clear.
 if j==1:q-=6.2*B
 def P(x,h,z=0):return q+x*A+h*Y+z*B
 low=L==1
 toe=1.14+2.07*sin(j*3.7)
 age=max(0,(toe+.05)/3.06)
 if silk:
  for s in (-1,1):seed(j,s,age,P,A,B)
  return
 # A reinforced submerged spreader, with two copper-shod floats outboard of the throats.
 shade=['257073','913c27','286965','395163'][j%4]
 for e in (-1,1):
  zz=1.07*e
  cap=1.787 if j==5 and e==1 else 1.99
  pipe(P(-1.99,-.65,zz),P(cap,-.65,zz),.232,shade,6 if low else 12,cap=False)
  for side in (-1,1):
   end=cap if side==1 else 1.99
   pipe(P(end*side,-.65,zz),P((end+.122)*side,-.65,zz),.236,bronze,6 if low else 12,.15)
   for xx in ([1.65] if low else [1.65,.72]):
    pipe(P((xx-.059)*side,-.65,zz),P((xx+.059)*side,-.65,zz),.26,yellow,6 if low else 12)
    if not low:
     bar(P(xx*side,-.71,zz),P(xx*side,-1.31,zz),.086,.106,steel,A)
   if low:bar(P(side*1.65,-.71,zz),P(side*1.65,-1.32,zz),.095,.099,steel,A)
  bar(P(-1.82,-1.33,zz),P(1.82,-1.33,zz),.153,.16,steel)
  # Guy the raft to the submerged side of the column, with a jaw at either end.
  anchor=P(-7.98,-2.32,e*.68) if j!=1 else p(x,-2.32,z)+3.08*(A*cos(-.69+e*.186)+B*sin(-.69+e*.186))
  seat=P(-1.68,-1.34,zz)
  pipe(anchor,seat,.038,ink,5)
  if not low:
   # Anchor flange projects through the small taper of the original concrete drum.
   toward=unit(seat-anchor)
   pipe(anchor+.018*toward,anchor+.231*toward,.127,bronze,8,.116)
   pipe(anchor+(seat-anchor)*.87,seat+.018*toward,.059,bronze,7)
   pipe(P(-1.69,-1.33,zz-.135),P(-1.69,-1.33,zz+.135),.117,red,8)
  for xx in [-1.18,1.18]:
   if not low:
    bar(P(xx-e*.4,-1.34,zz),P(xx-e*.185,-1.35,0),.109,.12,bronze)
 for s in (-1,1):
  x=1.18*s
  bar(P(x,-1.35,-1.185),P(x,-1.35,1.185),.206,.173,steel)
  pipe(P(x,-1.46),P(x,base),.57,bronze,10 if low else 20,.656)
  if not low:pipe(P(x,-1.49),P(x,-1.44),.47,steel,16)
  pipe(P(x,base-.012),P(x,base+.014),.359,ink,10 if low else 20)
  # The inner diameter registers on the tine, with radial clearance for the tide.
  h=-.245+.99*age
  n=12 if low else 24
  def annulus(profile):
   rings=[]
   for r,y,co in profile:
    row=[P(x+r*cos(2*pi*k/n),y,r*sin(2*pi*k/n)) for k in range(n)]
    if rings:wrap(row,rings[-1],co)
    rings.append(row)
  annulus([(.365,base-.012,0),(.365,h-.105,steel),(.435,h-.059,bronze),(.435,h+.012,green),(.40,h+.043,yellow),(.317,h+.043,sand),(.298,h+.015,bronze),(.298,base,ink)])
  if not low:
   for m in range(4):
    t=(2*m+1)*pi/4
    pin=P(x+.37*cos(t),h+.041,.37*sin(t))
    pipe(pin,pin+.019*Y,.023,bronze,6)
  # The collar is visible through the open side of each mantle.
  if not low:
   loop(P(x,h-.071),.434*A,.434*B,.018,red,20,4)
 # Crossbar and the captive twin ballast stones below the socket centres.
 bar(P(-1.204,-1.53),P(1.204,-1.53),.135,.178,steel)
 for x in (-.71,.71):
  pipe(P(x,-1.52),P(x,-1.93),.065,bronze,6)
  pipe(P(x,-1.84),P(x,-2.21),.185,'735b43',7,.134)
 if not low:
  # Recovery handles on the outer faces of the pontoons.
  for s in (-1,1):
   loop(P(s*1.65,-.39,1.07),.096*B,Y*.113,.021,yellow,12,5)
   loop(P(s*1.65,-.39,-1.07),.096*B,Y*.113,.021,yellow,12,5)
def seed(j,s,age,P,A,B):
 # A split mantle around the bronze sleeve. The outer lip rises on the seaward side.
 n=[36,18][L];x=s*1.18
 h=-.245+.99*age
 origin=-1.246
 phase=j*2.18+s*.98
 def pt(a,t,inside,lip):
  outer=(1+cos(a)*s)*.5
  flare=(.22+.78*outer)*(.68+.22*cos(a*2+phase)+.10*sin(3*a+phase))
  peak=h-.108+(.21+age*1.85)*flare+.053*cos(5*a+phase)
  d=.62+.16*sin(t*4.6)+.027*t+.155*outer*age
  rib=cos(a*(6+j%3)+phase+2*t)
  d+=.055*rib+.032*cos(2*phase+3*a)+.013*cos(2*phase+10*a)
  d+=.087*lip-.158*inside
  y=origin+(peak-origin)*t
  if inside>.6 and t<.3:d=.496+.039*t
  d=max(d,.497+.058*(1-inside))
  dx=d*cos(a)+s*.118*age*t*t;dz=d*.84*sin(a)
  reach=sqrt(dx*dx+dz*dz)
  floor=.481+.057*(1-inside)
  ratio=max(1,floor/reach)
  return P(x+dx*ratio,y,dz*ratio),(3.88*t+.22*rib+.3*cos(a+phase),.85)
 tiles=[(0,0,0),(.11,0,0),(.36,0,0),(.62,0,0),(.86,0,0),(.946,0,.05),(.98,.05,.66),(1,.3,.6),(.979,.89,.17),(.92,1,0),(.56,1,0),(.19,1,0),(0,1,0)]
 if L:tiles=[tiles[i] for i in (0,2,4,7,9,11,12)]
 start=len(V);cells=[]
 for t,inside,lip in tiles:
  for k in range(n):
   a=2*pi*k/n
   p0,uv=pt(a,t,inside,lip)
   V.append(p0);N.append(p(0,0,0));U.append(uv)
   C.append([int(254-15*inside-21*(1-t)),int(245*inside),int(108+85*sin(phase)),255])
 for row in range(len(tiles)):
  r0=start+n*row;r1=start+n*((row+1)%len(tiles))
  for k in range(n):
   w=(k+1)%n
   for tri in [(r0+k,r1+k,r1+w),(r0+k,r1+w,r0+w)]:
    a,b,c=[V[jj] for jj in tri];normal=np.cross(b-a,c-a)
    for jj in tri:N[jj]+=normal
    T.append(tri)
 for k in range(start,len(V)):N[k]=unit(N[k])
for region,collection in enumerate(sites):
 if pilot and region:break
 for silk in [False,True]:
  for L in [0,1]:
   reset()
   for j in collection[:1] if pilot else collection:rig(j,silk)
   mesh(('Mantle' if silk else 'Cradle')+str(region)+'-')
