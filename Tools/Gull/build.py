"""The Gale tide gauge. Local +X points across the water, +Z toward Draft."""
import sys,csv
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True);menders.home=out
cream='ffe8b5';pine='115652';oxide='943320';signal='ee642b';dark='132f36'
stone='af9471';sky='589b98';sun='ffb847';sea='16455a';ceramic='e9d0a0'
walk=[];solid=[];phys=[]
def batch(name,start):
 finish(name+(' far' if far else ''),start);begin()
def block(name,p,x,y,z):
 if not far:solid.append([name,*p,x,y,z])
def follow(name,points,n=10):
 if far:return
 for a,b in pairwise(points):
  m=ceil(n*sqrt((a-b).dot(a-b)))
  for i in range(m+1):walk.append((name,*(a+(b-a)*(i/m))))
def label(p,word,h,normal):
 for x,y,u,v in strokes(word):
  def xy(a,b):return p+(normal.cross(Y)*a+Y*b)*h
  rod(xy(x,y),xy(u,v),.04*h,cream,5)
def curve(t):
 return .14*sin(t*tau*3)+.11*sin(t*tau*7)+.62*exp(-((t-.60)/.145)**2)*sin(5*tau*t+.63)+.16*cos(t*tau)
def land(p,q,r,s,wall=False):
 if far:return
 if (q-p).cross(r-p)[1]<0:p,q,r,s=s,r,q,p
 phys.extend([(p,q,r),(p,r,s)])
 if wall:phys.extend([(r,q,p),(s,r,p)])
def rail(p,q):
 land(p,q,q+Y*1.1,p+Y*1.1,True)
 def between(y,w,d,c):beam(p+Y*y,q+Y*y,d,w,c,Y)
 between(1.04,.105,.129,brass)
 between(.087,.143,.094,pine)
 count=ceil(hypot(*(q-p))/2.05)
 if not far:
  between(.61,.044,.055,iron);between(.41,.048,.05,teak)
 for i in range(count):
  a=p+(q-p)*(i/count)
  cube(a+Y*.53,.087,1.047,.087,pine)
  if not far:
   cube(a+Y*.167,.119,.25,.119,oxide)
   cube(a+Y*.948,.127,.083,.127,brass)
a,b=-6.9,28.45
level=1.63
def height(x):return max(0,min((x-a)/6.85,(b-x)/6.97,1))*level+.028
def way(x,z=0):return V(x,height(x),z)
def planks(u,v,left,right):
 p=way(u,left);q=way(v,left);r=way(v,right);s=way(u,right)
 land(p,q,r,s)
 face(dark,p-Y*.142,s-Y*.142,r-Y*.142,q-Y*.142)
 if u!=5 or left<-2:face(oxide,p,p-Y*.142,q-Y*.142,q)
 if u!=5 or right>2:face(oxide,s,r,r-Y*.142,s-Y*.142)
 if u==a or u==5:face(oxide,p,s,s-Y*.142,p-Y*.142)
 if v==b or v==16:face(oxide,q,q-Y*.142,r-Y*.142,r)
 if far:face(teak,p,q,r,s)
 else:
  n=ceil((v-u)/.295)
  for i in range(n):
   j=i/n;k=(i+1)/n
   face(wood[(i*5+int(u))%len(wood)],p+(q-p)*j,p+(q-p)*k,s+(r-s)*k,s+(r-s)*j)
  for z,d in [(left,1),(right,-1)]:
   for offset,w,c in [(.081,.102,leaf),(.215,.029,sun)]:
    f=way(u,z+d*offset)+Y*.008;g=way(v,z+d*offset)+Y*.008
    face(c,f,g,g+Z*w,f+Z*w)
leaf='196058'
def bridge():
 # Capture existing railings between the top landing and its joists.
 for u,v in pairwise([a,-.05,5,16,21.48,b]):
  planks(u,v,-1.625,1.625)
  for sign in sides:
   if u!=5:rail(way(u,sign*1.62),way(v,sign*1.62))
   if u in (a,21.48):
    # Fascias close both low wedges where they meet the old deck.
    p,q=way(u,sign*1.53),way(v,sign*1.53)
    l=p-Y*p[1];r=q-Y*q[1]
    land(l,r,q,p,True)
    if sign>0:face(pine,l,p,q,r)
    else:face(pine,r,q,p,l)
    for x in [u+(v-u)*i/6 for i in range(1,6)]:
     h=height(x)
     cube(V(x,h*.5-.07,sign*1.527),.137,h-.14,.1,copper)
     if not far:rod(V(x,h-.235,sign*1.563),V(x,h-.235,sign*1.607),.043,brass,6)
   else:
    beam(way(u,sign*1.35)-Y*.215,way(v,sign*1.35)-Y*.215,.24,.3,oxide,Y)
  if u==5:
   for z,m in [(-6.72,-1.625),(1.625,3.67)]:
    planks(u,v,z,m)
    rail(way(u,z),way(u,m));rail(way(v,m),way(v,z))
    k=z if z<0 else m;rail(way(u,k),way(v,k))
  if not far:
   for z in [-1,0,1]:follow('Through',[way(u,z),way(v,z)])
 for x in [a,b]:
  for s in sides:cube(way(x,s*1.62)+Y*.5,.117,1.06,.117,oxide)
 for x in [2,5,8,11,14,16,19.6]:
  lo,hi=(-6.73,3.68)if 5<=x<=16 else(-1.58,1.58)
  cube(way(x,(lo+hi)*.5)-Y*.42,.205,.287,hi-lo,pine)
 for z in [-5.98,-3.31,2.84]:cube(way(10.5,z)-Y*.61,11,.36,.263,oxide)
 for x in [5.3,15.7]:
  for z in [-5.65,2.7]:
   rod(V(x,.94,z),V(x,-1.1,z),.16,pine)
   beam(V(x,-.95,z),V(x+(-1 if x>10 else 1)*4.2,-5,-1),.34,.33,oxide)
 for x in [6.1,7,14,15]:
  follow('Recorder',[way(x,2.81),way(x,-5.95)])
 for z in [-2,-2.67,1.91]:
  follow('Gallery',[way(5.7,z),way(15.25,z)])
 for z in [0,-.99,.99]:
  follow('Approach',[V(-10,0,z),V(a-.04,0,z)])
  follow('Archive',[V(b+.04,0,z),V(34,0,z)])
 batch('High water crossing',V(10,0,0))
def keep():
 # A stilling well below the float. Covered slots admit sea water near the base.
 p=V(10.5,0,-1.5)
 for y,h,r,t,c in [(-84,-71,2.22,2.06,dark),(-71,-66,2.06,2.06,oxide),(-66,-8,1.62,1.39,pine),(-8,-2,1.39,2.43,oxide),(-2,.65,2.43,2.45,iron)]:
  frustum(p+Y*y,p+Y*h,r,t,c,16)
 for i in range(8):
  j=i*pi/4;d=cos(j)*X+sin(j)*Z
  beam(p+d*1.27-9*Y,p+d*3.65+.71*Y,.35,.57,oxide,Y)
  rod(p+d*1.57-66*Y,p+d*1.36-7*Y,.104,copper,7)
 for y in range(-64,-8,9):
  r=1.5-(y+8)*.004
  rod(p+y*Y,p+(y+.25)*Y,r,brass,16)
 for s in sides:
  for x in [1.54,19.93]:
   beam(p+s*Z*.622-Y*7,V(x,.99,1.32*s),.43,.49,pine,Y)
 for i in range(9):
  rod(V(10.5,-65.3+i*6.88,-3.28),V(10.5,-63.26+i*6.88,-3.28),.195,cream,8)
 rod(V(10.5,-68,-3.28),V(10.5,1,-3.28),.173,oxide,10)
 for y in range(-64,0,7):rod(V(10.5,y,-3.27),V(10.5,y,-2.6),.113,brass,6)
 batch('Well casing',p-33*Y)
def recorder():
 o=way(10.5,-4.61)
 def drum(a,b,r,c):rod(o+a*Y,o+b*Y,r,c,40 if not far else 20)
 drum(-.06,.36,1.31,iron);drum(.36,.57,1.43,oxide);drum(.57,.68,1.36,brass)
 drum(.68,2.62,1.17,ceramic);drum(2.62,2.76,1.31,brass);drum(2.76,2.99,1.27,pine)
 drum(2.99,4.37,.23,brass)
 block('Gauge',o+1.5*Y,2.55,3,2.55)
 def chart(t,h,r):
  a=(t-.5)*pi*.85
  return o+Y*h+(X*sin(a)+Z*cos(a))*r
 if not far:
  for i in range(25):
   rod(chart(i/24,.69,1.17),chart(i/24,2.61,1.17),.014 if i%6==0 else .007,teak,5)
   for h,r in [(.29,1.31),(2.87,1.27)]:rod(chart(i/24,h,r-.018),chart(i/24,h,r+.034),.045,brass,6)
  for h in [.87,1.25,1.64,2.03,2.42]:path([chart(t/64,h,1.18)for t in range(65)],.007,teak,4)
 path([chart(t/96,1.62+curve(t/96)*.884,1.204)for t in range(97)],.029,oxide,6)
 # A weighted pen just touches the recorded peak. Its trolley runs on two guide rods.
 tip0=chart(.625,1.62+curve(.625)*.884,1.225)
 pivot=o+X*1.92+Z*1.18
 for d in [-.12,.12]:
  rod(pivot+d*Z,pivot+d*Z+Y*4.35,.051,brass,8)
 block('Traveller guides',pivot+2*Y,.33,4,.4)
 h=tip0[1]-o[1]
 cube(pivot+h*Y,.24,.351,.451,pine)
 frustum(pivot+h*Y,tip0,.088,.024,dark,10)
 rod(pivot+h*Y+Z*.229,pivot+h*Y+Z*.284,.086,brass)
 for x in [-1.94,1.94]:
  for z in [-1.46,1.46]:
   p=o+X*x+Z*z
   cube(p+2.16*Y,.18,4.32,.17,pine)
   cube(p+.285*Y,.31,.59,.32,oxide)
   cube(p+3.88*Y,.27,.16,.29,brass)
   block('Cap stanchion',p+2.18*Y,.25,4.36,.25)
   beam(p+3.23*Y,p+4.22*Y-X*x*.42,.14,.12,teak)
  cube(o+x*X+Y*4.22,.24,.31,3.57,oxide)
  cube(o+x*X+Y*.16,.28,.34,3.2,pine)
 # Big exposed sheave with cable, wrapped over its crown, dropping into the well.
 guide=pivot+Y*4.29
 wheel=guide+X*.411
 rim(wheel+Z*.06,X,Y,.439,.081,brass,24);rim(wheel-Z*.06,X,-Y,.439,.081,brass,24)
 strip(circle(wheel+.06*Z,X,Y,.435,24),circle(wheel-.06*Z,X,Y,.435,24),oxide)
 rod(wheel-.25*Z,wheel+.25*Z,.118,pine)
 for k in range(8):rod(wheel,wheel+.38*(cos(pi*k/4)*X+sin(pi*k/4)*Y),.032,oxide,6)
 path([pivot+h*Y]+[wheel+.411*(-cos(pi*i/16)*X+sin(pi*i/16)*Y) for i in range(17)]+[guide+.822*X-Y*4.27],.021,iron,6)
 cube(wheel-Y*.41-Z*.15,.104,.86,.114,pine)
 cube(o+Y*4.18,5.82,.23,.32,pine)
 cube(o+Y*4.04+1.17*Z+X*2.39,.95,.145,.421,oxide)
 cube(o+Y*4.125+1.166*Z+X*2.354,.613,.046,.22,pine)
 rod(pivot+.822*X,pivot+.822*X+.36*Y,.159,brass)
 block('Cable',pivot+.822*X+2.4*Y,.13,4.8,.13)
 for s in sides:
  cube(o+4.22*Y+s*1.46*Z,4.64,.24,.21,pine)
  # Vented copper rain cap. Leave a gap for the drum spindle.
  for j in range(7):
   x0=s*(.05+j*.415);x1=x0+s*.45
   def roof(x,z):return o+X*x+Z*z+Y*(5.91-.167*x*x)
   beam(roof(x0,0),roof(x1,0),3.64,.093,oxide if j%2==0 else copper,Z.cross(X))
   for z in [-1.82,1.82]:beam(roof(x0,z),roof(x1,z),.145,.168,brass)
  rod(o+Y*4.36+s*1.47*X,o+Y*5.48+s*1.47*X,.092,pine,7)
 rod(o+4.33*Y,o+6*Y,.117,oxide)
 cube(o+Y*5.925,.132,.095,3.83,brass)
 for x in [-1.47,1.47]:
  cube(o+Y*5.418+x*X,.158,.216,3.17,teak)
  for z in [-1.46,1.46]:
   beam(o+x*X+Y*5.43+z*Z,o+x*1.27*X+Y*4.26+z*Z,.114,.125,pine)
 rod(o+6*Y,o+6.64*Y,.186,lit,12)
 frustum(o+6.64*Y,o+6.89*Y,.29,.03,pine)
 batch('Float chart and brass nib',o)
def gateway():
 for x,k in [(-.75,-1),(20.5,1)]:
  o=way(x)
  for s in sides:
   p=o+1.62*s*Z
   cube(p+1.77*Y,.177,3.66,.19,pine)
   cube(p+.284*Y,.299,.61,.291,oxide)
   block('Lintel posts',p+1.78*Y,.215,3.56,.21)
   rod(p+3.55*Y,p+3.97*Y,.121,lit)
   frustum(p+3.97*Y,p+4.13*Y,.19,.026,pine)
   beam(p+2.25*Y,p+3.41*Y-s*.753*Z,.132,.16,copper,X)
  cube(o+3.53*Y,.278,.183,3.8,oxide)
  cube(o+3.12*Y,.15,.693,2.16,blue)
  cube(o+2.773*Y,.189,.069,2.3,brass)
  block('Overhead',o+3.177*Y,.28,.885,3.26)
  if not far:
   for side in sides:label(o+3.131*Y+side*.086*X,terms['archive' if side<0 else 'gale'],.451,side*X)
  path([o+(t/14-1)*1.45*Z+Y*(4.17+curve(t/28)*.67)for t in range(29)],.051,sun,6)
  for t in [0,7,14,21,28]:
   p=o+(t/14-1)*1.45*Z
   rod(p+3.6*Y,p+Y*(4.17+curve(t/28)*.67),.03,pine)
 # Small hooded bench with clear line of sight to the drum.
 o=way(10.5,3.08)
 for x in [-1.64,0,1.64]:
  cube(o+X*x+.236*Y,.216,.48,.544,iron)
  cube(o+X*x+.574*Y+.321*Z,.09,1.1,.089,pine)
 for i in range(4):cube(o+Y*.467+Z*(i-1.5)*.147,3.855,.062,.137,wood[i])
 for i in range(3):cube(o+Y*(.711+i*.145)+Z*.302,3.85,.13,.062,wood[i])
 block('Gauge bench',o+.247*Y,3.86,.494,.59)
 block('Gauge bench back',o+.794*Y+.321*Z,3.86,.614,.087)
 batch('Gale and archive',o)
def reading():
 o=V(37.815,0,0)
 # One storm in twenty-five ceramic sections. Each is a scale reading from the drum.
 cube(o+Y*.126,2.395,.252,7.4,pine)
 cube(o+Y*.27,2.26,.047,7.21,brass)
 cube(o+Y*.523,2.19,.46,7.116,blue)
 cube(o+Y*.812,2.52,.14,7.56,oak)
 cube(o+Y*.914,2.475,.065,7.51,ceramic)
 cube(o+Y*.956,1.56,.036,6.34,dark)
 block('Storm model',o+.526*Y,2.5,1.052,7.56)
 for side in sides:
  for i in range(5):
   p=o+X*side*1.102+Z*(i-2)*1.388
   cube(p+Y*.512,.067,.374,1.316,wood[i])
   cube(p+Y*.502+X*side*.057,.052,.123,.342,brass)
   rod(p+Y*.491+X*side*.063,p+Y*.491+X*side*.126,.047,iron)
  cube(o+X*side*1.244+Y*.855,.051,.046,7.57,brass)
  if not far:label(o+Y*.511+Z*side*3.573,'muteku',.27,Z*side)
  for k in range(3):
   p=o+X*side*1.121+Z*3.344*(k-1)
   rod(p+.95*Y,p+1.44*Y,.035,pine)
   rod(p+1.438*Y,p+1.438*Y-X*side*.233,.033,brass)
   a=p+1.433*Y-X*side*.233
   frustum(a-.068*Y,a+.036*Y,.157,.044,pine)
   rod(a-Y*.086,a-Y*.065,.125,lit)
 for i in range(25):
  t=i/24;v=curve(t)
  p=o+Z*(6*t-3)
  y=1.808+.927*v
  if far:
   cube(p+Y*(y+.967)*.5,.82,y-.967,.189,patina);continue
  for k in sides:
   cube(p+X*k*.895+.95*Y,.155 if i%6==0 else .084,.019,.032,oxide)
  # Thin cast ribs, shaped along the breaking crest. Brass rods show the original level.
  rod(p+.974*Y,p+Y*y,.066,brass)
  for k in sides:
   points=[p+Y*(.991+(y-1.02)*j/6)+X*(k*(.497-.426*j/6)+.18*sin(pi*j/6+t*tau*2))for j in range(7)]
   for l,(u,w) in enumerate(pairwise(points)):
    beam(u,w,.139,.084,[pine,leaf,patina,sky,mint,cream][l],X)
   rod(points[-1],p+Y*y,.035,brass)
  rod(p+Y*y-Z*.09,p+Y*y+Z*.09,.064,signal,9)
 path([o+Z*(6*i/24-3)+Y*(1.808+.927*curve(i/24))for i in range(25)],.032,signal,6)
 # A wet clay impression and tracing styli at the near end.
 p=o+Z*3.485+Y*.976
 cube(p,1.25,.056,.381,copper)
 if not far:
  path([p+X*(t/40-.5)*1.11+Y*.031+Z*curve(t/40)*.172 for t in range(41)],.012,shade,5)
  for k in range(2):
   v=p+X*.734+Z*(k-.5)*.102-Y*.005
   rod(v,v+X*.357,.023,iron,7);frustum(v,v-.096*X,.023,.006,brass,7)
 block('Exhibit rails',o+1.76*Y,1.38,1.59,6.22)
 for x in [35.7,39.9]:
  follow('Readers',[V(x,0,-8),V(x,0,11)])
  for z in [-4.62,4.62]:follow('Rounding the table',[V(34,0,z),V(41,0,z)])
 batch('One storm in twenty five sections',o)
def write():
 for name,rows in [('Specs',models),('Walk',walk),('Solids',solid)]:
  with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 with (out/'Surface.bin').open('wb')as f:
  for tri in phys:
   for p in tri:f.write(struct.pack('<fff',*p))
 print(len(walk),'walk',len(phys),'surface',len(solid),'contacts')
if __name__=='__main__':
 for far in (False,True):
  begin();bridge();keep();recorder();gateway();reading()
 write()

