"""A curved machine guard for Draft. X is the shaft axis, Z crosses the floor."""
import struct,math,sys
from pathlib import Path
sys.path.insert(0,'Tools/Spatway')
from shop import V,X,Y,Z,Body
D=Path('Tools/Pinion/Output')
ink='102f38';iron='283942';teal='185b61';edge='2b8380';brass='d89b50';cream='ffe7ad';red='a84229';copper='c06838'
p=lambda x,z,y=0:V(x,y,z)
def arc(x,z,r,start,extent,n):
 return [p(x+r*math.cos(math.radians(start+extent*j/n)),z+r*math.sin(math.radians(start+extent*j/n)))for j in range(n+1)]
# Round the corners without narrowing the circulation between the rear guard and the stair.
path=[p(-9.82,3.17),p(-9.82,1.86)]+arc(-8.64,1.53,1.18,180,90,5)+[p(-6.9,.35),p(-5.1,.35),p(-3.93,.35)]+arc(-3.93,-.78,1.13,90,-90,5)+[p(-2.8,-1.88)]+arc(-1.52,-1.88-0.41,1.28,180,90,5)+[p(.15,-3.57)]+arc(.37,-2.04,1.53,270,90,6)+[p(1.9,-1.64),p(1.9,1.23),p(1.9,2.9)]+arc(-.04,4.18,1.94,0,90,7)+[p(-2.19,6.12),p(-4.39,6.12),p(-6.59,6.12)]+arc(-8.04,4.34,1.78,90,90,6)
def write(b,key):
 with (D/(key+'.dat')).open('wb')as f:
  f.write(struct.pack('<ii',len(b.v),len(b.t)*3))
  for v in b.v:f.write(struct.pack('<6f4s',*v[:6],v[6]))
  for t in b.t:f.write(struct.pack('<3i',*t))
 print(key,len(b.v),len(b.t))
del path[10]
assert min(math.dist(v,path[i-1])for i,v in enumerate(path))>.15
def height(v):
 if v[0]>1.89 and -1.65<v[2]<1.24:return .779
 if v[0]>1.89 and -2.05<v[2]<1.8:return .883
 return 1.052
def rail(b,coll):
 # Offset each run at the miter so the strip has no cracks or overlapping end caps.
 corners=[]
 for j,v in enumerate(path):
  u=(v-path[j-1]).unit();w=(path[(j+1)%len(path)]-v).unit()
  m=(u+w).unit().cross(Y)
  corners.append(m*(1/m.dot(u.cross(Y))))
 def tube(h,r,sides,c,style=0):
  rings=[]
  for j,v in enumerate(path):
   base=height(v)if h==-1 else h
   if style:
    ring=[v+corners[j]*(r*x)+Y*(base+y)for x,y in [(1,0),(1,style),(-1,style),(-1,0)]]
   else:
    ring=[v+corners[j]*(r*math.cos(i*math.tau/sides))+Y*(base+r*math.sin(i*math.tau/sides))for i in range(sides)]
   rings.append(ring)
  for j,ring in enumerate(rings):
   for i,a in enumerate(ring):
    b.face([ring[i-1],a,rings[j-1][i],rings[j-1][i-1]],c,normal=(a-path[j]-Y*(height(path[j])if h==-1 else h)) if not style else [Y*-1,corners[j],Y,corners[j]*-1][i])
 if coll:
  # A narrow solid cheek follows the same bends and terminates at rail height.
  for j,v in enumerate(path):
   w=path[j-1];l=corners[j]*.057;k=corners[j-1]*.057
   a=v-Y*.018;d=w-Y*.018;u=v+Y*(height(v)+.053);q=w+Y*(height(w)+.053)
   for s in (-1,1):b.quad(a+l*s,u+l*s,q+k*s,d+k*s,teal,l*s)
   b.quad(u+l,q+k,q-k,u-l,teal,Y)
  return
 tube(-1,.059,8,copper)
 tube(.442,.03,6,teal)
 tube(.004,.054,4,iron,.128)
 tube(.12,.058,4,brass,.024)
 # A pair of enamel lines in the floor follows the bends.
 for j,v in enumerate(path):
  for offset,width,c,dy in [(.19,.105,teal,.008),(.191,.023,brass,.012)]:
   def a(k,r):return path[k]+corners[k]*r+Y*dy
   b.quad(a(j,offset-width),a(j,offset+width),a(j-1,offset+width),a(j-1,offset-width),c,Y)
 last=-10;acc=0
 for j,v in enumerate(path):
  acc+=math.dist(v,path[j-1])
  if j not in (0,2,5,7,8,9,10,13,15,17,20,22,24,27,30,31,32,33,34,37,41,42,43,44,45,48,51):continue
  last=acc
  for y1,y2,r,c,n in [(0,.115,.157,ink,8),(.109,.192,.119,brass,8),(.19,height(v)+.043,.076,teal,8),(.433,.493,.094,edge,8),(height(v)-.121,height(v)-.057,.096,brass,8),(height(v)+.048,height(v)+.088,.082,brass,8)]:
   b.rod(v+Y*y1,v+Y*y2,r,c,n)
 # Bind the existing Lettersea plate into the upwind rail.
 for x in (-1.45,-.175):
  b.bar(p(x,-3.57,1.051),p(x,-3.28,1.445),.067,.081,teal)
  b.rod(p(x,-3.378,1.47),p(x,-3.143,1.47),.038,brass,8)
def bearing(b):
 # Cast mounting cheeks and hold-downs remain on the fixed side of each shaft.
 for x in [-8.472,-4.072,-1.402]:
  for s in [-1,1]:
   for k in [-1,1]:
    a=p(x+s*.505,3+k*.843,.356)
    b.rod(a,a+Y*.058,.095,brass,6)
    b.rod(a+Y*.058,a+Y*.114,.056,iron,6)
   z=3+s*.699
   b.box(p(x,z,1.36),X*.305,Y*.864,Z*.044,teal)
   b.box(p(x,z+s*.061,1.404),X*.205,Y*.714,Z*.027,ink)
   for u in [-.235,.235]:
    b.bar(p(x+u,z+s*.072,.46),p(x+u,z+s*.072,2.15),.051,.054,brass)
   b.box(p(x,z+s*.102,1.38),X*.055,Y*.525,Z*.039,copper)
   for y in [.89,1.87]:
    b.box(p(x,z+s*.117,y),X*.118,Y*.047,Z*.056,brass)
  # Bolted oil well over each bearing cap.
  at=p(x,3,3.713)
  for a,h,r,c in [(0,.17,.187,ink),(.156,.086,.252,brass),(.24,.262,.192,teal),(.491,.076,.245,copper),(.562,.057,.119,brass)]:b.rod(at+Y*a,at+Y*(a+h),r,c,10)
 # Handwheel indexing arc fixed to the operator guard.
 origin=p(1.948,-.23,1.348)
 for sign in (-1,1):
  b.bar(p(1.902,-.23+sign*.781,.775),p(1.946,-.23+sign*.781,.829),.057,.064,brass)
 for j in range(29):
  a=math.radians(124+j*4)
  d=Y*math.cos(a)+Z*math.sin(a)
  skew=X.cross(d)
  def point(radius,angle):return origin+(Y*math.cos(angle)+Z*math.sin(angle))*radius
  if j:
   lo=a-math.radians(4)
   b.quad(point(.856,lo),point(1.044,lo),point(1.044,a),point(.856,a),ink,X)
   b.quad(point(.856,lo),point(1.044,lo),point(1.044,a),point(.856,a),teal,X*-1)
   b.rod(point(1.045,lo),point(1.045,a),.019,brass,5)
  b.box(origin+d*.94+X*.008,X*.008,skew*(.014 if j%4 else .027),d*(.034 if j%4 else .074),cream if j%4 else brass)
for coll in (False,True):
 b=Body()
 rail(b,coll)
 if not coll:bearing(b)
 write(b,'Guard'if coll else 'Iron')
# Restore the ship's frame across the crossing without taking the road.
def crown(detail):
 b=Body()
 close=detail==0
 def box(x,y,z,w,h,d,c):b.box(V(x,y,z),X*(w*.5),Y*(h*.5),Z*(d*.5),c)
 def member(a,v,w,d,c):b.box((a+v)*.5,X*(w*.5),Z*(d*.5),(v-a)*.5,c)
 # Shoes sit just inside opposite deck edges. A swept knee connects the offset to the original frame.
 for side,x,z,tx in [(-1,201.58,-1712.2,196.4),(1,217.6,-1710.23,217.6)]:
  top=-1712.2
  base=V(x,92,z)
  end=V(tx,100.81,top)
  for y,w,h,d,c in [(.11,1.47,.254,1.37,ink),(.287,1.302,.163,1.23,copper),(.59,1.05,.455,1.016,teal),(.889,1.123,.153,1.09,brass)]:
   box(x,92+y,z,w,h,d,c)
  if close:
   for a in (-1,1):
    for k in (-1,1):
     q=base+X*(a*.554)+Z*(k*.493)+Y*.36
     b.rod(q,q+Y*.096,.079,iron,6)
  def section(t):
   u=t*t*(3-2*t)
   return V(x+(tx-x)*u,95.36+t*5.45,z+(top-z)*u)
  pts=[base+Y*.9]+[section(j/(7 if close else 3))for j in range(8 if close else 4)]+[V(tx,110.41,top)]
  for a,v in zip(pts,pts[1:]):
   member(a,v,.782,.659,'38555b')
   if close:
    for k in (-1,1):
     u=Z*(.35*k)
     member(a+u,v+u,.626,.081,teal)
     member(a+u*1.128,v+u*1.128,.088,.043,brass)
  for y in [93.5,95.36,100.81,105.74]:
   px=x if y<96 else tx;pz=z if y<96 else top
   box(px,y,pz,.98,.235,.904,iron)
   if close:
    box(px,y+.014,pz,1.01,.073,.941,copper)
    for v in [-1,1]:box(px+v*.211,y,pz-.478,.094,.11,.053,brass)
  # Knee braces land on a sill under the existing station.
  b.bar(V(tx,100.71,top),V(tx-side*3.91,102.29,top),.415,.362,copper)
  box(tx,102.24,top,1.088,.791,1.052,teal)
 box(207,102.265,-1712.2,21.46,.422,.832,iron)
 for y in (102.04,102.469):box(207,y,-1712.2,21.58,.099,.99,copper)
 if close:
  for j in range(27):
   x=196.6+j*.798
   for z in (-1712.668,-1711.732):box(x,102.266,z,.069,.071,.124,brass)
 # The deck drops 10 cm per metre. Fit the underside of the stairs to both grades.
 def at(u,w,y):return V(205.38+u*1.62/35+w,y,-1676-u+w*.046286)
 def road(u,w):return 89.178+u*.10091+w*.00516
 def slope(u,w=0):return 88.8952+u*(13.7948/35)
 u0=1.02;u1=11.43
 def floor(u,w):return at(u,w,road(u,w)-.06)
 def ceil(u,w):return at(u,w,max(road(u,w)+.025,slope(u,w)+.054))
 for s in (-1,1):
  w=s*1.184
  b.quad(floor(u0,w),floor(u1,w),ceil(u1,w),ceil(u0,w),ink,X*s)
  if detail==2:continue
  b.bar(at(1.59,w,road(1.59,w)+.061),at(u1,w,road(u1,w)+.061),.095,.131,teal)
  b.bar(at(1.58,w,slope(1.58,w)-.028),at(u1,w,slope(u1,w)-.028),.081,.12,copper)
  for u in (2.04,3.65,5.26,6.87,8.48,10.09,11.33):
   b.bar(at(u,w,road(u,w)),at(u,w,slope(u,w)),.131,.117,teal)
  for j,u in enumerate([2.845,4.455,6.065,7.675,9.285,10.71]):
   lower=road(u,w)+.207;upper=slope(u-.72,w)-.146
   if upper-lower<.14:continue
   def panel(d,lo,hi,du,c):
    v=w+d*s
    b.quad(at(u-du,v,lo),at(u+du,v,lo),at(u+du,v,hi),at(u-du,v,hi),c,X*s)
   panel(.012,lower,upper,.58,teal)
   if not close:continue
   panel(.017,lower+.045,upper-.045,.534,'244951')
   for k in range(3):
    y=upper-.127-k*.074
    if y<=lower+.052:break
    b.bar(at(u-.391,w+s*.047,y),at(u+.391,w+s*.047,y),.057,.028,brass)
   if j>=2:
    latch=at(u+.33,w+s*.076,lower+min(.73,(upper-lower)*.42))
    b.rod(latch-X*.06,latch+X*.06,.083,copper,8)
    b.bar(latch+X*(.067*s),latch+X*(.067*s)+Z*.218,.033,.041,brass)
 for u,k in [(u0,1),(u1,-1)]:
  b.quad(floor(u,-1.184),floor(u,1.184),ceil(u,1.184),ceil(u,-1.184),teal,Z*k)
 # Return the stringer into the bottom railing panel. A boot can no longer
 # catch on the sloping flange where it emerges from the pavement.
 for s in (-1,1):
  w=1.476*s
  for u,v in [(0,2.92),(2.92,5.83)]:
   a=at(u,w,road(u,w)-.045)
   q=at(v,w,road(v,w)-.045)
   h=at(u,w,slope(u,w)+.786)
   k=at(v,w,slope(v,w)+.786)
   if u==0:
    a=at(u,1.335*s,road(u,w)-.045);h=at(u,1.335*s,slope(u,w)+.786)
   if detail==2:
    b.quad(a,q,k,h,teal,X*s)
    continue
   # Narrow rolled plate, doubling the lower bar of the guard.
   bot=at(u,1.335*s if u==0 else w,slope(u,w)+.049)
   end=at(v,w,slope(v,w)+.049)
   b.quad(bot,end,k,h,teal,X*s);b.quad(bot-X*(.015*s),end-X*(.015*s),k-X*(.015*s),h-X*(.015*s),ink,X*(-s))
   b.bar(h,k,.05,.046,brass)
   b.bar(bot,h,.061,.063,iron);b.bar(end,k,.057,.067,iron)
   if close:
    for r in (.09,.27,.45,.63,.81,.94):
     p0=bot+(end-bot)*r+Y*.123
     b.rod(p0,p0+X*(.024*s),.037,brass,6)
 # The sign socket closes the end of the first stringer against the path.
 box(206.508,89.423,-1676.007,.409,.565,.395,teal)
 if detail!=2:
  box(206.508,89.706,-1676.007,.432,.073,.402,brass)
  box(206.508,89.247,-1676.007,.422,.12,.419,ink)
  for s in (-1,1):
   for j in range(5):
    v=at(11.46,1.025*s,road(11.46,0)+.29+j*.23)
    b.bar(v,v+X*(-s*.273)+Y*.125,.056,.052,brass)
  for u in (8.8,10.2):
   for s in (-1,1):
    b.bar(at(u,1.19*s,slope(u)-.32),at(u,1.19*s,slope(u)),.11,.126,iron)
 return b
for i in range(3):write(crown(i),['Knee','Long','Solid'][i])
