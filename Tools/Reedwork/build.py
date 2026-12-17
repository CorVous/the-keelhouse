"""Pile bents, salt-pan caissons and the return manifold beneath the grading house."""
from loom import *
from collections import defaultdict
chunks=defaultdict(lambda:(Mesh(),Mesh()))
feet=[];contacts=[]
def start(p):
 global near,far
 near,far=chunks[int(p[0]//133),int((p[2]-3120)//120)]
def member(a,b,r,col,end=None,n=7,cc=None):
 assert math.dist(a,b)>.01
 rod(near,a,b,r,col,n,end,cc)
 rod(far,a,b,r,col,4,end,cc)
def ring(p,axis,h,r,c):
 rod(near,p-axis*h,p+axis*h,r,c,10)
def middle(ps):
 return sum(ps,V(0,0,0))*(1/len(ps))
def row(k,p,r):return f'{k}\t{p[0]:.4f}\t{p[1]:.4f}\t{p[2]:.4f}\t{r:.3f}'
patina='4b9385';shadow='314854';basalt='506472';salt='c7d7bc';lip='d59b55';rust='af5935';verd='29665e'
# Colonies on the sheltered side of selected castings. Kept inside a handspan.
oysters=random.Random(6118)
def colony(p,axis,r):
 a=axis.cross(X if abs(axis[0])<.9 else Z).unit()
 b=axis.cross(a)
 h=oysters.uniform(0,tau)
 for i in range(oysters.randint(6,11)):
  ang=h+oysters.uniform(-.75,.75)
  outward=a*cos(ang)+b*sin(ang)
  tangent=outward.cross(axis)
  root=p+outward*(r*.92)+axis*oysters.uniform(-.45,.45)
  size=oysters.uniform(.095,.22)
  rim=root+outward*size+axis*size*.7
  # Convex valve with a dark, cupped underside and a pale scalloped lip.
  co=oysters.choice(['b97055','aa6355','b5a57f','528987'])
  shell=[root]+[rim+(tangent*(.65*cos(j*pi/5))+outward*(.6*sin(j*pi/5)))*size for j in range(6)]
  for side in (1,-1):
   centre0=mix(root,rim,.73)+axis*size*.26*side
   idx=near.loop([centre0]+shell,[co if side>0 else shadow,shadow]+[salt if j%2 else co for j in range(6)])
   for j in range(1,8):
    face=(idx[0],idx[j],idx[j%7+1])
    near.t.append(face if side>0 else face[::-1])
def socket(p,r,k):
 contacts.append(row(k,p,r))
 member(p-Y*.53,p+Y*.11,r*1.1,shadow,r,8,patina)
 ring(p-Y*.12,Y,.059,r*1.15,lip)
 return p-Y*.36
def pier(top,w,u,k,flare=1):
 # The head narrows to a fluted shaft that splits into two raked feet.
 normal=u.cross(Y)
 base=above(top,-54+rng.uniform(-4,4))
 knee=mix(top,base,.25)
 def flute(m,n,lod):
  last=None
  for p,r,col in [(base-Y*.4,w*1.34,basalt),(base+Y*3,w*.96,patina),(knee-Y*4,w*.84,verd),(knee,w,patina),(top-Y*2,w*1.55,basalt),(top,w*1.63,salt)]:
   pts=[p+horizontal(tau*j/n)*(r*(1 if lod or j%2 else 1.21))for j in range(n)]
   loop=m.loop(pts,col)
   if last:m.strip(last,loop)
   else:m.cap(loop[::-1])
   last=loop
  m.cap(last)
 flute(near,16,False);flute(far,7,True)
 ring(top-Y*.74,Y,.23,w*2,shadow)
 ring(top-Y*.46,Y,.063,w*2.035,lip)
 if k in ('harp','shop') or oysters.random()<.08:
  for i in range(8):
   u1=horizontal(i*pi/4)
   rod(near,top-Y*1.1+u1*w*1.84,top-Y*.25+u1*w*1.84,.116,lip,6)
   rod(near,knee+u1*w*.93,top-Y*.85+u1*w*1.72,.11*w,verd,6,.25*w,patina)
   if i%2:colony(top-Y*.72+u1*w*1.84,Y,.10)
 ring(knee,Y,.26,w*1.3,rust)
 ring(base+Y*.94,Y,.35,w*1.61,shadow)
 splay=(normal*rng.uniform(4.6,7)+u*rng.uniform(-2,2))*flare
 for side in (-1,1):
  q=base+splay*side
  f=above(q,toe(q,w*2))
  feet.append(row(k,f,w*2))
  heel=above(q,bed(q)+3.2)
  member(f,heel,w*2,basalt,w*1.52,9,patina)
  member(heel-Y*.6,base+Y*.7,w*1.23,basalt,w*.62,8,patina)
  ring(heel-Y*.4,Y,.23,w*1.78,shadow)
  # A tension stay runs back from the saddle to each leg.
  member(mix(heel,base,.33),base+Y*2+normal*(side*w*.42),w*.18,patina,w*.25,5)
def groups(a,size):
 n=math.ceil(len(a)/size)
 for i in range(n):yield a[round(len(a)*i/n):round(len(a)*(i+1)/n)]
def branch(p,q,r,c):
 # Sweep the load down to a cast node. Reinforce the elbow.
 mid=mix(p,q,.53)+Y*(min(3.3,(p[1]-q[1])*.21))
 member(p,mid,r,c,r*1.24,7,patina)
 member(mid+Y*.1,q,r*1.25,patina,r*1.72,7,basalt)
 ring(mid,(p-q).unit(),.20,r*1.45,lip)
 if oysters.random()<.14:colony(mid+(p-mid).unit()*.75,(p-mid).unit(),r*1.2)
def extract(i,h):
 return [centre(g)for g in clusters(i,lambda p:p[1]<h)]
def bent(rows,k,scale=.82):
 centres=[middle(ps)for ps in rows]
 centre0=middle(centres)
 start(centre0)
 u=flat(centres[-1]-centres[0]).unit()if len(rows)>1 else X
 top=above(centre0,-rng.uniform(16.2,21.4)*scale-4)
 pier(top,scale*1.1,u,k)
 for ps,c in zip(rows,centres):
  ends=[socket(p,.29*scale,k)for p in ps]
  member(*ends,.32*scale,basalt,n=6)
  branch(c-Y*.35,top-Y*.46,.34*scale,verd)
  if len(rows)<3:
   for p in ends:member(p,mix(c,top,.4),.15*scale,rust,n=5)
for i in range(5,39):
 ps=extract(i,-5.95);k='timber'+str(i)
 assert len(ps)%2==0
 if ps[0][1]<-8:
  start(middle(ps));top=above(middle(ps),-19)
  pier(top,1.22,X,k)
  for p in ps:branch(socket(p,.39,k),top-Y*.48,.44,rust)
 else:
  rows=list(zip(ps[::2],ps[1::2]))
  assert max(dist(a,b)for a,b in rows)<3.4
  for g in groups(rows,4):bent(g,k)
# Curved perimeter of the settling pans. Follow the actual stockade, down both returns.
returns=[[],[]]
def bank(points,k):
 for g in groups(points,5):
  start(middle(g));top=above(middle(g),-rng.uniform(21,26))
  pier(top,1.11,flat(g[-1]-g[0]).unit(),k)
  for p in g:branch(socket(p,.43,k),top-Y*.7,.34,basalt)
for i in range(41,47):
 ps=[centre(g)for g in clusters(i,lambda p:p[1]<-2.99)if len(g)==7]
 if len(ps)>16:bank(ps[:96],'pan'+str(i));ps=ps[96:]
 for p in ps:returns[int(p[0]>530)].append(p)
for j,ps in enumerate(returns):bank(sorted(ps,key=lambda p:p[2]),'rim'+str(j))
# Harp bridge. Two independent colonnades leave the keel line open.
rows=defaultdict(list)
for i in range(48,58):
 for p in extract(i,-.26):rows[round(p[2],1)].append(p)
for g in groups([sorted(r)for z,r in sorted(rows.items())],5):
 c=middle([middle(r)for r in g]);start(c)
 h=-25-6*math.sin((c[2]-3400)*pi/440)
 cx=middle([middle([p for p in r if p[1]==-5])for r in g])
 pair=[above(cx+X*side*7,h)for side in [-1,1]]
 for j,top in enumerate(pair):
  pier(top,1.52,Z,'harp',.73)
  for r in g:
   mains=[p for p in r if p[1]==-5]
   assert len(mains)==2
   p=mains[j];q=socket(p,.7,'harp')
   branch(q,top-Y*.74,.56,rust)
   for s in r:
    if s[1]==-5 or min(mains,key=lambda a:dist(a,s))!=p:continue
    # The short struts stop above the sea. A diagonal shoe takes them into the main pile.
    if s[1]>-1:
     member(above(s,-.20),q,.31,patina,.39)
     contacts.append(row('shoe',s,.31))
    else:
     end=socket(s,.34,'strut')
     member(end,mix(q,top,.34)+Y*1.65,.32,basalt,.45)
     member(end,q,.23,patina)
 member(*pair,.82,basalt,n=8)
# South bypass and sounding steps.
for i in [3,4]:
 for p in extract(i,-16.9):
  start(p);q=socket(p,2.25,'bypass')
  pier(q,1.71,Z,'bypass',1.1)
ps=extract(2,-23.9)
start(middle(ps));top=above(middle(ps),-30)
pier(top,1.04,Z,'sounding')
for p in ps:branch(socket(p,.32,'sounding'),top-Y*.3,.28,patina)
# The grading house. Six saddles along the short side.
ps=extract(62,-.90)
hub=above(middle(ps),-13.5)
start(hub)
assert len(ps)==30
for j in range(6):
 r=ps[j::6]
 a,b=r[0]-Y*1.28,r[-1]-Y*1.28
 member(a,b,.44,basalt)
 for p in r:
  end=socket(p,.34,'shop')
  member(end,p-Y*1.38,.25,rust)
 for q in (a,b):branch(q,hub+X*(5 if q==b else -5)-Y*1.1,.38,verd)
for side in (-1,1):
 p=hub+X*side*5-Y*.75
 pier(p,1.27,X,'shop',.89)
member(hub-X*5,hub+X*5,.63,shadow)
# Graduated ceramic return mouths hanging from the pipe gallery.
for i in range(18):
 def station(a):return hub+X*(4.92*cos(a))+Z*(5.2*sin(a))
 a=i*tau/18;p=station(a);q=station(a+tau/18)
 member(p,q,.22,patina)
 if i%3==0:
  member(p,hub,.125,rust,n=5)
  end=above(p,-2.27)
  member(p,end,.25,verd,.31,8)
  member(end,above(p,-2.27)+Z*(min((pt[2]for pt in ps),key=lambda z:abs(z-p[2]))-p[2]),.32,patina)
  for dy in (1.4,5.4,10):ring(p+Y*dy,Y,.09,.355,lip)
 if i in (0,9):continue
 d=2.7+1.9*cos(3*a)+1.4*(1+cos(2*a))
 b=p-Y*d
 member(p,b,.26,patina,.31,9,salt)
 if i%3:colony(mix(p,b,.68),Y,.30)
 for t in (.42,.93):
  ring(mix(p,b,t),Y,.095,.35,shadow)
  ring(mix(p,b,t)+Y*.105,Y,.025,.355,lip)
 # Rolled lip and an inset throat. Winding runs down the outer curve and up the bore.
 prev=None
 for y,r,col in [(.12,.30,salt),(-.32,.39,'deeac9'),(-.68,.66,salt),(-.76,.72,lip),(-.86,.71,rust),(-.88,.61,lip),(-.66,.53,patina),(-.35,.29,'1d3033'),(-.04,.225,'081517')]:
  loop=near.loop([b+Y*y+horizontal(j*tau/14)*r for j in range(14)],col)
  if prev:near.strip(prev,loop)
  prev=loop
 near.cap(prev)
 rod(far,b+Y*.06,b-Y*.8,.28,salt,6,.63)
for filename,records in [('Feet',feet),('Contacts',contacts)]:
 (D/(filename+'.tsv')).write_text('\n'.join(records)+'\n')
names=[]
for (x,z),(a,b)in sorted(chunks.items()):
 name=f'bent {x:02} {z:02}'
 names.append(name);a.write(name);b.write(name+'C')
(D/'Chunks.txt').write_text('\n'.join(names)+'\n')
print(len(names),'cells',len(contacts),'sockets',len(feet),'feet',Counter(''.join(c for c in s.split()[0]if not c.isdigit())for s in contacts))
print('triangles',[sum(len(pair[j].t)for pair in chunks.values())for j in (0,1)],'largest',max(len(a.p)for a,b in chunks.values()))
print('hub',hub)
