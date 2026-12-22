"""The Last Chord. Work in metres. The point of reference is the deck above the two southern crossings."""
from pathlib import Path
from math import sin,cos,pi,sqrt
import numpy as np
import sys
O=Path('Tools/ThirdVisit/Output')
home=O/'ChordData'
home.mkdir(exist_ok=True)
X,Y,Z=np.eye(3)
def p(x,y,z):return np.array([x,y,z],float)
def unit(a):return a/np.linalg.norm(a)
def color(a,g=1.):
 if isinstance(a,str):a=list(bytes.fromhex(a))
 return np.clip(np.array(a[:3])*g,1,255).astype(np.uint8).tolist()+[255]
red='b4532f';ox='8c3829';bronze='a4683d';yellow='eea961';steel='364749';ink='233037';green='336968';sand='f8d893'
def reset():
 global V,T,C,N
 V=[];T=[];C=[];N=[]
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
def polygon(o,d,h,r,m):
 return [o+d*(r*x)+h*(m*y) for x,y in [(.81,-1),(1,-.81),(1,.81),(.81,1),(-.81,1),(-1,.81),(-1,-.81),(-.81,-1)]]
def arch(o,u,d,r,hw,dep,height,bottom,patina):
 # Follow a bent bar around the shoulder. Local section normal follows the arc.
 a=o-u*r+Y*bottom
 prev=None
 def bend(q,w,scale=1):
  nonlocal prev
  out=polygon(q,w,d,hw*scale,dep*scale)
  if prev is None:face(out[::-1],patina)
  else:wrap(prev,out,lambda k:color(patina,[.81,1.13,1,.92,.88,1.19,.89,.82][k]))
  prev=out
 bend(a,u,.64);bend(a+Y*hw*.43,u,.96);bend(a+Y*hw*.79,u)
 for t in np.linspace(0,pi,[22,14,9][L]+1):
  v=u*cos(t)-Y*sin(t)
  bend(o+Y*height-r*v,v)
 a=o+u*r+Y*bottom
 bend(a+Y*hw*.79,-u);bend(a+Y*hw*.43,-u,.96);bend(a,-u,.64)
 face(prev,patina)
def stack(o,r,h,col,k=12):
 pipe(o-Y*h*.5,o+Y*h*.5,r,col,k)
# Local crane datum, adjacent to the old inspection way
A=478
z1,z2=-2863,-2932
def post(z,lower):
 q=p(A,0,z)
 m=[16,10,7][L]
 pipe(q+lower*Y,q+Y*45,1.98,steel,m,1.11)
 for y,rad,h,c in [(lower+1.2,2.54,2.05,green),(.36,2.12,1.15,ox),(2,2.18,.31,bronze),(40,1.39,1.1,ox),(44.2,1.65,1.35,red)]:
  stack(q+y*Y,rad,h,c,m)
 if L!=2:
  for y in [4.5,19,34]:
   stack(q+y*Y,2.08-y*.018,.35,bronze,m)
  for a in [0,pi*.5,pi,1.5*pi]:
   v=X*cos(a)+Z*sin(a)
   bar(q+v*2.46+(lower+.34)*Y,q+v*1.71+(lower+4.07)*Y,.54,.42,ox)
def crane():
 # Girders sit on the two caps. Knee braces face inward.
 post(z1,-11.74);post(z2,-18.49)
 for z,sgn in [(z1,-1),(z2,1)]:
  q=p(A,45,z)
  box(q,X*2.6,Y*.55,Z*2.56,ox)
  for i in [-1,1]:
   bar(q+X*i*.91-Y*9,q+X*i*1.93+Z*sgn*9+Y*.86,.78,.87,red)
   if L<2:bar(q+X*i*.86-Y*6,q+X*i*1.22+Z*sgn*3-Y*5.64,.38,.33,steel)
 for i in [-1,1]:
  q=p(A+1.93*i,45.82,z1+2)
  bar(q,q-Z*73,.76,.59,red)
  bar(q+4.61*Y,q+4.61*Y-Z*73,.54,.43,red)
  if L<2:bar(q+.39*Y,q+.39*Y-Z*73,.16,.58,bronze)
  for j in range(16):
   a=q-Z*j*(73/16)
   bar(a,a-Z*(73/16)+4.61*Y,.28,.36,ox if j%2 else red,X,False)
   if L==0:bar(a+Y*4.61,a-Z*(73/16),.153,.188,bronze,X,False)
  for j in range(17):
   a=q-Z*j*(73/16)
   bar(a,a+4.61*Y,.27,.32,red,X,False)
   if i==1:
    bar(a,a-X*3.86,.44,.43,steel,Z,False)
    bar(a+4.61*Y,a-X*3.86+Y*4.61,.36,.34,red,Z,False)
   if L==0:
    for h in (0,4.61):
     box(a+Y*h+X*i*.329,X*.047,Y*.53,Z*.54,ox)
     for v in [-1,1]:
      bolt=a+Y*h+X*i*.371+Z*v*.28
      pipe(bolt,bolt+X*i*.086,.09,bronze,6)
forks=[(-2875,5.25,24.6,.61),(-2897,4.58,19.7,.28),(-2919,3.8,15.1,.45)]
def fork(index,record):
 z,r,h,angle=forks[index]
 q=p(A,0,z);u=X*sin(angle)+Z*cos(angle);d=np.cross(Y,u)
 # u cross d = Y. Large cast shoulders, hollow eyes, paired slings and sliding block.
 w=.20*r
 arch(q,u,d,r,w,.86*w,h,-1.92 if index!=1 else -.96,['996444','805137','ad7743'][index])
 for s in (-1,1):
  a=q+u*s*r
  if L!=2:
   for y in [2.6,h*.68,h-.8]:
    rows=[polygon(a+Y*(y+j),u,d,w*1.065,w*.928) for j in [-.126,.126]]
    wrap(rows[0],rows[1],bronze)
 base=q+Y*(h+r+w)
 apex=q+Y*40.2
 loop(base+Y*.74,u*1.08,Y*1.25,.294,bronze,14 if L==0 else 9,6)
 pipe(base-Y*.32,base+Y*.35,1.33,steel,10,.87)
 loop(apex+Y*.42,d*.62,Y*.81,.19,yellow,12,5)
 for s in (-1,1):
  foot=base+u*s*1.018+Y*.88
  hook=apex+d*s*.59+Y*.17
  pipe(foot,hook,.132,ink,6 if L==0 else 4)
  if L==0:
   for t in np.linspace(.05,.95,int(np.linalg.norm(hook-foot)/.84)):
    a=foot+t*(hook-foot)
    pipe(a-Y*.069,a+Y*.069,.196,bronze,6)
  box(apex+Y*2.16+X*s*.874,X*.15,Y*1.57,Z*1.27,ox)
 box(apex+Y*.72,X*1.01,Y*.32,Z*1.14,steel)
 for off in [-1,1]:pipe(apex+Y*2.16+Z*off*.85,apex+Y*5.9+Z*off*.85,.096,ink,5)
 pipe(apex-X*1.21+Y*2.5,apex+X*1.21+Y*2.5,1.19,bronze,14 if L==0 else 8)
 pipe(apex-X*1.45+Y*2.5,apex+X*1.45+Y*2.5,.43,steel,8)
 box(q+Y*45.38,X*2.37,Y*.46,Z*1.75,steel)
 for s in [-1,1]:
  box(q+Y*46.1+X*1.39*s,X*.34,Y*.62,Z*1.53,bronze)
  if L==0:
   for side in [-1,1]:
    a=q+Y*46.49+Z*side*1.14
    pipe(a+X*s*1.42,a+X*s*2.18,.47,ink,10)
 if record:print('lifting eye',index,base)

# Fluted oyster growth. The two sides meet across a turned, rolled edge.
def fan(o,height,r,phase,spread,turn=1):
 na,nb=[(108,20),(50,10),(26,6)][L];k=len(V)
 def vertex(t,j):
  b=2*j/na-1
  a=phase+spread*b+turn*(.95*t+.26*sin(t*4.5))
  fold=cos(15*pi*b+1.35*sin(6*b)+t)
  lobe=cos(3*pi*b+phase)
  tip=(1-.21*b*b+.039*lobe+.006*fold+.017*sin(17*b))
  s=t*tip
  zeta=1.45*s**2-.45*s**4
  reach=.46+r*(.055+(.86+.085*cos(5*b+phase))*zeta)
  dr=(.026*fold+.053*lobe+.025*sin(11*b))*r*(s+.02)
  ht=height*(s+.028*s*sin(7*b+phase)+.008*s*fold)
  ridge=.13*sin(2*pi*s*4.6)+.035*cos(61*s)
  return o+Y*ht,(X*cos(a)+Z*sin(a)),reach+dr+ridge*s,fold,lobe
 path=[(i/nb,-1) for i in range(nb+1)]+[(1.015,0)]+[(i/nb,1) for i in range(nb,-1,-1)]
 for row,(t,side) in enumerate(path):
  for j in range(na+1):
   a,rad,d,f,g=vertex(t,j)
   w=(.066+.57*(1-t)**1.6 if t<1 else .066)
   v=a+rad*(d+w*side)
   col=('ffe1a3' if side==0 else 'fff9d9' if t>.94 else 'ffd2ae' if t>.79 else 'eccdc3' if t>.55 else 'bdaca4' if t>.25 else '718f83')
   V.append(v);C.append(color(col,(.94+.067*f+.064*g+.055*sin(27*t))*(1 if side<0 else .84)));N.append(np.zeros(3))
   if row and j:
    h=len(V)-1;c=h-na-1
    T.extend([(h,c-1,c),(h,h-1,c-1)])
 # Close the sides and foot. Smooth the body only.
 end=len(V)
 for j in [0,na]:
  for i in range(nb):
   a=k+j+i*(na+1);b=k+j+(2*nb+2-i)*(na+1)
   pts=[V[a],V[b],V[b-na-1],V[a+na+1]]
   face(pts if j==0 else pts[::-1],'ffe6ba')
  face([V[a+na+1],V[a+2*(na+1)],V[b-na-1]][::1 if j==0 else -1],'fff4cf')
 for i in range(na):
  a=k+i;b=a+(2*nb+2)*(na+1)
  face([V[b],V[b+1],V[a+1],V[a]],'928173')
 ids=np.asarray(T);ids=ids[(ids[:,0]>=k)&(ids[:,0]<end)]-k
 verts=np.array(V[k:end]);a,b,c=verts[ids].transpose(1,0,2)
 nm=np.zeros_like(verts)
 for j in range(3):np.add.at(nm,ids[:,j],np.cross(b-a,c-a))
 N[k:end]=list(nm/np.linalg.norm(nm,axis=1)[:,None])
def bloom():
 o=p(A,-2.45,-2875)+5.25*(X*sin(.61)+Z*cos(.61))
 for args in [(15.9,5.4,-.36,1.53),(12.1,6.55,.62,1.47),(8.1,5.3,-.41,1.28),(14.1,5.1,2.41,1.53),(10.2,5.6,3.37,1.26)]:
  fan(o,*args)
 o=p(A,-2.3,-2875)-5.25*(X*sin(.61)+Z*cos(.61))
 for args in [(8.3,4.55,1.1,1.44),(6.1,5,-.82,1.65),(5.2,4,3.2,1.36)]:fan(o,*args,-1)

# Cut a single bay out of the two-tier handropes. Preserve all the decking and each post.
north=[p(487.5663,9.244849,-2850.7498),p(489.5224,9.5872,-2850.5479),p(491.3763,9.915732,-2850.3872)]
south=[p(486.6135,5.987813,-2944.946),p(488.6133,6.2313,-2944.5217),p(490.5496,6.474428,-2944.1426)]
def read(j):
 import struct
 f=(O/f'ChordLand/M{j}.bin').open('rb')
 n,k=struct.unpack('<ii',f.read(8))
 v=np.fromfile(f,'<f',n*3).reshape(-1,3)
 s=f.seek(0,2)-8-24*n-4*k
 f.seek(8+12*n if j==1 else 8+24*n+4*n)
 t=np.fromfile(f,'<i',k).reshape(-1,3)
 return v,t

def portals():
 for j,num in [(0,8),(1,8),(2,6),(4,150),(5,62),(7,8),(8,6),(10,150),(11,62)]:
  v,t=read(j);a,b,c=north if j<7 else south
  def delta(v):
   x,y,z=v.T
   f=(x-a[0])/(c[0]-a[0])
   return f,y-a[1]-f*(c[1]-a[1]),z-a[2]-f*(c[2]-a[2])
  f,y,z=delta(v[t].mean(1))
  inside=(f>.035)&(f<.965)&(y>.27)&(y<.93)&(abs(z)<.13)
  assert inside.sum()==num,(j,inside.sum())
  np.where(inside)[0].astype('<i').tofile(home/f'cut{j}.bin')
portals()

def mix(a,b,t):return a+(b-a)*t
def smooth(x):
 x=min(1,max(x,0));return x*x*(3-2*x)
def row(j):
 t=j/32
 if j==0:return np.array(north)
 if j==32:return np.array(south)
 broad=smooth((j-6)/4)*smooth((15-j)/3)
 x=489.5224+1.65*smooth(j/5)-.91*smooth((j-16)/7)-1.65*smooth((j-26)/6)
 y=9.5872-1.48*smooth(j/8)-1.8759*smooth((j-15)/17)
 z=mix(north[1][2],south[1][2],t)
 cross=.329*(1-smooth(j/3))+.243*smooth((j-29)/3)
 q=p(x,y,z);r=p(1.66,cross,0)
 return np.array([q-r-X*broad*3.42,q,q+r])
def walk(hit):
 rows=[row(j) for j in range(33)]
 if hit:
  with (home/'route.tsv').open('w') as f:
   for r in rows:f.write(' '.join(map(str,r[1]))+'\n')
 def skin(a,b):
  for i in range(2):face([a[i],a[i+1],b[i+1],b[i]],'55392a')
 wood='805039';tan='b4784d'
 for j,(a,b) in enumerate(zip(rows,rows[1:])):
  skin(a,b)
  if L==2:C[-8:]=[color('b7835b')]*8
  if hit:continue
  down=Y*.364
  skin((a-down)[::-1],(b-down)[::-1])
  if L<2:
   count=[12,6][L]
   for k in range(count):
    left=mix(a,b,(k+.017)/count)+Y*.021;right=mix(a,b,(k+.98)/count)+Y*.021
    shade=color('c18e60',.86+.12*cos(j*6.77+k*41.16)+.05*sin(j*5.67+k*2.65))
    for i in range(2):
     face([left[i],left[i+1],right[i+1],right[i]],shade)
     if L==0:
      for y in [left,right]:
       r=[y[i],y[i+1],y[i+1]-Y*.022,y[i]-Y*.022]
       face(r if y is right else r[::-1],wood)

  for i in [0,2]:
   h=a[i];e=b[i]
   side=-1 if i==0 else 1
   f=[h,e,e-down,h-down]
   face(f if i==0 else f[::-1],wood)
   bar(h-Y*.305,e-Y*.305,.17,.24,steel)
   for y in [.42,1.013]:
    if y<.6 and L==2:continue
    bar(h+Y*y,e+Y*y,.066 if y>.6 else .039,.08 if y>.6 else .038,bronze if y>.6 else steel,cap=False)
   if j==0:continue
   pipe(h-Y*.48,h+Y*1.07,.083,steel,[8,6,4][L])
   if L==0:
    for hh in [.067,.93]:stack(h+Y*hh,.113,.086,bronze,8)
    stack(h+Y*1.073,.094,.052,yellow,8)
  if j in [2,6,9,12,15,19,23,27,30]:
   mid=(a[0]+a[2])*.5
   for i in [0,2]:
    v=mix(mid,a[i],.85);u=p(v[0],-.92,v[2])
    pipe(u,v-Y*.23,.21,wood,[9,7,5][L])
    stack(u+Y*.78,.38,1.27,steel,8)
    stack(u+Y*1.22,.399,.132,red,8)
    bar(v-Y*2.37,mix(mid,a[2-i],.51)-Y*.5,.168,.19,tan)
   bar(a[0]-Y*.46,a[2]-Y*.46,.27,.35,steel)
   box(p(mid[0],-.49,mid[2]),X*((a[2,0]-a[0,0])*.5+.17),Y*.688,Z*1.13,green)

# A leached rib with a pair of deep grooves where the casting once sat.
def cast():
 o=p(452,0,-2916);u=Z;d=X
 k=len(V);h=16.7;r=5.25
 size=[26,15,9][L]
 sweep=[(0,y) for y in np.linspace(-10,h,size+1)]+[(t,h) for t in np.linspace(0,pi,size+1)[1:]]+[(pi,y) for y in np.linspace(h,-10,size+1)[1:]]
 profile=[(-1.45,1.65),(-1.13,1.87),(-.96,1.32),(-.9,.48),(-.82,-.53),(-.68,-.78),(0,-.89),(.68,-.78),(.82,-.53),(.9,.5),(.96,1.27),(1.17,1.83),(1.45,1.68),(1.87,.72),(2.13,-.19),(1.89,-1.23),(1.27,-2.12),(.28,-2.38),(-1.26,-2.24),(-1.93,-1.12),(-2.11,.22),(-1.8,1.14)]
 prev=None
 for j,(t,y) in enumerate(sweep):
  side=-u*cos(t)+Y*sin(t);q=o+Y*y+r*side
  ring=[]
  for i,(x,z) in enumerate(profile):
   a=(j/size)*2.4
   f=(sin(a*5)+.2*sin(a*17)+.35*cos(i*1.31+a*4))*(.085 if 2<=i<=10 else .26)
   ring.append(q+side*x*(1+f)+d*(z+f))
  if prev is None:face(ring[::-1],'73624b')
  else:wrap(prev,ring,lambda i:'82645e' if i in range(3,11) else 'ffe5aa' if i in [1,2,11,12] else 'dbc2b2')
  prev=ring
 face(prev,'73624b')
 for s in [-1,1]:
  a=o+u*r*s-Y*3
  fan(a,14,8.1,1.95*s,1.15,s)
  fan(a,10,7.2,1.33*s,1.5,s)
  fan(a+Y*11,11.7,6.9,2.42*s,1.13,s)
  fan(a+Y*18,9.9 if s<0 else 13.2,6.1,2.27*s,1.04,s)
def station(o,part):
 # The hand instrument is mounted in two shaped cleats on the sample bench.
 u=Z;d=X
 if part=='Tools':
  for j in [-1,1]:
   for s in [-1,1]:
    a=o+u*1.28*j+d*s*.333
    bar(a-Y*.078,a-Y*.99,.108,.108,'78412a',X)
    box(a-Y*.855,X*.07,Y*.08,Z*.07,steel)
   bar(o+u*1.28*j+X*.398-Y*.14,o+u*1.28*j-X*.398-Y*.14,.14,.14,steel)
   bar(o+X*j*.334-Y*.24-u*1.29,o+X*j*.334-Y*.24+u*1.29,.11,.083,bronze)
  for k in range(4):box(o+X*(k-1.5)*.214-Y*.054,X*.105,Y*.054,Z*1.46,['925135','ac714a','955533','bd8052'][k])
  a=o+Y*.21+Z*.52
  for x in [-.81,-.13]:
   at=o+Z*(x+.52)
   box(at+Y*.074,X*.25,Y*.074,Z*.063,red)
   for j in [-1,1]:box(at+Y*.146+X*j*.216,X*.039,Y*.073,Z*.062,bronze)
  # Rotate only these fork vertices about the x axis so that the bent end lies flat.
  k=len(V)
  arch(a,X,-Z,.123,.053,.061,.04,-1.02,'b8804b')
  for i in range(k,len(V)):
   for v,centre in [(V,a),(N,0*X)]:
    x,y,z=v[i]-centre;v[i]=centre+p(x,-z,y)
  pipe(a+Z*.17,a+Z*.61,.041,bronze,10,.03)
  pipe(a+Z*.53,a+Z*.67,.07,steel,10)
  pipe(a+Z*.62,a+Z*.71,.075,yellow,10,.06)
  for s in [-1,1]:
   box(a+X*s*.123-Z*.91,X*.06,Y*.068,Z*.047,steel)
  # Rope creel with splayed staves and a doubled rim.
  b=o-u*.978
  n=[18,12,9][L]
  pipe(b,b+Y*.046,.282,'6b3a23',n)
  for j in range(n):
   v=X*cos(2*pi*j/n)+Z*sin(2*pi*j/n)
   bar(b+v*.26,b+Y*.306+v*.332,.032,.04,bronze,v)
  for j in range([9,5,3][L]):
   t=j/([9,5,3][L]-1)
   r=.26+.073*t
   loop(b+Y*(.034+.263*t),X*r,Z*r,.016 if L==0 else .026,'dfa461' if j%2 else '9d5b35',n,5)
  # A red line running out through the bored samples and over the lip.
  a=b+Y*.279;cord='e72e19'
  line=[a-X*.29+Y*.003,a+X*.24,a+X*.333+Y*.06,a+X*.366-Y*.04,a+X*.38-Y*.238,a+X*.375+Z*.18-Y*.256,a+X*.313+Z*.276-Y*.257,a+X*.312+Z*.356-Y*.257]
  for i,j in zip(line,line[1:]):pipe(i,j,.018,cord,7)
  if L==0:
   for i in range(3):loop(b+Y*(.015+i*.0286)+X*.296+Z*.44,X*.092,Z*.083,.014,cord,15,5)
  # Thin cage around amber glass.
  c=o-X*.21+Z*1.238
  stack(c+Y*.036,.139,.072,steel)
  stack(c+Y*.211,.09,.28,'ffc75d',10)
  pipe(c+Y*.346,c+Y*.44,.152,bronze,10,.049)
  for v in [X,-X,Z,-Z]:pipe(c+.106*v+Y*.063,c+.106*v+Y*.358,.012,ink,5)
  loop(c+Y*.453,Z*.081,Y*.105,.014,bronze,10,5)
 else:
  b=o-u*.978
  for j,(x,y,z,r) in enumerate([(-.136,.278,0,.132),(.138,.278,0,.123),(.0,.244,.197,.103),(-.023,.231,-.201,.098),(-.038,.414,-.121,.103)]):
   pearl(b+p(x,y,z),r,X if j<2 else unit(p(1,.8*j,-.36)),j)
def pearl(a,r,ax,index):
 v,w=basis(ax,Y);n=[17,11,8][L]
 prev=None
 for t in np.linspace(.22,pi-.22,[13,8,5][L]):
  ring=[a-ax*r*cos(t)+r*sin(t)*(v*cos(j*2*pi/n)+w*sin(j*2*pi/n))*(1+.04*cos(6*j*2*pi/n+t+index)) for j in range(n)]
  if prev is None:first=ring
  else:wrap(prev,ring,'fff6cb' if t>1.73 else 'd3be9a')
  prev=ring
 wrap(prev,first,'694431')

def strand(o,loft):
 # The menders thread their measures, the nursery suspends the first cutting.
 line='ec311b'
 if loft:
  box(o+Y*.018,X*.339,Y*.018,Z*.152,'205358')
  a=o+Y*.109-Z*.062
  for j in range(4):
   pearl(a+X*(j-1.5)*.146,.071,X,j)
  pipe(a-X*.32,a+X*.299,.011,line,7)
  last=a+X*.299
  for b in [o+p(.314,.125,.064),o+p(.385,.208,.218),o+p(.386,.243,.347)]:
   pipe(last,b,.012,line,7);last=b
  for i in range(4):
   loop(o+p(.253,.218+.029*i,.347),X*.134,Z*.134,.014,line,[17,11,8][L],5)
  for j in [-1,1]:
   b=o+X*.314*j
   box(b+Y*.078-Z*.062,X*.017,Y*.057,Z*.057,bronze)
   pipe(b+Y*.068+Z*.11,b+Y*.068-Z*.015,.026,steel,6)
   loop(b+Y*.068+Z*.12,X*.045,Y*.046,.008,yellow,9,4)
 else:
  box(o+Y*.03,X*.494,Y*.03,Z*.231,'603b28')
  for s in [-1,1]:
   a=o+X*s*.439
   pipe(a+Y*.052,a+Y*.56,.032,green,8)
   stack(a+Y*.534,.043,.046,yellow,8)
   stack(a+Y*.436,.045,.078,line,8)
   for i in [-1,1]:bar(a+Z*.19*i+Y*.054,a+Y*.229,.027,.026,bronze)
  a=o+Y*.436
  pipe(a-X*.438,a+X*.438,.014,line,7)
  for j in [-1,0,1]:
   q=o+X*j*.268
   pearl(q+Y*.436,.111,X,j)
   stack(q+Y*.105,.119,.089,green,10)
   stack(q+Y*.146,.133,.029,bronze,10)
   stack(q+Y*.16,.117,.008,'463025',10)
   if j==-1:continue
   pipe(q+Y*.16,q+Y*.333,.017,'ba8751',6)
   for i in range(2+2*j):
    r=X*cos(i*2.4)+Z*sin(i*2.4)
    b=q+Y*(.19+.025*i)
    pipe(b,b+r*.105+Y*.038,.028,'8eae50',5,.004)

for L in range(3):
 reset();crane()
 for i in range(3):fork(i,L==0)
 mesh('Rig')
 reset();bloom();mesh('Bloom')

 reset();walk(False);mesh('Landing')
 if L==0:reset();walk(True);mesh('Walk')

 reset();cast();mesh('Cast')
 for name in ['Tools','Samples']:
  reset();station(p(486.7,9.0482,-2883.1),name);mesh(name)

 for loft in [True,False]:
  reset();strand(p(439.057,154.88,-1506.63) if loft else p(640.41,104.805,-945.148),loft)
  mesh('Threading' if loft else 'Seed')

