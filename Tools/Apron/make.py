# Mesh and grouping primitives adapted from the White Beds in Tools/Holdfast.
import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Apron')
D=shop.D=root/'Output'
def table(name):return [row.split('\t')for row in (D/(name+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
from math import sin,cos,tau,pi
def mix(a,b,t):return a+(b-a)*t
class Mesh:
 def __init__(self):
  self.p=[];self.t=[]
 def loop(self,points,color):
  n=len(self.p)
  for i,v in enumerate(points):
   c=color[i]if isinstance(color,list)else color
   if len(c)==6:
    depth=max(0,min(1,(-v[1]-1)/21))
    shade=(.98-.22*depth,.99-.11*depth,1-.035*depth)
    color4=bytes([round(x*y)for x,y in zip(bytes.fromhex(c),shade)]+[255])
   else:color4=bytes.fromhex(c)
   self.p.append((*v,color4))
  return list(range(n,len(self.p)))
 def strip(self,s,t):
  for i in range(len(s)):
   self.t.extend([(s[i-1],s[i],t[i]),(s[i-1],t[i],t[i-1])])
 def cap(self,s):
  self.t.extend((s[0],s[j-1],s[j])for j in range(2,len(s)))
 def write(self,k):
  assert self.p and self.t
  with (D/(k+'.dat')).open('wb')as f:
   f.write(struct.pack('<2i',len(self.p),len(self.t)*3))
   for v in self.p:f.write(struct.pack('<3f4s',*v))
   for t in self.t:f.write(struct.pack('<3i',*t))
def rod(m,a,b,r,c,n=7,r2=None,cc=None):
 # Ring coordinates follow a right-handed frame about the axis.
 d=(b-a).unit();u=d.cross(Y if abs(d[1])<.97 else X).unit();v=d.cross(u)
 radial=[u*cos(tau*i/n)+v*sin(tau*i/n)for i in range(n)]
 x=m.loop([a+q*r for q in radial],c);y=m.loop([b+q*(r2 or r)for q in radial],cc or c)
 m.strip(x,y);m.cap(x[::-1]);m.cap(y)


def cube(m,p,a,b,c,colour):
 for _ in range(3):
  for s in (1,-1):
   v=p+c*s
   t=m.loop([v-a-b,v+a-b,v+a+b,v-a+b],colour)
   m.cap(t if a.cross(b).dot(c)*s>0 else t[::-1])
  a,b,c=b,c,a


from pathlib import Path
import struct,math
D=Path('Tools/Apron/Output')
def geo(id):
 b=(D/f'{id}.bin').read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f',b[8:8+n*12])),list(struct.iter_unpack('<3i',b[8+n*12:]))
def rim(i):
 u=i/96
 return 51+958*u,3330+208*u*(1-u)+(13*math.sin(30*u)+5*math.sin(55*u)+24*math.sin(13*u))*math.sin(math.pi*u)

from collections import defaultdict
def field(*ids):
 bins=defaultdict(list)
 for id in ids:
  p,t=geo(id)
  for a,b,c in t:
   (x,y,z),(u,v,w),(l,m,n)=p[a],p[b],p[c]
   if max(z,w,n)<3230 or min(z,w,n)>3450 or max(x,u,l)<0 or min(x,u,l)>1100:continue
   det=(u-x)*(n-z)-(w-z)*(l-x)
   if abs(det)<1e-6:continue
   for i in range(int(max(0,min(x,u,l))//10),int(min(1100,max(x,u,l))//10)+1):
    for j in range(int(max(3230,min(z,w,n))//10),int(min(3450,max(z,w,n))//10)+1):
     bins[i,j].append((x,y,z,u-x,v-y,w-z,l-x,m-y,n-z,det))
 def f(X,Z):
  top=-999
  for x,y,z,u,v,w,l,m,n,det in bins[int(X//10),int(Z//10)]:
   r=((X-x)*n-(Z-z)*l)/det;s=((Z-z)*u-(X-x)*w)/det
   if r>=-1e-6 and s>=-1e-6 and r+s<=1.000001:top=max(top,y+v*r+m*s)
  return top
 return f
bed=field(77702001000002,431872555)
deck=field(784589751,1264024936)
def posts(k):
 b=Path(f'Tools/Trusses/Output/{k}_0.bin').read_bytes()
 n,t=struct.unpack_from('<ii',b)
 ps=sorted({(x,z)for x,y,z in struct.iter_unpack('<3f32x',b[8:8+44*n]) if abs(y+6)<.01},key=lambda p:p[1])
 groups=[]
 for x,z in ps:
  for g in groups:
   if abs(g[0][0]-x)<.5 and abs(g[0][1]-z)<.5:g.append((x,z));break
  else:groups.append([(x,z)])
 for g,h in zip(groups[::2],groups[1::2]):
  a,b=sorted(tuple(sum(q)/len(q)for q in zip(*l))for l in (g,h))
  x,z=map(lambda v:sum(v)/2,zip(a,b))
  yield a,b,deck(x,z)

def face(x):
 t=(x-51)*96/958;i=int(t)
 return mix(rim(i)[1],rim(i+1)[1],t-i)
def beam(m,a,b,r,c,w=None):
 d=b-a;u=d.cross(Y if abs(d.unit()[1])<.95 else X).unit()
 cube(m,(a+b)*.5,d*.5,u*r,d.cross(u).unit()*(w or r),c)
def box(m,p,w,h,d,c):
 cube(m,p,X*(w*.5),Y*(h*.5),Z*(d*.5),c)
def shaft(m,p,levels,n=8):
 # Each tier has an independent shoulder and face colour.
 for a,b in zip(levels,levels[1:]):
  def ring(v):
   y,r,c=v
   return m.loop([p+V(r*cos(tau*(i+.5)/n),y,-r*sin(tau*(i+.5)/n))for i in range(n)],a[2])
  u,v=ring(a),ring(b)
  if a==levels[0]:m.cap(u[::-1])
  m.strip(u,v)
  if b==levels[-1]:m.cap(v)
iv='f6dfa8';stone='d8ba90';wet='446661';ox='377e72';ink='2a4247';rust='c25028';sun='ffb849';deep='314e52'
feet=[];parts=[]
def sink(p,r):
 top=[bed(p[0]+r*cos(i*pi/6),p[2]+r*sin(i*pi/6))for i in range(12)]
 y=min(top)-1.15
 assert y>-100 and max(top)<-3
 if near:feet.append((*p,y,r))
 return y
def section(m,name):
 key=name.replace(' ','')+('' if near else 'C')
 if near:parts.append(name)
 assert len(m.p)<65535
 m.write(key)
 print(key,len(m.p),len(m.t))
def pier(m,x,i):
 p=V(x,0,face(x)-1.55)
 heavy=i%4==0
 r=3.5 if heavy else 2.5
 y=sink(p,r*1.26)
 shaft(m,p,[(y,r*1.26,deep),(y+4,r*1.23,wet),(-5,r*.95,ink),(-3.4,r*1.16,ox),(-1.9,r*1.16,stone),(1.25,r*1.02,iv),(10.9,r*.56,stone),(12.45,r*.85,rust),(13.37,r*.85,None)],10 if near else 6)
 if heavy:
  # Projecting cutwater. Narrow prow tapers into the head.
  def nose(h,t,d):
   return m.loop([p+V(u*t,h,z*d)for u,z in [(-1,0),(1,0),(.82,.69),(.25,1),(-.25,1),(-.82,.69)]],iv if h>1 else wet)
  a=nose(-3,r*.78,-6.1);b=nose(1.7,r*.72,-5.9);c=nose(12,r*.45,-1.05)
  m.strip(a,b);m.strip(b,c);m.cap(a[::-1]);m.cap(c)
  beam(m,p+V(0,1.64,-5.92),p+V(0,12,-1.1),.41,rust,.14)
 if near:
  for h,t,col in [(1.3,1.055,wet),(1.62,1.035,stone),(10.63,.62,rust),(-3.42,1.21,ink)]:
   shaft(m,p,[(h-.135,r*t,col),(h+.135,r*t,None)],10)
  if not heavy:
   beam(m,p+V(0,2,-r*.96),p+V(0,10.8,-r*.55),.42,ox,.12)
   for j in range(6):
    box(m,p+V(0,2.75+j*1.18,-r*(.94-.056*j)-.15),.64 if j%3==0 else .29,.097,.14,iv)
def arch(m,x0,x1,i):
 high=i%4 in (1,2)
 low=2.25 if high else .35
 def pos(t,y,d):
  x=mix(x0,x1,(1-cos(t))*.5)
  return V(x,y,face(x)-d)
 def arc(t):return low+(10.5-low)*sin(t)
 n=16 if near else 8
 # Continuous curved voussoir and sill. Frame cross-sections wind toward +X.
 def span(profile,col):
  old=None
  for j in range(n+1):
   t=pi*j/n
   h=m.loop([pos(t,y,d)for y,d in profile(t)[::-1]],col)
   if old:m.strip(old,h)
   else:m.cap(h[::-1])
   old=h
  m.cap(h)
 span(lambda t:[(arc(t),2.08),(arc(t),-.45),(12.82,-.45),(12.82,2.08)],stone if high else 'b89a77')
 span(lambda t:[(arc(t)-.23,2.57),(arc(t)-.23,1.98),(arc(t)+.86,1.98),(arc(t)+.86,2.57)],iv)
 span(lambda t:[(12.49,2.77),(12.49,-.34),(13.57,-.34),(13.57,2.77)],rust)
 span(lambda t:[(-3.24,1.26),(-3.24,-.51),(-1.68,-.51),(-1.68,1.26)],wet)
 if near:
  span(lambda t:[(12.99,2.89),(12.99,2.71),(13.24,2.71),(13.24,2.89)],sun)
  for j in range(2,n-1):
   t=pi*j/n
   u=arc(t)
   beam(m,pos(t,u-.25,2.59),pos(t,u+.87,2.59),.06,'937356')
   if j%2==0 and u<9.9:beam(m,pos(t,u+.9,2.08),pos(t,12.55,2.08),.19,iv)
  for j in range(3,14,2):
   t=pi*j/n
   rod(m,pos(t,11.99,2.05),pos(t,11.99,2.24),.16,ink,8)
  box(m,pos(pi/2,11.05,2.58),1.17,1.97,.3,iv)
  rod(m,pos(pi/2,11.2,2.7),pos(pi/2,11.2,2.9),.45,ox,8)
  rod(m,pos(pi/2,11.2,2.89),pos(pi/2,11.2,2.97),.26,sun,4)
 # Peened sluice covers follow the local tangent. A recessed grate keeps
 # the dark original pressure wall visible between the bars.
 if i in (1,4,5,9,12,14,16,17,19,22,23,24,28,30,32):
  x=(x0+x1)/2
  f=V(1,0,(face(x+1.5)-face(x-1.5))/3).unit();out=Y.cross(f)
  p=V(x,4.17,face(x)-.54)
  n=24 if near else 12
  def disk(off,r,c,w):
   rod(m,p+out*off,p+out*(off+w),r,c,n)
  disk(-1.37,3.14,wet,1.86)
  disk(.48,2.97,rust,.29)
  disk(.76,2.59,ink,.1)
  for j in range(-4,5):
   a=p+out*.91+f*(j*.534)
   l=(2.64**2-(j*.534)**2)**.5
   beam(m,a-Y*l,a+Y*l,.094,ox)
  for h in [-1.1,1.1]:beam(m,p+Y*h+out*1.01-f*2.44,p+Y*h+out*1.01+f*2.44,.127,stone)
  if near:
   for j in range(20):
    a=p+(Y*cos(j*pi/10)+f*sin(j*pi/10))*2.785
    rod(m,a+out*.752,a+out*.928,.123,sun,6)
   for sign in [-1,1]:
    a=p+f*sign*3.47
    rod(m,a-Y*5.93,a+Y*3.85,.204,ox,9)
    for h in [-3.6,0,3.5]:
     rod(m,a+Y*h,a+Y*(h+.25),.32,rust,9)
     beam(m,a+Y*(h+.12),a+Y*(h+.12)-out*1.41,.11,ink)
 elif i%3:
  for j in [-1,1]:
   x=mix(x0,x1,.5+j*.182)
   p=V(x,0,face(x)-.4)
   box(m,p+Y*3.03,.93,10.88,1.3,wet)
   box(m,p+Y*3.04,.395,10.8,1.63,ox)
   if near:
    for h in (1.55,5.74,7.68):box(m,p+Y*h,1.07,.24,1.77,rust)
xs=[51,76,109,136,164,197,228,252,277,302,331,363,395,425,447,478,501,539,567,584,612,639,669,697,720,751,788,817,845,879,913,939,970,991,1009]
for near in [True,False]:
 for start in range(0,len(xs)-1,4):
  m=Mesh()
  for i in range(start,min(start+4,len(xs)-1)):
   pier(m,xs[i],i)
   arch(m,xs[i],xs[i+1],i)
   if i==len(xs)-2:pier(m,xs[-1],i+1)
  section(m,'Arcade '+str(1+start//4))
 for k in [9,10]:
  m=Mesh()
  for a,b,y in posts(k):
   if y<0 or a[1]>face(a[0])-3:continue
   l=V(a[0],0,a[1]);r=V(b[0],0,b[1])
   top=y-.56
   for p,q in [(l,r),(r,l)]:
    shaft(m,p,[(-5.94,.265,wet),(-.8,.32,ox),(.66,.306,rust),(.93,.25,None)],8 if near else 5)
    if near:
     for h in [.12,.69,top-.19]:
      shaft(m,p,[(h-.074,.339,sun if h<1 else ox),(h+.074,.339,None)])
    if top>2.5:
     beam(m,p+Y*(top-min(3,top*.55)),mix(p,q,.5)+Y*top,.153,rust)
    if top>6:
     shift=Z*(.141 if p==l else -.141)
     beam(m,p+Y*.7+shift,q+Y*(top-3.09)+shift,.11,oak)
   beam(m,l+Y*top,r+Y*top,.205,ink)
   if top>6:beam(m,l+Y*(top-3.08),r+Y*(top-3.08),.16,ox)
  section(m,'Yokes '+str(k-8))

 # The assay landing. All dimensions local to the open wet well.
 m=Mesh()
 def P(x,y,z):return V(520+x,y,3384+z)
 for x in [-5.65,5.65]:
  for z in [-4.95,5.12]:
   p=P(x,0,z);bot=sink(p,1.08)
   shaft(m,p,[(bot,1.06,deep),(bot+2,1.02,wet),(-2.4,.52,ox),(-.7,.62,ink),(.4,.68,stone),(.95,.68,rust),(1.19,.57,ox),(4.43,.33,ink),(4.82,.55,rust),(5.15,.5,None)],10 if near else 6)
   for u in [X,Z]:
    for s in [-1,1]:
     dst=p+u*s*1.46+Y*5
     if abs(dst[0]-520)<6.9 and abs(dst[2]-3384)<6.4:beam(m,p+Y*3.36,dst,.14,rust)
   if near:
    for h in (1.37,4.41):shaft(m,p,[(h-.08,.53,sun),(h+.08,.53,None)],10)
  beam(m,P(x,4.96,-6.2),P(x,4.96,6.35),.22,ink)
 # Raised limestone edge and an unobstructed swim-out to sea.
 for x,z,w,d in [(0,-4.4,14,3.2),(0,4.4,14,3.2),(-5.1,0,3.8,5.6),(5.1,0,3.8,5.6)]:
  box(m,P(x,.245,z),w,.61,d,stone)
  box(m,P(x,-.197,z),w-.08,.274,d-.085,ox)
 for s in [-1,1]:
  box(m,P(s*4.55,.33,-6.05),4.9,.36,.17,iv)
  box(m,P(s*7,.16,0),.16,.46,12.1,iv)
  box(m,P(s*3.24,.555,0),.19,.075,5.77,iv)
  box(m,P(0,.555,s*2.86),6.31,.075,.18,iv)
 # Ramp is one sloping plane with a vertical end matched to the deck.
 cube(m,P(0,-1.455,-14.5),X*2.1,V(0,1.825,8.5),Y*.18,iv)
 for z in [-22,-14,-6.6]:
  for s in [-1,1]:
   y=.55+3.65*(z+6)/17
   p=P(s*1.8,0,z)
   shaft(m,p,[(sink(p,.46),.46,wet),(y-.8,.25,deep),(y-.51,.38,ox),(y-.26,.32,None)],7)
  box(m,P(0,y-.47,z),4.16,.32,.36,ink)
 for s in [-1,1]:
  beam(m,P(s*2.16,-3.19,-23),P(s*2.16,.46,-6),.084,ox)
  for j in range(4):
   z=-6.7-j*4.55;y=.55+(z+6)*3.65/17
   p=P(s*2.12,y-.21,z)
   rod(m,p,p+Y*1.19,.079,ink)
   rod(m,p+Y*.94,p+Y*1.19,.105,sun)
  beam(m,P(s*2.12,1.38,-6.7),P(s*2.12,-1.551,-20.35),.064,rust)
  for z in [-4.23,4.23]:
   p=P(s*6.64,.54,z)
   shaft(m,p,[(0,.24,ink),(.12,.23,ox),(.18,.145,ox),(.48,.145,ink),(.53,.21,sun),(.6,.21,None)])
 # Ribbed folded copper hood. Its front edge rises to admit morning sun.
 n=24 if near else 12
 def hood(t,z):
  a=pi*t
  return P(-7.4*cos(a),5.15+(3.11-.17*z)*sin(a)**1.45,z)
 for z in [-6.06,-4.95,0,5.12,6.08]:
  if not near and abs(z)in (4.95,5.12):continue
  for i in range(n):
   beam(m,hood(i/n,z),hood((i+1)/n,z),.123 if abs(z)>6 else .1,iv if abs(z)>6 else ink)
 for i in range(n):
  c=['a83c22','d3572d','bc4522','df6833','35726c','559484'][i*12//n%6]
  a,b=hood(i/n,-6),hood((i+1)/n,-6);d,e=hood(i/n,6),hood((i+1)/n,6)
  m.cap(m.loop([a,d,e,b],c))
  m.cap(m.loop([b,e,d,a],stone if c[0] in '35' else '895132'))
  if near:beam(m,a,d,.068,ox)
 for z in [-4.95,0,5.12]:
  beam(m,P(-6.97,5.07,z),P(6.97,5.07,z),.179,ox)
  for i in [-1,1]:
   beam(m,P(i*5.62,5.2,z),hood(.5,z),.082,ink)
   beam(m,P(i*5.51,5.2,z),hood(.5+i*.236,z),.128,rust)
  beam(m,P(0,5.17,z),hood(.5,z),.125,rust)
 # Three chained density floats with weighted keels and sight marks.
 for i in range(-1,2):
  p=P(i*1.96,0,0);h=.86-i*.53
  shaft(m,p,[(-3.96+h,.1,ink),(-3.69+h,.27,ink),(-3.48+h,.27,sun),(-3.41+h,.15,ox),(-2.3+h,.135,ox),(-1.93+h,.45,rust),(-1.35+h,.62,rust),(-1.17+h,.62,iv),(-.42+h,.56,iv),(-.21+h,.38,sun),(h,.135,ox),(h+2.04,.135,rust),(h+2.29,.24,sun),(h+2.35,.22,None)],16 if near else 8)
  rod(m,p+Y*(h+2.31),p+Y*4.97,.037,ink)
  rod(m,p+Y*4.79-Z*.216,p+Y*4.79+Z*.216,.284,ink,12)
  beam(m,p+Y*4.945-Z*.86,p+Y*4.945+Z*.86,.093,ink)
  for s in [-1,1]:
   guide=p+Z*(s*.716)
   rod(m,guide-Y*4.33,guide+Y*5.03,.05,ox)
   if near:
    for j in range(13):
     y=.15+j*.186
     beam(m,guide+Y*y,guide+Y*y+X*(.242 if j%4==0 else .116),.03,iv)
    rod(m,p+Y*4.79+Z*(s*.212),p+Y*4.79+Z*(s*.26),.172,sun,12)
  beam(m,p-Z*.78-Y*4.3,p+Z*.78-Y*4.3,.087,ink)
  if near:
   for j in range(10):
    v=p+Y*(h+.19+j*.183)
    rod(m,v,v+Y*.054,.15,iv if j%3 else sun,12)
 # Wear strips let the attendants fit sample bottles on either side.
 for s in [-1,1]:
  x=s*6.12
  for z in [-2,2]:
   for u in [-.256,.256]:
    beam(m,P(x+u,.54,z),P(x+u,1.36,z),.082,ink)
  box(m,P(x,1.39,0),.8,.155,4.43,oak)
  box(m,P(x+.37*s,1.51,0),.076,.164,4.41,ox)
  for j in range(5):
   z=s*(j*.42-1.19)
   v=P(x,1.456,z)
   t=.42+.069*((2*j+s)%3)
   shaft(m,v,[(0,.143,wet),(.11,.155,ox),(t-.16,.149,iv),(t-.112,.072,iv),(t-.04,.071,oak),(t,.059,None)],10 if near else 6)
   if near:
    for k in range(j+1):rod(m,v+Y*(.142+.023*k),v+Y*(.154+.023*k),.155,sun if s>0 else rust,10)
  if near:
   for j in range(2):
    v=P(x,1.46,s*(1.72-j*.49))
    shaft(m,v,[(0,.162,stone),(.15,.189,iv),(.162,.157,ink),(.163,.149,None)],12)
  # Mineral-coloured setting strips on each side of the inspection lane.
  for z in [-3.28,3.28]:
   box(m,P(s*5.07,.553,z),3.55,.009,.088,ox)
  box(m,P(s*3.64,.555,0),.098,.013,6.39,rust)
  if near:
   for j in range(-4,5):
    a=P(s*3.95,.557,j*.62)
    cube(m,a,(X+Z)*.089,Y*.008,(X-Z)*.089,ox)
 # Curved seat on the lee side, facing seaward.
 def seat(a):return P(3.55*sin(a),.55,1.96+3.55*cos(a))
 for j in range(-4,4):
  a=seat(j*.149);b=seat((j+1)*.149);d=(b-a)*.5;f=d.cross(Y).unit()
  cube(m,(a+b)*.5+Y*.397,d,Y*.082,f*.28,oak)
  cube(m,(a+b)*.5+Y*.72+f*.26,d,Y*.239,f*.055,ox)
  if j%2==0 or j==3:box(m,(a+b)*.5+Y*.16,.25,.32,.37,wet)
 section(m,'Assay well')
(D/'Parts.tsv').write_text(''.join(f"{s.replace(' ','')}\t{s}\n" for s in parts))
(D/'Feet.tsv').write_text(''.join('\t'.join(map(str,q))+'\n'for q in feet))
(D/'Ramps.tsv').write_text('Assay well\t520\t0.55\t3378\t520\t-3.1\t3361\n')
