# Mesh and grouping primitives adapted from the White Beds in Tools/Holdfast.
import sys
sys.path.insert(0,'Tools/Spatway')
import shop
from shop import *
root=Path('Tools/Drying')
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
D=Path('Tools/Drying/Output')
def geo(id):
 b=(D/f'{id}.bin').read_bytes()
 n,t=struct.unpack_from('<ii',b)
 return list(struct.iter_unpack('<3f',b[8:8+n*12])),list(struct.iter_unpack('<3i',b[8+n*12:]))

def table(s):return [r.split('\t')for r in (D/(s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
rows=table('Input')

def bottom(v):
 y=min(p[1]for p in v)
 groups=[]
 for x,h,z in sorted(set(v)):
  if h>y+.003:continue
  for g in groups:
   if math.dist((x,z),g[0])<.45:g.append((x,z));break
  else:groups.append([(x,z)])
 return [(*[sum(c)/len(c)for c in zip(*g)],y)for g in groups]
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
def section(m,name):
 key=name.replace(' ','')+('' if near else 'C')
 if near:parts.append(name)
 assert len(m.p)<65535
 m.write(key)
 print(key,len(m.p),len(m.t))

O=V(384.5,5.46,3795.7)
def L(x,y,z):return O+V(x,y,z)
parts=[]
oak='834827';cedar='a36439';gold='e4a049';jade='23615f';indigo='264a67';clay='b64528';shell='ffe5b4'
def piles(m,i):
 v,t=geo(i)
 ends=sorted(bottom(v))
 for j in range(0,len(ends),2):
  pair=[V(x,y,z)for x,z,y in ends[j:j+2]]
  a,b=pair;u=(b-a).unit();t=Y.cross(u)
  deck=5.46 if i==7 else min(h for x,h,z in v if math.dist((a[0],a[2]),(x,z))<.194 and h>1)+1.439
  if i==5:
   pair=[swing(*p) for p in pair];a,b=pair;u=(b-a).unit();t=Y.cross(u)
  floor=3.8 if a[0]>402 else 1.24
  def at(p,y):return p+Y*(y-p[1])
  mid=(a+b)*.5
  beam(m,a-u*.39,b+u*.39,.236,wet,.156)
  beam(m,at(a,deck-.56)-u*.32,at(b,deck-.56)+u*.32,.21,oak,.155)
  for k,p in enumerate(pair):
   s=2*k-1
   h=4.08 if 397<p[0]<397.75 else floor
   q=at(p,h)
   rod(m,p-Y*.21,p+Y*.26,.241,ink,8)
   beam(m,p+Y*.17,at(p-u*s*.67,floor-.43),.107,ox)
   rod(m,q-Y*.07,q+Y*.49,.348,wet,8,.245)
   rod(m,q+Y*.48,q+Y*.62,.26,clay,8)
   if deck-h>2.6:
    for direction in (-1,1):
     # Knees under the running stringers. At the turn, tie only to the room.
     if i==5 and j==0 and direction==-1:continue
     if i==7 and ((direction>0 and p[0]>384) or (direction<0 and p[0]<384)):continue
     d=direction*(1.44 if i!=7 else 1.72)
     slope=(.25 if p[0]<394 else -.19 if p[0]>427 else 0) if i==5 else -.327 if i==4 else .283 if i==6 else 0
     beam(m,at(p,deck-1.87),at(p+t*d,deck-.3+d*slope),.093,cedar)
   if near:
    for y,r,col in [(h+.62,.22,gold),(deck-.7,.215,ox),(deck-.79,.212,gold),(p[1]-.226,.19,clay)]:
     rod(m,at(p,y-.045),at(p,y+.045),r,col,9)
    rod(m,p+u*(.32*s),p+u*(.435*s),.081,gold,6)

# Keep the upper joint in place. Swing the lower joint clear of the guard
# and square its cut across the grain so both edges meet the new turn.
def swing(x,y,z):
 t=((395-x)*10.5+(z-3792.38)*1.07)/(10.5**2+1.07**2)
 if t<=0:return V(x,y,z)
 width=z-(3792.38+1.07*t)
 return V(x+t*(1.22-width*1.07/10.5),y,z+t*(-1.32+.00518*width))
for i,n in [(1,618),(5,15720),(8,32),(11,3393)]:
 v,t=geo(i)
 assert all(all(j>=n for j in tri) or all(j<n for j in tri) for tri in t)
 with (D/('Span%d.dat'%i)).open('wb')as f:
  for j,p in enumerate(v):f.write(struct.pack('<3f',*(swing(*p)if j>=n else p)))
def step(m,hull=False):
 # Square head, open towards the long gallery and the bath.
 box(m,L(.034,-.145,-3.306),2.372,.29,2.012,oak)
 for i in range(8):
  box(m,L(-1.152+(i+.5)*.2965,.005,-3.306),.292,.052,2.014,[cedar,'bc8052','d3925f'][i%3])
 for a,b in [(L(-1.064,0,-2.24),L(-1.064,0,-4.56)),(L(-1.064,0,-4.56),L(1.22,0,-4.56))]:
  for y,r,col in [(.974,.058,gold),(.53,.033,jade),(-.326,.129,oak)]:
   beam(m,a+Y*y,b+Y*y,r,col)
 # Extend the landing to meet the outer rail.
 box(m,L(.034,-.14,-4.476),2.372,.282,.328,oak)
 box(m,L(.034,.01,-4.475),2.37,.045,.32,cedar)
 for s in (-1,1):
  p=L(s*1.064,-2.55,-2.24)
  beam(m,p+Y*.1,L(s*1.064,-.32,-4.51),.128,cedar)
  beam(m,p+Y*.1,L(s*1.064,-.42,.27),.118,cedar)
  rod(m,p-Y*.12,p+Y*.24,.183,ox,8)
  beam(m,L(s*1.064,-.38,-4.58),L(s*1.064,-.38,1.57),.136,oak)
  beam(m,L(s*1.064,-.37,.6),L(s*3.94,-1.42,1.55),.128,ox)
  beam(m,L(s*3.94,-1.55,1.55),L(s*3.94,-.4,-.53),.115,oak)
 beam(m,L(-1.18,-2.48,-2.24),L(1.18,-2.48,-2.24),.14,ink)
 rod(m,L(-1.064,-.44,-4.56),L(-1.064,1.09,-4.56),.112,oak,8)
 beam(m,L(-1.064,-.24,-4.21),L(-1.064,-.24,-4.578),.117,oak)
 if near:
  for x in (-1.064,1.22):
   for h in (.44,.837,1.05):rod(m,L(x,h,-4.56),L(x,h+.062,-4.56),.122,ox if h<1 else gold,9)
 # Scarf pieces from the cross boards onto the deck. Full-width continuous
 # collision skin, thin inlaid strips where the wood changes direction.
 for s in (-1,1):
  west=s<0
  start=V(380.31,5.46,3795.7)if west else V(388.89,5.46,3795.7)
  span=V(-14.61,-4.211,2.75)if west else V(12.87,-4.211,0)
  run=math.hypot(span[0],span[2]);side=span.cross(Y).unit()
  def scarf(u,v):
   p=start+side*(v*1.12)
   a=p+span*(2.10/run)+Y*.031
   b=V(379.815 if west else 389.184,5.495,p[2])
   return mix(a,b,u)-Y*(.031+.004*u if hull else 0)
  def skin(a,b,h,d,c):
   # axis to landing cross side points down
   r=m.loop([scarf(u,v)+Y*h for u,v in [(a,-1),(b,-1),(b,1),(a,1)]],c)
   q=m.loop([scarf(u,v)+Y*(h-d) for u,v in [(a,-1),(b,-1),(b,1),(a,1)]],c)
   m.cap(r);m.cap(q[::-1]);m.strip(m.loop([V(*m.p[i][:3])for i in q],c),m.loop([V(*m.p[i][:3])for i in r],c))
  for j in range(8):
   skin(j/8,(j+1)/8,0,.089,[gold,oak,'b17c52','be8352','b97945','ca915b',oak,gold][j])
  box(m,V(379.905 if west else 389.094,5.414 if hull else 5.449,3795.7),.18,.092,2.204 if west else 2.24,oak)

def room(m):
 # Open gables, curved return knees, lower wind baffles and drying ledges
 for s in (-1,1):
  x=s*3.94
  beam(m,L(x,2.85,1.31),L(x,2.85,4.39),.105,jade)
  beam(m,L(x,2.85,2.63),L(x,3.79,2.63),.091,cedar)
  for j in range(5):
   h=.27+j*.215
   cube(m,L(x,h,2.86),X*.038+Y*(s*.021),Y*.078-X*(s*.043),Z*1.25,[jade,ox,'61958a',ox,jade][j])
  box(m,L(x,1.245,2.86),.39,.079,2.52,cedar)
  for z in [1.55,4.18]:
   p=L(x,0,z)
   for h,w,k in [(.16,.32,ink),(.3,.29,gold),(1.84,.283,clay),(1.94,.298,gold),(2.91,.32,ox)]:
    box(m,p+Y*h,w,.118,w,k)
   if near:
    for i in range(8):
     def pt(u):return p+Y*(2.98-.99*(1-sin(u*pi/2)))-X*(s*.91*(1-cos(u*pi/2)))
     beam(m,pt(i/8),pt((i+1)/8),.066,jade,.065)
    for h in (1.86,2.94):
     rod(m,p+Y*h-Z*.19,p+Y*h+Z*.19,.034,gold,7)
  if near:
   for j in range(7):
    v=(j+1)/8
    beam(m,L(x,2.94,1.5+2.62*v),L(x,3.24+.52*sin(pi*v),1.5+2.62*v),.022,gold)
   for j in range(3):
    a=L(x-s*.16,1.286+j*.058,3.27)
    rod(m,a,a+Z*.53,.056,[iv,rust,iv][j],9)
 for z,h in [(.92,2.83),(4.98,2.92)]:
  beam(m,L(-4.61,h,z),L(4.61,h,z),.063,oak,.066)
  if near:
   for j in range(10):
    p=L(j-4.5,h,z)
    box(m,p,.15,.186,.19,jade)
    rod(m,p-Z*.105,p+Z*.106,.047,gold,7)
 # Slatted footrest under the bench
 for j in range(4):box(m,L(0,.165,3.15+j*.176),6.3,.051,.149,oak)
 for x in (-3,0,3):box(m,L(x,.094,3.41),.08,.161,.69,ink)
 # Caned creel at the left end, fitted lid, turned handle
 p=L(-2.75,.49,3.41)
 rod(m,p,p+Y*.48,.212,cedar,12,.284)
 rod(m,p+Y*.474,p+Y*.519,.295,oak,12,.235)
 rod(m,p+Y*.511,p+Y*.56,.075,jade,9)
 if near:
  for j in range(15):
   v=X*cos(tau*j/15)+Z*sin(tau*j/15)
   rod(m,p+v*.212,p+v*.285+Y*.483,.011,stone,5)
  for j in range(8):
   h=.026+j*.061
   rod(m,p+Y*h,p+Y*(h+.022),.226+h*.15,ox if j in (0,1,6,7)else gold,12)
  for j in range(10):
   def hoop(t):return p+X*(.293*cos(pi*t))+Y*(.39+.42*sin(pi*t))
   rod(m,hoop(j/10),hoop((j+1)/10),.024,oak,6)
 # Glazed water jug and stacked cups
 p=L(2.87,.49,3.46)
 shaft(m,p,[(0,.124,ink),(.058,.131,indigo),(.29,.184,ox),(.39,.159,jade),(.45,.074,gold),(.53,.076,jade),(.54,.09,iv),(.566,.09,ink),(.566,.064,ink),(.499,.054,ink)],12)
 if near:
  for j in range(8):
   def grip(t):return p+X*(.09+.173*sin(pi*t))+Y*(.327+.135*cos(pi*t))
   rod(m,grip(j/8),grip((j+1)/8),.024,indigo,7)
  for j in range(3):
   q=L(2.52,.49+j*.065,3.37)
   shaft(m,q,[(0,.047,iv),(.09,.087,jade),(.116,.092,gold),(.116,.076,indigo),(.06,.056,indigo)],9)
 for j in range(3):
  box(m,L(-1.69,.535+.092*j,3.47),.658-.047*j,.093,.458-.029*j,[indigo,ox,shell][j])
  if near:
   for s in (-1,1):box(m,L(-1.69+s*.21,.537+.092*j,3.47),.037,.097,.466-.029*j,[iv,gold,rust][j])
 if not near:return
 for j,c in enumerate([indigo,jade,clay,indigo,ox]):
  x=-2.69+j*1.05+(.93 if j>2 else 0)
  for s in (-1,1):
   px=x+s*.247
   top=2.23+.25*(px/3.94)**2
   box(m,L(px,top,4.153),.042,.176,.082,cedar)
   box(m,L(px,top+.014,4.153),.047,.023,.088,gold)
   # Short coloured woven keeper looping over each peg.
   a=L(px,top+.015,4.108);b=a-Y*(.14+.038*j)+Z*(-.033)
   beam(m,a,b,.032,c,.012)
   rod(m,b-Z*.02,b+Z*.02,.022,iv,7)
   q=L(x+s*.11,.086,2.636)
   for t in (-1,1):beam(m,q+X*(t*.062),q+Y*.062+Z*.035,.015,c)
   box(m,q+Z*.199+Y*.012,.125,.009,.028,c)
  # Different knotted ends indicate which pair belongs to each watch.
  for k in range(j%3+1):
   p=L(x-.26+.068*k,2.224+.25*(x/3.94)**2,4.097)
   rod(m,p,p-Y*.087,.013,gold,6)
   rod(m,p-Y*.08,p-Y*.145,.012,c,6,.029)
for near in (True,False):
 m=Mesh();room(m);section(m,'Watch bench')
 m=Mesh();step(m);section(m,'Turn')
 if not near:
  m=Mesh();step(m,True);m.write('TurnHull')
 m=Mesh()
 for i in (4,6,7):piles(m,i)
 section(m,'Bath trestles')
 m=Mesh();piles(m,5);section(m,'High trestles')
(D/'Parts.tsv').write_text(''.join(f"{s.replace(' ','')}\t{s}\n" for s in parts))
