"""The Lantern Brood. Local-space mesh pairs, physical contacts and measured underwater routes."""
from pathlib import Path
import sys,csv,random,contextlib,io
from collections import Counter
here=Path(__file__).resolve().parent
out=here/'Output'
out.mkdir(exist_ok=True)
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders as m
m.home=out
heights={(int(a),int(b)):float(c)for a,b,c,d in csv.reader((out/'Depth.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t') if 'Silt shelf'in d}
def bed(x,z):return heights[round(x),round(z)]
def lines(name,table):
 with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(table)
def record(key,mid):
 global start
 with contextlib.redirect_stdout(io.StringIO()):finish(('Horizon 'if far else '')+key,mid)
 begin()
def mix(a,b,t):
 t=max(0,min(1,t))
 return bytes(round(x+(y-x)*t)for x,y in zip(rgb(a),rgb(b))).hex()[:6]
def tint(a,t):
 return bytes(max(0,min(255,round(x*t)))for x in rgb(a)[:3]).hex()
def norm(v):return sqrt(v.dot(v))
def smooth(x):return x*x*(3-2*x)
tide='154850';clay='ac5944';fire='ffc04a';ivory='eee1c3';pearl='d7f6ed';reed='76bf9c';rose='d07c78';lilac='9d87ac'
contact=[];routes=[];seats=[]
def solid(tris,both=False):
 if far:return
 for a,b,c in tris:
  if norm((b-a).cross(c-a))<.00001:continue
  contact.append((a,b,c))
  if both:contact.append((a,c,b))
def wall(a,b,c,d):
 solid([(a,b,c),(a,c,d)],True)
def tube(a,b,r,k=6):
 if far:return
 axis=(b-a).unit();u=axis.cross(X if abs(axis[0])<.85 else Z).unit();v=axis.cross(u)
 l=circle(a,u,v,r,k);h=circle(b,u,v,r,k)
 for i in range(k):
  solid([(l[i],l[i+1],h[i+1]),(h[i+1],h[i],l[i]),(a,l[i+1],l[i]),(b,h[i],h[i+1])])
def chain(ps,r,col,n=6,closed=False):
 # Mitered sweep. Each ring shares vertices around its circumference.
 rings=[]
 for j,p in enumerate(ps):
  a=ps[-2]if closed and j==0 else ps[max(0,j-1)]
  b=ps[1]if closed and j==len(ps)-1 else ps[min(j+1,len(ps)-1)]
  w=(b-a).unit()
  if j==0:u=w.cross(Y if abs(w[1])<.83 else X).unit()
  else:u=(u-w*u.dot(w)).unit()
  v=w.cross(u)
  row=[]
  for t in steps(n)[:-1]:
   d=u*cos(t)+v*sin(t)
   row.append(vertex(*(p+d*r),*d,rgb(col)))
  rings.append(row)
 if closed:
  first,last=rings[0],rings[-1]
  def at(i):return V(*struct.unpack_from('<fff',geom.verts[i]))
  shift=min(range(n),key=lambda i:norm(at(first[i])-at(last[0])))
  rings[-1]=first[shift:]+first[:shift]
 for a,b in pairwise(rings):
  for i in range(n):
   j=(i+1)%n
   geom.tris.extend([(a[i],a[j],b[j]),(b[j],b[i],a[i])])
def orb(p,u,v,w,col,n=10):
 rings=[]
 for i in range(1,n//2):
  a=tau*i/n
  row=[]
  for t in steps(n)[:-1]:
   d=(u*cos(t)+v*sin(t))*sin(a)+w*cos(a)
   row.append(vertex(*(p+d),*d.unit(),rgb(col)))
  rings.append(row)
 top=vertex(*(p+w),*w.unit(),rgb(col));low=vertex(*(p-w),*(-w.unit()),rgb(col))
 for i in range(n):
  j=(i+1)%n
  geom.tris.extend([(top,rings[0][i],rings[0][j]),(low,rings[-1][j],rings[-1][i])])
  for a,b in pairwise(rings):geom.tris.extend([(a[i],b[i],b[j]),(b[j],a[j],a[i])])
def bead(p,r,c,n=8):orb(p,X*r,Y*r,Z*r,c,n)
def keel(x):
 return -6.98-.85*x-.6*sin(x*2*pi),239+.42*sin(x*2*pi+.4)
def hull(t,a,inside=0):
 y,z=keel(t)
 spiral=8*a+7*t+1.9*sin(2*pi*t)
 flute=.5+.5*cos(spiral)
 ring=7*t+.105*cos(3*a-3*t)+.074*sin(5*a+2*t)
 lip=exp(-t*28)+.5*exp((t-1)*32)
 growth=sin(t*3*pi+.45)*.32
 r=3.34-1.33*t+growth+.59*sin(pi*t)**2+.9*lip
 r+=(.33*flute**3+.22*cos(3*a-5*t)+.13*sin(4*a+1.6*t)+.27*(.5+.5*cos(tau*ring))**4)*(1-.62*inside)
 r-=inside*(.23+.13*lip)
 return V(2.42-27.3*t+lip*(.59*cos(4*a)+.29*sin(7*a))+.18*sin(2*a+tau*t),y+r*cos(a),z+r*(1.083+.12*cos(a+.6))*sin(a))
def radiance(t,a,inside):
 if inside:
  c=mix('81c6ce','e8b3be',.5+.5*sin(3*a+t*14))
  c=mix(c,'fffada',.16+.53*(.5+.5*sin(7*a-8*t))**4)
 else:
  c=mix('70535f','eadcc1',.41+.19*sin(3*a+t*8)+.27*cos(8*a+7*t+1.9*sin(2*pi*t))+.10*sin(12*t*pi+a))
 return mix(c,'ffe1aa',clamp01(1-min(t,1-t)*21))
def clamp01(t):return max(0,min(1,t))
# A rectangular patch opens into an oval. Warp only adjacent rings, keeping the
# central ellipse free to swim through. Indices are in thirty-seconds of a turn.
windows=[(14,0,5,4),(31,8,5,4),(47,-7,5,4)]
def warp(i,j):
 for m,b,du,dv in windows:
  u=(i-m)/du;v=((j-b+16)%32-16)/dv
  q=max(abs(u),abs(v));d=hypot(u,v)
  if q<1.65 and d>.001:
   s=1+(q/d-1)*clamp01((1.65-q)/.65)
   return (m+u*du*s)/64,(b+v*dv*s)*tau/32
 return i/64,j*tau/32
def excised(i,j):
 return any(abs(i-m)<w and abs((j-b+16)%32-16)<h for m,b,w,h in windows)
def conch():
 # Near and distant skins have the same mouth and the same three escape ports.
 step=1 if far else .5
 nx=round(64/step);na=round(32/step)
 panels=[]
 for i in range(nx):
  for j in range(na):
   if not excised((i+.5)*step,(j+.5)*step):
    panels.append(((i,j),(i+1,j),(i+1,(j+1)%na),(i,(j+1)%na)))
 counter=Counter(tuple(sorted((a,b)))for f in panels for a,b in pairwise((*f,f[0])))
 pairs={};geometry={}
 for side in [0,1]:
  for i,j in set(p for f in panels for p in f):
   t,a=warp(i*step,j*step)
   p=hull(t,a,side)
   da=hull(t,a+.006,side)-hull(t,a-.006,side)
   dt=hull(t+.001,a,side)-hull(t-.001,a,side)
   n=dt.cross(da).unit()*(1-2*side)
   pairs[(i,j),side]=vertex(*p,*n,rgb(radiance(t,a,side)))
   geometry[(i,j),side]=p
  for f in panels:
   a,b,c,d=[pairs[j,side]for j in (f if side==0 else f[::-1])]
   geom.tris.extend([(a,b,c),(a,c,d)])
   if side==1 and far:
    points=[geometry[j,0]*.62+geometry[j,1]*.38 for j in f]
    for x,y,z in [(0,1,2),(0,2,3)]:
     tri=(points[x],points[y],points[z]);contact.extend([tri,tri[::-1]])
 for (a,b),count in counter.items():
  if count==1:
   p,q,r,s=geometry[a,0],geometry[b,0],geometry[b,1],geometry[a,1]
   face('ffdfad',p,q,r,s)
 for t in ([0,1]if far else [0,.016,.034,.061,.84,.92,.967,1]):
  chain([hull(t,a,.035)for a in steps(na)],.072 if t in [0,1]else .029,ivory if t in [0,1]else 'd6aa8c',4 if far else 6,True)
 for m,b,w,h in windows:
  ring=[]
  corners=[(m-w,b-h),(m+w,b-h),(m+w,b+h),(m-w,b+h),(m-w,b-h)]
  for (a,c),(d,e)in pairwise(corners):
   l=round(hypot(a-d,c-e)/step)
   for i in range(l):ring.append(hull(*warp(a+(d-a)*i/l,c+(e-c)*i/l),.02))
  chain(ring+[ring[0]],.084,'ffd497',4 if far else 6,True)
 record('The sounding shell',V(-11,-7,239))
ramps=[(14.185,201),(3.815,216.99),(3.815,246.84),(14.185,264.54),(3.815,283.3),(3.815,311.39)]
def feet():
 for t in [.083,.365,.64,.916]:
  for sign in sides:
   cap=hull(t,pi+sign*.54)
   x,y,z=cap
   foot=V(x,bed(x,z)-.36,z+.64*sign)
   center=foot*.48+cap*.52
   frustum(foot,center,1.07,.48,patina,8)
   crown=[hull(t+.020*cos(b),pi+sign*.54+.19*sin(b),.35)for b in steps(16)]
   shoulder=circle(center,-X,-Z,.49,16)
   strip(shoulder,crown,'648c82')
   tube(foot,cap,.62)
   for d in sides:
    s=foot+X*d*1.12
    frustum(s,center,.38,.24,'637a75',6)

   if not far:
    for i in [-1,0,1]:
     a=center+Y*(i*.133)
     rod(a-Y*.028,a+Y*.028,.555,brass,12)
 record('Eight stools',V(-11,-11,239))
 # Votive boat, miniature split sail, a row of pearls in the hold.
 p=hull(.594,2.08,1)
 q=p-Z*.77+Y*.57
 rod(p+Z*.086,q,.048,brass)
 o=q-Y*.49
 rod(o,q,.015,gold)
 if far:
  orb(o-Y*.41,X*.53,Y*.118,Z*.13,brass,6)
  face(ivory,o-X*.43-Y*.31,o-Y*.04,o-Y*.31)
 else:
  for a in [q,o]:
   chain(circle(a,X,Y,.055,12),.013,gold,5,True)
  rod(o+Y*.022,o-Y*.421,.017,brass)
  for side in sides:
   for i in range(8):
    u=-1+i/4;v=u+.25
    def rail(t,h):
     return o+X*t*.555+Y*(-.54+h*.172+.139*t*t)+Z*(.012+(.067+.092*h)*(1-t*t))*side
    face(clay if i%2 else teak,rail(u,0),rail(u,1),rail(v,1),rail(v,0))
    rod(rail(u,1),rail(v,1),.017,fire,5,False)
    if side==1:face(tide,rail(u,0),rail(v,0),rail(v,0)-Z*2*(rail(v,0)-o)[2],rail(u,0)-Z*2*(rail(u,0)-o)[2])
   for i in range(5):
    def canvas(t):return o-Y*.312+X*side*(.02+t*(.41 if side<0 else .312))-Z*.066*sin(t*pi)
    face(ivory if side<0 else fire,o+X*.017*side-Y*.033,canvas(i/5),canvas((i+1)/5))
   for i in range(3):bead(o+X*side*(.093+.094*i)-Y*(.367-.012*i*i),.049,pearl)
 record('A first crossing',p)
def lanterns():
 for j,(x,z)in enumerate(ramps,1):
  d=X*(1 if x<9 else -1)
  a=V(x,-3.76,z);b=a+d*.705;o=b-Y*.78
  n=6 if far else 12
  rod(a,b,.079,brass,n)
  rod(a-Y*.44,b-d*.098,.055,copper,n)
  rod(b,o+Y*.41,.051,gold,n)
  orb(o,X*.28,Y*.52,Z*.28,'ffb338',n)
  for sign in sides:
   c=o+Y*.435*sign
   frustum(c,c+Y*.16*sign,.247,.088,brass,n)
  if not far:
   for t in steps(6)[:-1]:
    w=X*cos(t)+Z*sin(t)
    chain([o+w*(.19+.153*sin(ti*pi))+Y*(.46-.92*ti)for ti in [0,.25,.5,.75,1]],.023,tide,5)
   chain(circle(o,X,Z,.355,16),.027,brass,5,True)
  # Amber tallies suspended from each slip increase northward.
  rod(o-Y*.53,o-Y*(.63+.209*j),.019,brass,5)
  for i in range(j):
   s=o-Y*(.737+.209*i)
   orb(s,X*.114,Y*.081,Z*.114,fire,6 if far else 8)
  tube(o-Y*.57,o+Y*.57,.277)
  if j in [2,4,6]:record('Slip lights '+str(j//2),V(9,-5,z-13))
def nursery():
 # Two adjacent growing lines. Slings distribute each tier to three knots.
 rng=random.Random(245)
 for row,z in enumerate([232,246,260,274,288]):
  for x in ([19,30]if row in [0,2,3]else [19]):
   def wire(t):return V(x+11*t,-1.87-.56*4*t*(1-t),z)
   chain([wire(i/8)for i in range(9)],.061,'926442',4 if far else 7)
   for t in [0,1]:
    if t==0 and x==30:continue
    e=wire(t)
    rod(e-Y*.17,e+Y*.17,.663,copper,10)
    if not far:rod(e-Y*.057,e+Y*.057,.687,brass,12)
   for idx,t in enumerate([.205,.495,.79]):
    top=wire(t)
    start=top-Y*rng.uniform(.99,2.27)
    count=2+(row+idx+x)%3
    n=6 if far else 12
    r=.68+.09*idx
    rod(top,start+Y*.69,.035,brass,5,False)
    for a in steps(3)[:-1]:
     dr=(X*cos(a)+Z*sin(a))*r
     chain([start+Y*.69,start+dr,start+dr-Y*(count*.83),start-Y*(count*.83+.47)],.036,tide,4)
    end=start-Y*(count*.83+.46)
    frustum(end,end-Y*.36,.102,.203,clay,n)
    tube(start,start-Y*(.83*count),r,8)
    for k in range(count+1):
     o=start-Y*(k*.83)
     rod(o-Y*.048,o+Y*.048,r,brass if not k else '488380',n)
     if k==0:continue
     if far:orb(o+Y*.26,X*r*.81,Y*.26,Z*r*.81,rose if idx else ivory,6)
     else:
      for b in steps(6)[:-1]:
       def knot(a,h):return o+(X*cos(a)+Z*sin(a))*r+Y*h
       for s in sides:
        chain([knot(b,0),knot(b+s*pi/6,.415),knot(b+s*pi/3,.83)],.019,'989a6a',3)
      for j in range(4):
       a=j*pi*.5+k
       u=X*cos(a)+Z*sin(a);v=Y.cross(u)
       egg=o+u*r*.48+Y*.237
       orb(egg,u*.185,Y*(.244+.055*sin(a)),v*.227,[pearl,rose,lilac,ivory][(k+idx+j)%4],8)
       frustum(egg-Y*.194,egg-Y*.055,.111,.218,clay,6)
  record('Nursery line '+str(row+1),V(30,-5,z))
def fans():
 # Successive cohorts attached by the hinge to the shaded side of each pile.
 for row in range(9):
  z=204+row*14
  rng=random.Random(93+row)
  for x in [-23,-12,-1,19,30,41]:
   if x>=19 and 2<=row<=6 and x!=19:continue
   if x<=0 and row in [2,3] and x!=-1:continue
   sign=1 if x<9 else -1
   angle=rng.uniform(-.61,.61)
   size=rng.uniform(1.5,2.45)if row<6 else rng.uniform(3.02,4.25)
   if row==2 or row==3:size*=.82
   if x==19 and row==6:size*=.85
   y=rng.uniform(-9.2,-6.45)
   if row==7:y-=.9
   for j in range(3 if row>=6 or x in [-1,19]else 2):
    a=angle+[0,1.47,-1.63][j]
    u=V(sign*cos(a),0,sin(a));v=u.cross(Y)
    p=V(x,y+[0,1.74,-.97][j],z)+u*.39
    w=size*[1,.64,.71][j]
    hi=rng.uniform(.4,.89)
    base=['6c4072','945043','168079','914761'][(row+j)%4]
    tipcol=[rose,'ffbd70',pearl,'95cfbf'][(row//2+j)%4]
    def point(t,b,side):
     l=t*(1-.46*b*b+.022*cos(5*pi*b))
     return p+w*(u*l+v*(b*(.074+.82*t)) +Y*(hi*l-.39*sin(t*pi)+.11*t*b*b+.023*t*cos(5*pi*b)-side*(.027+.122*sin(pi*t)*(1-.7*b*b))))
    n=8 if far else 24
    m=3 if far else 5
    for i in range(m):
     t=i/m;e=(i+1)/m
     for k in range(n):
      b=2*k/n-1;c=2*(k+1)/n-1
      f=.5+.5*cos(5*pi*(b+c)*.5)
      top=mix(base,tipcol,.14+.37*t+.43*f)
      for s in [0,1]:
       if s and far:continue
       face(top if not s else mix(tide,base,.28+.66*f),point(t,b,s),point(e,b,s),point(e,c,s),point(t,c,s))
      if not far and i==m-1:face(ivory,point(e,b,0),point(e,c,0),point(e,c,1),point(e,b,1))
     if not far:
      for b in sides:face(tipcol,point(t,b,0),point(e,b,0),point(e,b,1),point(t,b,1))
    if not far:
     for b in [-.8,-.4,0,.4,.8]:
      bead(point(.96,b,0),w*.033,ivory if b else fire,6)
     for b in [-1,-.5,0,.5]:
      for t in [0,.333,.667]:
       wall(point(t,b,.5),point(t+.333,b,.5),point(t+.333,b+.5,.5),point(t,b+.5,.5))
  record('Bloom '+str(row+1),V(9,-7,z))
def samples():
 def leg(name,*ps):
  for a,b in pairwise(ps):
   n=ceil(norm(b-a)/.15)
   for i in range(n):routes.append((name,*(a+(b-a)*(i/n))))
  routes.append((name,*ps[-1]))
 for y in [-4,-7,-9.6]:leg('Canal '+str(y),V(9,y,193),V(9,y,329))
 for z in [239,267]:leg('East '+str(z),V(9,-6,z),V(42.8,-4.35,z))
 leg('East return',V(42.8,-4.35,239),V(42.8,-4.35,267))
 leg('West return',V(-28,-7.8,239),V(-28,-7,267),V(9,-7,267))
 def center(t):return V(2.42-27.3*t,*keel(t))
 leg('Spine',V(9,-7,239),*[center(i/64)for i in range(65)],V(-28,-7.8,239))
 for i,(m,b,w,h)in enumerate(windows):
  p=center(m/64);a=b*tau/32
  leg('Vent '+str(i+1),p,p+V(0,cos(a),sin(a))*(5.55 if i else 5.57))
 for j,(x,z)in enumerate(ramps,1):
  h=x+(-1.235 if x<9 else 1.235)
  leg('Ramp '+str(j),V(9,-5,z-2),V(h,-4.5,z-2),V(h,-2.18,z-.52))
 lines('Samples',routes)
def build():
 global far
 for far in [False,True]:
  begin()
  conch()
  feet()
  lanterns()
  nursery()
  fans()
 samples()
 lines('Specs',models)
 with (out/'Contact.bin').open('wb')as f:
  for tri in contact:
   for p in tri:f.write(struct.pack('<fff',*p))
 print('Meshes',len(models),'tris',[sum(r[6]for r in models[j:j+len(models)//2])for j in (0,len(models)//2)],'contact',len(contact))
if __name__=='__main__':build()
