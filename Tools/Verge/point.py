"""The last sounding. New work beyond the open end of the Salt road."""
from build import *
import build as b
b.out=here/'Output'/'Point'
b.out.mkdir(exist_ok=True)
menders.home=b.out
o=nodes[-1];U=x[-1];W=f[-1]
def P(u,d,h=0):return o+U*u+W*d+Y*h
def lip(u):return 8.45-6.15*(u/11.32)**2
def lay(far):
 b.far=far
 begin()
 # Landing flares over the head channel on paired diagonal brackets.
 for i in range(32):
  a=(i-16)*11.32/16;c=(i-15)*11.32/16
  p=P(a,lip(a));q=P(c,lip(c))
  r=P(a,-.19,.071);s=P(c,-.19,.071)
  b.quad(r,s,P(c,0,.018),P(a,0,.018),brass,True)
  b.quad(P(a,0,.018),P(c,0,.018),q,p,['155660','18565d','1c6065','205960'][i%4],True)
  b.quad(P(a,0,-.47),P(c,0,-.47),q-.47*Y,p-.47*Y,iron)
  face(copper,p,q,q-.47*Y,p-.47*Y)
  if not far:
   face(brass,p+.019*Y,q+.019*Y,q+.019*Y-.18*W,p+.019*Y-.18*W)
   rod(p-.23*W-.02*Y,p-.23*W+.028*Y,.046,brass,6)
  guard(p,q,1,False,False)
 for side in sides:
  a=side*11.32
  p=P(a,lip(a))
  face(iron,p,P(a,0),P(a,0,-.47),p-Y*.47)
  gate=road(9,a,run[9]-4.5)+Y*.022
  guard(gate,P(a,0,.018),side,False,False)
  guard(P(a,0,.018),p,side,False,False)
  for j in (1,4,7,10):
   u=side*j
   beam(P(u,-1,-.4),P(u,lip(u),-.61),.31,.37,iron,Y)
   beam(P(u,-.9,-4.3),P(u,lip(u)-.42,-.69),.27,.34,copper,Y)
   beam(P(u,-1,-4.3),P(u,-1,-.48),.43,.54,iron,W)
   if j<10:
    beam(P(u,-1,-4.28),P(u+3*side,-1,-4.28),.28,.37,iron,Y)
 # Two azimuth sights on the rail frame an open view down the launch channel.
 for side in sides:
  u=side*5.66
  base=P(u,lip(u))
  for h,k,r,col in [(0,1.07,.16,ink),(.19,.27,.225,brass),(1.07,1.27,.245,copper),(1.23,1.37,.17,brass)]:
   rod(base+Y*h,base+Y*k,r,col,12)
  center=base+Y*2.15
  A=(U-W*side*.52).unit();B=A.cross(Y)
  for e,g,r,col,w in [(A,Y,.83,brass,.06),(B,Y,.72,copper,.047),(A,(B+Y*.46).unit(),.92,brass,.033)]:
   path(circle(center,e,g,r,32 if not far else 14),w,col,6)
  rod(center-Y*.95,center+Y*.95,.031,brass,8)
  rod(center-.079*Y,center+.079*Y,.124,lit,12)
  if not far:
   for a in steps(36)[:-1]:
    n=cos(a)*A+sin(a)*Y
    rod(center+.739*n,center+.825*n,.016,cream,5)
 # A compass rose in enamel and inlaid brass.
 origin=P(0,3.95,.025)
 for r,h,col in [(3,0,ink),(2.93,.004,brass),(2.855,.008,blue),(2.44,.012,night)]:
  rod(origin-Y*.08,origin+Y*h,r,col,48)
 for i in range(16):
  a=i*pi/8;n=sin(a)*U+cos(a)*W;j=Y.cross(n)
  tip=origin+Y*.019+n*(2.78 if i%4==0 else 2.32 if i%2==0 else 1.73)
  p=origin+Y*.019+.61*n
  for s in sides:face(cream if s==1 else copper,p,tip,origin+Y*.019+.94*n+s*j*.168)
  if not far:
   for k in [-1,0,1]:
    t=a+k*pi/24
    d=sin(t)*U+cos(t)*W
    beam(origin+d*2.831+Y*.014,origin+d*(2.55 if k==0 else 2.71)+Y*.014,.046,.01,brass,Y)
 for j in range(4):
  r=.72-j*.17
  rod(origin-Y*.05,origin+Y*(.022+.004*j),r,[brass,blue,copper,lit][j],24)
 batch('Last sounding',o)
for far in [False,True]:lay(far)
b.far=False
for i in range(-10,11):
 sample('Through '+str(i),[road(9,i,run[9]-6),P(i,0),P(i,lip(i)-.8)],.09)
for d in [1,2,3,4,5,6,7]:
 w=11.32*min(.89,((8.45-d-1)/6.15)**.5)
 sample('Through side '+str(d),[P(-w,d),P(w,d)],.09)
for label,v,t,angle in [('End',P(0,-12,4.9),P(0,5,1.1),63),('Compass',P(-1,-.5,3.3),P(0,4),64),('Sights',P(0,1,1.58),P(0,8,1.25),79),('Sun ring',P(4,4,1.5),P(5.66,lip(5.66),1.9),56),('Landfall',P(10,7,4),P(2,3,1),65),('Brackets',P(-15,17,-5),P(0,3,-1),59)]:
 shots.append([label,*v,*t,angle])
b.save()
