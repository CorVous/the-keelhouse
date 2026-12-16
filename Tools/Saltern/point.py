"""North Point and Salt Harp. Work in local metres from the west side of the junction."""
from pathlib import Path
import sys,random,ast
home=Path(__file__).resolve().parent
sys.path.insert(0,str(home.parent/'Lark'))
import build as kit
from build import *
kit.out=Path(__file__).resolve().parent/'Output'
kit.out.mkdir(exist_ok=True)
menders.home=kit.out
kit.base=V(504.5,2.429,3845.526)
rho=random.Random(821)
salts=['ffefd2','ffe4c1','ffd2a3','ffbaa3','e99080','c76462']
indigo='23445c'; skyblue='579696'; lime='efc04e'; wax='ffedc7'
far=False
def batch(name):
 kit.batch(('Offshore '+name)if far else name)
def strut(a,b,w,c):span(a,b,w,w,c)
def textbar(p,u,v,h,word,n,c=cream):
 for i,j,k,l in strokes(word):
  rod(p+h*(u*i+v*j),p+h*(u*k+v*l),.046*h,c,5)
def sign(p,width,h,word):
 cube(p,width,h,.106,indigo)
 for k in sides:
  cube(p+Y*k*h*.45,width+.02,.055,.141,edge)
  textbar(p+Z*k*.064,-X*k,Y,h*.61,word,k)
def pile(x,z):
 p=V(x,0,z)
 rod(p-Y*3.4,p-Y*.19,.26,deep,9)
 rod(p-Y*.78,p-Y*.49,.31,rust,10)
def ground():
 # Board ends and joints carry baked colour beneath the sheltered stair and weighbeam.
 solid('Kiln deck',V(9,-.15,9.25),18.02,.3,18.52)
 cube(V(9,-.254,9.25),17.98,.275,18.49,shade)
 for i in range(74):
  z=(i+.5)*.25
  tone=bytes.fromhex(wood[(i*7+i//3)%6])
  div=6 if far else 60
  for j in range(div+1):
   x=18*j/div
   loftshade=.39*max(0,min(1,(z-12.55)*.6))
   beamshade=.28*exp(-((x-9)/4.6)**4-((z-8)/4.5)**4)
   foot=.36*max(exp(-((x-t)**2+(z-8)**2)/1.76)for t in [5,9,13])
   stair=.33*min(1,max(0,(z-2)/2))*max(exp(-((x-t)/1.84)**4)for t in [2.5,15.5])
   f=max(.32,1-loftshade-beamshade-foot-stair)
   rgb8=bytes([int(q*f)for q in tone])+b'\xff'
   now=[vertex(x,0,z+s*.121,*Y,rgb8)for s in sides]
   if j:geom.tris.extend([(last[0],now[0],now[1]),(last[0],now[1],last[1])])
   last=now
  for s in sides:
   if not far:cube(V(9,-.065,z+s*.117),17.99,.125,.007,wood[i%6])
   cube(V(9+8.96*s,-.07,z),.081,.137,.229,teak)
 for x in (.35,4.52,9,13.48,17.65):
  cube(V(x,-.42,9.25),.36,.396,18.42,iron)
  for z in (.55,4.41,8,11,14.79,17.96):pile(x,z)
 flat(18,21,0,3,0,True)
 rail(V(.09,0,.09),V(20.9,0,.09),True)
 rail(V(18,0,2.91),V(20.91,0,2.91))
 rail(V(.09,0,.09),V(.09,0,18.4))
 rail(V(17.91,0,2.91),V(17.91,0,18.4))
 rail(V(.09,0,18.4),V(17.91,0,18.4),True)
 for x in (2.5,15.5):
  flight(x,4.48,14.5,0,4.28,26)
  for side in sides:
   q=V(x+side*1.37,0,9)
   cube(q+.94*Y,.16,1.88,.17,pine)
   span(q,q+Y*2.41+Z*2,.15,.15,teak)
  for i in range(8):
   h=.428*(i+1)-.25
   a=V(x,h/2,5.98+i)
   cube(a,2.57,h,.993,wood[i%5])
   for d in sides:
    cube(a+X*d*1.3,.046,h,.08,ink)
    cube(a+X*d*1.309+Y*h*.26,.043,.053,.89,edge)
   solid('Stair store',a,2.62,h,1)
 flat(.5,17.5,14.5,18.5,4.28,True)
 for x in (.59,17.41):rail(V(x,4.28,14.5),V(x,4.28,18.4))
 rail(V(.59,4.28,18.4),V(17.41,4.28,18.4),True)
 for a,b in [(.59,1.09),(3.91,14.09),(16.91,17.41)]:rail(V(a,4.28,14.51),V(b,4.28,14.51))
 for x in (1,4.49,9,13.51,17):
  for z in (14.7,18.12):
   if z==14.7 and x==9:continue
   a=V(x,0,z)
   cube(a+Y*2,.36,4,.34,indigo)
   solid('Drying pier',a+Y*2,.36,4,.34)
   for s in sides:
    if .48<x+1.55*s<17.52:
     span(a+2.7*Y,a+3.96*Y+s*1.57*X,.17,.17,teak)
   cube(a+.45*Y,.413,.25,.386,brass)
 route(V(24,0,1.5),V(2.5,0,1.5))
 for x in (2.5,15.5):
  route(V(x,0,1.5),V(x,0,4.48),V(x,4.28,14.5),V(x,4.28,16.25))
 route(V(2.5,4.28,16.25),V(15.5,4.28,16.25))
 for x in (7.06,10.94):
  route(V(x,0,1.5),V(x,0,12),V(x,0,16.22))
 route(V(7.06,0,12),V(10.94,0,12))
 for z,h in ((14.7,3.85),(14.6,7.52)):
  p=V(9,h,z)
  cube(p,9.31,.21,.223,teak)
  cube(p-.58*Y,9.31,.115,.156,indigo)
  for i in range(-6,6):
   strut(p+X*(i*.75)-Y*((i%2)*.58),p+X*((i+1)*.75)-Y*(((i+1)%2)*.58),.091,brass)
 batch('Split stair and grading floor')
def canopy():
 # A sea-blue double sail, higher over its centre ridge. Each scallop is laced to a rib.
 r=[.59,3.39,6.2,9,11.8,14.61,17.41]
 def at(i,f,t):
  x=r[i]+f*(r[i+1]-r[i])
  return V(x,7.01+1.47*max(0,1-abs(x-9)/8.41)+.52*cos(t*pi/2)-.275*sin(f*pi),16.45+t*2.77)
 for i in range(6):
  for j in range(6):
   for k in range(6):
    a,b=j/6,(j+1)/6;t,u=k/3-1,(k+1)/3-1
    q=[at(i,a,t),at(i,b,t),at(i,b,u),at(i,a,u)]
    c=[pine,skyblue,'36838a'][i%3]if j!=1 else cream
    face(c,*q);face(c,*reversed(q))
   for t in sides:
    a=at(i,j/6,t);b=at(i,(j+1)/6,t)
    q=[a,b,b-.31*Y,a-.31*Y]
    face(indigo,*q);face(indigo,*reversed(q))
    rod(a-.31*Y,b-.31*Y,.033,edge,5)
  for s in sides:
   u=at(i,0,s);v=at(i,1,s)
   strut(u,v,.128,teak)
 for i,x in enumerate(r):
  top=at(min(i,5),1 if i==6 else 0,1)
  path([at(min(i,5),1 if i==6 else 0,k/4)for k in range(-4,5)],.079,teak)
  for z in (14.6,18.26):
   a=V(x,4.28,z)
   if z==14.6 and i in [1,3,5]:continue
   cube((a+V(x,top[1]+.3,z))/2,.156,top[1]+.3-a[1],.16,indigo)
   solid('Sail mast',a+1.3*Y,.17,2.6,.17)
   cube(a+.62*Y,.19,.22,.198,brass)
   s=-1 if z<16 else 1
   strut(V(x,top[1]-.89,z),V(x,top[1],16.45+s*2.77),.097,pine)
 for x in (5.5,12.5):
  bench(V(x,4.28,17.84))
 batch('Dry loft and double sail')
def sea_salt(p,r,h,c,n=18):
 # Irregular pyramidal crystals at the crown, cut faces along the flanks.
 def at(k,j):
  a=tau*j/n
  f=[1,.87,.48,.155][k]*(1+.039*sin(5*a+k))
  return p+r*f*(X*cos(a)+Z*sin(a))+h*([0,.27,.71,.98][k]+.044*cos(7*a+k))*Y
 for j in range(n):
  for k in range(3):
   q=[at(k,j),at(k,j+1),at(k+1,j+1),at(k+1,j)]
   face(c if (j+3*k)%4 else wax,*q)
  face(c,at(3,j),at(3,j+1),p+h*1.044*Y)
 for _ in range(15):
  a=rho.random()*tau;t=rho.uniform(.16,.81)
  u=(cos(a)*X+sin(a)*Z);v=u.cross(Y)
  b=p+r*t*u+h*(1.06-.9*t)*Y
  box(b,r*.089*u,h*.091*Y,r*.067*v,c if _%2 else shell)
def basket(a,r,h,c=None):
 frustum(a,a+Y*h,r*.71,r,oak,16,False)
 if far:
  rod(a+h*Y*.84,a+h*Y,r*1.03,edge,10)
  if c:frustum(a+.98*h*Y,a+1.75*h*Y,r*.96,r*.16,c,10)
  return
 frustum(a+Y*h*.012,a+Y*h,r*.688,r*.96,shade,16,False)
 for i in range(12):
  d=cos(i*pi/6)*X+sin(i*pi/6)*Z
  rod(a+.713*r*d,a+Y*h+1.007*r*d,.025*r,edge,5)
 for j in range(10):
  y=j/9
  rad=r*(.716+.288*y)
  path(circle(a+y*h*Y,X,Z,rad,16),r*(.056 if j in [0,9]else .031),warm if j%3 else edge,5)
 if c:sea_salt(a+.94*h*Y,r*.96,h*.79,c)
 else:rod(a,a+.045*Y,r*.738,teak,12)
 for s in sides:
  path([a+Y*h+X*s*r*.96+.217*r*Z*cos(t)+.36*r*Y*sin(t)for t in [j*pi/7 for j in range(8)]],.031*r,edge,5)
def weigh():
 a=V(9,0,8)
 solid('Footing',a+Y*1.16,1.69,2.32,1.83)
 for h,r,v,c in [(0,.94,.28,ink),(.28,.773,.47,indigo),(.749,.856,.19,brass),(.939,.59,1.26,blue),(2.19,.683,.155,edge)]:
  rod(a+h*Y,a+(h+v)*Y,r,c,12)
 for s in sides:
  p=a+s*.56*Z
  frustum(p+Y*2.28,p+Y*7.32,.29,.175,indigo,10)
  for d in sides:
   strut(p+d*.51*X+.72*Y,p+4.84*Y,.133,teak)
  for h,c in [(2.44,brass),(3.32,rust),(6.7,brass),(7.02,brass)]:rod(p+Y*h,p+Y*(h+.131),.321,c,10)
  c=a+6.22*Y+.85*s*Z
  for r,l,col in [(1.085,.12,ink),(1,.173,brass),(.916,.213,cream)]:
   rod(c,c+s*l*Z,r,col,40)
  for j in range(-12,13):
   d=Y*cos(j*.19)+X*sin(j*.19)
   p=c+.22*s*Z
   rod(p+d*.838,p+d*(.615 if j%4==0 else .75),.029 if j%4==0 else .016,red if j<-8 else deep,5)
  frustum(c+.252*s*Z-.14*Y,c+.252*s*Z+.729*Y-.072*X,.072,.008,red,9)
  rod(c+.223*s*Z,c+.344*s*Z,.135,ink,14)
  cube(a+Y*3.79+s*X*.627,1.254,.75,1.665,indigo)
  sign(a+3.79*Y+s*.831*Z,2.53,.78,terms['salt']+terms['balance'])
 rod(a+6.22*Y-1.24*Z,a+6.22*Y+1.24*Z,.148,rust,12)
 # Cantilevered teak scale and its long indicator. Small fall across the right arm.
 hub=a+6.22*Y
 for s in sides:
  end=hub+s*X*3.98-Y*(.23*s)
  for d in sides:
   q=Z*d*.254
   span(hub+q,end+q,.231,.15,teak)
   span(hub+q+1.47*Y,end+q,.15,.12,rust)
   for j in range(1,6):
    t=j/6
    strut(hub+q+(end-hub)*t,hub+q+(end-hub)*t+Y*1.47*(1-t),.071,edge)
  cube(end,.33,.3,.77,brass)
  rod(end-.405*Z,end+.405*Z,.165,ink,12)
  base=end-5.2*Y
  rod(end,base+Y*2.5,.051,ink)
  rod(base+2.31*Y,base+2.6*Y,.119,edge)
  for i in range(3):
   d=X*cos(tau*i/3)+Z*sin(tau*i/3)
   rod(base+2.38*Y,base+1.04*d,.035,warm,6)
  rod(base-.11*Y,base,1.056,pine,24)
  rod(base-.098*Y,base-.027*Y,1.091,edge,24)
  solid('Scale pan',base+.515*Y,1.91,1.33,1.91)
  if s==1:
   basket(base,.94,.74,salts[0])
  else:
   for n in range(4):
    q=base+.48*(cos(n*pi*.5)*X+sin(n*pi*.5)*Z)
    h=.58+.17*n
    frustum(q,q+h*Y,.32,.242,indigo,10)
    for v in [.09,h-.087]:rod(q+Y*v,q+Y*(v+.049),.325 if v<.2 else .27,brass,10)
    path([q+Y*h+.16*(cos(i*pi/8)*X+sin(i*pi/8)*Y)for i in range(9)],.033,brass)
 strut(hub,hub+Y*1.66,.31,indigo)
 rod(hub+Y*1.65,hub+Y*2,.294,brass)
 lantern(hub+2*Y,1.63)
 batch('Beam scale and counterweights')
def rack():
 # A double rack under the loft keeps six lots separate during draining.
 for s in sides:
  q=V(9+s*2.24,0,17.51)
  cube(q+Y*.79,3.57,.154,1.063,teak)
  for i in sides:
   for j in sides:
    cube(q+X*1.53*i+Z*.41*j+Y*.41,.12,.82,.121,deep)
   cube(q+Z*i*.497+.898*Y,3.64,.103,.08,brass)
  solid('Grading table',q+.49*Y,3.64,.98,1.08)
  for j in range(3):
   n=j+(3 if s==1 else 0)
   p=q+X*1.144*(j-1)+Y*.867
   basket(p,.441,.36,salts[n])
   plate=p-Z*.582+.223*Y
   rod(p+Y*.06-Z*.455,plate,.025,brass)
   cube(plate,.379,.262,.045,indigo)
   word=terms[['one','two','three','four','five','six'][n]]
   textbar(plate-.031*Z,X,Y,.158,word,-1)
  for k in range(5):
   start=q+X*(k-2)*.661+Z*.434+Y*1.485
   bar=start+Y*(1.64-.12*(k%2))+Z*.16
   rod(start,bar,.045,teak)
   rod(start+1.21*Y+.127*Z,start+1.32*Y+.127*Z,.079,brass,9)
   cube(start,.51,.064,.116,teak)
   if k%2==0:
    for j in range(7):rod(start+X*(j-3)*.073,start+X*(j-3)*.073-.134*Y-.074*Z,.014,edge,6)
   else:
    cube(start-.08*Y,.49,.19,.051,cream)
    cube(start-Y*.166,.52,.043,.068,brass)
  rod(q+Z*.56+Y*2.724-X*2.28,q+Z*.56+Y*2.724+X*2.28,.07,teak)
 batch('Six baskets and skimming tools')
def gate():
 # A pair of narrow timber gates, one at the weigh floor and one over the seaward sightline.
 for z in (.16,2.84):
  p=V(19.38,0,z)
  cube(p+Y*1.875,.215,3.75,.212,indigo)
  for h in [.21,1,2.76,3.66]:cube(p+Y*h,.285,.138,.273,edge)
  lantern(p+Y*3.75,1.21)
  span(p+2.58*Y,p+3.28*Y+Z*copysign(.61,1.5-z),.13,.11,teak)
 q=V(19.38,3.36,1.5)
 cube(q,.22,.25,3.37,teak)
 cube(q+X*.118,.118,.84,2.38,indigo)
 for s in sides:cube(q+.132*X+.385*s*Y,.139,.051,2.49,brass)
 textbar(q+.19*X,Z,Y,.481,terms['salt']+terms['balance'],1)
 # Two low islands of coarse salt and spare rakes on the otherwise blind side of the stair.
 for d in sides:
  p=V(9+4.07*d,0,4.1)
  cube(p+.116*Y,2.12,.231,1.85,teak)
  for k in sides:
   cube(p+X*k*1.01+Y*.27,.11,.28,1.88,ink)
   cube(p+Z*k*.875+Y*.27,1.88,.28,.124,ink)
  sea_salt(p+.22*Y,.926,.876,salts[2 if d>0 else 0])
  solid('Salt bin',p+.447*Y,2.12,.894,1.9)
  rod(p+.4*Y-.93*X-.814*Z,p+X*.92+Y*.58-.72*Z,.037,teak)
  cube(p+.4*Y-.91*X-.71*Z,.08,.172,.51,brass)
 batch('Salt pans and weighhouse sign')

if __name__=='__main__':
 begin()
 ground();canopy();weigh();rack();gate()
 from hoppers import specimens
 specimens(sys.modules[__name__])
 # Keep one set of physical contacts in the level, irrespective of distance.
 size=len(contacts),len(walks)
 far=True
 kit.base=V(504.5,2.429,3845.526)
 kit.posts.clear()
 ground();weigh();rack()
 specimens(sys.modules[__name__])
 del contacts[size[0]:],walks[size[1]:]
 export_walk()
