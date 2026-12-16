"""Compass inlays. Tessellate the lettering into the enamel so the colours share edges."""
from channel import *
import csv,struct,hashlib
from math import sin,cos,pi,tau,hypot
from lettersea import strokes
marks={}
for l in (here/'Marks.tsv').read_text().splitlines():
 n,word,c,path=l.split('\t')
 marks[n]=(word,c,[[((int(a)-4)/5.45,(int(b)-4)/5.45)for a,b in s.split()]for s in path.split('/')])
brass='eeb966';ink='102e33';teal='165353';bone='fff1b5';dark='362019'
stock=[]
def turn(a,b,p):return (b[0]-a[0])*(p[1]-a[1])-(b[1]-a[1])*(p[0]-a[0])
def area(poly):return sum(x*t-y*s for (x,y),(s,t) in zip(poly,poly[1:]+poly[:1]))*.5
def circle(x,y,r,n):return [(x+r*cos(t*tau/n),y+r*sin(t*tau/n)) for t in range(n)]
def draw(points,color):
 if area(points)<0:points=points[::-1]
 def index(p):
  key=(round(p[0],9),round(p[1],9),color)
  if key not in ids:ids[key]=len(ids)
  return ids[key]
 for a,b in zip(points[1:],points[2:]):
  if turn(points[0],a,b)>2e-7:tris.append((index(points[0]),index(a),index(b)))
def strip(x,y,a,b,r):
 dx,dy=a-x,b-y
 l=hypot(dx,dy)
 u=-r*dy/l;v=r*dx/l
 return [(x-u,y-v),(a-u,b-v),(a+u,b+v),(x+u,y+v)]
def line(path,w):
 for a,b in zip(path,path[1:]):
  if a!=b:yield strip(*a,*b,w)
 for p in path:yield circle(*p,w,4)
def field(outline,parts,fg,bg):
 # Sweep horizontal slabs, splitting whenever polygon edges cross. This keeps
 # the white strokes, their joints and the coloured background disjoint.
 shapes=[outline]+parts
 cuts=set(y for s in shapes for x,y in s);edges=[]
 for i,s in enumerate(shapes):
  for p,q in zip(s,s[1:]+s[:1]):
   if p[1]==q[1]:continue
   if p[1]>q[1]:p,q=q,p
   k=(q[0]-p[0])/(q[1]-p[1]);b=p[0]-k*p[1]
   for l,h,m,n,j in edges:
    if h<=p[1] or l>=q[1] or abs(k-m)<1e-7 or i==j:continue
    y=(n-b)/(k-m)
    if max(p[1],l)<y<min(q[1],h):cuts.add(y)
   edges.append((p[1],q[1],k,b,i))
 queue=sorted(cuts)
 active={}
 def flush(key,y):
  (m,n),(k,j),c=key
  start=active.pop(key)
  draw([(m*start+n,start),(k*start+j,start),(k*y+j,y),(m*y+n,y)],c)
 for a,b in zip(queue,queue[1:]):
  if b-a<1e-6:continue
  y=(a+b)*.5
  intersections=sorted((m*y+n,m,n,j) for l,h,m,n,j in edges if l<y<h)
  inside=set();left=None;spans=set()
  def col():return (fg if len(inside)>1 else bg) if 0 in inside else None
  for x,m,n,j in intersections:
   old=col();inside.symmetric_difference_update({j});new=col()
   if old==new:continue
   if old:spans.add((left,(m,n),old))
   left=(m,n)
  for key in list(active):
   if key not in spans:flush(key,a)
  for key in sorted(spans):active.setdefault(key,a)
 for key in list(active):flush(key,queue[-1])
def ring(c,a,b,n,col):
 p=circle(*c,a,n);q=circle(*c,b,n)
 for i in range(n):draw([p[i-1],p[i],q[i],q[i-1]],col)
def offset(o,u,v,x,y):return (o[0]+x*u[0]+y*v[0],o[1]+x*u[1]+y*v[1])
def seal(o,r,n,v,main=False,small=False):
 word,c,patterns=marks[n]
 u=(v[1],-v[0])
 count=(16 if main else 9) if far else 36 if main else 20 if not small else 12
 ring(o,r,r*.925,count,ink);ring(o,.925*r,.84*r,count,brass)
 if main:ring(o,.84*r,.793*r,count,ink)
 radius=(.793 if main else .84)*r
 def at(x,y):return offset(o,u,v,x*r,y*r)
 parts=[]
 if not far:
  for pat in patterns:
   p=[at(x*(.57 if main else .712),y*(.57 if main else .712)+(.145 if main else 0))for x,y in pat]
   parts.extend(line(p,r*(.043 if main else .051 if small else .059)))
  if main and not far:
   for x,y,a,b in strokes(word):
    sc=.22 if len(word)<=4 else .172
    parts.append(strip(*at(x*sc,y*sc-.50),*at(a*sc,b*sc-.50),.018*r))
 if not parts:draw(circle(*o,radius,count),c)
 else:field(circle(*o,radius,count),parts,bone,c)
def ray(n,k,angle,slip=False):
 v=(sin(angle),cos(angle));u=(v[1],-v[0])
 def p(x,y):return offset((0,0),u,v,x,y)
 def tile(poly,c):draw([p(*q)for q in poly],c)
 if slip:
  seal(p(0,1.21),.324,'Slip',v)
  for y in (1.62,1.81):
   tile([(-.23,y),(.23,y),(.23,y+.083),(-.23,y+.083)],'9B3B27')
  return
 route=[exit for exit in ('Sound','Wood') if directions[n][exit]==k and exit!=k]
 a=1.71;r=.463
 # No paint under the medallions. The lozenge and pointer meet their own rims.
 if not route:
  tile([(-.079,.787),(.079,.787),(.101,1.222),(-.101,1.222)],ink)
  if not far:tile([(-.11,.845),(-.11,1.185),(-.19,1.035)],brass)
 else:
  for j,exit in enumerate(route):
   x=0 if len(route)==1 else (j-.5)*.458
   seal(p(x,1.018),.219,exit,v,small=True)
 seal(p(0,a),r,k,v)
 tile([(-.366,2.233),(.366,2.233),(0,2.525)],ink)
 tile([(-.261,2.223),(.261,2.223),(.261,2.184),(-.261,2.184)],brass)
def build(n):
 global ids,tris
 ids={};tris=[]
 v=(0,1)
 seal((0,0),.779,n,v,True)
 for k in graph[n]:ray(n,k,bearing(n,k))
 if n in slips:
  exit=slips[n];angle=math.atan2(exit[0]-locations[n][0],exit[2]-locations[n][2])
  ray(n,'Slip',angle,True)
 x,h,z=locations[n];y=h+.061
 if n in ('Bird','Crab','Gate','Mud','Fiddler','Heron','Basket'):y=.636
 # Draw a shallow raised insert at the height of the highest plank.
 scale0=scale(n)
 xyz=[(a*scale0,.013,b*scale0) for a,b,c in ids]
 raw=b''.join(struct.pack('<6f4s',*p,0,1,0,bytes.fromhex(c+'ff'))for p,(_,_,c)in zip(xyz,ids))
 raw+=b''.join(struct.pack('<3H',a,c,b)for a,b,c in tris)
 lab=n+(' far' if far else '')
 (out/(lab+'.bin')).write_bytes(raw)
 stock.append((lab,'Beds',x,y,z,len(ids),len(tris),hashlib.sha256(raw).hexdigest()))
slips={row.split('\t')[0]:read(row.split('\t')[1])[1]for row in (here/'Western.tsv').read_text().splitlines()[19:]}
if __name__=='__main__':
 for far in (False,True):
  for n in markers:build(n)
 put('Specs.tsv',stock)
 print('Geometry',sum(r[5] for r in stock),sum(r[6] for r in stock[:20]),sum(r[6] for r in stock[20:]))

