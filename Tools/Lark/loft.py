"""An inverted ribbed hull shelters the launch crew and their drying kit."""
from menders import *
def furnish(b):
 y=b.bay
 cream=b.cream;orange=b.orange;rust=b.rust;pine=b.pine
 def p(x,h,z):return V(x,h+y,z)
 # Lifeboat slung at two stout bulkheads. Hull strakes share all edges.
 def hull(i,k,s):
  w,h=[(.036,-1.32),(.43,-1.23),(.76,-1.08),(.95,-.8),(1,-.3),(1,-.22),(1.018,-.095),(1.01,.02),(.885,.045),(.83,-.55),(.57,-.87),(.017,-.89)][k]
  t=i/16-1
  flare=1-.965*abs(t)**2.6
  return p(25.56+s*1.62*flare*w,h+(.26+.13*t)*t*t,5.23*t)
 for s in sides:
  for i in range(32):
   for k,c in enumerate([ink,blue,rust,orange,cream,orange,ink,teak,'e3b966',wood[2],pine]):
    q=[hull(i,k,s),hull(i+1,k,s),hull(i+1,k+1,s),hull(i,k+1,s)]
    face(c,*(q if s>0 else q[::-1]))
  for k in [0,11]:
   for i in range(32):
    q=[hull(i,k,-1),hull(i+1,k,-1),hull(i+1,k,1),hull(i,k,1)]
    if s==-1:face(ink,*(q if k==0 else q[::-1]))
  for i in [0,32]:
   if s==1:cube((hull(i,1,1)+hull(i,7,-1))/2,.137,1.38,.108,rust)
  for k in [3,5,7]:path([hull(i,k,s) for i in range(33)],.03,brass if k==7 else ink)
 for i in [6,9,13,16,19,23,26]:
  q=hull(i,7,1)
  cube(p(25.56,-.23,q[2]),(q[0]-25.56)*1.8,.123,.39,warm)
  for s in sides:tip(p(25.56+s*(q[0]-25.56)*.77,-.173,q[2]),Y,.032,iron)
 for s in sides:
  a=p(25.56+s*.39,-.05,-2.35);c=p(25.56+s*.69,-.05,2.22)
  rod(a,c,.047,teak)
  b.span(c,c+(c-a)*.19,.18,.065,edge)
  b.ring(p(25.56,.04,s*3.72),X,Z,.415)
 # Level outboard booms, heel pivots, dual falls and trussed backstays
 for s in sides:
  z=3.14*s
  q=p(22,0,z);head=p(25.56,6.6,z)
  b.solid('Davit',q+.9*Y,.79,1.8,.78)
  for h,r,l,c in [(0,.51,.23,ink),(.23,.37,1.46,pine),(1.69,.45,.18,orange),(1.87,.28,4.97,rust),(6.84,.39,.24,orange)]:
   rod(q+Y*h,q+Y*(h+l),r,c,12)
  for o in sides:
   a=q+Z*o*.19
   b.span(a+Y*6.62-X*.7,head+Z*o*.19,.31,.16,orange)
   b.span(a+Y*3.74,head+Z*o*.19-X*.5,.24,.14,rust)
   b.span(a+Y*5.11+X*1.48,a+Y*6.6+X*1.48,.155,.108,orange)
   rod(head+o*.21*Z,head+o*.32*Z,.38,ink,16)
   rod(head+o*.32*Z,head+o*.36*Z,.28,brass,16)
   rod(head+o*.36*Z,head+o*.395*Z,.115,blue,12)
   a=p(25.56,1.98,z)
   rod(head+o*.18*X,a+o*.18*X,.036,ink)
   rod(a,p(25.56+1.22*o,-.12,z),.058,teak)
   cube(p(25.56+1.22*o,-.045,z),.16,.27,.31,brass)
  cube(p(25.56,1.98,z),.46,.52,.25,orange)
  rod(q+X*.1+Y*2,q+X*.1+Y*6.95,.047,ink)
  rod(q+X*.1+Y*6.95,head+Y*.35,.047,ink)
  b.lantern(q+Y*7.08,1.52)
  for t in sides:
   centre=q+Z*t*.45+Y*1.19
   rod(centre-.29*Z*t,centre+.08*Z*t,.283,iron)
   b.ring(centre+Z*t*.102,X,Y,.21)
 b.batch('Copperback and her falls')
 # Vault profile, with a raised ridge lantern.
 def arch(i,z):
  a=pi*i/24
  return p(15.45+3.69*cos(a),3.12+2.76*sin(a)+.83*max(0,1-abs(i-12)/5),z)
 for i in range(24):
  c=[rust,orange,'d96b36','b74d27'][i%4]
  for z,v in [(-7,-5),(-5,5),(5,7)]:
   q=[arch(i,z),arch(i+1,z),arch(i+1,v),arch(i,v)]
   face(lit if 9<=i<15 and z==-5 else c,*reversed(q))
   face(lit if 9<=i<15 and z==-5 else teak,*q)
  for z in [-7,-5,-2.5,0,2.5,5,7]:
   b.span(arch(i,z),arch(i+1,z),.17,.18,pine if abs(z)<7 else brass)
  if i%3==0:rod(arch(i,-7),arch(i,7),.083,ink)
 for t in sides:
  x=15.45+t*3.52
  cube(p(x,3.09,0),.39,.3,14.25,pine)
  cube(p(x,3.23,0),.44,.064,14.39,cream)
  for z in (-6.88,-2.5,2.5,6.88):
   a=p(x,0,z)
   cube(a+1.53*Y,.253,3.06,.253,pine)
   b.solid('Rib',a+1.51*Y,.255,3.02,.255)
   for h,c in [(.32,ink),(.69,orange),(2.84,brass)]:cube(a+h*Y,.342,.17,.342,c)
   b.span(a+Y*2.42,a+Y*3.52-X*t*.85,.135,.14,rust)
   b.lantern(a+1.68*Y+.267*t*X,1.04)
   cube(a+1.64*Y+.15*t*X,.42,.108,.17,teak)
  # Set a brass compass rose in the gable with its needle fixed toward the water.
  z=t*6.88
  cube(p(15.45,3.17,z),7.18,.26,.26,teak)
  for i in range(1,24):
   a=arch(i,z);b.span(p(a[0],3.21,z),a,.089,.086,blue)
  a=p(15.45,4.55,z+.147*t)
  rod(a-.09*t*Z,a,.99,pine,40)
  rod(a,a+.052*Z*t,.91,brass,40)
  rod(a+.052*Z*t,a+.078*Z*t,.855,ink,40)
  for i in range(32):
   u=X*cos(tau*i/32)+Y*sin(tau*i/32)
   rod(a+u*.8+.09*Z*t,a+u*(.59 if i%4==0 else .72)+.09*Z*t,.021,lit,6)
  for u in (X,-X,Y,-Y):
   b.span(a+.119*t*Z,a+.119*t*Z+.52*u,.066,.05,cream)
  needle=.91*X+.41*Y
  for s in sides:
   frustum(a+.16*t*Z,a+.16*t*Z+needle*.74*s,.102,.011,orange if s>0 else mint,8)
  rod(a+.12*t*Z,a+.186*t*Z,.133,orange,10)
  b.ring(p(x,1.32,-7.08),X,Y,.416)
  b.ring(p(x,1.32,7.08),X,Y,.416)
 b.batch('Inverted hull lantern')
 # Paired benches, six sets of oilskins and a tea shelf
 b.bench(p(14,0,5.87));b.bench(p(16.82,0,5.87))
 for t in sides:
  q=p(15.45,0,t*4.33)
  if t>0:
   rod(q,q+.64*Y,.105,blue)
   rod(q+.64*Y,q+.73*Y,.84,warm,24)
   b.solid('Table',q+.36*Y,1.45,.73,1.45)
   b.lantern(q+.73*Y)
   for d in (-.4,.4):
    a=q+d*X+.73*Y
    rod(a,a+.148*Y,.099,cream)
    rod(a+.148*Y,a+.151*Y,.083,shade)
    b.ring(a+.08*Y+.1*X,X,Y,.047)
  else:
   for d in sides:
    a=q+2.16*X*d
    cube(a+1.1*Y,.122,2.2,.132,blue)
    cube(a+.068*Y,.33,.134,1.11,rust)
   rod(q+2.13*Y-2.27*X,q+2.13*Y+2.27*X,.057,brass)
   b.solid('Coat stand',q+1.11*Y,4.42,2.22,.59)
   for k in range(6):
    a=q+(k-2.5)*.67*X
    if k==1:
     # Space left on the rack for the watch at the tow office.
     path([a+2.13*Y,a+1.89*Y,a+1.77*Y-.27*X,a+1.77*Y+.27*X,a+1.89*Y],.021,teak)
     continue
    a+=Y*(.046*cos(k*2.2)-.046)
    rod(a+Y*2.13,a+Y*1.86,.026,teak)
    rod(a+Y*1.94,q+(k-2.5)*.67*X+Y*2.13,.029,brass)
    c=orange if k not in (1,4) else 'db9c30'
    frustum(a+Y*.65,a+Y*1.83,.26,.199,c,8)
    rod(a+.67*Y,a+.708*Y,.264,rust,8)
    seam=[a+Y*h-r*Z for r,h in [(.26,.67),(.24,1.13),(.214,1.62),(.195,1.82)]]
    path(seam,.013,ink)
    for j in range(5):
     tip(a+Y*(.956+j*.158)-Z*(.253-.008*j),-Z,.019,brass)
    rod(a+1.76*Y,a+1.9*Y,.158,ink,8)
    for d in sides:
     u=a+1.74*Y+.148*d*X;v=a+1.05*Y+.231*d*X-.185*Z
     rod(u,v,.102,c,8)
     rod(v,v+(u-v)*.115,.109,cream,8)
     boot=q+((k-2.5)*.67+d*.111)*X+Z*(.048*sin(k+d))
     cube(boot+.033*Y,.17,.065,.36,ink)
     rod(boot+.07*Y-.102*Z,boot+.071*Y+.09*Z,.084,iron)
     frustum(boot+.065*Y+.078*Z,boot+.425*Y+.078*Z,.078,.1,iron,9)
     rod(boot+.385*Y+.078*Z,boot+.422*Y+.078*Z,.105,edge,9)
     rod(boot+.425*Y+.078*Z,boot+.427*Y+.078*Z,.074,ink,9)
    rod(a+.82*Y,a+.91*Y,.259,cream,8)
    rod(a+1.4*Y,a+1.47*Y,.232,ink,8)
 b.batch('Oilskins and tea')

