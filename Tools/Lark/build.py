"""Build the Lark rescue walk in local metres. Run python -B Tools/Lark/build.py."""
import sys,csv
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True)
menders.home=out
base=V(207.5,25,-3149)
contacts=[]; walks=[]
low=-22.9
bay=-3.4
rust='963624'; orange='e65a23'; cream='ffe5ae'; pine='18575b'; deep='17333d'
def batch(name):
 finish(name,O)
 model=models[-1]
 models[-1]=(*model[:2],*base,*model[5:])
 begin()
def solid(name,p,x,y,z,pitch=0):
 contacts.append((name,*(base+p),x,y,z,pitch))
def span(a,b,w,h,c):
 beam(a,b,w,h,c,X if abs((b-a).unit()[0])<.7 else Z)
def route(*points):
 for a,b in pairwise(points):
  delta=b-a
  n=ceil(sqrt(delta.dot(delta))/.25)
  cross=delta.cross(Y).unit()
  for k in range(n+1):
   for side in (-.64,0,.64):walks.append((*((a+delta*(k/n)+cross*side)+base),))
def lantern(p,sz=1):
 for y,r,h,c in [(0,.16,.08,ink),(.08,.125,.24,lit),(.32,.17,.05,brass),(.37,.1,.055,iron)]:
  rod(p+y*sz*Y,p+(y+h)*sz*Y,r*sz,c,10)
 for d in (X,-X,Z,-Z):rod(p+sz*(.124*d+.07*Y),p+sz*(.124*d+.33*Y),.012*sz,blue,5)
def rail(a,b,lights=False):
 d=b-a
 n=ceil(sqrt(d.dot(d))/2.6)
 for k in range(n+1):
  p=a+d*(k/n)
  if p in posts:continue
  posts.add(p)
  cube(p+Y*.46,.099,1.14,.099,blue)
  cube(p+.09*Y,.15,.18,.15,ink)
  if lights and (k==0 or k==n or k%6==0):lantern(p+Y*1.025,.83)
  else:cube(p+Y*1.046,.141,.09,.141,brass)
 for y,w,c in [(1,.079,teak),(.54,.036,patina),(.19,.032,blue)]:
  span(a+Y*y,b+Y*y,w,w,c)
 pitch=degrees(atan2(-d[1]*copysign(1,d[2]),abs(d[2]))) if d[2] else 0
 solid('Handrail',(a+b)*.5+.535*Y,max(abs(d[0]),.106),1.045,max(hypot(d[2],d[1]),.106),pitch)
def flat(x,u,z,v,y,along=False):
 a,b=u-x,v-z
 assert a>0 and b>0
 p=V((x+u)/2,y,(z+v)/2)
 # Overlap support boxes by 2 cm at stair seams, including the submerged step.
 # At the tow quay a flush pair can round apart at the exact boundary.
 solid('Deck',p-.14*Y,a+.02,.28,b+.02)
 cube(p-Y*.227,a-.012,.204,b-.012,deep)
 n=ceil((a if along else b)/.32)
 for i in range(n):
  w=(a if along else b)/n
  q=p-.064*Y+(X if along else Z)*(w*(i+.5-n/2))
  tone=wood[(i*i+i//3+int(u))%len(wood)]
  if x==8 and u==23:
   # Split only the upper face across the gradient beneath the roof.
   cube(q-.009*Y,a,.11,w-.007,tone)
   for k in range(61):
    xk=x+k*.25
    strength=min(1,max(0,(4.9-abs(xk-15.45))/1.83))*min(1,max(0,(7.85-abs(q[2]))/2.2))
    foot=max(exp(-2.5*((xk-px)**2+(q[2]-pz)**2)) for px in (11.93,18.97) for pz in (-6.88,-2.5,2.5,6.88))
    gear=max(exp(-1.4*((xk-15.45)**2*.21+(q[2]-pz)**2)) for pz in (4.33,-4.33,5.87))
    col=bytes([int(v*(1-.42*strength-.18*gear-.31*foot)) for v in bytes.fromhex(tone)])+b'\xff'
    pair=[vertex(xk,y,q[2]+sign*(w-.007)*.5,*Y,col)for sign in sides]
    if k:
     geom.tris.extend([(last[0],pair[0],pair[1]),(last[0],pair[1],last[1])])
    last=pair
   for sign in sides:
    cube(q+.054*Y+Z*sign*(w*.5-.006),a-.002,.016,.005,tone)
  else:cube(q,w-.007 if along else a,.128,b if along else w-.007,tone)
 for s in sides:
  q=p+(Z*(b/2-.17) if along else X*(a/2-.17))*s
  cube(q-Y*.396,a if along else .28,.44,.28 if along else b,rust)
  cube(q-Y*.57,a if along else .33,.054,.33 if along else b,orange)
def pier(x,y,z,w=.43):
 p=V(x,y,z)
 rod(V(x,-37,z),p-Y*.22,w,deep,9)
 for h,r,c in [(y-.93,1.3,rust),(y-1.12,1.16,edge),(-25.42,1.16,teak)]:
  rod(V(x,h,z),V(x,h+.18,z),w*r,c,9)
def flight(x,a,b,y,v,n=20):
 d=(b-a)/n;h=(v-y)/n
 pitch=atan(-(v-y)/(b-a));centre=V(x,(y+v)*.5,(a+b)*.5)
 solid('Flight',centre-V(0,cos(pitch),sin(pitch))*.13,3,.26,hypot(v-y,b-a),degrees(pitch))
 for i in range(n):
  q=V(x,y+h*(i+.5),(i+.5)*d+a)
  cube(q-Y*.106,3,.212,abs(d),wood[i%6])
  cube(q-Y*.024+Z*copysign(abs(d)*.5-.023,d),2.98,.054,.046,brass if i%5 else cream)
 for s in sides:
  p=V(x+s*1.408,y,a);q=V(x+s*1.408,v,b)
  rail(p,q)
  span(p-.32*Y,q-.32*Y,.38,.2,rust)
  span(p-.51*Y,q-.51*Y,.056,.28,orange)
def columns(x,u,z,y,r):
 for i in (x,u):
  pier(i,y,z,r)
  span(V(i,y-4,z),V((u+x)/2,y-.39,z),.23,.21,pine)
 cube(V((u+x)*.5,y-.64,z),u-x+.78,.42,.58,iron)
def crossing():
 for s in sides:
  z=s*18.5
  flat(0,12,z-1.5,z+1.5,0,True)
  rail(V(.14,0,20*s),V(11.91,0,20*s),True)
  rail(V(.14,0,17*s),V(9.09,0,17*s))
  rail(V(11.91,0,20*s),V(11.91,0,17*s))
  pier(10.5,0,z,.56)
  for t in sides:
   span(V(10.5,-5,z+t),V(.06,-.4,z+t),.39,.26,rust)
   span(V(10.5,-5,z+t),V(10.5,-.4,z+t),.21,.26,iron)
   span(V(10.5,-5,z+t),V(10.5,-5,z),.24,.24,rust)
  flight(10.5,17*s,10*s,0,bay)
  for x,u in [(8,9.09),(11.91,19.09 if s<0 else 22.91)]:
   rail(V(x,bay,s*10),V(u,bay,s*10),True)
  columns(9,22,8*s,bay,.58)
  route(V(-2,0,z),V(10.5,0,z),V(10.5,0,17*s),V(10.5,bay,10*s),V(10.5,bay,8.5*s),V(20.5,bay,8.5*s))
 flat(8,23,-10,10,bay)
 rail(V(8,bay,-10),V(8,bay,10))
 rail(V(21.91,bay,-10),V(22.91,bay,-10))
 rail(V(22.91,bay,-10),V(22.91,bay,10),True)
 columns(9,22,0,bay,.58)
 for x in (9,22):
  cube(V(x,bay-.79,0),.5,.71,20,iron)
  for s in sides:
   span(V(x,-21,8*s),V(x,-5,0),.36,.33,rust)
   span(V(x,-21,0),V(x,-5,8*s),.32,.29,pine)
 for z in (-8,0,8):
  span(V(9,-20,z),V(22,bay-1,z),.33,.28,pine)
  span(V(22,-20,z),V(9,bay-1,z),.43,.35,rust)
 route(V(10.5,bay,-8.5),V(10.5,bay,8.5))
 route(V(20.5,bay,8.5),V(20.5,bay,-10))
 route(V(10.5,bay,0),V(15.45,bay,0),V(20.5,bay,0))
 route(V(15.45,bay,-3),V(15.45,bay,3))
 batch('Upper gates and bridge')
def descent():
 z=-10;y=bay
 for k in range(6):
  v=bay+(low-bay)*(k+1)/6
  end=z-7.6
  flight(20.5,z,end,y,v)
  route(V(20.5,y,z),V(20.5,v,end))
  if k!=5:
   z=end-4.2
   flat(19,22,z,end,v)
   for x in (19.09,21.91):rail(V(x,v,z),V(x,v,end),True)
   columns(19.5,21.5,z+2.1,v,.32)
   for x in (19.5,21.5):
    for i in sides:span(V(x,v-3,z+2.1),V(x,v-.51,z+2.1+i*2),.19,.18,iron)
   route(V(20.5,v,end),V(20.5,v,z))
   y=v
 batch('Six tides stair')
 return end
def ring(p,u,v,r):
 for i,(a,b) in enumerate(pairwise(circle(p,u,v,r,24))):
  rod(a,b,.19*r,cream if i%6<2 else orange,8,False)
def bench(p):
 for x in (-1.04,1.04):
  cube(p+X*x+Y*.21,.13,.42,.54,iron)
  cube(p+X*x+Z*.25+Y*.47,.1,.94,.1,pine)
 for k in range(4):cube(p+Y*.443+Z*(k-1.5)*.14,2.53,.078,.133,wood[k+1])
 for k in range(3):cube(p+Y*(.639+k*.135)+Z*.21,2.51,.126,.07,warm)
 solid('Bench',p+.25*Y,2.55,.5,.59)
 solid('Back',p+.72*Y+.23*Z,2.55,.43,.11)
def dock(end):
 y=low
 def fence(x,z,u,v):rail(V(x,y,z),V(u,y,v),True)
 flat(19,22,-159.5,end,y)
 for i in range(13):columns(19.43,21.57,end-.72-i*6.78,y,.245)
 fence(19.09,end,19.09,-162.41)
 fence(21.91,end,21.91,-114)
 fence(21.91,-124,21.91,-159.59)
 route(V(20.5,y,end),V(20.5,y,-161))
 batch('Swim walk')
 flat(19,82.5,-162.5,-159.5,y,True)
 fence(21.91,-159.59,82.41,-159.59)
 fence(19.09,-162.41,79.59,-162.41)
 flat(79.5,82.5,-165,-162.5,y)
 fence(79.59,-162.41,79.59,-164.94)
 fence(82.41,-159.59,82.41,-164.94)
 for i in range(11):
  x=20.5+6.03*i
  for z in (-162.08,-159.92):pier(x,y,z,.265)
  cube(V(x,y-.65,-161),.38,.42,2.93,blue)
 route(V(20.5,y,-161),V(81,y,-161),V(81,y,-167))
 batch('Tow office return')
 flat(22,29,-124,-114,y,True)
 fence(21.91,-114,28.91,-114)
 fence(28.91,-114,28.91,-124)
 fence(21.91,-124,23.59,-124)
 fence(26.41,-124,28.91,-124)
 columns(23,28,-115,y,.26);columns(23,28,-123,y,.26)
 bench(V(25.5,y,-114.83))
 flight(25,-124,-132,y,-26.5,22)
 flat(23.5,26.5,-133.6,-132,-26.5)
 for s in sides:
  pier(25+s*1.22,-24.82,-128.3,.18)
  rod(V(25+s*1.22,-31,-131.7),V(25+s*1.22,-26.6,-131.7),.16,blue)
 route(V(20.5,y,-119),V(25,y,-119),V(25,y,-124),V(25,-26.5,-132))
 for x in (22.7,27.6):
  a=V(x,y,-114.55)
  rod(a,a+3.35*Y,.092,pine)
  lantern(a+3.35*Y,1.48)
  ring(a+1.4*Y-.17*Z,X,Y,.38)
  rod(a+1.9*Y,a+1.9*Y-.24*Z,.03,brass)
 # Scalloped canvas above the stone steps. End arches carry inboard tension.
 for i in range(4):
  u=22.7+i*1.225
  for j in range(8):
   def at(k,l):
    t=k/8
    return V(u+l*1.225,3.21-.38*sin(t*pi)-.11*sin(l*pi)-t*.32+y,-114.55-2.9*t)
   for m in range(4):
    points=[at(j,m/4),at(j+1,m/4),at(j+1,(m+1)/4),at(j,(m+1)/4)]
    colour=cream if i%2 else orange
    face(colour,*points);face(colour,*reversed(points))
 for x in (22.7,27.6):
  a=V(x,y,-114.55)
  rod(a+1.6*Y,a+2.89*Y-2.9*Z,.047,blue)
  path([a+Y*(3.21-.38*sin(t*pi)-t*.32)-2.9*t*Z for t in [j/8 for j in range(9)]],.041,brass)
 for h,z in [(3.21,-114.55),(2.89,-117.45)]:rod(V(22.7,y+h,z),V(27.6,y+h,z),.052,pine)
 batch('Bathing steps and sunshade')
def gate():
 for s in sides:
  z=s*18.5
  for t in sides:
   p=V(2,0,z+t*1.39)
   cube(p+1.79*Y,.23,3.58,.24,pine)
   for h,c in [(.22,ink),(.65,brass),(2.87,orange),(3.52,orange)]:cube(p+h*Y,.3,.19,.29,c)
   span(p+2.34*Y,p+3.14*Y-t*.83*Z,.104,.124,rust)
   lantern(p+Y*3.63,1.32)
  p=V(2,3.15,z)
  cube(p,.23,.24,3.74,rust)
  cube(p+.22*Y,.426,.81,2.22,blue)
  for k in sides:
   cube(p+.22*Y+k*.36*Y,.44,.038,2.24,brass)
   # Facing east, the reader's right is south. Reverse the return face.
   for a,b,c,d in strokes(terms['lark']+terms['quay']):
    def at(x,y):return p+.22*Y+.55*(Z*x*k+Y*y)+.226*X*k
    rod(at(a,b),at(c,d),.022,cream,6)
  ring(p+.07*Y-.24*X-s*1.49*Z,Y,Z,.33)
  ring(V(2.23,.84,z+s*1.405),Z,Y,.36)
 batch('Lettersea gates')
posts=set()
def export_walk():
 for name,data in [('Specs',models),('Contacts',contacts),('Walk',walks)]:
  with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(data)
 print(sum(row[6]for row in models),'triangles,',len(contacts),'colliders and',len(walks),'probes')
if __name__=='__main__':
 begin()
 crossing()
 dock(descent())
 gate()
 from loft import furnish
 furnish(sys.modules[__name__])
 export_walk()

