"""Lockwater, traction hall. Offline renderer replacements only, no Unity APIs."""
from pathlib import Path
import sys,random
sys.dont_write_bytecode=True
sys.path.insert(0,str(Path(__file__).resolve().parent.parent))
import market as mk
from market import *
home=mk.home=Path(__file__).resolve().parent
mk.datum=V(34,0,74)
rows.clear()
scene=[]
random.seed(170)
for line in (source/'original.tsv').read_text(encoding='utf8').splitlines():
 group,label,obj,rid,state,col,mesh,pos,size,q=line.split('\t')
 if group=='Nightjar - Lockwater' and label.startswith('Counterweight -'):
  assert obj=='1211562717' and xyz(pos)==mk.datum and xyz(size)==V(1,1,1) and xyz(q)==V(0,0,0,1)
 if group.startswith('Counterweight -') and state=='1':
  p=xyz(pos);sz=xyz(size)
  if label in ('Seat','Backrest','Leg') and p[0]<0:p-=X*.93
  x,y,z,w=(float(v) for v in re.findall(r': ([-+\d.eE]+)',q))
  def rotate(v):
   a=V(x,y,z)
   return v+2*a.cross(a.cross(v)+w*v)
  scene.append((label,p,sz,rotate(X),rotate(Y),rotate(Z)))
  rows.append((label,obj,rid,col,state,p))
def done(name,origin,labels):
 finish(name,origin,lambda l,p:l in labels,sum(1 for r in rows if r[0] in labels))
def each(labels):
 for name,p,sz,u,v,w in scene:
  if name in labels:yield name,p,sz,u,v,w
wood=['81472c','995c34','8a5136','945833','885239']
iron='253940'; inky='18272c'; coal='233033'; dark='393334';steel='5a7475';fog='9ba995';rust='943d27';red='b84427';ochre='d8792c';cream='ffdda1';cable='78624b';spruce='17454b';lit='ffc66905';steel2='426366';verm='cd4b26'
def along(p,u,v,w,x,y,z,c):
 box(p,u*x*.5,v*y*.5,w*z*.5,c)
def ring(o,r,k,h,c,n=24):
 a=circle(o-Z*h/2,X,Y,r,n);b=circle(o+Z*h/2,X,Y,r,n)
 d=circle(o-Z*h/2,X,Y,k,n);e=circle(o+Z*h/2,X,Y,k,n)
 for f,g in [(b,a),(e,b),(d,e),(a,d)]:strip(f,g,c)
def bearing(p,r):
 rod(p-Z*r*.73,p+Z*r*.73,r,blue,12)
 for s in sides:
  a=p+Z*s*r*.721
  rod(a,a+Z*s*r*.221,r*.825,bronze,12)
  rod(a+Z*s*r*.193,a+Z*s*r*.336,r*.577,brass,8)
def pall():
 begin()
 labels=['Ballast plate','Suspension','Guide','Brass guide strip']
 o=V(.5,0,1.5)
 for l,p,sz,u,v,w in each(['Ballast plate']):
  i=round((p[1]-1.3)/.79)
  # Cast segmental disks, slight shrink at guides. Peripheral wear bands catch the light.
  c=[steel2,iron,'355258'][i%3]
  lathe(p,[(-.376,2.797,None),(-.314,3.043,inky),(-.24,3.112,bronze),(-.142,3.112,c),(.124,3.064,c),(.197,3.121,steel2),(.296,3.121,bronze if i%3==1 else steel),(.372,2.94,c)],24)
  if i==0:rod(p-Y*.376,p-Y*.354,2.808,coal,24)
  if i==10:rod(p+Y*.353,p+Y*.372,2.956,steel,24)
  rod(p-Y*.402,p+Y*.402,2.819,inky,18,False)
  for j in range(12):
   a=pi/12+j*pi/6
   d=cos(a)*X+sin(a)*Z
   b=p+d*3.087
   box(b,Y.cross(d)*.143,Y*.164,d*.07,bronze if j%3 else rust)
   rod(b+d*.061,b+d*.114,.073,brass if i%3==1 else steel,6)
  # Graduated cast number bars, readable without lettering.
  for j in range(i+1):
   t=(j-i*.5)*.051;d=sin(t)*X-cos(t)*Z
   box(p+d*3.094,Y.cross(d)*.046,Y*.104,d*.027,cream)
 # Four threaded clamps and the cross head.
 for s in sides:
  x=.5+s*3.4
  cube(V(x,11,1.5),.261,28,.625,steel2)
  for k in sides:
   cube(V(x,11,1.5+k*.301),.479,28,.11,iron)
   cube(V(x,11,1.5+k*.36),.144,28,.037,brass)
   b=V(.5+2.081*s,0,1.5+2.464*k)
   rod(b+Y*.623,b+Y*9.956,.108,bronze)
   for h in [.557,9.737]:
    rod(b+Y*h,b+Y*(h+.202),.19,brass,6)
  for i in range(35):
   a=V(x,22.8-i*.65,1.109)
   cube(a,.371 if i%5==0 else .176,.053,.029,cream if i%5==0 else bronze)
  for h in [1.102,9.394]:
   cube(V(x-s*.33,h,1.5),.322,.666,.603,red)
   for k in sides:
    cube(V(x-s*.127,h,1.5+k*.441),.643,.679,.166,rust)
    rod(V(x,h,1.5+k*.519),V(x,h,1.5+k*.592),.177,brass,8)
 for y in [.716,9.764]:
  for s in sides:
   p=o+Y*y+Z*s*.824
   cube(p,5.65,.366,.352,rust)
   for k in sides:cube(p+Y*k*.174,5.68,.079,.511,red)
   for k in sides:
    a=p+X*k*2.066
    beam(a,a+Z*s*1.684,.397,.237,bronze)
  for s in sides:cube(o+Y*y+X*1.92*s,.423,.385,2.135,red)
 for i,(x,z) in enumerate([(-1.42,.952),(2.42,2.048)]):
  a=V(x,9.897,z)
  bearing(a+Y*.297,.279)
  for s in sides:cube(a+Z*s*.27+Y*.086,.336,.479,.126,iron)
  lathe(a,[(.253,.199,None),(.477,.118,bronze),(.651,.13,brass),(.999,.085,bronze),(1.07,.061,steel)],10)
  rod(a+Y*.803,V(x,22.694,z),.083,steel,10,False)
  for h in [1.38,1.53,1.68,8.61,8.73]:rod(a+Y*h,a+Y*(h+.061),.103,brass,8,False)
 done('eleven cast weights and slides',V(.5,9,1.5),labels)
def head():
 begin()
 labels=['Hanger','Overhead brake beam','Brake truss','Headlight']
 for l,p,(x,y,z),u,v,w in each(['Overhead brake beam','Brake truss']):
  cube(p,x,y,z*.318,blue if y<1 else rust)
  for s in sides:cube(p+Y*s*(y*.429),x,y*.146,z,steel2 if y<1 else red)
  for j in range(13):
   a=p+X*(j-6)*(x-.243)/12
   cube(a,.142,y*.871,z*.887,iron)
   for s in sides:rod(a+Z*s*z*.434,a+Z*s*z*.496,y*.109,brass,6)
  if y<1:
   for j in range(10):
    a=p-Y*.521+X*(j-4.5)*.803
    cube(a,.703,.354,.417,bronze)
    cube(a-Y*.147,.557,.184,.447,lit)
 cube(V(.5,24.78,1.5),6.3,.64,5.6,iron)
 for x,z in [(-1.42,.952),(2.42,2.048)]:
  p=V(x+1.252,22.694,z)
  for s in sides:
   a=p+Z*s*.307
   for k in sides:
    b=a+X*k*.776+Y*1.929
    beam(a,b,.179,.232,red,Z)
   ring(p+Z*s*.112,1.317,1.059,.104,bronze)
   ring(p+Z*s*.172,1.215,1.154,.041,brass)
  for t in steps(8)[:-1]:
   d=cos(t)*X+sin(t)*Y
   beam(p+d*.111,p+d*1.119,.147,.147,steel2,Z)
  rod(p-Z*.549,p+Z*.549,.181,brass,10)
  bearing(p,.381)
  for i in range(12):
   def pt(j):return p+1.252*(-X*cos(j*pi/24)+Y*sin(j*pi/24))
   rod(pt(i),pt(i+1),.083,steel,7,False)
  rod(pt(12),V(7.9,23.946,z),.083,steel,8,False)
 # Twin helical winding drums, motor casing, bearing blocks and brake bands.
 o=V(7.9,22.694,1.5)
 rod(o-Z*2.28,o+Z*2.28,.253,brass,12)
 rod(o-Z*1.064,o+Z*1.064,1.168,ink,20)
 for i in range(-6,7):
  a=o+Z*i*.156
  rod(a-Z*.066,a+Z*.066,1.242,bronze if i%2 else steel,20,False)
 for s in sides:
  a=o+Z*1.067*s
  rod(a,a+Z*s*.134,1.423,red,24)
  ring(a+Z*s*.137,1.338,1.099,.074,brass)
  for k in sides:
   b=o+Z*s*1.974
   beam(b,b+Y*1.946+X*k*1.065,.271,.245,blue,Z)
  bearing(o+Z*s*1.978,.432)
 for j in range(2):
  z=1.5+(1 if j else -1)*1.479
  ring(V(7.9,22.694,z),.889,.659,.227,blue)
  for a in steps(8)[:-1]:
   d=cos(a)*X+sin(a)*Y
   beam(V(7.9,22.694,z),V(7.9,22.694,z)+d*.777,.125,.103,steel,Z)
 done('traction sheaves and winding drums',V(1,24,1),labels)
def walls():
 begin()
 labels=['Back wall','West return','Shaft wall','Southern return']
 for l,p,(x,y,z),u,v,w in each(labels):
  cube(p,x,y,z,'293f43')
  u=X if x>z else Z
  v=u.cross(Y)
  size=max(x,z)
  thick=min(x,z)
  n=round(size/4.77)
  for s in sides:
   o=p+v*s*thick*.5
   def plate(q,a,b,d,c):
    if d<=.052:
     r=q+v*s*d*.5;m=u*a*.5;k=Y*b*.5
     face(c,r-m-k,r+m-k,r+m+k,r-m+k)
    else:along(q,u,Y,v,a,b,d,c)
   plate(o+Y*(.5*y-.203),size,.458,.32,blue)
   plate(o+Y*(.5*y-.017),size,.109,.361,brass)
   plate(o-Y*(.5*y-.241),size,.487,.26,iron)
   d=(size-.336)/n
   for j in range(n+1):
    q=o+u*d*(j-n/2)
    plate(q,.332,y,.298,blue)
    plate(q+v*s*.164,.171,y,.067,steel2)
    plate(q+v*s*.207,.047,y,.024,bronze)
    for k in range(4):
     h=5.5+k*5.37
     a=V(q[0],h,q[2])
     plate(a,.53,.652,.498,ink)
     plate(a+v*s*.251,.423,.336,.067,bronze)
    if j==n:continue
    for k in range(5):
     if l=='Southern return' and not k:continue
     h=2.827+k*5.37
     if k==4:h=23.44
     b=V(q[0],h,q[2])+u*d*.5
     r=1.283 if k==4 else 1.854
     plate(b,d-.422,r*2+.303,.097,spruce)
     plate(b+v*s*.066,d-.706,r*2-.019,.047,ink)
     # Tall mullioned cast-glass lights. Braces tie the closed bays.
     if (k+j)%3 or k==4:
      for m in [-1,0,1]:
       c=b+u*m*(d-.825)/3+v*s*.097
       a=r-.289-.238*abs(m)
       plate(c,(d-1.188)/3,a*2,.029,['46726c','bd8247','598582','82a18d','ffb9630a'][(j+2*k)%5] if k!=4 else 'ffbc680a')
       plate(c+v*s*.029,.042,a*2,.041,steel2)
       for t in sides:plate(c+Y*t*a*.439+v*s*.027,(d-1.09)/3,.056,.047,burl)
     else:
      for t in sides:beam(b-u*(d*.5-.183)-Y*t*r+v*s*.113,b+u*(d*.5-.183)+Y*t*r+v*s*.113,.104,.199,steel2,v)
     plate(b-Y*(r+.108)+v*s*.048,d-.176,.166,.227,bronze)
   for k in range(4):
    q=V(o[0],5.5+k*5.37,o[2])
    plate(q,size,.383,.247,inky)
    plate(q+v*s*.14,size,.078,.046,teak)
  # The southern curtain wall hangs from the upper trusses.
  if l=='Southern return':
   for j in range(n+1):
    a=p+u*d*(j-n/2)+Y*y/2
    cube(a,.423,.9,.654,blue)
    beam(a,a+V(0,.763,1.558),.278,.23,bronze)
    beam(a+V(0,.763,1.558),a+V(0,.689,6.84),.259,.271,steel2)
    cube(a+Z*1.55+Y*.767,.368,.477,.612,red)
   # Raised iron crown, fluted like a winding drum
   for i in range(11):
    a=p+X*(i-5)*1.166+Y*(y*.5-.119)
    h=2.73-.383*abs(i-5)
    cube(a+Y*h*.5,.986,h,.583,blue)
    cube(a+Y*(h*.5+.12)-Z*.323,.32,h-.252,.091,brass)
    cube(a+Y*h,1.07,.117,.658,bronze)
   # Winding wheel crest
   a=p+Y*8.681-Z*.837
   rod(a+Z*.16,a+Z*.71,2.431,blue,32)
   ring(a+Z*.17,2.466,2.156,.26,bronze,32)
   ring(a+Z*.037,2.253,2.132,.081,brass,32)
   for j in steps(10)[:-1]:
    d0=X*cos(j)+Y*sin(j)
    beam(a+d0*.36,a+d0*2.211,.157,.18,brass,Z)
    rod(a+d0*1.732,a+d0*1.732-Z*.107,.126,lit,8)
   bearing(a,.699)
 done('chain house and hanging facade',V(1,14,0),labels)
def balconies():
 begin()
 labels=['Ladder stile','Rung','Baluster','Service balcony','Rim','Gauge','Light chain','Lift light','Reflector']
 for l,p,(x,y,z),u,v,w in each(labels):
  if l=='Rung':
   cube(p,x,.058,z,bronze)
   cube(p-Z*.035,.517,.061,.026,brass)
  elif l=='Ladder stile':
   cube(p,x,y,z,blue)
   for i in range(5):
    a=V(p[0],.278+i*5.37,p[2])
    cube(a,.125,.277,.157,brass)
    if i:cube(a+Z*.165,.09,.11,.307,blue)
  elif l=='Service balcony':
   cube(p,x,y,z,steel2)
   for j in range(9):cube(p+V(0,.209,(j-4)*.273),x-.09,.027,.262,wood[(j+1)%5])
   cube(p-Z*1.25,x,.281,.162,blue)
   cube(p-Z*1.342,x,.056,.027,brass)
   for j in range(6):
    b=p+X*(j-2.5)*3.914
    beam(b+Z*1.182-Y*1.527,b-Z*1.094,.224,.214,blue)
    cube(b-Z*1.296,.237,.51,.178,bronze)
  elif l=='Baluster':
   if p[0]<-4.5:continue
   cube(p,.082,y,.091,blue)
   cube(p-Y*.251,.118,.14,.137,brass)
  elif l=='Rim':
   p+=X*.84;x-=1.68
   cube(p,x,.102,.11,teak)
   cube(p-Y*.33,x,.041,.066,bronze)
  elif l=='Gauge':
   cube(p,x,y,z,blue)
   for j in range(26):
    cube(p+V(-.116,0,(j-12.5)*.418),.045,.247 if j%5==0 else .13,.072,brass)
  elif l=='Light chain':
   rod(p-w*z*.5,p+w*z*.5,.041,cable,6)
  elif l=='Lift light':
   lathe(p,[(-.414,.029,None),(-.32,.172,brass),(-.255,.299,lit),(.119,.36,lit),(.171,.459,bronze),(.236,.601,blue),(.309,.618,brass),(.417,.248,blue),(.513,.119,bronze)],12)
   for t in steps(6)[:-1]:
    d=X*cos(t)+Z*sin(t)
    rod(p+d*.25-Y*.297,p+d*.464+Y*.175,.023,iron,5,False)
 done('fly galleries and work lights',V(0,12,6),labels)
def floor():
 begin()
 labels=['East gallery','Back gallery','West gallery','Crossing','Handrail','Stanchion','Rail infill','Lamp standard','Porcelain shade','Rain cap']
 for l,p,(x,y,z),u,v,w in each(labels):
  if 'gallery' in l or l=='Crossing':
   cube(p-Y*.01,x,y-.02,z,inky)
   n=round(z/.279)
   for i in range(n):
    a=0
    while a<x:
     b=min(x,a+random.uniform(2.418,4.31))
     if x-b<.53:b=x
     q=p+Y*.16+X*(.5*(a+b-x))+Z*((i+.5)*z/n-z*.5)
     m=X*((b-a-.016)*.5);k=Z*((z/n-.013)*.5)
     face(random.choice(wood),q-m-k,q+m-k,q+m+k,q-m+k)
     a=b
   for s in sides:
    cube(p+Z*s*(z*.5-.087),x,y,.173,blue)
    cube(p+X*s*(x*.5-.077),.156,y-.004,z-.27,iron)
  if l=='Stanchion':
   cube(p,.121,1.04,.118,blue)
   cube(p-Y*.391,.169,.249,.164,iron)
   cube(p+Y*.41,.152,.153,.154,bronze)
  if l=='Rail infill':along(p,u,v,w,.065,.074,z,bronze)
  if l=='Handrail':
   along(p,u,v,w,.125,.123,z,teak)
   along(p-Y*.048,u,v,w,.137,.019,z,brass)
   # Inlaid edge by the shaft.
   q=p-Y*1.035
   along(q,u,v,w,.224,.017,z,iron)
   for i in range(int(z/.468)):
    a=q+w*((i+.5)*.468-z/2)+Y*.011
    face(ochre,a-u*.106-w*.143,a-u*.106+w*.018,a+u*.106+w*.135,a+u*.106-w*.026)
  if l=='Lamp standard':
   a=p-Y*y*.5
   lathe(a,[(0,.155,None),(.127,.153,iron),(.181,.111,bronze),(.296,.087,blue),(1.92,.069,blue),(2.02,.122,brass),(2.09,.208,bronze),(2.52,.198,lit),(2.66,.128,lit),(2.72,.262,brass),(2.837,.06,blue)],8)
 done('landing and pit rails',V(1,0,0),labels)
def booth():
 begin()
 labels=['Watch roof','Hatch','Shift wall','Sill','Lintel','Post','Task lamp','Drop wire','Seat','Leg','Backrest']
 for l,p,(x,y,z),u,v,w in each(labels):
  if l=='Watch roof':
   cube(p,x,y,z,blue)
   for j in range(14):cube(p+V(0,.161,(j-6.5)*.492),x-.067,.034,.474,jade if j%3 else sea)
   for s in sides:
    cube(p+X*s*x*.5,.114,.363,z+.064,teak)
    cube(p+X*s*(x*.5+.04),.047,.103,z+.099,brass)
    cube(p+Z*s*z*.5,x+.12,.338,.117,bronze)
   for j in range(7):cube(p+Z*(j-3)*.998-Y*.21,x-.117,.142,.112,oak)
  if l in ['Hatch','Shift wall','Sill','Lintel']:
   cube(p,x,y,z,burl)
   n=round(y/.17)
   for i in range(n):
    a=p+Y*((i+.5)*y/n-y/2)
    if x>z:cube(a,x-.033,y/n-.008,z+.021,wood[i%5])
    else:cube(a,x+.021,y/n-.008,z-.033,wood[i%5])
   for s in sides:
    a=p+Y*s*(y/2-.044)
    if x>z:cube(a,x,.106,z+.061,blue)
    else:cube(a,x+.066,.106,z,blue)
  if l=='Post':
   cube(p,x,y,z,blue)
   for h in [.14,1.065,2.516,3.36]:
    cube(V(p[0],h,p[2]),.303,.116,.287,brass)
   for s in sides:
    if -.2<p[2]+s<5.39:
     a=V(p[0],2.124,p[2])
     beam(a,a+Y*.453+Z*s*.511,.081,.094,teak)
  if l=='Drop wire':rod(p-Y*y*.5,p+Y*y*.5,.028,bronze,7)
  if l=='Task lamp':
   cube(p,x,y,z,blue)
   cube(p-Y*.046,x+.066,.051,z+.05,brass)
   for j in range(5):cube(p+Z*(j-2)*.773-Y*.113,.29,.123,.735,lit)
  if l=='Seat':
   for k in range(4):along(p+w*(k-1.5)*.18,u,v,w,x,.18,.175,wood[k])
   for k in range(3):along(p-w*.32+Y*(.181+k*.185),u,v,w,x,.18,.122,teak)
   for s in sides:
    a=p+u*s*1.23
    along(a-Y*.237,u,v,w,.174,.326,.613,burl)
    along(a+Y*.304-w*.326,u,v,w,.084,.417,.176,blue)
    along(a-Y*.32,u,v,w,.2,.117,.658,bronze)
 # Two adjustable brass reading lights by the front posts.
 # External oil ports with a chart of the stack and service labels in enamel.
 for j in range(2):
  z=1.262+2.797*j
  cube(V(8.398,.523,z),.082,.736,2.307,blue)
  cube(V(8.339,.523,z),.048,.582,2.116,spruce)
  for s in sides:
   cube(V(8.308,.523,z+s*.972),.046,.639,.049,brass)
   cube(V(8.317,.523+s*.263,z),.041,.036,1.976,bronze)
  for k in range(11):
   u=V(8.304,.523,z+(k-5)*.159)
   h=.101+.026*(k if j else 10-k)
   cube(u,.05,h,.079,brass if k%3 else red)
  for k in range(5):
   q=V(8.394,3.043,z+(k-2)*.408)
   cube(q,.084,.542,.319,iron)
   for i in range(4):
    cube(q-X*.069+Y*(i-1.5)*.124,.085,.05,.269,teak)
  for s in sides:
   cube(V(8.351,3.05+s*.351,z),.078,.042,2.404,brass)
 cube(V(8.343,1.084,2.7),.329,.091,6.115,teak)
 cube(V(8.199,1.061,2.7),.051,.027,6.129,brass)
 for z in [1.258,4.064]:
  a=V(8.373,1.407,z)
  cube(a+Y*.166,.163,.901,.104,blue)
  for i in range(4):
   rod(a+Y*i*.131,a+Y*i*.131+Z*.137,.027,bronze,6)
   rod(a+Y*i*.131+Z*.137,a+Y*i*.131+Z*.204,.047,[red,ochre,brass,jade][i],7)
  rod(a+Y*.572,a+Y*.622,.087,brass,8)
  rod(a+Y*.622,V(8.373,2.517,z),.028,bronze,6)
 for z in [.127,5.096]:
  o=V(8.162,2.237,z)
  rod(o,o+X*.416,.043,bronze)
  lathe(o,[(-.283,.023,None),(-.207,.141,bronze),(.049,.172,lit),(.123,.238,brass),(.272,.071,blue)],8)
  rod(o+Y*.132,o+Y*.423,.043,blue)
  rod(o+Y*.37,o+Y*.37+X*.436,.045,brass)
 # Enamel route disk on the hatch, and a stripe repeated on the balcony rim.
 a=V(10.551,3.144,-.314)
 rod(a,a-Z*.051,.454,bronze,20)
 rod(a-Z*.051,a-Z*.119,.388,blue,20)
 for t in steps(6)[:-1]:
  d=X*cos(t)+Y*sin(t)
  beam(a-Z*.13,a-Z*.13+d*.279,.025,.044,brass,Z)
 ring(a-Z*.138,.329,.279,.025,brass,16)
 rod(a-Z*.127,a-Z*.177,.114,cream)
 # Coat hooks and a hanging canvas apron on the back of the booth.
 cube(V(10.62,1.949,5.411),2.947,.206,.103,blue)
 for j in range(5):
  a=V(9.5+j*.552,1.958,5.399)
  rod(a,a-Z*.167,.029,brass)
  rod(a-Z*.167,a-Z*.187+Y*.086,.031,bronze)
 def pleat(t,h):return V(10.34+t*(.286+.11*h),1.711-h*1.155,5.255+.055*cos(t*8+h))
 for i in range(10):
  u=i*.2-1
  for a,b,c in [(0,.4,teak),(.4,.827,'a96736'),(.827,.874,brass),(.874,1,teak)]:face(c,pleat(u,a),pleat(u+.2,a),pleat(u+.2,b),pleat(u,b))
 for s in sides:beam(pleat(s,0),V(10.33+s*.276,2.02,5.256),.019,.053,burl,Z)
 done('shift cabin and gallery seats',V(8,2,2),labels)
def gauge(p,r,t):
 # Enamelled dial, dial marks and pointer are all fixed parts of the casting.
 for a,b,f,c in [(-.119,.012,1,blue),(.012,.043,.947,brass),(.043,.056,.853,cream)]:
  rod(p+X*a,p+X*b,r*f,c,20)
 q=p+X*.064
 for j in range(17):
  h=(j-8)*pi*.043
  d=Z*sin(h*1.78)+Y*cos(h*1.78)
  beam(q+d*r*.76,q+d*r*(.49 if j%4==0 else .612),.008,r*.047,wine if j>13 else ink)
 beam(q+X*.012,q+X*.012+r*.706*(Y*cos(t)+Z*sin(t)),.012,r*.061,red)
 rod(q,q+X*.03,r*.132,ink,8)
def instruments():
 begin()
 p=V(9.16,0,2.95)
 cube(p+Y*.504,1.125,1.008,3.28,burl)
 for k in sides:
  cube(p+Z*1.661*k+Y*.521,1.169,1.041,.082,blue)
  cube(p+Z*1.66*k+Y*.213,1.176,.074,.088,bronze)
 for i in range(5):cube(p+Y*1.023+X*(i-2)*.233,.23,.114,3.44,wood[i])
 for j in range(4):
  a=p+X*.58+Z*(j-1.5)*.793
  for i in range(3):
   b=a+Y*(.208+i*.292)
   cube(b,.041,.253,.751,blue if j%2 else spruce)
   cube(b+X*.029,.027,.201,.67,steel2)
   cube(b+X*.051,.031,.072,.24,bronze)
   cube(b+X*.082,.044,.033,.141,brass)
 # Compact three-dial recorder facing the operator.
 a=p+V(-.244,1.4,.417)
 cube(a-X*.171,.327,.639,1.454,blue)
 cube(a-X*.155+Y*.32,.353,.038,1.491,teak)
 gauge(a,.246,-.74)
 for s in sides:gauge(a+Z*.491*s,.181,s*1.21)
 # Up-and-down indicator from the shaft enters an enclosed recorder.
 for s in sides:
  a=p+V(-.414,1.714,.417+.57*s)
  rod(a,a+Y*.826,.027,bronze)
  for j in [0,.766]:rod(a+Y*j,a+Y*(j+.048),.052,brass)
 # Clockwork paper strip with a stair trace of the eleven suspended plates.
 a=p+V(.134,1.095,.418)
 cube(a,.47,.024,1.021,cream)
 for j in range(12):
  cube(a+Z*(j-5.5)*.086+Y*.013,.436,.003,.005,teak)
 for j in range(11):
  o=a+Z*(j-5)*.086+Y*.017
  cube(o+X*.161,.021,.003,.034,ink)
  cube(o-X*.161,.021,.003,.034,ink)
  b=o+X*(.073*sin(j*.75))
  cube(b,.017,.009,.084,wine)
  if j<10:
   d=o+Z*.043+X*(.073*sin((j+1)*.75))
   beam(b+Z*.043,d,.011,.008,wine,Y)
 # Ledger and a pen.
 a=V(9.36,1.08,2.05)
 for h,x,z,c in [(.013,.504,.715,wine),(.053,.482,.687,ceramic),(.089,.51,.716,wine)]:
  cube(a+Y*h,x,.032 if c!=ceramic else .057,z,c)
 cube(a+Y*.111+Z*.246,.523,.029,.032,brass)
 cube(a+Y*.107,.29,.017,.309,blue)
 for j in range(5):cube(a+Y*.122+Z*(j-2)*.033,.146,.014,.01,brass)
 rod(a+V(-.132,.145,-.226),a+V(.173,.145,-.166),.017,teak,7)
 # A cup of tea and a rack of individual brass shift tokens.
 a=p+V(.247,1.08,1.368)
 lathe(a,[(0,.078,None),(.037,.098,blue),(.156,.099,ceramic),(.167,.104,blue),(.171,.092,ceramic),(.082,.086,blue)],12)
 rod(a+Y*.09,a+Y*.131,.088,'583023',12)
 for j in range(6):
  def pt(t):return a+X*(.083+.071*sin(t))+Y*(.083+.057*cos(t))
  rod(pt(j*pi/6),pt((j+1)*pi/6),.012,ceramic,5,False)
 a=p+V(-.384,1.215,-.933)
 cube(a,.151,.27,1.025,oak)
 for j in range(6):
  b=a+Z*(j-2.5)*.155+Y*.068
  rod(b,b+X*.137,.019,brass,6)
  rod(b+X*.101-Y*.069,b+X*.123-Y*.069,.068,[red,blue,brass][j%3],8)
 done('dial bank and shift record',V(9,1,3),['Desk','Ledger'])
if __name__=='__main__':
 pall();head();walls();balconies();floor();booth();instruments()
 assert len(hidden)==len(rows)==221
 export()


