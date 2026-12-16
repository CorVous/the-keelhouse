"""Quiet Market floor and instrument maker; separate from the six arcade bodies."""
from pathlib import Path
import sys,random
home=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(home.parent))
import market as mk
from market import *
home=Path(__file__).resolve().parent
mk.home=home
mk.datum=O
random.seed(5083)
decks=['North aisle','West passage','East quay','South stalls','Bridge between light and ramp']
groups={'Quiet Market - cloth hall':V(39,5,57),'Household instrument maker':V(59,5,56)}
rows.clear()
for line in (source/'original.tsv').read_text(encoding='utf8').splitlines():
 group,label,obj,rid,active,col,mesh,pos,scale,rot=line.split('\t')
 if group=='Nightjar - Lockwater' and label in groups:
  assert xyz(pos)==groups[label] and xyz(rot)==V(0,0,0,1) and xyz(scale)==V(1,1,1)
 if group in groups and (group=='Household instrument maker' or label in decks):
  assert active=='1' and xyz(rot)==V(0,0,0,1)
  rows.append((label,obj,rid,col,active,xyz(pos)+groups[group]))
dim='392a27'
oakboards=['815039','744536','81513a','965e3d','844833','885035','815039','8f5a42']
lightboards=['a96d49','986041','a36a42','9f684a','996246','af774d']
def tile(x,y,z,w,d,c):
 a=V(x-w/2,y,z-d/2)
 face(c,a,a+X*w,a+X*w+Z*d,a+Z*d)
def field(x0,x1,z0,z1,n,colors,along=True):
 # Joint lines sit 16mm below the floor. The top of each plank meets the collider.
 if not along:x0,x1,z0,z1=z0,z1,x0,x1
 dz=(z1-z0)/n
 for j in range(n):
  a=x0
  while a<x1:
   d=random.uniform(2.77,4.6)
   if a==x0:d-=1.12*(j%3)
   if a+d>=x1-.7:d=x1-a
   x=a+d/2;z=z0+(j+.5)*dz
   w=d-.013;h=dz-.012
   if along:tile(x,5,z,w,h,random.choice(colors))
   else:tile(z,5,x,h,w,random.choice(colors))
   a+=d
def inlay(x):
 # Square stone pocket filled by a brass compass and alternating rays.
 p=V(x,5,56)
 def point(i,r):
  a=i*pi/16
  return p+X*cos(a)*r+Z*sin(a)*r
 for j in range(32):
  u=point(j,1)-p;v=point(j+1,1)-p
  a=p+u*(1/max(map(abs,u)));b=p+v*(1/max(map(abs,v)))
  face('654333',a,b,point(j+1,.81),point(j,.81))
  for i,k,c in [(.81,.756,'bc8546'),(.756,.705,'413628'),(.705,.685,'cb9a57'),(.685,.612,'365454'),(.612,.579,'c08742')]:
   face(c,point(j,i),point(j+1,i),point(j+1,k),point(j,k))
  face('845431' if j%2 else 'b17c42',p,point(j,.123),point(j+1,.123))
  r=.56 if j%4==0 else .402 if j%2==0 else .195
  s=.56 if (j+1)%4==0 else .402 if (j+1)%2==0 else .195
  face('2e4744',point(j,r),point(j+1,s),point(j+1,.579),point(j,.579))
  face('cc9e60' if j%2 else '955c37',point(j,r),point(j+1,s),point(j+1,.123),point(j,.123))
def quay():
 begin()
 rects=[(24,62,48,64),(24,39,43,48),(62,68,38,64),(24,62,38,43),(43,45,43,48)]
 for a,b,c,d in rects:
  cube(V((a+b)/2,4.752,(c+d)/2),b-a,.464,d-c,dim)
  for s in sides:
   z=c+.026 if s==1 else d-.026
   cube(V((a+b)/2,4.865,z),b-a-.005,.173,.058,oak)
   cube(V((a+b)/2,4.581,z),b-a-.005,.077,.064,blue)
 field(24,39,43,48,18,oakboards)
 field(62,68,38,64,20,oakboards,False)
 field(24,62,38,43,17,oakboards)
 field(43,45,43,48,16,lightboards)
 field(54,62,48,64,25,oakboards,False)
 field(24,54,48,53.95,20,oakboards)
 field(24,54,58.05,64,20,oakboards)
 for s in sides:
  z=56+s*1.68
  for a,b,c in [(1.31,1.42,'583929'),(1.42,1.46,'ce9450'),(1.46,1.84,'2f5552'),(1.84,1.89,'ce9450'),(1.89,2.05,'614133')]:
   if a!=1.46:
    for j in range(20):tile(24.75+j*1.5,5,56+s*(a+b)/2,1.5,b-a,c)
   else:
    for j in range(50):
     x=24.3+.6*j
     # Four cut wood corners hold a brass or mother-of-pearl lozenge.
     p=V(x,5,56+s*1.65)
     for k in sides:
      for t in sides:
       a=p+X*.298*k;b=p+Z*.19*t
       face('305354' if j%2 else '284746',p+X*.124*k,a,a+b-p,b,p+Z*.095*t)
     face('d8a761' if j%5==0 else '9e8654',p-X*.124,p+Z*.095,p+X*.124,p-Z*.095)
  field(24,54,56+s*1.155-.155,56+s*1.155+.155,1,lightboards)
 a=24
 for i in range(5):
  x=27.85+5.7*i
  field(a,x-1,55,57,round((x-1-a)/.295),lightboards,False)
  inlay(x)
  a=x+1
 field(a,54,55,57,8,lightboards,False)
 finish('shell walk and quays',V(44,5,54),lambda l,p:l in decks,5)
def column(p):
 cube(p+Y*2.65,.348,5.3,.348,teak)
 for h,w,b,c in [(0,.432,.27,pitch),(.27,.448,.09,bronze),(.36,.398,.22,blue),(.58,.425,.09,brass),(3.303,.398,.117,brass),(3.42,.428,.43,blue),(3.85,.481,.126,jade),(3.976,.541,.154,brass)]:
  cube(p+Y*(h+.5*b),w,b,w,c)
 for s in sides:
  cube(p+X*.173*s+Y*1.97,.029,2.594,.163,burl)
  cube(p+X*.192*s+Y*1.97,.016,2.515,.036,bronze)
def portico():
 for z in [52,61]:column(V(54.1,5,z))
 # Front arch. Both corners spring from the existing posts.
 for s in sides:
  p=V(54.1,5,56.5+4.5*s)
  def arch(t,h):return p+Y*(3.42+h+1.56*sin(t))-Z*s*(2.464*(1-cos(t)))
  for i in range(10):
   a=i*pi/20;b=a+pi/20
   beam(arch(a,0),arch(b,0),.369,.213,blue)
   beam(arch(a,-.111)-X*.108,arch(b,-.111)-X*.108,.192,.078,brass)
   if i in [2,4,6,8]:
    q=arch(a,0)
    beam(q,V(q[0],10.14,q[2]),.134,.107,jade)
  beam(p+Y*3.53,p+X*1.45+Y*5.2,.186,.242,oak,Z)
  # Trumpet pendants at both jambs
  q=p-Z*s*.766+Y*3.136
  rod(q+Y*.19,q+Y*1.201,.031,bronze,7)
  lathe(q,[(-.252,.061,None),(-.137,.136,brass),(.179,.208,lit),(.203,.279,bronze),(.33,.114,blue),(.394,.062,brass)],10)
 cube(V(54.1,10.047,56.5),.459,.319,10.882,burl)
 cube(V(53.863,9.944,56.5),.04,.046,10.882,brass)
 # Round enamel shop plaque shaped around a tuning fork.
 p=V(53.245,10.266,56.5)
 for k in sides:
  cube(p+X*.365+Z*.661*k,.755,.296,.181,bronze)
 for d,r,c in [(0,1.291,pitch),(.058,1.218,bronze),(.109,1.163,brass),(.152,1.084,blue),(.205,.923,pitch)]:
  rod(p-X*d,p-X*(d+.062),r,c,32)
 for a in steps(24)[:-1]:
  o=p-X*.211+(cos(a)*Y+sin(a)*Z)
  rod(o,o-X*.03,.036,lit,6)
 q=p-X*.281-Y*.076
 for i in range(12):
  def bend(t):return q+Z*.381*cos(t)-Y*.381*sin(t)
  beam(bend(pi*i/12),bend(pi*(i+1)/12),.109,.112,gold)
 for s in sides:
  cube(q+Z*.381*s+Y*.36,.109,.72,.112,gold)
  cube(q+Z*.381*s+Y*.622,.138,.14,.147,brass)
 cube(q-Y*.521,.112,.387,.108,gold)
 rod(q-X*.079+Y*.145,q+Y*.145,.139,lit,14)
def house():
 begin()
 # Timber roof with shallow sawtooth monitors.
 cube(V(58.975,10.24,57.04),10.95,.32,12.88,blue)
 for x in [53.5,64.45]:
  cube(V(x,10.393,57.04),.182,.179,12.95,jade)
  cube(V(x,10.286,57.04),.193,.054,12.92,brass)
 for z in [50.6,63.48]:
  cube(V(58.975,10.266,z),10.936,.251,.188,teak)
  cube(V(58.975,10.396,z),10.987,.077,.212,brass)
 for i in range(4):
  x=53.7+i*2.647
  cube(V(x,10.752,57.04),.146,.704,12.164,'d38c42')
  for j in range(11):cube(V(x-.072,10.761,51.04+1.2*j),.108,.724,.082,blue)
  for s in sides:
   z=57.04+s*6.076
   face(jade if i%2 else blue,V(x,11.114,z),V(x+2.57,10.4,z),V(x,10.4,z))
  beam(V(x-.15,11.128,57.04),V(x+2.548,10.422,57.04),12.355,.131,jade,Z)
  for j in range(8):
   z=51.02+1.72*j
   beam(V(x-.15,11.201,z),V(x+2.548,10.495,z),.057,.069,bronze,Z)
 for i in range(11):cube(V(59,10.048,51.08+1.194*i),10.777,.117,.156,oak)
 cube(V(59,7.57,62.82),10,5.14,.4,blue)
 cube(V(63.8,7.57,57),.45,5.14,12,pitch)
 for i in range(21):
  cube(V(54.287+.469*i,7.52,62.612),.459,5.033,.044,random.choice(oakboards))
  cube(V(54.287+.469*i,7.52,63.028),.459,5.033,.044,random.choice(oakboards))
 for i in range(5):
  x=54.22+i*2.379
  cube(V(x,7.54,63.073),.169,5.08,.143,blue)
  cube(V(x,7.54,62.502),.157,5.08,.157,burl)
  if i!=4:
   for s in sides:
    cube(V(x+1.189,8.19,62.82+s*.274),2.081,2.537,.064,jade)
    cube(V(x+1.189,8.19,62.82+s*.316),1.964,2.407,.033,'e4a85e')
    for j in range(3):cube(V(x+.69+.49*j,8.19,62.82+s*.34),.052,2.41,.04,blue)
    for j in range(2):cube(V(x+1.189,7.776+.828*j,62.82+s*.34),1.988,.056,.042,blue)
 for i in range(24):
  z=51.25+i*.5
  cube(V(64.028,7.551,z),.049,5,.491,random.choice(oakboards))
  cube(V(63.55,7.54,z),.074,5.02,.486,'423432' if i%2 else '49312a')
 for i in range(6):
  cube(V(64.102,7.543,51.113+i*2.349),.19,5.095,.213,blue)
 for h in [.287,1.194,4.74]:
  cube(V(64.114,h+5,57),.16,.153,12.115,teak)
 portico()
 finish('chimehouse and shell lights',V(59,8,57),lambda l,p:l in ['Shop post','Sawtooth roof','Kiln wall','Parts wall'],5)
def parts():
 # Each pitch sits in an open backed rack, with the mouth cut into the flue.
 for j in range(4):
  h=5.72+j*.72
  cube(V(63.14,h,57.24),1,.11,10,oak)
  cube(V(62.637,h,57.24),.04,.086,10,brass)
  for k in range(5):
   z=53.278+1.975*k
   if j==3:
    for m in range(7):
     o=V(63.119,h+.055,z+(m-3)*.251)
     length=1.036+.133*(3-abs(m-3))+.476*(2-abs(k-2))
     lathe(o,[(0,.044,None),(.298,.095,bronze),(.324,.11,brass),(.412,.114,'ca8d49'),(.45,.11,bronze),(length-.076,.11,'dcab69' if m%2 else 'bf7942'),(length,.123,brass)],10)
     cube(o+V(-.108,.491,0),.016,.113,.117,pitch)
     cube(o+V(-.121,.427,0),.023,.028,.144,brass)
     rod(o+Y*(length-.009),o+Y*length,.098,pitch,10)
   elif (k+j)%3==0:
    for m in range(4):
     o=V(62.933,h+.055,z+(m-1.5)*.396)
     lathe(o,[(0,.136,None),(.033,.174,brass),(.086,.128,bronze),(.277,.086,brass),(.301,.056,teak)],8)
     rod(o+Y*.27,o+Y*.369,.048,burl)
   else:
    for m in sides:
     p=V(63.032,h+.315,z+.474*m)
     cube(p,.706,.503,.916,teak)
     cube(p-X*.359,.025,.397,.82,blue if (k+j)%2 else wine)
     cube(p-X*.384,.038,.121,.327,bronze)
     cube(p-X*.414,.032,.054,.211,brass)
 for i in range(6):
  p=V(62.755,5,52.316+1.969*i)
  cube(p+Y*1.478,.131,2.956,.147,burl)
  cube(p+Y*.097,.175,.194,.182,blue)
def goods():
 begin()
 parts()
 # Open display counter on the south side.
 cube(V(58.9,5.568,51.25),9.638,1.137,.589,burl)
 cube(V(58.9,6.172,51.25),9.73,.136,.679,teak)
 for s in sides:
  for j in range(8):
   p=V(54.694+j*1.2,5.626,51.25+s*.307)
   cube(p,1.092,.844,.064,blue)
   cube(p+Z*s*.039,.865,.604,.029,jade)
   cube(p+Z*s*.064+Y*.227,.843,.039,.031,brass)
 for i in range(4):
  fork(V(55.1+2.1*i,6.24,51.25),1+.333*i)
 # Polished resonator chimes on felt with turned strikers.
 o=V(59,5,56.9)
 for s in sides:
  for t in sides:
   p=o+X*.874*s+Z*1.834*t
   cube(p+Y*.457,.192,.914,.192,oak)
   cube(p+Y*.069,.227,.138,.227,blue)
   cube(p+Y*.774,.213,.089,.213,brass)
  cube(o+Z*s*1.834+Y*.287,1.792,.128,.119,teak)
  cube(o+X*s*.872+Y*.754,.136,.168,3.766,oak)
  cube(o+X*s*.872+Y*.757,.152,.042,3.776,brass)
 cube(o+Y*.284,.124,.131,3.67,oak)
 cube(o+Y*.907,2.1,.146,4.1,teak)
 cube(o+Y*1.005,1.85,.05,3.94,'9e3927')
 for j in range(5):
  p=o+Z*(j-2)*.67+Y*1.03
  h=.265+j*.094
  lathe(p,[(0,.174,None),(.057,.22,blue),(.092,.208,brass),(.118,.25,bronze),(h-.063,.209,'d39447'),(h,.257,brass),(h+.013,.229,ceramic),(h-.052,.182,bronze),(.12,.213,'804228')],14)
  rod(p+Y*.076,p+Y*.127,.218,oak,12)
  a=p-X*.467+Y*.047+Z*.172
  rod(a,a-X*.34-Z*.354,.034,teak)
  rod(a-X*.056-Z*.034,a+X*.043+Z*.065,.057,ceramic)
 for s in sides:
  p=o+Z*s*1.62
  rod(p+Y*3.303,p+Y*5.147,.033,bronze)
  rod(p+Y*3.364,p+Y*3.478,.094,brass)
 cube(o+Y*3.326,.398,.152,4,blue)
 cube(o+Y*3.298,.43,.052,4.028,brass)
 for j in range(5):
  p=o+Z*.77*(j-2)
  cube(p+Y*3.197,.302,.123,.717,lit)
 finish('organ rack and chime testing',V(59,6,56),lambda l,p:l in ['Parts shelf','Tine','Tuning stem','Tuning yoke','Testing bench','Felt','Lamp bar','Chime','Display window','Pendant'],31)
if __name__=='__main__':
 quay();house();goods()
 oldids={r.split('\t')[2] for r in (home.parent/'Hide.tsv').read_text().splitlines()}
 assert not oldids.intersection(r[2] for r in hidden)
 export()

