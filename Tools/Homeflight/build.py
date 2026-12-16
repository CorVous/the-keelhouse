"""The Returning Fish. +Z towards Pans, +X out from the Salt road."""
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
 count=ceil(hypot(*(q-p))/(2.05 if not far else 4.1))
 if not far:
  between(.61,.044,.055,iron);between(.41,.048,.05,teak)
 for i in range(count):
  a=p+(q-p)*(i/count)
  cube(a+Y*.53,.087,1.047,.087,pine)
  if not far:
   cube(a+Y*.167,.119,.25,.119,oxide)
   cube(a+Y*.948,.127,.083,.127,brass)
g=170/hypot(65,515)
rise=g*36
def floor(z):return max(-1,min(1,(z-copysign(6,z))/39 if abs(z)>6 else 0))*rise
def at(x,z):return V(x,floor(z),z)
def cord(points,r,c,n=6):
 for a,b in pairwise(points):rod(a,b,r,c,n,False)
def panel(col,pts):
 a,b,c=pts[:3]
 if (c-a).cross(b-a)[1]<0:pts=pts[::-1]
 face(col,*pts);land(*pts)
 face(dark,*[p-Y*.43 for p in pts[::-1]])
def section(a,b,c,d):
 panel(wood[1] if not far else teak,[a,b,c,d])
 for p,q in ((a,d),(b,c)):
  beam(p-Y*.236,q-Y*.236,.17,.466,oxide,Y)
 if far:return
 ct=ceil(hypot(*(a-d))/.47)
 for i in range(ct):
  t=i/ct
  p=a+(d-a)*t;q=b+(c-b)*t
  face([wood[3],wood[5],wood[0],wood[2]][i%4],p+.009*Y,q+.009*Y,q+(c-b)*(.963/ct)+.009*Y,p+(d-a)*(.963/ct)+.009*Y,normal=Y)
def platform(x1,x2,z1,z2):
 section(at(x1,z1),at(x2,z1),at(x2,z2),at(x1,z2))
def walkway():
 for s in sides:
  h=rise*s
  def entry(x,z):return V(x,h+(.031+g*(z-36*s))*min(1,max(0,(17-x)/6.25)),z)
  points=[(10.75,36),(17,36),(20,36),(35,49),(41,49)]
  mid=[entry(x,z*s)for x,z in points]
  right=[V(b[2]-a[2],0,a[0]-b[0]).unit()for a,b in pairwise(mid)]
  widths=[(a+b)*(1.8/(1+a.dot(b)))for a,b in zip([right[0]]+right,right+[right[-1]])]
  pairs=[[entry(p[0]+k*w[0],p[2]+k*w[2]) for k in sides]for p,w in zip(mid,widths)]
  for j,((a,b),(d,c)) in enumerate(pairwise(pairs)):
   if not j:
    # Match the road's cross slope exactly and unwind it in eight strips.
    for i in range(8):
     t=i/8;u=(i+1)/8
     section(a+(d-a)*t,b+(c-b)*t,b+(c-b)*u,a+(d-a)*u)
   else:section(a,b,c,d)
   rail(a,d);rail(b,c)
   for p,q in [(a,d),(b,c)]:
    beam(p-Y*1.37,q-Y*1.37,.19,.3,dark,Y)
    ct=ceil(hypot(*(p-q))/(6.4 if far else 3.2))
    for k in range(ct):
     v=p+(q-p)*(k/ct);w=v+(q-p)/ct
     beam(v-Y*1.37,w-Y*.24,.16,.17,copper,Y)
     beam(v-Y*.24,w-Y*1.37,.16,.17,copper,Y)
   if j>0:
    beam(mid[j]+Y*.032,mid[j+1]+Y*.032,.094,.024,cream,Y)
  platform(41,49,min(45*s,53*s),max(45*s,53*s))
  for x,z,x1,z1 in [(41,45,41,47.2),(41,50.8,41,53),(41,53,49,53),(49,53,49,45),(49,45,47.6,45),(42.4,45,41,45)]:
   rail(at(x,s*z),at(x1,s*z1))
  # Keep both approaches and both turning arcs wide enough to pass.
  for offset in (-1.21,-.82,0,.82,1.21):
   path=[entry(x,s*36-offset) for x in (7.5,10.75,14,17)]
   path+=[p+w*(offset/1.8)for p,w in zip(mid[2:],widths[2:])]
   path+=[at(45+offset,s*49-offset),at(45+offset,45*s),at(45+offset,6*s),at(45+offset,0)]
   follow('Crown' if s<0 else 'Pans',path)
  for x in (42.4,47.6):
   rail(at(x,45*s),at(x,6*s))
   beam(at(x,45*s)-Y*2.52,at(x,6*s)-Y*2.52,.4,.48,oxide,Y)
   for k in range(10):
    a=at(x,s*(6+3.9*k));b=at(x,s*(9.9+3.9*k))
    beam(a-Y*.32,b-Y*2.52,.23,.31,iron)
    beam(b-Y*.32,a-Y*2.52,.23,.31,iron)
  platform(42.4,47.6,min(6*s,45*s),max(6*s,45*s))
  for x in (42.91,47.09):
   beam(at(x,s*6)+Y*.033,at(x,s*45)+Y*.033,.096,.025,brass,Y)
 platform(42.4,56.3,-6,6)
 rail(at(42.4,-6),at(42.4,6));rail(at(56.3,-6),at(56.3,6))
 for s in sides:rail(at(47.6,6*s),at(56.3,6*s))
 for z in (-4.65,-3.48,3.48,4.65):follow('Observation wing',[at(43,z),at(55.4,z)])
 for x in (49.5,50.5,53.25,55.4):follow('Circulation',[at(x,-5),at(x,5)])
 batch('The two landings',V(35,0,0))
def rig():
 for s in sides:
  # Pair of stayed booms under the landings. Two ties pick up each end shoe.
  base=V(14.45,rise*s,30*s)
  foot=base-Y*7.5;head=base+Y*23
  beam(foot-X*4.8,foot+X*1,.86,1.17,oxide)
  beam(foot,head,1.14,1.05,pine)
  for k in (-1,1):
   lug=V(13.75,30*s*g+k*3.4*g-5.3,30*s+k*3.4)
   beam(lug-X*4,lug,.6,.69,pine)
   beam(lug,head,.5,.51,oxide)
   beam(lug,foot,.6,.65,teak)
  for h in [0,3,18.5,22.6]:cube(base+h*Y,1.46,.55,1.42,brass)
  for z in (43.66,54.28):
   p=V(40.45,rise*s-.86,z*s)
   beam(p,foot,.56,.81,oxide)
   cord([head,p],.124,iron,8)
   frustum(p,p+(head-p)*.102,.31,.205,brass)
   cube(p,.88,1.17,.89,pine)
   rod(p,p+1.41*Y,.259,oxide,8)
   rod(p+1.41*Y,p+1.67*Y,.226,brass,8)
   beam(p,p+X*2.38-Z*copysign(1.91,z-49)*s,.55,.55,iron,Y)
  beam(V(40.45,rise*s-.86,s*43.66),V(40.45,rise*s-.86,s*54.28),.72,.76,iron,Y)
  for z in (45.45,52.55):beam(V(40.45,rise*s-.86,s*z),V(49,rise*s-.86,s*z),.88,.88,iron)
  # The side gallery bears on a transverse box truss.
  for x in (10,29,47,56):
   beam(V(x,-1,s*5),V(x,-3.6,s*5),.7,.55,oxide)
  for h in (-1,-3.6):beam(V(9,h,5*s),V(56,h,5*s),.62,.84,oxide)
  for k in range(12):
   x=9+k*47/12
   beam(V(x,-1 if k%2 else -3.6,5*s),V(x+47/12,-3.6 if k%2 else -1,5*s),.4,.48,iron)
  beam(V(9,-24,5*s),V(47,-3.6,5*s),1.06,1.4,oxide)
  beam(V(9,-24,5*s),V(9,-1,5*s),1.06,1.2,iron)
  for k in range(0,10,2 if far else 1):
   z=(7+k*4)*s
   beam(at(42.4,z)-Y*.69,at(47.6,z)-Y*.69,.5,.6,iron)
 batch('Stays and knees',V(26,-5,0))
indigo='19395a';lagoon='238b86';tide='65bba5';persimmon='e65928';honey='ffc763';plum='572435';cream='fff1c5'
def radius(z):
 knots=[(-56,5.46),(-52,7.02),(-46,8.33),(-35,9.15),(-18,8.87),(0,8.05),(15,7.08),(32,5.4),(46,4.18),(52,4.6)]
 for (a,x),(b,y) in pairwise(knots):
  if a<=z<=b:return x+(y-x)*((z-a)/(b-a))
 return 4.6
def skin(z,a,h=0):
 r=radius(z)+h
 return V(45+r*cos(a),floor(z)+1.49+.95*r*sin(a),z)
def void(z,t):
 # Break the hoops at both landings and at the wing.
 c=cos(t);s=sin(t)
 if c<-.63 and (z<=-44 or z>=40):return True
 if c>.63 and abs(z)<8:return True
 # A ribbon of open windows, with a broad pillar every other bay.
 return abs(s)<.352 and -43<z<40 and not (-44<z<-36)
def cloth(col,a,b,c,d):
 # Works is two-sided. A duplicate lining would fight the front face.
 face(col,a,b,c);face(col,a,c,d)
def body():
 # Narrow bands of hardwood pull the silk taut over the paired trusses.
 for j,z in enumerate(range(-56,52,4)):
  for i in range(16):
   a=i*tau/16;b=(i+1)*tau/16
   if void(z+2,(a+b)/2):continue
   top=sin((a+b)/2)
   col=([indigo,'1c566b','16516a','23647b'][(i+j)%4] if top>.61 else
        [lagoon,'298c8a','249296',tide][(j+i)%4] if top>-.39 else
        ['bd6034',persimmon,'b44228','d67a38'][(i+j)%4] if top>-.72 else 'e6c090')
   if z<-36:col=[persimmon,'bc3922','de5129','ca4528'][(i+j)%4] if top>-.38 else 'f4b051'
   if z>=40:col='247577' if top>.1 else 'c46040'
   # A real cutout under the scallop. Four short returns take the binding tape.
   scallop=not far and z>=-36 and z<40 and (abs(top)<.8 or j%2==0)
   div=5 if scallop else 1
   for k in range(div):
    def pair(m):
     t=m/div;u=a+(b-a)*t
     return u,z+4-(.14+.88*(1-sin(pi*t)) if scallop else 0)
    u,r=pair(k);v,w=pair(k+1)
    cloth(col,skin(z,u),skin(r,u),skin(w,v),skin(z,v))
    if scallop:
     cloth(honey if (j+i)%3 else cream,skin(r,u),skin(r+.135,u),skin(w+.135,v),skin(w,v))
  if far and j%2:continue
  for i in range(16):
   a=i*tau/16;b=(i+1)*tau/16;m=(a+b)*.5
   if (cos(m)<-.63 and (z<=-44 or z>=40)) or (cos(m)>.63 and abs(z)<8):continue
   beam(skin(z,a,-.09),skin(z,b,-.09),.245,.24,brass if j%3==1 else oxide,Z)
   if not far and i in [1,6,9,14]:
    p=skin(z,a,-.19);frustum(p,p-.36*Y,.17,.115,brass,6)
    rod(p-.36*Y,p-.63*Y,.135,'ffdb8a05',6)
  if -44<=z<=44:
   for s in sides:
    foot=at(45+2.61*s,z)-Y*.79
    beam(foot,skin(z,pi*1.25 if s<0 else pi*1.75,-.05),.28,.23,pine)
    if abs(z)>=8 or s<0:
     beam(foot,skin(z,pi*1.125 if s<0 else pi*1.875,-.08),.13,.16,brass)
 # Along the two sills and spine each seam terminates against a spar.
 for i in [1,4,7,9,12,15]:
  a=i*tau/16
  for z in range(-56,52,4):
   if cos(a)<-.63 and (z<-44 or z>=40) or cos(a)>.63 and abs(z+2)<8:continue
   beam(skin(z,a),skin(z+4,a),.18,.16,brass if i!=12 else oxide,Y)
 batch('Scalloped sailcloth',V(45,0,0))
def features():
 # Circular mouth with a double rolled rim, and two long cheek cords.
 for z,r,col in [(-56,.34,persimmon),(-55.26,.23,honey),(52,.18,brass)]:
  cord([skin(z,a)for a in steps(16 if far else 32)],r,col,4 if far else 8)
 for side in sides:
  x=X*side
  eye=at(45+side*9.06,-39)+Y*3.16
  for off,r,c in [(-1.02,3.1,plum),(.035,2.79,honey),(.29,2.4,cream),(.55,1.91,ink),(.71,1.29,lagoon),(.84,1.04,ink)]:
   p=eye+x*off-Z*(off*.48)
   rod(p-x*(1.1 if off<0 else .64),p,r,c,12 if far else 36)
  rod(eye+x*.84+Y*.65-Z*.925,eye+x*.97+Y*.65-Z*.925,.406,cream,12)
  if not far:
   for j in range(9):
    a=(.05+j*.116)*pi
    p=eye+x*.117+Y*(3.17*sin(a))+Z*(3.17*cos(a))
    rod(p-x*1.6,p,.104,brass)
  lip=skin(-56,-.52 if side>0 else pi+.52)
  pts=[lip,lip-4*Z+x*1.35-Y*.42,lip-6*Z+x*4-Y*1.84,lip-5*Z+x*6.5-Y*3.76,lip-2*Z+x*8-Y*5.8,lip+6*Z+x*10-Y*6.13]
  cord(pts,.18,brass,8);frustum(pts[-1],pts[-1]+Z*4+Y,.24,.015,honey,8)
  # Two vanes sweep aft, inlaid with lines carried by real spars.
  for j in range(6):
   def fan(k):
    t=k/6
    base=skin(-31+13*t,-.38 if side>0 else pi+.38)
    tip=base+x*(13-8*t)+Z*(11+3*t)-Y*(4*sin(pi*t)+3)
    return [base,base*.66+tip*.34+1.4*Y,base*.31+tip*.69+Y*2,tip]
   a,b=fan(j),fan(j+1)
   for i in range(3):
    cloth([plum,signal,persimmon][i],a[i],b[i],b[i+1],a[i+1])
   cord(a,.126,honey,4 if far else 6)
   rod(a[-1],b[-1],.16,cream)
   if j==5:cord(b,.126,honey)
  # Forked caudal fin spanning the outlet.
  def fork(j):
   t=j/7
   stem=skin(52,side*(.147+1.28*t))
   end=V(45+(3-2*t)*cos(2*t),rise+1.49+side*(.33+11*t),58+9*t*t)
   return [stem,stem*.55+end*.45+X*(1.2*sin(pi*t)),stem*.15+end*.85,end]
  for j in range(7):
   a,b=fork(j),fork(j+1)
   for k in range(3):
    cloth([lagoon,persimmon,plum][k],a[k],b[k],b[k+1],a[k+1])
   cord(a,.154,honey,4 if far else 6);rod(a[-1],b[-1],.18,cream)
   if j==6:cord(b,.168,brass)
 # Dorsal comb
 def spine(j):
  p=skin(-32+j*4,pi/2)
  h=1.2+6.33*sin(j*pi/16)**.73
  return [p,p+Y*h*.77+Z*3.2,p+Y*h+Z*4.4]
 for j in range(16):
  a,b=spine(j),spine(j+1)
  for k in range(2):cloth([persimmon,honey][k],a[k],b[k],b[k+1],a[k+1])
  cord(a,.16,brass);rod(a[2],b[2],.13,cream)
 batch('The two eyes and fins',V(45,0,0))
def logbook():
 # Over the work surface the two end hoops carry a folded sunshade.
 for s in sides:
  post=V(52.298,0,s*2.22)
  a=post+Y*2.96
  rod(a,a+Y*1.13,.078,pine)
  beam(a+Y*.508,a+Y*1.096-X*1.69,.078,.085,brass,Y)
  beam(a+Y*.53,a+Y*1.07+X*1.38,.076,.083,brass,Y)
  beam(a+Y*1.1-X*2.69,a+Y*1.1+X*2.2,.105,.112,brass,Y)
  beam(a+Y*1.1-X*1.88,skin(s*8,.393),.104,.136,oxide,Y)
 beam(V(52.29,4.83,-3.56),V(52.29,4.83,3.56),.14,.13,brass,Y)
 for i in range(12):
  z=(i-6)*.568
  for s in sides:
   u=-2.61 if s<0 else 2.152
   a=V(52.29,4.94,z);b=V(52.29+u*.48,4.425,z);c=V(52.29+u,4.141,z)
   d=Z*.568
   col=[persimmon,oxide,'cd5426',cream][i%4]
   cloth(col,a,b,b+d,a+d);cloth(col,b,c,c+d,b+d)
   face(col,c,c+d,c+d-Y*.173,c+d*.5-Y*.304,c-Y*.173)
   rod(c-Y*.172,c+d*.5-Y*.293,.024,honey,5)
   rod(c+d*.5-Y*.293,c+d-Y*.172,.024,honey,5)
  if i in [0,11]:
   e=Z*(.568 if i==11 else 0)
   beam(a+e,c+e,.079,.082,brass,Y)
   beam(a+e,V(49.68,4.141,z)+e,.079,.082,brass,Y)
 if far:return
 for s in sides:
  # Back of each large pupil is a separate miniature made of painted veneer.
  n=-s*X;w=s*Z
  p=at(45+s*6.94,-39)+Y*3.16+Z*.4896+n*.048
  rod(p-n*.081,p,2.778,indigo,36)
  rim(p+n*.012,w,Y,2.74,.118,brass,36)
  rim(p+n*.026,w,Y,2.53,.021,honey,36)
  def pt(x,y,off=.09):return p+x*w+y*Y+n*off
  for j in range(15):
   t=j*.45
   a=pt(cos(t)*(2.04+.197*cos(t*7)),abs(sin(t))*(1.78+.33*sin(t*11))+.192,.048)
   rod(a,a+n*.025,.039 if j%3 else .073,'ffe6a705',6)
  rod(pt(1.08,1.06,.07),pt(1.08,1.06,.103),.514,'ffd69005',20)
  for j in range(6):
   y=-.54-j*.285
   l=sqrt(2.41**2-y*y)
   pts=[pt(l*(i/9-1),y+.05*sin(i*1.47+j*.77),.111)for i in range(19)]
   cord(pts,.058 if j%2 else .084,[lagoon,tide,pine][j%3],5)
  if s==1:
   # Steam tug, cabin, three portholes and a warm funnel.
   face(oxide,pt(-1.87,.074),pt(.09,.074),pt(-.28,-.483),pt(-1.585,-.483))
   face(cream,pt(-1.49,.071),pt(-1.46,.61),pt(-.56,.61),pt(-.418,.071))
   for i in range(3):
    rod(pt(-1.332+.313*i,.349,.105),pt(-1.332+.313*i,.349,.154),.101,ink,9)
   beam(pt(-1.638,.61),pt(-.37,.61),.133,.126,brass,Y)
   beam(pt(-1.23,.63),pt(-1.31,1.225),.245,.235,persimmon,X)
   for i in range(3):rod(pt(-1.39+i*.33,1.44+.109*i),pt(-1.39+i*.33,1.44+.109*i,.134),.127+.039*i,ceramic,10)
   cord([pt(.01,-.05),pt(.44,-.185),pt(.68,.02)],.041,brass)
  for j in range(1 if s==1 else 3):
   a=pt(1.265-j*1.258,-.35,.16)
   cord([a+(.625*cos(t))*w+(.869*sin(t))*Y for t in [k*pi/12 for k in range(13)]],.166,cream,6)
   if s<0:
    for h in (-.22,0,.22):
     rod(a+Y*.748,a+w*h+Y*(1.32-abs(h)),.053,tide,6)
def badge(p,w,u,r,k):
 # Three reports from the new reef. A kelp bed, a star and a pearl.
 n=w.cross(u)
 rod(p-.065*r*n,p,r,[pine,indigo,oxide][k],24)
 if far:return
 rim(p+n*.013*r,w,u,r*.953,r*.073,honey,24)
 def v(a,b):return p+r*(w*a+u*b+n*.049)
 if k==0:
  for s in sides:
   for j in range(3):
    a=v(0,-.42+j*.29)
    b=v(.37*s*(1-.19*j),-.19+j*.29)
    face(tide,a,v(.26*s,-.46+j*.29),b,v(.07*s,-.19+j*.29))
  rod(v(0,-.64),v(0,.64),r*.057,cream,6)
 elif k==1:
  for j in range(5):
   t=j*tau/5+.31
   face(persimmon,v(0,0),v(.32*cos(t-.63),.32*sin(t-.63)),v(.76*cos(t),.76*sin(t)),v(.32*cos(t+.63),.32*sin(t+.63)))
  rod(v(0,0),v(0,0)+n*.044*r,.154*r,cream,9)
 else:
  for i in range(7):
   a=i*.41+.34
   rod(v(0,-.56),v(.69*cos(a),-.56+.55*sin(a)),.041*r,honey,5)
  rod(v(0,.29),v(0,.29)+n*.071*r,.353*r,cream,16)
  rod(v(.12,.41)+n*.072*r,v(.12,.41)+n*.099*r,.104*r,'fffdee05',10)
def workshop():
 # Pierced enamel patterns are also kept as hand samples at the sewing table.
 p=V(51.75,0,0)
 for s in sides:
  for q in sides:
   a=p+Z*(s*2.03)+X*(q*.456)
   cube(a+Y*.463,.12,.924,.12,pine);cube(a+Y*.113,.164,.219,.17,brass)
  cube(p+Z*(2.03*s)+Y*.257,1.03,.142,.124,oxide)
 cube(p+Y*.268,.16,.124,4.09,teak)
 cube(p+Y*.882,1.35,.168,4.71,wood[0]);cube(p+Y*.967,1.39,.043,4.78,brass)
 cube(p+Y*.999,1.365,.033,4.742,wood[3])
 block('Pattern table',p+Y*.575,1.38,1.15,4.76)
 # A rack above the outboard edge and the matching pieces on the bench.
 for s in sides:
  a=p+Z*(2.22*s)+X*.548
  rod(a+Y,a+Y*2.99,.066,pine)
  rod(a+Y*2.94,a+Y*3.06,.102,brass)
  block('Rack',a+1.95*Y,.166,2.025,.166)
 beam(p+X*.548+2.89*Y-2.25*Z,p+X*.548+2.89*Y+2.25*Z,.12,.106,teak,Y)
 for k in range(3):
  a=p+Z*(1.396*(k-1))
  m=a+X*.53+Y*2.01
  badge(m,Z,Y,.599,k)
  for s in sides:
   rod(m+.491*Y+Z*s*.292,m+.88*Y+Z*s*.292,.028,brass,6)
  if not far:
   cube(a+1.028*Y-X*.16,.676,.022,1.105,ceramic)
   cube(a+1.046*Y-X*.16,.633,.015,1.064,indigo)
   badge(a+1.072*Y-X*.133,Z,X,.263,k)
   for s in sides:
    for j in range(9):
     n=a-X*.417+Y*1.057+Z*(s*.057*(j+.43))
     cube(n,.044 if j%4 else .096,.008,.015,cream)
   for j,c in enumerate([[pine,honey],[persimmon],[pine,honey,persimmon]][k]):
    b=a+X*.392+Z*(j-1)*.268+Y*1.011
    rod(b,b+Y*.221,.085,c,10)
    for h in [.02,.216]:rod(b+Y*h,b+Y*(h+.014),.104,brass,10)
   # Needle and the two little jaws on a pair of shears.
   m=a+Y*1.067+Z*.372-X*.22
   if k==0:
    for s in sides:
     rim(m+X*s*.053,X,Z,.05,.013,brass,9)
     beam(m+X*.045*s,m-X*.017*s+Z*.203,.015,.008,cream,Y)
    rod(m+Z*.139-Y*.005,m+Z*.139+Y*.009,.018,copper,7)
   if k==1:
    # One unfinished red knot with thread still on its spindle.
    pts=[a+X*.34+Y*1.19-Z*.218,a+X*.24+Y*1.073-Z*.266,a+X*.129+Y*1.067-Z*.224]
    for j in range(14):
     v=-1+j*.215
     pts.append(a-X*.133+Y*1.093+(X*cos(v)+Z*sin(v))*.257)
    cord(pts,.008,persimmon,5)
   if k==2:
    # Pearl buttons in a shallow dish.
    b=m+Z*.033
    rod(b-Y*.012,b+Y*.008,.126,oxide,13)
    for j in range(6):
     n=b+.078*V(sin(j*1.9),.1,cos(j*1.9))
     frustum(n,n+Y*.035,.027,.017,cream,7)
 block('Samples',p+.535*X+2.024*Y,.17,1.29,4.115)
 # Large examples hang between the ribs where the aisle changes slope.
 for k,z in enumerate((-32,-16,16)):
  for s in sides:
   b=at(45+s*3.65,z)+Y*2.038
   badge(b,Z*s,Y,1.18,k)
   if not far:badge(b+s*X*.149,Z*(-s),Y,1.18,k)
   for v in sides:
    a=b+Z*(v*.63)+Y*.92
    t=skin(z,pi*.688 if s<0 else pi*.312,-.11)
    rod(a,t,.04,brass,6)
   rod(b-Y*1.13,at(45+s*2.63,z)+Y*.569,.052,pine)
 # A single little fish stamped at each bridge, under the local names.
 for s in sides:
  base=V(17.82,s*rise,-1.8+s*36)
  cube(base+1.67*Y,.188,3.34,.195,pine)
  block('Road seal',base+Y*1.37,.27,2.74,.29)
  rod(base+Y*3.24-X*.132,base+Y*3.24+X*.132,.773,brass,20)
  for side in sides:
   normal=X*side
   a=base+Y*3.24+normal*.151
   rod(a-normal*.02,a,.698,indigo,20)
   if not far:
    a=a+normal*.021
    label(a+Y*.251,terms['return'],.189,normal)
    label(a-Y*.258,terms['fish'],.202,normal)
    for i in sides:
     rod(a+Z*i*.28-Y*.201,a+Z*i*.495-Y*.201,.019,honey,6)
 logbook()
 batch('Three letters from the sea',V(45,0,0))
def write():
 for name,rows in [('Specs',models),('Walk',walk),('Solids',solid)]:
  with (out/(name+'.tsv')).open('w',newline='')as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(rows)
 with (out/'Surface.bin').open('wb')as f:
  for tri in phys:
   for p in tri:f.write(struct.pack('<fff',*p))
 print(len(walk),'walk',len(phys),'surface',len(solid),'contacts')
if __name__=='__main__':
 for far in (False,True):
  begin();walkway();rig();body();features();workshop()
 write()
