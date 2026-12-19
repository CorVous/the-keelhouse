"""Spliced timber across the flag beds. Positions in metres, Y up."""
from pathlib import Path
import sys,re,csv
from collections import Counter
site=Path(__file__).resolve().parent
sys.path[:0]=[str(site.parent),str(site.parent/'deck')]
from tidewalk import *
menders.home=site
wet="Wetland - causeway and passing place"
watch="Listening station - watch room and tide gauge"
quay="Quiet Market - cloth hall"
origins={wet:V(0,0,17),watch:V(0,0,-7),quay:V(39,5,57)}
def vec(field):return V(*(round(float(x),5)for x in re.findall(r': ([-+.eE0-9]+)',field)))
hiddenBefore={l.split('\t')[3]for l in (site.parent.parent/'Hide.tsv').read_text(encoding='utf8').splitlines()}
src=[]
for r in (site.parent/'original.tsv').read_text(encoding='utf8').splitlines():
 g,l,o,i,a,c,m,p,s,q=r.split('\t')
 if g in origins and i not in hiddenBefore and a=='1':
  src.append([g,l,o,i,c,vec(p)+origins[g],vec(s),vec(q)])
assert Counter(r[0] for r in src)=={wet:108,watch:1,quay:109}
pairs=[]
def batch(name,origin,test):
 finish(name,origin)
 pairs.extend((name,*r[1:5])for r in src if test(*r[:2]))
def edge(a,b,w,h,c):
 along=(b-a).unit()
 box((a+b)*.5,Y.cross(along)*(.5*w),Y*(.5*h),(b-a)*.5,c)
def compass(p,r,far=False):
 # Every sector ends at the same spoke as the next one. The enamel, rays,
 # rim and centre share their cut edges, including on the distant mesh.
 center=p+Y*.009
 steps=1 if far else 3
 def point(i,radius):
  a=(i%16)*pi/8
  return center+(Z*cos(a)+X*sin(a))*(r*radius)
 for i in range(16):
  j=(i+1)%16
  tip=lambda k:point(k,.236 if k%2 else .58 if k%4 else .866)
  a,b=point(i,.11),point(j,.11)
  m,n=tip(i),tip(j)
  face(brass,center,b,a)
  face(gold if i%2==0 else copper,a,b,n,m)
  face(blue,m,n,point(j,.921))
  for k in range(steps):
   u=i+k/steps;v=i+(k+1)/steps
   m0,m1=point(u,.921),point(v,.921)
   b0,b1=point(u,1),point(v,1)
   face(blue,m,m1,m0)
   face(brass,m0,m1,b1,b0)
   if not far:
    face(brass,b0,b1,b1-Y*.023,b0-Y*.023)
    face(brass,p-Y*.014,b0-Y*.023,b1-Y*.023)
def station():
 begin()
 # Join around the exterior walls and align along the watch room threshold.
 floor(V(0,0,-13),12,Z*17,65,lambda i:[-6,-2.6+((i*7)%5)*.44,.8+(i%4)*.47,6],['704637','734834','80533f','83523a','89573b','724130'])
 for x in (-5.65,5.65):
  cube(V(x,.002,-4.5),.073,.012,16.89,brass)
 for z in (-12.82,-3.79,3.75):
  cube(V(0,.004,z),11.39,.01,.049,brass)
 for s in sides:
  cube(V(s*1.68,.001,1.19),.112,.012,5.59,copper)
  cube(V(s*1.643,.009,1.19),.019,.003,5.585,gold)
 compass(V(0,0,.6),.94)
 for k in [0,1,2]:
  for s in sides:
   edge(V(.301*s,.004,2.08+k*.49),V(0,.004,2.29+k*.49),.058,.012,brass)
 batch('Yera - compass pier',V(0,0,-5),lambda g,l:g==watch)
def bridge():
 begin()
 floor(V(0,0,4),3.6,Z*11,37,lambda i:[-1.8,1.8],planks,True)
 floor(V(0,0,15),7.6,Z*5,17,lambda i:[-3.8,-1.1+(i%4)*.61,3.8],weather)
 floor(V(9,0,23),5,Z*4,14,lambda i:[-2.5,2.5],weather)
 for s in sides:
  cube(V(s*1.68,.001,9.5),.14,.016,10.994,copper)
  cube(V(s*1.633,.01,9.5),.022,.005,10.994,gold)
 # The diagonal is clipped at the actual rim of each landing. No covered boards.
 a=V(2,.014,18);b=V(9,.014,25);d=(X+Z).unit();u=Y.cross(d)
 def limits(r):
  return (min(1.8*sqrt(2)-r,2*sqrt(2)+r),dist(a,b)-min(2.5*sqrt(2)+r,2*sqrt(2)-r))
 def point(r,t,h=0):return a+u*r+d*t+Y*h
 def board(r0,r1,height,depth,col,gap):
  l,r=r0+gap,r1-gap
  f0,g0=limits(l);f1,g1=limits(r)
  # The cross grain is cut against the two independent corners.
  p=[point(l,f0+.002,height),point(r,f1+.002,height),point(r,g1-.002,height),point(l,g0-.002,height)]
  q=[v-Y*depth for v in p]
  face(col,*p);face(shade,*q[::-1]);strip(p+[p[0]],q+[q[0]],col)
 cut1=-.1*sqrt(2);cut2=-.25*sqrt(2)
 cuts=[-1.8,-1.53,-1.24,-.94,-.655,cut2,cut1,.14,.42,.69,.98,1.27,1.55,1.8]
 for i,(l,r)in enumerate(pairwise(cuts)):
  board(l,r,-.064,.252,shade,.00012)
  board(l,r,0,.066,planks[(i*5)%len(planks)],.0032)
  mid=(l+r)*.5;lo,hi=limits(mid)
  for t in (lo+.21,hi-.21):
   p=point(mid,t);rod(p-Y*.005,p+Y*.002,.017,iron,6)
 for s in sides:
  board(s*1.68-.069,s*1.68+.069,.009,.017,copper,.001)
  board(s*1.633-.011,s*1.633+.011,.012,.004,gold,.001)
 for x,z,w,theta in [(0,5,1.8,0),(0,10,1.8,0),(0,14,1.8,0),(0,16,3.75,0),(0,19,3.75,0),(5.5,21.5,1.8,pi/4),(9,24,2.45,0),(9,26,2.45,0)]:
  cen=V(x,0,z);dir=X*cos(theta)-Z*sin(theta)
  edge(cen-dir*w-Y*.457,cen+dir*w-Y*.457,.418,.293,blue)
  for s in sides:
   p=cen+dir*(s*(w-.24));pile(p[0],p[2])
   beam(p-Y*1.288,p-dir*s*.895-Y*.518,.166,.16,oak)
   rod(p+dir*s*.207-Y*.453,p+dir*s*.286-Y*.453,.054,brass,8)
 compass(V(.615,0,17.57),.795)
 compass(V(9,0,25),.587)
 batch('Pilo - folded crossing',V(4,0,15),lambda g,l:g==wet and l in ('Promenade','Edge stripe','Passing place','Sleeper','Turnout','Driven pile'))
def bench(p,sign,span):
 # Curved ribs carry the seat and an inclined five-slat back.
 def q(x,y,z):return p+X*(x*sign)+Y*y+Z*z
 for i in range(6):
  cube(q(-.299+.122*i,.438,0),.113,.097,span,planks[(i+1)%len(planks)])
 for i in range(5):
  cube(q(-.281-i*.022,.568+.108*i,0),.072,.099,span,weather[(i+1)%len(weather)])
 for k in (-1,1):
  z=k*(span*.5-.224)
  for x in (-.221,.221):
   rod(q(x,0,z),q(x,.398,z),.06,blue,8)
   rod(q(x,.001,z),q(x,.067,z),.108,brass,8)
  rod(q(-.393,.356,z),q(.34,.356,z),.052,iron,8)
  rod(q(-.34,.291,z),q(-.441,1.111,z),.059,blue,8)
  rod(q(-.45,1.062,z),q(-.45,1.145,z),.074,brass,9)
 for x in (-.377,.36):cube(q(x,.426,0),.026,.104,span,brass)
 cube(q(-.379,1.07,0),.106,.049,span,copper)
def lights(p,scale):
 def at(h):return p+Y*h*scale
 def shaft(a,b,r,col,n=8):rod(at(a),at(b),r*scale,col,n)
 shaft(.01,.158,.136,iron);shaft(.13,.205,.109,brass)
 shaft(.192,1.94,.063,blue)
 for h in (.306,1.635,1.86):shaft(h,h+.076,.081,brass)
 frustum(at(1.905),at(2.108),.083*scale,.251*scale,iron,8)
 shaft(2.104,2.145,.254,copper)
 frustum(at(2.133),at(2.581),.163*scale,.223*scale,lit,8)
 for a in steps(8)[:-1]:
  d=(X*cos(a)+Z*sin(a))*scale
  rod(at(2.106)+d*.179,at(2.616)+d*.234,.014*scale,blue,5)
 shaft(2.571,2.635,.295,brass)
 frustum(at(2.621),at(2.793),.317*scale,.079*scale,patina,8)
 shaft(2.785,2.866,.064,brass)
def trim(group):
 sideset=[r for r in src if r[0]==group]
 begin()
 posts=[V(7.32,0,27),V(10.68,0,27)] if group==wet else []
 for _,l,o,_,_,p,sz,q in sideset:
  if l=='Handrail':
   v=V(2*q[3]*q[1],0,1-2*q[1]*q[1]).unit()
   a=p-Y*1.04-v*(sz[2]/2)
   length=sz[2]
   if group==wet and p[2]<10:length=10.996
   railing(a,a+v*length,posts)
  elif l=='Seat':bench(p-Y*.4,1 if group==wet else -1,sz[0])
  elif l=='Lamp standard':
   base=p-Y*(sz[1]*.5)
   if sz[1]<1:
    outward=X*(1 if base[0]>0 else -1)
    base+=outward*.167
    cube(base-outward*.127-Y*.061,.407,.126,.21,blue)
    rod(base-Y*.006,base+Y*.022,.088,brass,8)
    beam(base-Y*.095,base-outward*.161-Y*.291,.076,.071,copper)
   lights(base,.453 if sz[1]<1 else 1)
 batch('Pilo - lantern rail' if group==wet else 'Vela - outer galleries',V(4,0,16)if group==wet else V(45,5,51),lambda g,l:g==group and l in ('Stanchion','Rail infill','Handrail','Lamp standard','Rain cap','Porcelain shade','Seat','Backrest','Leg'))
def export():
 assert len({r[3] for r in pairs})==len(src)==len(pairs)
 for k,data in [('Models',models),('Hide',pairs)]:
  with (site/(k+'.tsv')).open('w',newline='',encoding='utf8')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
if __name__=='__main__':
 from egrets import perch
 station();bridge();trim(wet);trim(quay)
 for p,a,h,key in [(V(3.53,-.137,11.75),-2.47,False,'watching'),(V(-5.57,-.566,17.72),.83,True,'fishing')]:
  begin();perch(p,a,h);finish('Pilo - '+key+' egret',p)
 export()

