"""D03. Bake local triangle strips for the cup counter and capstan tables."""
from pathlib import Path
from math import pi,sin,cos,asin
import struct,numpy as np
out=Path(__file__).parent/'Output'
P=lambda *v:np.array(v,float)
X,Y,Z=np.eye(3)
def unit(x):return x/np.linalg.norm(x)
def clear():
 global triangles,parts
 triangles=[];parts=[]
def tri(a,b,c,color):
 assert np.linalg.norm(np.cross(b-a,c-a))>2e-7
 triangles.append(struct.pack('<9f4B',*a,*b,*c,*bytes.fromhex(color),255))
def mark(name):parts.append((name,len(triangles)))
def done(j):
 (out/f'Change{j}.bin').write_bytes(b''.join(triangles))
 (out/f'Parts{j}.tsv').write_text(''.join(f'{k}\t{n}\n' for k,n in parts))
 print(j,len(triangles))
def join(a,b,c,d,tint):
 if np.linalg.norm(b-a)>1e-6:tri(a,b,c,tint)
 if np.linalg.norm(d-c)>1e-6:tri(a,c,d,tint)
def lathe(p,n,profile,lo=0,hi=None,phase=0):
 prev=None
 for k,(r,h,tint) in enumerate(profile):
  def vertex(i):
   a=i*2*pi/n+phase
   radius=r(i) if callable(r) else r
   y=h(i) if callable(h) else h
   return p+(X*sin(a)+Z*cos(a))*radius+Y*y
  row=[vertex(i) for i in range(lo,(n if hi is None else hi)+1)]
  if k:
   for i in range(len(row)-1): join(prev[i],prev[i+1],row[i+1],row[i],tint(i) if callable(tint) else tint)
  prev=row
def tube(points,r,n,tint,up=Y):
 last=None
 for j,p in enumerate(points):
  axis=unit(points[min(j+1,len(points)-1)]-points[max(0,j-1)])
  v=unit(np.cross(axis,up));up=unit(np.cross(v,axis))
  rr=r(j) if callable(r) else r
  row=[p+rr*(up*cos(i*2*pi/n)+v*sin(i*2*pi/n)) for i in range(n)]
  if j:
   for i in range(n):
    join(last[i-1],last[i],row[i],row[i-1],tint(j,i) if callable(tint) else tint)
  else:
   for i in range(n):tri(row[i],row[i-1],p,tint(0,i) if callable(tint) else tint)
  last=row
 for i in range(n):tri(p,row[i-1],row[i],tint(j,i) if callable(tint) else tint)
def cup(p,turn,drink=False):
 navy='204557';milk='FFE8B7';clay='894733'
 lathe(p,12,[(0,.005,''),(.059,-.0007,clay),(.066,.016,clay),(.071,.056,navy),(.072,.064,milk),(.073,.073,navy),(.079,.141,milk),(.082,.15,navy),(.074,.15,navy),(.063,.114 if drink else .023,'B59976'),(0,.114 if drink else .023,'4D2823' if drink else '806248')])
 tube([p+(turn*X+Z*.63)*(.055+.043*sin(i*pi/8))+Y*(.083-.042*cos(i*pi/8)) for i in range(9)],.0105,6,milk,turn*Z-X*.63)
def plate(p,r):
 lathe(p,20,[(0,.004,''),(r*.64,-.0007,'386D72'),(r,.021,'184651'),(.99*r,.03,'247679'),(.95*r,.032,'FFF0A0'),(.9*r,.03,'22797B'),(.70*r,.014,'1A525E'),(0,.014,'255758')])
def pie(p,j,mode):
 # Quarter removed towards the customer. The serving sits on its own plate.
 lo,hi=[(0,20),(3,18),(-2,3)][mode]
 def edge(i):return .127 if i%2 else .115
 s=['7B2240','AC3921','5E293E'][j%3]
 crust=['DA792F','C75E25','DF8532'][j%3]
 phase=-pi*.05+(2.32 if mode==2 else 0)
 lathe(p,20,[(0,.003,''),(.085,-.0003,'873523'),(.104,.02,crust),(.111,.067,'B54C22'),(edge,.076,'884224'),(edge,.087,lambda i:'E39743' if i%2 else 'B65121'),(.098,.087,'F5AA52'),(.08,.104,crust),(.042,.112,'EC9845'),(.023,.104,'69201A'),(0,.102,s)],lo,hi,phase)
 if mode:
  for k,reverse in [(lo,True),(hi,False)]:
   a=k*2*pi/20+phase
   v=X*sin(a)+Z*cos(a)
   # The cut edge traces the same fluted profile as the outside.
   for y,y2,r,r2,t in [(0,.02,.085,.104,'FCCC7D'),(.02,.067,.104,.111,s),(.067,.076,.111,edge(k),'FFD284'),(.076,.087,edge(k),edge(k),'E39E51')]:
    a1=p+Y*y;a2=p+Y*y2
    corners=[a1,a1+v*r,a2+v*r2,a2]
    join(*(corners if reverse else corners[::-1]),t)
   rim=[(.098,.087),(.08,.104),(.042,.112),(.023,.104),(0,.102),(0,.087)]
   anchor=p+v*.055+Y*.095
   last=p+Y*.087
   for r,h in rim:
    now=p+v*r+Y*h
    tri(anchor,*([last,now] if reverse else [now,last]),'FFCC78')
    last=now
   for i in range(4):
    c=p+v*(.014+.025*i)+Y*(.04+.009*(i%2))
    q=unit(np.cross(v,Y))*(.0035 if reverse else -.0035)
    a,b=v*.009,Y*.008
    corners=[c-a+q,c-b+q,c+a+q,c+b+q]
    ring=corners if reverse else corners[::-1]
    for left,right in zip(ring,ring[1:]+ring[:1]):tri(left-1.3*q,right-1.3*q,c+q,'F9893F' if i%2 else 'F5C26C')
def counter():
 clear()
 for k in range(5):
  for j in range(5-k):cup(P(1.16+.228*j+.114*k,.15*k,.07),1)
 cup(P(-2.26,0,.424),-1,True)
 mark('cups')
 for j in range(7):
  p=P(-.336-.297*j,0,0)
  plate(p,.143);pie(p+Y*.014,j,1 if j==3 else 0)
  mark('pie'+str(j))
 p=P(-1.227,0,.397)
 plate(p,.166);pie(p+Y*.014+P(-.038,0,.047),3,2)
 mark('serving')
 # Wooden pie server, offset brass ferrule and tapered blade.
 p=P(-.964,0,.378)
 a=[p+P(x,.000 if z<0 else .006,z) for x,z in [(-.056,.06),(.042,.128),(.121,-.141)]]
 for j in range(3):join(a[j],a[j]+Y*.005,a[j-1]+Y*.005,a[j-1],'817060')
 tri(*a,'736153');tri(*(v+Y*.005 for v in a[::-1]),'CCD0BD')
 tube([p+Y*.007+Z*.082,p+P(-.005,.022,.112),p+P(-.031,.022,.152)],.0075,7,'C69F61')
 tube([p+P(-.03,.022,.15),p+P(-.042,.022,.169),p+P(-.085,.021,.225)],lambda i:[.013,.021,.022][i],9,lambda j,i:'B27E39' if j==1 else '6F2A19')
 mark('server')
 done(0)
counter()
def rig(n):
 clear()
 # Board surface y=0. Existing cast feet start at .010, drum centres at .202.
 brass='BF783D';navy='163C43';oak='904025';bone='FCE5A7'
 dye=['B53528','167675','B46324','28628B','8B2139','265044'][n-1]
 handed=1 if n in (1,4,5) else -1
 radius=.018+.0023*n
 posts=[]
 for i in range(5):
  p=X*(.655*i-1.30);r=.073+i*.022
  posts.append((p,r*.52+radius*.975))
  lathe(p,12,[(r+.012,-.004,''),(r+.012,.005,navy),(r+.007,.016,brass),(.91*r,.016,navy)])
  lathe(p,12,[(.39*r,.246,''),(.93*r,.26,oak),(.93*r,.288,brass),(0,.293,brass)])
  lathe(p,6,[(.24*r,.287,''),(.24*r,.32,navy),(.194*r,.327,brass),(0,.327,navy)])
  mark('flange'+str(i))
 # Consecutive inside tangents with short contact arcs.
 links=[0]+[asin((a[1]+b[1])/.655) for a,b in zip(posts,posts[1:])]+[0]
 h=.196
 path=[]
 for i,(p,r) in enumerate(posts):
  side=handed*(-1)**i
  for a in np.linspace(-links[i],links[i+1],5 if i>0 and i<4 else 3):
   path.append(p+P(r*sin(a),h,side*r*cos(a)))
 entry=path[0];exit=path[-1]
 # Feed stock from a spiral with its tangent oriented along the table.
 c=P(-1.928,radius,.018)
 turns=2 if n>3 else 3
 def winding(a):
  r=.262+radius*2.11*a/(2*pi)
  return c+P(r*sin(a),0,-r*cos(a))
 raw=[winding(a) for a in np.linspace(-turns*2*pi,0,turns*20+1)]
 def rise(t):
  return raw[-1]*(1-t)**3+(raw[-1]+X*.299)*(3*t*(1-t)**2)+(entry-X*.305)*(3*t**2*(1-t))+entry*t**3
 feed=raw+[rise(t/9) for t in range(1,9)]+path
 # Spliced eye. Seizing binds two branches into a single neck near the output.
 bend=exit+P(.553,radius-h+.0003,-handed*.112)
 loop=[bend+P(.216*sin(a),0,handed*.13*cos(a)) for a in np.linspace(-1.15,pi+1.15,23)]
 points=feed+[exit+X*.159,exit+X*.252-Y*.02,loop[0]+P(-.023,.014,-handed*.015)]+loop+[loop[-1]+P(-.064,.032,.008*handed)]
 tube(points,radius,8,lambda j,i:bone if (i+j//3)%4 else 'CB9056')
 mark('line')
 for j in range(4):
  a=posts[j][0];b=posts[j+1][0]
  t=links[j+1]
  tangent=P(cos(t),0,-handed*(-1)**j*sin(t))
  mid=a+P(sin(t),0,handed*(-1)**j*cos(t))*posts[j][1]+Y*h+tangent*(.315+.029*sin(j+2*n))
  tube([mid+tangent*q for q in [-.052,-.032,.032,.052]],radius+.003,8,lambda k,i:dye if k==2 else navy)
 mark('whipping')
 # Tie off the returning end at the throat.
 neck=(loop[0]+loop[-1])*.5
 for j in range(3):
  p=neck+P(j*.015,.002,0)
  tube([p+P(0,(radius-.006)*sin(a),(.052+radius)*cos(a)) for a in np.linspace(0,2*pi,13)],.006,5,dye)
 mark('eye')
 done(n)
for j in range(1,7):rig(j)

