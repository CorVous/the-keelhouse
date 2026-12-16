"""Main elevated pedestrian roads. XZ distances in scene metres."""
import csv,sys
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True)
menders.home=out
A=V(207,11,160);B=V(207,213,-2040);C=V(899,213,-2040)
D=V(244,168,2230);E=V(899,168,2230);F=V(899,49,620)
G=V(207,92,-1720);H=V(87,6,160);I=V(280,150,2892);J=V(774,150,2892)
pool=[A,B,C,D,E,F,H,I,J]
names=['Orchard','Splice','Harbour','Gauge','Spring','Comb','Seed','Neap','Flood']
turns={o:(14.6 if k<6 else 10) for k,o in enumerate(pool)}
turns[F]=15.97
palette=['ba5534','17665e','164b66','a95232','235d74','357165','21656a','336479','22505a','195c66','2b4a68']
routes=[
('Seed run',9,[V(87,2,68),H,A]),
('West lock',12,[A,V(207,13,-102),V(197,25,-424),V(165,25,-887),V(165,51,-1300),G,B]),
('Towpath',11,[B,V(196,111,-2310),V(202,35,-2770),V(202,25,-3110),V(202,25,-3345)]),
('Crossing',18,[B,V(445,280,-2040),V(615,280,-2040),C]),
('Harbour arm',12,[C,V(895,83,-2450),V(879,37,-2910),V(875,25,-3345)]),
('East lock',14,[C,V(902,54,-1620),V(879,20,-960),V(840,20,-370),V(879,48,325),F]),
('Spring arcade',13,[F,V(939,78,1140),V(934,101,1530),E]),
('Intake',17,[E,D]),
('Gauge walk',14,[D,V(185,92,1620),V(106,56,1190),V(91,27,650),A]),
('Inside neck',13,[A,V(491,44,294),F]),
('Head reach',12,[D,V(280,150,2670),I,J,V(774,150,2680),E])]
def level(v):return V(v[0],0,v[2])
def dist(v):return hypot(*v)
def flat(p):return 16 if p[2] in (160,-1720,-2040,2230,620,1010) else 0
def board(k):
 global title,nodes,lat,run,f,x,start,end,grade,length,tone,width
 title,width,nodes=routes[k];tone=palette[k]
 run=[dist(level(b-a)) for a,b in pairwise(nodes)]
 f=[level(b-a).unit()for a,b in pairwise(nodes)];x=[Y.cross(v)for v in f]
 lat=[width*.5]*len(run)
 start=[flat(p)for p in nodes[:-1]];end=[flat(p)for p in nodes[1:]]
 grade=[(b[1]-a[1])/(run[i]-start[i]-end[i])for i,(a,b) in enumerate(pairwise(nodes))]
 length=[turns.get(p,4.15 if j and j<len(run) else .17) for j,p in enumerate(nodes)]
 if k==9:length[1]=0
 if k==1:length[5]=0
def road(i,u,d):
 return nodes[i]+x[i]*u+f[i]*d+Y*(grade[i]*max(0,min(d-start[i],run[i]-start[i]-end[i])))
def joint(i,u):
 # Offset roads meet on a bisector. u is the width fraction.
 h=(f[i]-f[i-1]).dot(x[i-1])/(1+f[i].dot(f[i-1]))
 a,b=lat[i-1]*u,lat[i]*u
 g=0 if end[i-1] else grade[i-1]
 k=0 if start[i] else grade[i]
 c=f[i-1].dot(f[i])
 left=road(i-1,a,run[i-1]-length[i])+Y*.033
 right=road(i,b,length[i])+Y*.033
 mid=nodes[i]+(x[i]+x[i-1])*((a+b)*.5/(1+c))

 d=h*a
 # Near the inside corner the new tread has to clear whichever span is higher.
 w=abs(d)/c+.155
 lo,hi=g*(-d-w),k*(d+w)
 if d>=0:
  lo=max(lo,k*(d-w*c))
  hi=max(hi,g*(w*c-d))
 pa=mid-f[i-1]*w+Y*(lo+.065)
 pb=mid+f[i]*w+Y*(hi+.065)
 return [left,pa,mid+Y*((lo+hi)/2+.065),pb,right]
def quad(a,b,c,d,clr,solid=False):
 if (c-a).cross(b-a)[1]<0:a,b,c,d=d,c,b,a
 face(clr,a,b,c);face(clr,a,c,d)
 if solid and not far:contact.extend([(a,c,b),(a,d,c)])
contact=[];checks=[];sites=[];shots=[];lengths=[]
def sample(label,pts,sep=.1):
 if far:return
 for a,b in pairwise(pts):
  n=ceil(dist(b-a)/sep)
  if n:
   for j in range(n):checks.append((label,*(a+(b-a)*(j/n))))
 checks.append((label,*pts[-1]))
def batch(label,o):
 finish(label+(' distant' if far else ''),o);begin()
teal='174653';orange='c75029';fog='789193';night='284556';wheat='ffb951';cream='ffe1a0'

def addshot(n,p,target,fov=70):
 if not far:shots.append((n,*p,*target,fov))
def addgate(name,p,d):
 if not far:sites.append((name,*p,*d))
gaps={}
for row in (here/'Doors.tsv').read_text().splitlines():
 k,i,s,a,b,tag=row.split('\t')
 gaps.setdefault((int(k),int(i),int(s)),[]).append((float(a),float(b),tag))

def cutbox(p,q,s):
 # Narrow solid on both faces. One box per straight stretch.
 u=level(q-p).unit().cross(Y)*.05
 h=Y*1.12
 a,b,c,d=p+u,q+u,q-u,p-u
 for w,v in [(a,b),(b,c),(c,d),(d,a)]:contact.extend([(w,v,v+h),(w,v+h,w+h)])
 contact.extend([(a+h,b+h,c+h),(a+h,c+h,d+h),(a,d,c),(a,c,b)])

def guard(p,q,tip0=False,tip1=False):
 if dist(q-p)<.025:return
 t=level(q-p).unit();n=Y.cross(t)
 if not far:
  cutbox(p-Y*.029,q-Y*.029,1)
  lengths.append((tone,*p,*q))
 cap={'ba5534':'efc98c','17665e':'e5ad59','164b66':'b2d9d1','a95232':'f4ba67','235d74':'dcb174','357165':'ffe1ab','21656a':'dda055','336479':'eac08c','22505a':'e8ac5c','195c66':'cf9352','2b4a68':'cbdad0'}[tone]
 if far:
  face(cap,p+Y*.96,q+Y*.96,q+Y*1.071,p+Y*1.071)
  face(cap,p+Y*1.071-n*.068,p+Y*1.071+n*.068,q+Y*1.071+n*.068,q+Y*1.071-n*.068)
 else:
  beam(p+Y*1.025,q+Y*1.025,.153,.104,cap,Y)
  beam(p+Y*.135,q+Y*.135,.078,.132,tone,Y)
  for h in [.454,.736]:beam(p+Y*h,q+Y*h,.039,.039,iron,Y)
 m=ceil(dist(q-p)/3.54)
 for j in range(m+int(tip1)):
  a=p+(q-p)*(j/m);end=(j==0 and tip0)or(j==m and tip1)
  if far:
   face(tone,a-t*.068,a+t*.068,a+t*.068+Y*1.04,a-t*.068+Y*1.04)
   if end:face(cream,a-t*.128+Y,a+t*.128+Y,a+t*.128+Y*1.54,a-t*.128+Y*1.54)
   continue
  h=.093 if end else .052
  box(a+Y*.48,n*h,Y*.552,t*h,tone)
  if j%4==0 or end:
   box(a+Y*.186,n*.1,Y*.1,t*.099,copper)
   box(a+Y*.89,n*.08,Y*.057,t*.083,brass)
  if end:
   # Deck-edge pilot light with pierced metal hood.
   rod(a+Y*.92,a+Y*1.19,.145,tone,8)
   for z in [1.16,1.48]:rod(a+Y*z,a+Y*(z+.047),.159,brass,8)
   rod(a+Y*1.20,a+Y*1.48,.117,lit,8)
   for side in sides:
    rod(a+Y*1.2+side*t*.114,a+Y*1.49+side*t*.114,.021,ink,5)
   frustum(a+Y*1.52,a+Y*1.62,.16,.074,tone,8)
   rod(a+Y*1.62,a+Y*1.67,.039,brass,8)
def elbow(i):
 # A small expansion joint, narrower than the high Salt aprons.
 count=ceil(width/.66)
 def edge(u):return joint(i,u)
 for j in range(count):
  a=edge(-1+2*j/count);b=edge(-1+2*(j+1)/count)
  for z,(p,q)in enumerate(pairwise(a)):
   r,s=b[z:z+2]
   col=brass if j in (0,count-1) else [night,ink,'34505d','284955'][j%4] if z in (1,2) else ['526e72','557175','587577'][j%3]
   quad(p,q,s,r,col,True)
   if z in (0,3) and not far:
    m=.15 if z==0 else .85
    c=(p+r)*(1-m)*.5+(q+s)*m*.5
    rod(c-Y*.016,c+Y*.017,.046,brass,6)
   if j==0:face(iron,p,q,q-Y*.24,p-Y*.24)
   if j==count-1:face(iron,s,r,r-Y*.24,s-Y*.24)
   if z==0:face(iron,p,r,r-Y*.12,p-Y*.12)
   if z==3:face(iron,q,s,s-Y*.12,q-Y*.12)
   quad(p-Y*.24,q-Y*.24,s-Y*.24,r-Y*.24,iron)
 for u in range(-6,7):
  sample('0 '+title+' '+str(i)+' '+str(u),edge((1-1.45/width)*u/6),.085)


arms={p:[] for p in pool}
def mainroads(k):
 board(k)
 for i,span in enumerate(run):
  if not far:
   if nodes[i] in arms:arms[nodes[i]].append((f[i],lat[i],length[i],tone,title))
   if nodes[i+1] in arms:arms[nodes[i+1]].append((-f[i],lat[i],length[i+1],tone,title))
  lo=length[i];hi=span-length[i+1]
  if k==9:
   if i==0:hi=37.83
   else:lo=497.38
  if i and nodes[i] not in pool and nodes[i]!=G and k!=9:elbow(i)
  for s in sides:
   u=s*(lat[i]-.18)
   # Existing Crown ramps and split. Preserve both edges and all gates.
   first,last=lo,hi
   if k==1 and i==4 and s==-1:last=373.0
   if k==1 and i==5 and s==-1:first=10.85
   if k==5 and s==-1 and i==1:last=span-2.24
   if k==5 and s==-1 and i==2:first=2.46
   pieces=[];a=first
   for left,right,tag in gaps.get((k,i,s),[]):
    assert a<left<right<last,(title,i,a,left,right,last)
    pieces.append((a,left))
    a=right
    m=(left+right)*.5
    addgate(tag,road(i,u,m),x[i]*s)
    if tag in ['Pools gate','Clay gate','Ebb','Neap','Splice pier','Heel','Lark watch','Swing bridge','Gills','Seedfall','Draft','Kite bridge','Strainer','Gauge','West return','South wash','Wind','North wash']:
     addshot(tag,road(i,s*1.28,m-8)+Y*1.53,road(i,u,m)+Y*1.08)
   pieces.append((a,last))
   for a,b in pieces:
    ds=[a]+[d for d in (start[i],span-end[i])if a+.05<d<b-.05]+[b]
    pts=[road(i,u,d)+Y*.027 for d in ds]
    for j,(p,q)in enumerate(pairwise(pts)):
     guard(p,q,j==0 and (a!=first or first!=lo),j==len(pts)-2 and (b!=last or last!=hi))
   if i and nodes[i] not in pool and nodes[i]!=G and k!=9:
    if k==5 and i==2 and s==-1:
     addgate('Slings',nodes[i]-x[i]*6.82,-x[i])
     addshot('Slings',road(i,1,8)+Y*1.62,nodes[i]-x[i]*6.7+Y*.76)
    else:
     for p,q in pairwise(joint(i,u/lat[i])):guard(p,q)
   # Turn back along both shoulders where a broad road narrows at a bridge.
   if k==0 and i==0 or k in (2,4) and i==len(run)-1:
    d=first if k==0 else last
    door={0:1.89,2:2.14,4:3.17}[k]
    q=road(i,door*s,d)+Y*.027
    guard(road(i,u,d)+Y*.027,q,False,True)
    if s<0:addgate(title+' foot',road(i,0,d),f[i]*(-1 if k==0 else 1))
  for u in [-1.38,1.38]:
   label='Line '+title+' '+str(i)+' '+str(u)
   sample(label,[road(i,u,d)for d in [lo]+[d for d in (start[i],span-end[i]) if lo<d<hi]+[hi]],.18)
  if k in (0,2,4) and (i==0 if k==0 else i==len(run)-1):
   addshot(title+' foot',road(i,1,9 if k==0 else span-9)+Y*1.54,road(i,0,0 if k==0 else span)+Y*1.08)
  if k==4 and i==2:addshot('Derricks',road(i,1,329)+Y*1.6,road(i,-5,319)+Y)
  batch(title+' meridian '+str(i+1),nodes[i]+f[i]*((lo+hi)/2)+Y*(nodes[i+1][1]-nodes[i][1])*.5)


# For every throat the far end has a matching junction colour and glyph.
# A route without another chart uses the destination on the existing signs.
local=['lockwater','pier','harbour','bellows','springs','comb','seed','intake','harp']
def destination(o,d):
 if o==F and d==X:return 'rain'
 for title,width,chain in routes:
  if o not in chain:continue
  index=chain.index(o)
  for j in (-1,1):
   h=index+j
   if h<0 or h>=len(chain) or level(chain[h]-o).unit().dot(d)<.99999:continue
   for m in range(h,len(chain)if j==1 else -1,j):
    if chain[m]in pool:return local[pool.index(chain[m])]
   return {'Towpath':'lark','Seed run':'yard','Harbour arm':'cape'}[title]
 raise ValueError((o,d))
def legend(pt,d,word,size):
 w=Y.cross(d)
 for x1,y1,x2,y2 in strokes(terms[word]):
  a=pt+size*(w*x1+d*y1);b=pt+size*(w*x2+d*y2)
  beam(a-(b-a).unit()*.017,b+(b-a).unit()*.017,.082*size,.009,cream,Y)
def badge(o,d,r,leg):
 w=Y.cross(d)
 aim=destination(next(p for p in pool if dist(p-o)<.1),d)
 word=terms[aim]
 y=o+d*(4.94 if ((dist(o-F)<.1 and d[2]<0) or (dist(o-A)<.1 and d[0]>.8)) else 3.74 if r>8 else 3.25)
 side=w*(.34*len(word)+.24)
 for h,c,factor in [(.013,brass,1),(.021,ink,.935)]:
  a=y+Y*h
  v=side*factor;b=d*(.632*factor)
  quad(a-v-b,a+v-b,a+v+b,a-v+b,c)
 legend(y+Y*.031,d,aim,.93)
 if r<8:return
 # Thin strips pick up the bearing beyond the lettering.
 for s in sides:
  m=w*s*(leg-.94)
  beam(o+d*(8.1 if ((dist(o-F)<.1 and d[2]<0) or (dist(o-A)<.1 and d[0]>.8)) else 6.3)+m*.347+Y*.018,o+d*(r-.27)+m+Y*.018,.052,.014,brass,Y)
  for i in range(5):
   p=o+m*(1-i*.033)+d*(r-.32-i*.46)
   rod(p+Y*.006,p+Y*.028,.065,iron,7)
   rod(p+Y*.028,p+Y*.036,.033,brass,6)

def chart(o,k):
 if k==6:o=o+Z*2.52-X*.58
 # West is always -X. Heights left implicit. The eastern tide line is clear
 # of Sound and Salt, and the tiny fork in the south is the two launch horns.
 def pos(p):return o+X*((p[0]-493)*.00258)+Z*((p[2]+110)*.00056)
 for radius,y,c in [(2.61,.006,ink),(2.52,.010,brass),(2.465,.014,'183842'),(2.205,.018,'225363')]:
  rod(o-Y*.022,o+Y*y,radius,c,48)
 if far:
  rod(pos(pool[k])+Y*.02,pos(pool[k])+Y*.042,.18,glass,8)
  return
 for i,t in enumerate(steps(48)[:-1]):
  d=X*sin(t)+Z*cos(t)
  beam(o+Y*.021+d*(2.22 if i%4==0 else 2.32),o+Y*.021+d*2.437,.048 if i%4==0 else .022,.012,cream,Y)
 # The home glyph sits to the right of the plan.
 legend(o+X*1.573+Y*.033,Z,local[k],.32)
 # Stencil over dark water. Doglegs are preserved at the two sluices.
 for r,(_,_,pts) in enumerate(routes):
  for a,b in pairwise(pts):
   beam(pos(a)+Y*.028,pos(b)+Y*.028,.05,.016,cream,Y)
 for p in pool+[G]:
  if p!=pool[k]:rod(pos(p)+Y*.022,pos(p)+Y*.043,.072,orange,10)
 for r,y,c in [(.203,.044,ink),(.175,.047,wheat),(.115,.051,orange),(.064,.053,lit)]:
  rod(pos(pool[k])+Y*.016,pos(pool[k])+Y*y,r,c,20)
def plaza(k,o):
 global tone
 legs=list(arms[o])
 if o==F:
  legs.append((X,2.7,6.45,'ba5534','Comb descent'))
  addgate('Comb descent',o+X*6.45,X)
 legs.sort(key=lambda v:atan2(v[0][0],v[0][2]))
 center=o+Y*.037
 chart(center,k)
 def boundary(leg,s):
  d,w,r,c,name=leg
  return center+d*r+Y.cross(d)*(w-.18)*s
 # Radial bands cover the original yellow deck edges at each intersection.
 def panel(a,b,clr,wall):
  if (b-center).cross(a-center)[1]<0:a,b=b,a
  v=a-center;w=b-center
  if not far:contact.append((center,b,a))
  face(clr,center,a,b);face(iron,center-Y*.46,b-Y*.46,a-Y*.46)
  face(iron,a,b,b-Y*(.46 if wall else .109),a-Y*(.46 if wall else .109))
  if not far:
   e=(a+b)*.5
   if dist(b-a)>.22:
    beam(a+.012*Y-.12*v.unit(),b+.012*Y-.12*w.unit(),.078,.017,brass,Y)
    if wall:rod(e-Y*.48,e-Y*.047,.063,copper,6)
 for l,(leg,nxt)in enumerate(pairwise(legs+[legs[0]])):
  d,half,r,tone,label=leg;x0=Y.cross(d)
  a=boundary(leg,-1);b=boundary(leg,1);c=boundary(nxt,-1)
  for j in range(14):
   p=a+(b-a)*j/14;q=a+(b-a)*(j+1)/14
   panel(p,q,('506a70','49636b','516b72','496870')[j%4],False)
  if not far:badge(center,d,r,half)
  # A pair of enamel arrowheads on the bearing of the outgoing road.
  for j in [0,1]:
   r0=min(6.17,r-.65)-j*.74
   p=center+d*(r0+(1.41 if ((o==F and d[2]<0) or (o==A and d[0]>.8)) else 0))+Y*.016
   for side in sides:
    v=side*x0*.73-d*.46
    quad(p,p+v,p+v-d*.235,p-d*.235,cream if j else brass)
  if not far:
   for u in [-1.32,0,1.32]:
    sample('Junction '+names[k]+' '+label+' '+str(l)+' '+str(u),[o+u*x0,o+u*x0+d*(r+.69)],.095)
  # Fill the outer corner between two consecutive throats. A broad turn
  # uses an arc. At the inner corner keep the original throats unobstructed.
  gap=dist(c-b)
  theta=atan2((b-center).cross(c-center)[1],(b-center).dot(c-center))
  if theta< -pi/2:theta+=tau
  if theta<=0:raise ValueError((names[k],label,nxt[-1],theta))
  count=max(1,ceil(theta/.235))
  def arc(t):
   v=b-center
   return center+(cos(theta*t)*v.unit()+sin(theta*t)*Y.cross(v).unit())*((1-t)*dist(v)+t*dist(c-center)-max(0,min(3.38,theta-1.2))*sin(t*pi))
  for j in range(count):
   p,q=arc(j/count),arc((j+1)/count)
   panel(p,q,'2a515b' if j%2 else '345961',True)
   guard(p,q,j==0,j==count-1)
   if dist(p-q)>.52:
    u=((p+q)*.5-center).unit()
    beam(center+u*1.3-Y*.92,(p+q)*.5-Y*.61,.23,.41,iron,Y)
    beam(center+u*3-Y*2.2,(p+q)*.5-u*.42-Y*.62,.23,.26,copper,Y)
 for rr in [3.1,5.6]:
  sample('Circle '+names[k]+' '+str(rr),circle(o,X,Z,rr,116),.102)
 addshot(names[k]+' plan',o+Y*20-Z*5,o,81)
 addshot(names[k]+' eye',o-legs[0][0]*.1+legs[0][0]*(legs[0][2]-.4)+Y*1.61,o+Y*.72,75)
 if k in (0,3,5,7):addshot(names[k]+' chart',o+Y*2.53-Z*2.4,o+Z*.34,82)
 if k in (0,5,8):addshot(names[k]+' letters',o+legs[0][0]*.17+Y*1.61,o+legs[0][0]*3.6,66)
 if k==6:addshot('Seed chart',o+Y*2.9-Z*.26,o+Z*2.52-X*.58,76)
 if k==0:addshot('Tube',o+V(10,1.61,6),o+V(15,1,14),81)
 batch(names[k]+' chart',o)


def traverse():
 for k in range(len(routes)):
  board(k)
  for s in sides:
   pts=[]
   for i,span in enumerate(run):
    # Pass the six western stations on the side clear of stairs.
    u=(-1.65+.74*s) if k==0 and i==0 else (1.99+.61*s) if k==1 and i==0 else (1.72+.75*s) if k in (1,2,8) else (-1.28+.82*s) if k==10 else 1.13*s if k in (0,4) else 1.78*s
    lo=length[i];hi=span-length[i+1]
    if i==0:
     if nodes[i] in turns:pts.append(nodes[i])
     else:pts.append(road(i,0,lo))
    if i:
     if nodes[i] in pool or nodes[i]==G or k==9:pts.append(nodes[i])
     else:pts.extend(joint(i,u/lat[i]))
    a=lo+4.5 if nodes[i] in pool+[G] or i==0 else lo
    b=hi-4.5 if nodes[i+1] in pool+[G] or i==len(run)-1 else hi
    for d in sorted(set([a,b]+[q for q in (start[i],span-end[i])if lo<=q<=hi])):
     w=min(1,max(0,(d-lo)/(a-lo))) if d<a else min(1,max(0,(hi-d)/(hi-b))) if d>b else 1
     pts.append(road(i,u*w,d))
   pts.append(nodes[-1] if nodes[-1] in turns else road(i,0,hi))
   sample('Through '+title+' '+str(s),pts if s==1 else pts[::-1],.142)
 for tag,a,b,c,g,h,j in sites:
  p=V(a,b,c);d=V(g,h,j)
  if tag=='Slings':
   sample('Door Slings',[V(877.3,20,-960),V(875,20,-960),V(869,21.875,-960.375)],.085)
   continue
  sample('Door '+tag,[p-1.42*d,p+1.65*d],.09)

def save():
 for name,data in [('Specs',models),('Samples',checks),('Views',shots),('Lengths',lengths),('Gates',sites)]:
  with (out/(name+'.tsv')).open('w',newline='')as f0:
   csv.writer(f0,delimiter='\t',lineterminator='\n').writerows(data)
 with (out/'Surface.bin').open('wb')as f0:
  for tri in contact:
   for p in tri:f0.write(struct.pack('<fff',*p))
 print(len(models),'meshes',len(checks),'positions',len(contact),'triangles in contact mesh')
if __name__=='__main__':
 for far in [False,True]:
  begin()
  for k in range(len(routes)):mainroads(k)
  for k,o in enumerate(pool):plaza(k,o)
 far=False
 traverse()
 save()
