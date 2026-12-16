"""Seedfall, the pedestrian link from Sound to the Nest slip. World coordinates in metres."""
import sys,csv
from pathlib import Path
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
from menders import *
import menders
out=here/'Output'
out.mkdir(exist_ok=True);menders.home=out
cream='ffedbf';leaf='226e66';pine='184444';orange='e36127';rust='853628';sun='fcad42';wick='ffb54405'
panels=['996040','a56742','a9683d','945434','aa6945','995638','a2603f','945436']
start=192.28;end=368.95
walk=[];phys=[];solid=[];seen=set()
def contact(a,b,c,d):
 # Front faces of the collision strip point up.
 if (b-a).cross(c-a)[1]<0:a,b,c,d=d,c,b,a
 phys.extend([(a,b,c),(a,c,d)])
def block(label,p,x,y,z):
 if not low:solid.append([label,*p,x,y,z])
def batch(name,origin):
 finish(name+(' distant' if low else ''),origin)
 begin()
def smooth(s):
 t=max(0,min(1,s));return t*t*(3-2*t)
grade=[(start,25.038),(202,25.038),(255,15.4),(275,15.4),(335,3.16),(361,.923),(end,.923)]
def level(x):
 for (a,y),(b,h) in pairwise(grade):
  if x<=b:return y+(h-y)*max(0,(x-a)/(b-a))
 return grade[-1][1]
def half(x):
 return 2.04+3.56*(smooth((x-247)/10)-smooth((x-273)/10))-.86*smooth((x-334)/24)
def point(x,z=0,y=0):
 return V(x,level(x)+y,-574+22.05*smooth((x-305)/56)+z)
def posts(p,cap=False):
 key=tuple(round(i,3)for i in p)
 if key in seen:return
 seen.add(key)
 cube(p+Y*.44,.105,1.21,.105,pine)
 cube(p+Y*.105,.178,.21,.178,brass)
 cube(p+Y*1.08,.145,.09,.145,orange)
 if cap:
  rod(p+Y*1.123,p+Y*1.45,.099,wick,8)
  frustum(p+Y*1.45,p+Y*1.58,.168,.047,leaf,8)
  if not low:
   for d in (X,Z,-X,-Z):rod(p+Y*1.11+d*.101,p+Y*1.46+d*.101,.012,iron,5)
def span(a,b,w,h,c):
 beam(a,b,h,w,c,Y)
def way(x,z=0):return point(x,z=half(x)*z)
def rails(a,b):
 for sign in sides:
  if sign>0 and a>=368:continue
  p,q=way(a,sign),way(b,sign)
  span(p+Y*1.035,q+Y*1.035,.091,.102,teak if not low else gold)
  if low and (a==start or int(a)%4==0):cube(p+.45*Y,.13,1.19,.13,pine)
  if not low:
   for h,r,c in [(.14,.061,leaf),(.52,.033,brass),(.71,.024,pine)]:span(p+Y*h,q+Y*h,r,r,c)
   for x in [a,b]:
    if x in (196,364):continue
    posts(way(x,sign),x in [195,212,234,254,276,294,314,332,349,start,end] or (sign==1 and x==368))
   # A narrow vertical collision ribbon under each handrail, solid from either side.
   if b<=end:
    u,v=p+Y*1.082,q+Y*1.082
    phys.extend([(p,q,u),(q,v,u),(p,u,q),(q,u,v)])
def segment(a,b,k):
 # All adjacent faces share their cut at the same x, including on the curving apron.
 aa,ab,bb,ba=way(a,-1),way(a,1),way(b,1),way(b,-1)
 if not low:contact(aa,ab,bb,ba)
 if low:
  face(teak,aa,ba,bb,ab)
 else:
  n=ceil((b-a)/.318)
  def edge(t,s):return (aa+(ab-aa)*s)*(1-t)+(ba+(bb-ba)*s)*t
  for j in range(n):
   i=j/n;l=(j+1)/n
   face(panels[(k*17+j*5)%len(panels)],edge(i,0),edge(l,0),edge(l,1),edge(i,1))
  for sign in sides:
   p,q=way(a,sign),way(b,sign)
   for r,w,c in [(.17,.095,leaf),(.25,.037,sun)]:
    d=-Z*sign*r+Y*.012
    face(c,p+d,q+d,q+d+Z*w,p+d+Z*w)
   if a>193 and b<367 and k%2==0:
    # Each side of the deck points in its own direction of travel.
    p=point(a+.32,-sign*.64,.015)
    q=point(a+.32+.147*sign,-sign*.64,.015)
    for u in sides:span(p+Z*u*.111,q,.038,.012,cream)
 for sign in sides:
  p,q=way(a,sign),way(b,sign)
  face(leaf,p,q,q-Y*.48,p-Y*.48)
  span(p-Y*.411,q-Y*.411,.126,.12,brass)
  if not low:span(p-Y*.064,q-Y*.064,.118,.142,pine)
 face(iron,aa-Y*.48,ab-Y*.48,bb-Y*.48,ba-Y*.48)
 rails(a,b)
 if a<340 and a>196:
  for s in sides:
   p=point(a,s*1.45,-.62);q=point(b,s*1.45,-.62)
   span(p,q,.26,.44,blue)
   if not low:
    span(p-Y*.224,q-Y*.224,.38,.076,rust)
    span(p-Y*.59,q-Y*.59,.13,.15,rust)
    span(p,point((a+b)/2,s*1.45,-1.21),.116,.106,orange)
    span(point((a+b)/2,s*1.45,-1.21),q,.116,.106,orange)
  cube(point(a,0,-.62),.21,.34,2*half(a)+.23,pine)
def anchor(x):
 h=level(x)
 p=point(x)
 for s in sides:
  q=p+Z*s*(1.34 if x<340 else .84)
  r=.62 if x<340 else .28
  block('Pile',q-Y*(h*.5+4),r*1.78,h+7,1.78*r)
  frustum(q-Y*(h+11),q-Y*.53,r*1.31,r,iron,10)
  for offset in [-.05,.24]:rod(q-Y*(h-offset),q-Y*(h-offset-.13),r*1.19,orange,10)
  rod(q-Y*1.66,q-Y*.82,r*1.18,leaf,10)
  if not low:rod(q-Y*1.6,q-Y*1.45,r*1.19,gold,10)
 cube(p-Y*.73,1.22,.55,2*half(x)+.37,blue)
def beamwork():
 cuts=sorted(set([start,195,196,end,367,368]+[x for x,h in grade]+list(range(198,367,2))+[247,257,273,283,305,349]))
 for k,(a,b) in enumerate(pairwise(cuts)):
  segment(a,b,k)
  if b in [202,335,349,364]:anchor(b)
  if b in [238,292,end]:
   batch({238:'Head span',292:'Reading room',end:'Tail span'}[b],point({238:216,292:265,end:330}[b]))
 if not low:
  for i in range(905):
   x=191.0+.2*i
   for z in [-.72,0,.72]:
    p=point(x,z)
    if x<192.28:p=V(x,25,p[2])
    if x>end:p=V(x,.895,p[2])
    walk.append(['Crossing',*p])
  for x in [258,259,271,272]:
   for i in range(-18,19):walk.append(['Landing',*point(x,.21*i)])
  for i in range(60):
   for z in [-.48,0,.48]:
    # The original water stair climbs toward the centre of the circular quay.
    x=362.25+i*.145
    t=x-367
    walk.append(['Slip',x,min(.911,.988+.28402*t-.07936*z),-549.45-.308*t+z])
  for i in range(50):
   t=i*.2
   for w in [-.39,0,.39]:
    walk.append(['Coils',371+w-.15*t,.895 if t<=4 else .836,-550-t])
  for i in range(80):
   for x in [186.5,189,191.5]:walk.append(['Sound',x,25,-582+.2*i])
  for i in range(41):
   for z in [-.36,0,.36]:
    walk.append(['Landing front',*point(261+i*.2,-3.55+z)])
    walk.append(['Specimen desk',*point(261+i*.2,1.92+z)])
def tower():
 root=point(265)
 for s in sides:
  sole=root+Z*s*7.92
  block('Caisson',sole-17*Y,3.28,32,3.28)
  frustum(sole-32*Y,sole-Y*.82,2.16,1.66,blue,14)
  for y,r,h,c in [(-15.64,2.02,.83,leaf),(-14.81,2.02,.24,cream),(-2.7,1.89,1.16,rust),(-1.54,2.12,.38,brass),(-1.16,1.93,.96,iron)]:
   rod(sole+Y*y,sole+Y*(y+h),r,c,14)
  toe=sole-.24*Y
  top=root-X*15.3+Y*45.8+Z*s*1.02
  def shaft(t):return toe+(top-toe)*t
  # Paired enamel ribs with brass collar plates and an inlaid white stripe.
  frustum(toe,top,1.27,.59,orange,10)
  for axis in [-X,X]:
   frustum(toe+axis*1.125,top+axis*.456,.272,.172,rust,8)
   frustum(toe+axis*1.353,top+axis*.59,.101,.065,cream,7)
  for t in [.04,.18,.41,.63,.83,.98]:
   r=1.32-.68*t
   rod(shaft(t),shaft(t+.011),r+.077,blue,10)
   rod(shaft(t+.011),shaft(t+.015),r+.053,brass,10)
  # The cable sockets sit outside the rail. The outer stays pick up the long spans.
  for i,x in enumerate([251,243,235,227,219,211,207,279,287,295,303,311,319,327]):
   t=.49+(i%7)*.069+(i//7)*.031
   a=shaft(t)+Z*s*(1.24-t*.56)
   b=point(x,s*(half(x)+.65),-.43)
   cube(b,.78,.61,1.64,rust)
   rod(a,b,.064 if not low else .087,iron,7)
   rod(a,(a*.94+b*.06),.137,cream,8)
   rod(b,(a*.058+b*.942),.161,pine,8)
   if not low:
    for v in [.033,.055,.063]:rod(b+(a-b)*v,b+(a-b)*(v+.004),.19,gold,8)
    rod(b-.45*Z,b+.45*Z,.26,orange,10)
    rod(b-.49*Z,b+.49*Z,.155,brass,10)
  for y in [-1,-2.3]:
   span(sole+y*Y-6*X,sole+y*Y+6*X,.61,.48,blue)
  for k in sides:
   span(sole-2.5*Y,root+k*8*X+Z*s*3.9-.67*Y,.54,.51,leaf)
 for x in [260,265,270]:
  cube(root+(x-265)*X-Y*.79,.58,.66,17.37,pine)
 for t in [.31,.57,.79,.95]:
  a=shaft(t)
  b=V(a[0],a[1],-1148-a[2])
  rod(a,b,.297,blue,10)
  if t<.9:
   for s in sides:rod((a+b)*.5,a+(b-a)*(.5+.5*s)+Y*1.65-.55*X,.123,cream,8)
 p=root-X*15.3+Y*45.8
 cube(p,1.73,.64,3.89,rust)
 rod(p,p+Y*1.6,.58,wick,12)
 frustum(p+Y*1.6,p+Y*2.43,1.06,.14,pine,12)
 rod(p+Y*2.42,p+Y*4.56,.067,brass)
 batch('Split needle',root)
def sign(p,w=3.24):
 cube(p,.21,.94,w,pine)
 for s in sides:
  cube(p+.439*s*Y,.24,.068,w+.1,brass)
  if not low:
   for x,y,x1,y1 in strokes(terms["beds" if s<0 else "sound"]):
    def xy(a,b):return p+X*s*.121+(.56*Z*a*s+.56*Y*b)
    rod(xy(x,y),xy(x1,y1),.026,cream,6)
def canopy():
 # Scalloped collector cloth catches seed blown off the beds. Sloped gutter feeds the tray.
 o=point(265)
 for s in sides:
  for k in sides:
   p=o+s*X*4.61+k*Z*3.34
   cube(p+Y*1.62,.19,3.27,.19,leaf)
   cube(p+Y*.25,.35,.5,.35,rust)
   block('Pier',p+Y*1.66,.26,3.32,.26)
   if not low:
    for y in [.14,.47,2.41,2.66]:cube(p+y*Y,.25,.067,.25,brass)
    span(p+Y*2.34,p-X*s*.84+Y*3.19,.111,.125,leaf)
    span(p+Y*2.34,p-Z*k*.88+Y*3.62,.115,.103,rust)
  cube(o+Y*3.18+Z*s*3.34,9.6,.2,.27,pine)
  cube(o+Y*3.12+X*s*4.61,.18,.23,6.8,pine)
 for i in range(12):
  u=(i-6)*.79
  def cloth(t,v):
   return o+X*(u+.79*v)+Z*(t*4.2)+Y*(3.02+1.42*(1-t*t)-.23*abs(t)+.10*sin(pi*v))
  for k in range(-6,6):
   a=k/6;b=(k+1)/6
   for l in [0,.5]:face([cream,sun,orange,cream,leaf,pine][i%6],cloth(a,l),cloth(b,l),cloth(b,l+.5),cloth(a,l+.5))
   if not low:rod(cloth(a,0),cloth(b,0),.027,ink,6,False)
  for k in sides:
   a,b=cloth(k,0),cloth(k,1)
   face([cream,orange,leaf][i%3],a,b,b-Y*.15,(a+b)*.5-Y*.32,a-Y*.15)
   if not low:rod(a,b,.047,brass,6)
 for k in sides:
  for x in [-4.61,0,4.61]:
   p=o+X*x
   def arc(t):return p+Z*t*4.16+Y*(2.75+1.42*(1-t*t)-.23*abs(t))
   path([arc(t/8) for t in range(0,9)] if k>0 else [arc(t/8) for t in range(-8,1)],.063,brass)
   rod(arc(.77*k),p+Z*3.34*k+Y*3.18,.056,iron)
  lamp=o+Z*2.26*k
  rod(lamp+Y*2.62,lamp+Y*3.96,.039,blue)
  rod(lamp+Y*2.58,lamp+Y*2.93,.181,wick,10)
  frustum(lamp+Y*2.93,lamp+Y*3.14,.344,.096,rust,12)
 block('Awning',o+Y*3.25,9.45,.16,8.4)
 # Bench looks over the rail towards the reefs, facing -Z.
 for x in [-3.03,3.03]:
  p=o+X*x-Z*2.04
  block('Bench',p+.28*Y,2.46,.56,.67)
  block('Back',p+.72*Y+.28*Z,2.46,.51,.13)
  for s in sides:
   cube(p+X*s*.91+Y*.207,.126,.416,.57,leaf)
   cube(p+X*s*.91+Y*.49+.273*Z,.102,.93,.073,blue)
  for i in range(4):cube(p+Y*.442+Z*(i-1.5)*.151,2.44,.076,.144,teak)
  for i in range(2):cube(p+Y*(.695+i*.166)+Z*.297,2.44,.148,.064,warm)
 # Glazed seed chart, with a cut-open flower head and four stages of growth.
 p=o+Z*3.31
 cube(p+Y*.49,4.46,.98,.84,leaf);cube(p+Y*.98,4.65,.14,1.03,teak)
 cube(p+Y*1.826+Z*.38,4.46,1.55,.13,blue)
 block('Specimens',p+.57*Y,4.64,1.14,1.05);block('Chart',p+Y*1.84+Z*.38,4.46,1.55,.15)
 if not low:
  for i in range(4):
   a=p+X*((i-1.5)*1.071)
   cube(a+Y*.524-Z*.44,1.021,.793,.044,pine)
   cube(a+Y*.74-Z*.485,.263,.07,.059,brass)
   cube(a+Y*1.107-Z*.13,.936,.117,.559,brass)
   cube(a+Y*1.168-Z*.13,.865,.023,.491,ink)
   for j in range(7-i*2):
    seed=a+X*((j%4-1.5)*.19)+Y*1.197-Z*(.05+.186*(j//4))
    rod(seed,seed+V(.09,.017,.052),.043,[gold,orange,red,mint][i],7)
   s=a+Y*1.65+Z*.266
   rod(s-.101*Y,s+Y*(.07+.16*i),.022,mint,6)
   for k in range(1+i*2):
    u=s+Y*(k*.068)
    frustum(u,u+V((.14+.024*k)*(-1)**k,.16,0),.059,.012,[gold,mint,leaf,orange][i],7)
   for x,y,a1,b1 in strokes(['wo','di','tu','fo'][i]):
    rod(s+X*x*.18+Y*(y*.18-.247),s+X*a1*.18+Y*(b1*.18-.247),.011,cream,6)
   cube(a+Y*2.499+Z*.279,1,.029,.047,brass)
 batch('Seed shelter',o)
def gates():
 for x,label in [(196,'beds'),(364,'sound')]:
  p=point(x)
  w=half(x)
  for s in sides:
   a=p+Z*w*s
   cube(a+Y*1.96,.239,3.92,.216,pine)
   cube(a+Y*.38,.351,.76,.34,rust)
   cube(a+Y*3.94,.333,.18,.32,sun)
   block('Portal',a+Y*1.97,.255,3.94,.23)
   span(a+Y*2.32,a+Y*3.24-Z*w*.44*s,.102,.16,leaf)
   rod(a+Y*4.04,a+Y*4.38,.102,wick,8)
   frustum(a+Y*4.38,a+Y*4.53,.182,.041,leaf,8)
  cube(p+Y*3.69,.241,.23,2*w+.8,blue)
  sign(p+Y*3.22,min(2*w-.2,2.81))
  block('Lintel',p+Y*3.28,.25,1.1,2*w)
  # Copper seed bearing its two cotyledons.
  o=p+4.05*Y
  rod(o-X*.138,o+X*.138,.285,brass,14)
  for s in sides:
   frustum(o+Y*.16,o+Y*.72+s*.78*Z,.155,.035,leaf,8)
  batch('Beds threshold' if x==196 else 'Sound threshold',p)
def write():
 for name,rows in [('Specs',models),('Walk',walk),('Solids',solid)]:
  with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 with (out/'Surface.bin').open('wb')as f:
  for tri in phys:
   for p in tri:f.write(struct.pack('<fff',*p))
 print(len(walk),'walk',len(phys),'surface',len(solid),'contacts')
if __name__=='__main__':
 for low in (False,True):
  begin();seen.clear()
  beamwork();tower();canopy();gates()
 write()

