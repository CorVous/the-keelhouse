"""Loom Lane: dye house, night weavers' flat, and lookout. Offline only."""
import sys,random
from pathlib import Path
sys.dont_write_bytecode=True
sys.path.insert(0,str(Path(__file__).resolve().parent.parent))
import market as mk
from market import *
home=mk.home=Path(__file__).resolve().parent
mk.datum=V(13,9.8,75)
rows.clear()
scene=[]
for line in (source/'original.tsv').read_text(encoding='utf8').splitlines():
 group,label,obj,rid,state,col,mesh,pos,size,q=line.split('\t')
 if group=='Nightjar - Lockwater' and label.startswith('Loom lane'):
  assert obj=='750464621' and xyz(pos)==mk.datum and xyz(size)==V(1,1,1) and xyz(q)==V(0,0,0,1)
 if group.startswith('Loom lane') and state=='1':
  p=xyz(pos);sz=xyz(size)
  x,y,z,w=(float(v) for v in re.findall(r': ([-+\d.eE]+)',q))
  def rotate(v):
   a=V(x,y,z)
   return v+2*a.cross(a.cross(v)+w*v)
  scene.append((label,p,sz,rotate(X),rotate(Y),rotate(Z)))
  rows.append((label,obj,rid,col,state,p))
random.seed(284)
wood=['7d4430','a05e37','8a5136','925330','945b3a']
clay='b44d32';redwood='742d27';peach='f5b86c';navy='243558';ori='d47732';flax='e7c893';deep='462824';satin='d08240';white='f5e7bf'
warp=[wine,ori,navy,jade,clay,navy,satin,wine]
def done(name,origin,labels):
 finish(name,origin,lambda l,p:l in labels,sum(1 for r in rows if r[0] in labels))
def each(labels):
 for name,p,sz,u,v,w in scene:
  if name in labels:yield name,p,sz,u,v,w
def edge(p,size,c):
 cube(p,*size,c)
def deck():
 begin()
 labels=['Promenade','Side lane','Back alley','Crossing','Loom floor','Sleepers over the ovens','Edge stripe','Lane trestle','Overpass support']
 for label,p,(x,y,z),u,v,w in each(labels):
  if label in ['Overpass support','Lane trestle']:
   edge(p,(x,y,z),burl)
   for s in sides:edge(p+Y*s*(y/2-.127),(x+.05,.169,z+.05),blue)
   for s in sides:edge(p+Y*s*(y/2-.198),(x+.067,.037,z+.084),brass)
  elif label=='Edge stripe':
   box(p,u*x*.5,v*y*.5,w*z*.5,'50c3bc')
  else:
   box(p-v*.009,u*x*.5,v*(y-.018)*.5,w*z*.5,deep)
   count=round(z/.307)
   for i in range(count):
    a=0
    while a<x:
     b=min(x,a+random.uniform(2.44,4.236))
     if b+.65>x:b=x
     o=p+v*y*.5+u*((a+b-x)/2)+w*((i+.5)*z/count-z/2)
     m=u*((b-a-.014)/2);n=w*(z/count-.013)*.5
     face(random.choice(wood),o-m-n,o+m-n,o+m+n,o-m+n)
     a=b
   for s in sides:
    box(p+u*s*(x*.5-.071)-v*.012,u*.076,v*y*.361,w*(z/2),blue)
    box(p+w*s*(z*.5-.052)-v*.012,u*x*.5,v*y*.268,w*.061,teak)
    if label=='Crossing':
     cube(p+X*s*2.652+Y*.164,.105,.012,z,brass)
     cube(p+X*s*2.505+Y*.164,.14,.012,z,blue)
 done('lookout crossing and lane',V(-4,-2,4),labels)
def rails():
 begin()
 labels=['Handrail','Rail infill','Stanchion','Lamp standard','Porcelain shade','Rain cap']
 for l,p,(x,y,z),u,v,w in each(labels):
  if l=='Handrail':
   box(p,u*.065,v*.062,w*z*.5,teak)
   box(p-v*.039,u*.071,v*.015,w*z*.5,brass)
  elif l=='Rail infill':box(p,u*.038,v*.041,w*z*.5,blue)
  elif l=='Stanchion':
   cube(p,.125,y,.125,blue)
   for h in [-.439,.39]:cube(p+Y*h,.155,.144,.155,bronze)
   cube(p+Y*.419,.163,.033,.163,brass)
  elif l=='Lamp standard':
   o=p-Y*y*.5
   lathe(o,[(0,.179,None),(.126,.173,pitch),(.176,.117,brass),(.41,.107,blue),(.436,.072,bronze),(1.829,.068,blue),(1.931,.115,brass),(2.068,.236,blue),(2.132,.223,bronze),(2.489,.204,lit),(2.651,.14,lit),(2.664,.267,brass),(2.78,.118,jade),(2.88,.049,bronze)],8)
   for a in steps(4)[:-1]:
    d=X*cos(a)+Z*sin(a)
    rod(o+d*.217+Y*2.083,o+d*.202+Y*2.676,.016,blue,5,False)
 done('balustrades and beacon shades',V(-4,-1,1),labels)
def stripe(p,u,v,width,length,c,phase,crest=True):
 # Diamond-selvedge cloth held by rings, shaped over its pleats.
 n=u.cross(v)
 def at(x,t):
  return p+u*x*width/2+v*t*length+n*(.059*sin(x*6.28+phase)+.043*sin(t*4+phase)+.045*t*t)
 def fancy(a,b,t,h,col):face(col,at(a,t),at(b,t),at(b,h),at(a,h))
 for j in range(8):
  a=j*.25-1;b=a+.25
  for t,h,col in [(0,.07,brass),(.07,.76,c),(.76,.792,flax),(.792,.875,c),(.875,.926,navy),(.926,1,c)]:fancy(a,b,t,h,col)
  if j%2==0:
   q=at(a+.125,1)
   rod(q,q+v*.089,.013,peach,4,False)
 if crest:
  def mark(x,t):
   k=(t-.07)/.69
   return at(x,.07)*(1-k)+at(x,.76)*k
  for s in sides:
   for j in range(3):
    a=j*s*.25;b=(j+1)*s*.25
    pts=[mark(a,.145+.086*j),mark(a,.661-.086*j),mark(b,.661-.086*(j+1))]
    if j!=2:pts.append(mark(b,.145+.086*(j+1)))
    for side in sides:face(white if c!=flax else navy,*(t+side*n*.011 for t in pts))
def walls():
 begin()
 labels=['End wall','Dye room wall','West wall','North wall','Sill','Divider','Transom','Sleep partition','Porch upright']
 for l,p,(x,y,z),u,v,w in each(labels):
  if l in ['Divider','Porch upright']:
   cube(p,x,y,z,oak)
   for s in sides:
    for k,b,c in [(.118,.207,blue),(.246,.055,brass)]:
     cube(p+Y*s*(y/2-k),x+.066,b,z+.066,c)
   if l=='Porch upright':
    for k in [-.41,.28,3.75,4.24]:
     cube(V(p[0],k,p[2]),.383,.117,.395,bronze)
   continue
  horiz=(x>z)
  a=X if horiz else Z
  b=Y.cross(a);length=max(x,z);thick=min(x,z)
  cube(p,x,y,z,redwood)
  count=round(y/.292)
  for s in sides:
   for j in range(count):
    o=p+Y*((j+.5)*y/count-y/2)+b*s*(thick/2+.009)
    box(o,a*length/2,Y*(y/count-.01)*.5,b*.016,random.choice([clay,'a24632','993f31','af4731']) if l!='Sleep partition' else random.choice(wood))
   for k in sides:
    box(p+b*s*(thick/2+.026)+Y*k*(y/2-.109),a*length*.5,Y*.102,b*.048,burl)
   count2=ceil(length/2.79)
   if l not in ['Transom','Sill']:
    for j in range(count2+1):
     box(p+b*s*(thick/2+.032)+a*((length-.14)*(j/count2-.5)),a*.076,Y*y*.5,b*.048,teak)
   if l in ['North wall','Dye room wall','End wall','West wall']:
    for yh in ([-1.993,3.38] if y>8 else [2.77]):
     for j in range(count2):
      o=p+b*s*(thick/2+.039)+a*((length-.14)*((j+.5)/count2-.5))
      o=V(o[0],yh,o[2]);r=(length-.14)/count2*.421
      box(o,a*r,Y*.949,b*.061,blue)
      box(o+b*s*.069,a*(r-.107),Y*.84,b*.031,'e8ab63' if j%2 else 'ffbd6909')
      for k in range(3):box(o+b*s*.113+a*(k-1)*r*.5,a*.027,Y*.856,b*.023,burl)
      box(o+b*s*.115,a*r,Y*.031,b*.028,oak)
      box(o+b*s*.074-Y*.931,a*(r+.089),Y*.059,b*.126,brass)
 # Woven window blinds, raised to maintain the original lookout sight lines.
 for j in range(3):
  x=-11.13+j*3.305
  rod(V(x-1.576,2.984,-3.994),V(x+1.576,2.984,-3.994),.091,teak)
  for i in range(3):
   stripe(V(x+.84*(i-1),2.998,-4.048),X,-Y,.792,.45+.212*cos(j+i),[navy,ori,jade][j],i,False)
 cube(V(-7.9,1.122,-3.73),10.62,.123,.587,teak)
 done('madder clapboards and slatted lights',V(0,1,0),labels)
def roof():
 begin()
 labels=['Loft eaves','Oven eaves']
 for name,p,(x,y,z),u,v,w in each(labels):
  cube(p,x,.316,z,burl)
  for i in range(24):
   o=p+X*((i+.5)*x/24-x/2)+Y*.155
   cube(o,x/24-.009,.029,z,random.choice([blue,'175762','1d605e','1b5558']))
  for j in range(9):
   o=p-Y*.21+Z*(j-4)*(z-.38)/8
   cube(o,x-.061,.117,.135,teak)
  for s in sides:
   cube(p+X*s*(x/2-.024),.147,.363,z+.128,blue)
   cube(p+Z*s*(z/2-.017),x+.157,.367,.132,jade)
   cube(p+Z*s*(z/2+.055)-Y*.114,x+.148,.051,.033,brass)
   # Raised copper eyebrow over each facade, stepped like loom heddles.
   count=4 if x>10 else 3
   d=x/count
   for j in range(count):
    o=p+Z*s*(z/2-.08)+X*((j+.5)*d-x/2)+Y*.106
    def flute(t,h,k):
     return o+X*(t-.5)*d+Y*(.066+h*(.112+.73*sin(pi*t))*(1-k))+Z*s*(.169-.929*k)
    for i in range(10):
     t=i*.1;a=t+.1
     face(jade if j%2 else blue,flute(t,1,0),flute(a,1,0),flute(a,1,1),flute(t,1,1))
     for h,k,c in [(0,.21,teak),(.21,.73,'ed9952'),(.73,.864,blue),(.864,1,brass)]:
      face(c,flute(t,h,0),flute(a,h,0),flute(a,k,0),flute(t,k,0))
     if i%2==1:beam(flute(t,0,0),flute(t,1,0),.061,.048,bronze)
    for k in sides:
     a=o+X*k*(d/2-.061)
     rod(a-Y*.205,a+Y*.326,.107,blue,7)
     rod(a+Y*.215,a+Y*.277,.121,brass,7)
   for j in range(1,count*2):
    o=p+X*(j*.5*d-x/2)+Z*s*(z/2-.116)
    beam(o-Y*.154,o-Y*.654-Z*s*.699,.123,.119,oak)
  # Eave finials echo the yarn bobbins.
  for i in sides:
   for j in sides:
    a=p+X*i*(x*.5-.084)+Z*j*(z*.5-.13)+Y*.156
    lathe(a,[(0,.143,None),(.22,.164,blue),(.24,.199,brass),(.38,.166,bronze),(.45,.13,brass),(.558,.162,lit),(.699,.091,lit),(.719,.147,bronze),(.849,.039,brass)],8)
 # Upper drying gallery, ample clearance above the existing lookout.
 for x,h,z in [(-2.91,4.776,1.934),(3.57,5.87,1.934)]:
  cube(V(x,h+.121,z),.184,.655,.198,teak)
 a=V(-2.91,4.451,1.934);b=V(3.57,5.68,1.934)
 def line(t):return a*(1-t)+b*t-Y*.511*sin(pi*t)
 for j in range(14):
  rod(line(j/14),line((j+1)/14),.028,bronze,6,False)
  if j%2==0:
   o=line((j+1)/14)
   stripe(o,X,-Y,.767,1.413+.323*sin(j),warp[j//2],j*.86)
   for s in sides:beam(o+X*s*.271-Y*.093,line((j+1+.583*s)/14)+Y*.072,.06,.087,teak,Z)
 done('heddle roofs and airing line',V(0,5,0),labels)
def spools(p,n,d=.206):
 for j in range(n):
  o=p+X*j*d;h=.209+.087*sin(j*2)
  lathe(o,[(0,.081,None),(.024,.081,teak),(.041,.057,flax),(h,.064,warp[j%8]),(h+.006,.079,flax),(h+.026,.077,teak)],8)
  rod(o+Y*(h+.025),o+Y*(h+.056),.026,brass,6)
def pendant(p,drop):
 rod(p,p-Y*drop,.023,bronze,6)
 a=p-Y*drop
 lathe(a,[(-.28,.029,None),(-.197,.104,bronze),(-.183,.149,brass),(-.077,.181,lit),(.139,.165,lit),(.163,.242,brass),(.236,.122,blue),(.299,.046,jade)],10)
 for t in steps(5)[:-1]:
  s=cos(t)*X+sin(t)*Z
  rod(a-Y*.191+s*.146,a+Y*.168+s*.202,.014,bronze,4,False)
def drive(p):
 # Hand-wheel and brake tucked against the weaver's left upright.
 for j in range(16):
  def point(t):return p+.337*(cos(t)*X+sin(t)*Y)
  a=j*pi/8
  beam(point(a),point(a+pi/8),.058,.059,teak,Z)
  if j%2==0:
   beam(p,point(a),.038,.036,brass,Z)
   rod(point(a)-Z*.037,point(a)+Z*.036,.029,bronze,6)
 rod(p-Z*.089,p+Z*.283,.078,blue)
 rod(p-Z*.12,p-Z*.079,.044,brass)
 rod(p+X*.333-Z*.163,p+X*.333,.029,oak)
 rod(p+X*.333-Z*.201,p+X*.333-Z*.159,.043,bronze)
def skeins():
 # Hanks hanging from the dye yard's clear upper wall.
 rod(V(4.811,-1.352,2.318),V(8.712,-1.352,2.318),.061,teak)
 for x in [4.894,8.615]:
  rod(V(x,-1.352,2.318),V(x,-1.352,2.68),.075,blue)
 for k in range(11):
  p=V(5.064+.337*k,-1.352,2.306)
  color=[navy,navy,blue,jade,jade,flax,peach,ori,clay,wine,wine][k]
  length=.697+.133*cos(k*1.55)
  for s in sides:
   a=p+X*.097*s
   b=a-Y*length
   rod(a,b,.054,color,6,False)
   for j in range(3):
    for sign in sides:
     def bend(t):
      return p+X*s*.097*cos(t)+Y*(.097*sign*sin(t)-(length if sign<0 else 0))
     rod(bend(j*pi/6),bend((j+1)*pi/6),.055,color,5,False)
   rod(a-Y*.18,a-Y*.226,.057,flax,7,False)
   rod(a-Y*(length-.189),a-Y*(length-.236),.057,bronze,7,False)
def vatroom():
 begin()
 labels=['Dye vat','Warp beam','Warp']
 skeins()
 pendant(V(7,-.253,.086),1.306)
 pendant(V(7,6.15,-.516),2.385)
 carpet(V(6.878,.009,-.872),1.721,1.254,jade)
 drive(V(5.143,1.259,1.004))
 for j,x in enumerate([4.05,9.48]):
  p=V(x,-4.8,1.11)
  color=[navy,wine][j]
  lathe(p,[(0,.831,None),(.095,.856,blue),(.186,.857,bronze),(.779,.866,teak),(.874,.878,bronze),(.904,.874,teak),(1.034,.897,blue),(1.083,.905,brass),(1.096,.799,ceramic),(.915,.774,redwood)],24)
  rod(p+Y*.889,p+Y*.944,.795,color,24)
  for j2 in range(20):
   a=j2*pi/10
   u=X*cos(a)+Z*sin(a);v=Y.cross(u)
   box(p+u*.86+Y*.476,v*.119,Y*.29,u*.017,random.choice(wood))
   for h in [.141,.843]:
    rod(p+u*.853+Y*h,p+u*.891+Y*h,.021,brass,5,False)
  for s in sides:
   a=p+X*s*.738+Z*.114
   cube(a+Y*1.542,.11,1.149,.114,oak)
   cube(a+Y*2.049,.147,.186,.139,blue)
  rod(p+V(-.899,2.048,.114),p+V(.899,2.048,.114),.092,teak,12)
  for k in range(3):
   a=p+V((k-1)*.444,2.134,.114)
   rod(a-X*.175-Y*.09,a+X*.175-Y*.09,.116,color,10)
   stripe(a-Z*.141,X,-Y,.356,1.239,[color,clay if j else jade,color][k],k*.5)
  o=p+X*.874+V(0,2.048,.114)
  beam(o,o-Y*.296,.069,.072,bronze)
  rod(o-Y*.296,o-Y*.296+X*.184,.046,teak,8)
  a=p+V(-.529,.877,-.071);b=p+V(.174,1.397,-.722)
  rod(a,b,.043,oak)
  rod(b,b+(b-a)*.289,.057,brass)
 # Overhead drying rail and gradient sample run.
 rod(V(3.55,-.924,-2.53),V(9.98,-.924,-2.53),.08,burl)
 for i in range(7):
  p=V(4.104+.894*i,-.924,-2.53)
  stripe(p,X,-Y,.808,1.016+.511*sin(i*.82),[navy,blue,jade,flax,ori,clay,wine][i],i)
  for s in sides:rod(p+X*.298*s-Y*.086,p+X*.298*s+Y*.101,.04,brass,6)
 # Eight warp ribbons, an exposed run of fine threads and a common drawbar.
 for x in [5.099,8.901]:
  cube(V(x,1.444,1.414),.21,2.888,.317,oak)
  for h in [.107,.848,2.415,2.768]:
   cube(V(x,h,1.414),.259,.14,.379,blue)
  for h in [.815,2.782]:
   rod(V(x,h,1.139),V(x,h,1.333),.062,brass,8)
 for h,r,c in [(.176,.142,teak),(.871,.071,brass),(2.067,.043,oak),(2.749,.11,teak)]:
  rod(V(4.92,h,1.344),V(9.08,h,1.344),r,c,10)
 for j in range(8):
  x=5.402+j*.456
  h=1.172+.337*cos(j*2.14)
  stripe(V(x,h,1.197),X,-Y,.414,h-.258,warp[j],j*.65)
  rod(V(x-.206,h,1.221),V(x+.206,h,1.221),.03,flax,6)
  rod(V(x-.216,.194,1.344),V(x+.216,.194,1.344),.154,warp[j],10)
  for k in range(9):
   a=V(x+(k-4)*.041,h-.076,1.208+.02*sin(j))
   b=V(a[0],2.744,1.233)
   face(flax if k%2 else warp[j],a-X*.009,a+X*.009,b+X*.009,b-X*.009)
  for k in range(4):
   a=V(x+(k-1.5)*.084,1.809,1.212)
   cube(a,.016,.399,.035,bronze)
 for h in [1.615,2.0]:cube(V(7,h,1.176),3.797,.049,.071,burl)
 cube(V(7,.484,1.083),3.822,.062,.241,teak)
 spools(V(5.407,.515,1.038),5,.192)
 a=V(7.344,.598,1.057)
 rod(a-X*.199,a+X*.199,.073,flax,8)
 for s in sides:frustum(a+X*.197*s,a+X*.368*s,.104,.011,teak,8)
 done('indigo winches and pattern loom',V(7,0,0),labels)
def cup(p,c):
 lathe(p,[(0,.053,None),(.023,.072,blue),(.137,.091,c),(.15,.098,brass),(.151,.084,ceramic),(.094,.073,c)],10)
 rod(p+Y*.094,p+Y*.119,.078,deep,10)
 a=p+Y*.123+X*.074
 for j in range(1,7):
  t=j*pi/6
  b=p+Y*(.079+.045*cos(t))+X*(.074+.065*sin(t))
  rod(a,b,.012,ceramic,5,False)
  a=b
def soft(p,w,h,d,c):
 # Rounded rectangular padded top with a separately bound seam.
 def loop(y,f):
  return [p+V(x*w*f,y*h,z*d*f) for x,z in [(1,.81),(.89,1),(-.89,1),(-1,.81),(-1,-.81),(-.89,-1),(.89,-1),(1,-.81),(1,.81)]]
 loops=[loop(*a) for a in [(0,.92),(.27,1),(.58,1),(.84,.903),(.995,.664)]]
 for j,(a,b) in enumerate(pairwise(loops)):strip(a,b,flax if j==1 else c)
 face(c,*loops[-1][:-1])
def bunks():
 begin()
 labels=['Sleeping mat','Shift bunk','Seat','Backrest','Leg']
 for i,z in enumerate([.62,3.22]):
  o=V(-11.42,0,z)
  cube(o+Y*.303,2.644,.588,1.76,burl)
  cube(o+Y*.586,2.697,.107,1.823,oak)
  for s in sides:
   for t in sides:
    p=o+X*1.288*s+Z*.839*t
    cube(p+Y*.323,.136,.646,.139,teak)
    cube(p+Y*.136,.161,.064,.164,blue)
   for k in range(3):
    a=o+Z*.887*s+X*.805*(k-1)+Y*.32
    cube(a,.749,.372,.053,teak)
    cube(a+Z*.034*s,.294,.061,.047,brass)
  cube(o+Y*.71,2.57,.14,1.7,flax)
  soft(o-X*.916+Y*.78,.296,.187,.55,white)
  soft(o-X*.438+Y*.772+Z*.47,.196,.216,.265,[ori,navy][i])
  # Two differently folded coverlets. Edge falls over the foot of the bunk.
  def blanket(t,v):
   x=-.629+.24*i+min(1,t)*(1.996-.24*i)+.044*cos(v*3.14+t)
   y=.822-max(0,t-1)*1.26+.018*sin(12*v+2*t)+.012*cos(24*t+v)
   return o+V(x,y,.782*v)
  for k in range(16):
   a=k/8-1;b=a+.125
   for j in range(13):
    t=j*.1;u=t+.1
    c=[jade,navy][i]
    if k in [1,14] or j in [1,10]:c=flax
    elif k in [0,15] or j in [0,11]:c=[blue,wine][i]
    elif (k+j)%3==1:c=['29746b','324169'][i]
    face(c,blanket(t,a),blanket(t,b),blanket(u,b),blanket(u,a))
  # Slipped-off slippers, paired at the foot of the bed.
  for s in sides:
   a=o+X*(1.61+.062*s)+Z*.133*s
   soft(a,.178,.053,.078,oak)
   soft(a-X*.067+Y*.038,.096,.081,.086,navy if i else clay)
  p=o-X*1.192+Y*1.582-Z*.507
  rod(p-X*.31,p,.044,bronze)
  lathe(p,[(-.134,.046,None),(-.079,.103,lit),(.042,.122,lit),(.079,.144,blue),(.167,.059,bronze)],8)
 for l,p,(x,y,z),u,v,w in each(['Seat']):
  for k in range(4):
   box(p+w*(k-1.5)*.18,u*x*.5,Y*.09,w*.087,wood[k])
  for k in range(3):
   box(p-w*.321+Y*(.181+k*.185),u*x*.5,Y*.089,w*.059,teak)
  for s in sides:
   a=p+u*s*(x/2-.27)
   box(a-Y*.234,u*.093,Y*.172,w*.297,burl)
   box(a+Y*.331-w*.337,u*.066,Y*.357,w*.071,blue)
   box(a-Y*.32,u*.101,Y*.047,w*.312,jade)
 done('shift bunks and lookout seats',V(-3,1,1),labels)
def carpet(p,w,d,c):
 def at(x,z):return p+X*w*x+Z*d*z
 cube(p-Y*.006,2*w,.011,2*d,c)
 for k in sides:
  for x,width,col in [(.91,.115,navy),(.834,.024,flax),(.951,.017,ori)]:
   cube(p+X*k*w*x+Y*.001,w*width,.001,2*d,col)
  for z,width,col in [(.88,.19,navy),(.759,.027,flax),(.935,.021,ori)]:
   cube(p+Z*k*d*z+Y*.001,w*1.638,.001,d*width,col)
  for i in range(46):
   a=at((i-22.5)/23,k)
   face(flax,a-X*.016,a+X*.016,a+X*.013+Z*k*.072,a-X*.013+Z*k*.072)
  for j in range(13):
   o=at(k*.91,.148*(j-6))+Y*.003
   face(peach,o-X*.058,o+Z*.069,o+X*.058,o-Z*.069)
 for j in range(3):
  for i in range(5):
   o=at((i-2)*.316,(j-1)*.472)
   for radius,col in [(.149,peach),(.123,c),(.093,navy),(.051,flax)]:
    a=o+Y*(.002+(.149-radius)*.062)
    face(col,a-X*w*radius,a+Z*d*radius*1.394,a+X*w*radius,a-Z*d*radius*1.394)
def desk():
 begin()
 carpet(V(-5.986,.009,.398),2.019,1.81,wine)

 o=V(-6.07,0,-2.88)
 for s in sides:
  for t in sides:
   a=o+X*1.455*s+Z*.537*t
   cube(a+Y*.404,.163,.808,.163,oak)
   cube(a+Y*.097,.182,.194,.182,blue)
   rod(a+Y*.182,a+Y*.211,.124,brass,8)
  cube(o+X*1.44*s+Y*.23,.136,.146,1.141,teak)
  cube(o+Z*.539*s+Y*.693,2.932,.211,.157,oak)
 for i in range(4):cube(o+Y*.812+Z*(i-1.5)*.3275,3.16,.136,.324,wood[i])
 for i in range(4):
  p=o+V((i-1.5)*.655,.681,.639)
  cube(p,.634,.183,.096,blue)
  cube(p+Z*.081,.174,.031,.057,brass)
 # Binding cards and uncut warp samples, no lettering.
 p=o+Y*.881
 for j in range(3):cube(p+V(.012*j,.021*j+.011,.06),1.11,.022,.87,[navy,white,flax][j])
 for i in range(7):
  a=p+V(.391-.127*i,.074,.064)
  for j in range(11):
   cube(a+Z*(j-5)*.062,.109,.012,.053,warp[(j+2*i)%8] if ((j-5)**2+(i-3)**2)%8<4 else ceramic)
 for j in range(2):
  a=p+V(.07,.081,.391+j*.063)
  rod(a-X*.241,a+X*.34,.023,teak)
  frustum(a-X*.241,a-X*.336,.023,.004,brass)
 spools(o+V(-1.354,.88,-.434),12,.227)
 a=p+X*1.147+Z*.079
 cup(a-Z*.168,ceramic)
 for i in range(3):
  cube(a+Z*.247+Y*(.023+i*.045),.503,.044,.259,[wine,peach,navy][i])
 a=p-X*1.152
 for j in range(6):
  u=V(cos(j*.37),0,sin(j*.37))
  b=a+Y*(.038+.032*j)
  rod(b-u*.251,b+u*.251,.033,warp[j])
  for s in sides:rod(b+u*s*.248,b+u*s*.336,.026,teak)
 # Wall-mounted sample board. Pattern cards are repeated on the desk.
 p=V(-8.832,1.885,1.064)
 cube(p,.095,1.742,2.441,teak)
 cube(p+X*.064,.051,1.553,2.263,blue)
 for j in range(5):
  a=p+Z*(j-2)*.429+X*.209+Y*.58
  rod(a-X*.125,a+X*.018,.049,brass)
  stripe(a,Z,-Y,.391,.823+.214*sin(j),warp[j],j)
 # Task lamp precisely follows the original light.
 p=V(-6.67,2.26,1)
 rod(p+Y*.14,p+Y*2.627,.022,bronze)
 lathe(p,[(-.179,.08,None),(-.123,.159,ceramic),(.118,.254,lit),(.159,.361,bronze),(.283,.19,blue),(.377,.074,jade)],12)
 done('pattern cards and draw table',V(-6,1,-1),['Writing desk'])
if __name__=='__main__':
 deck();rails();walls();roof();vatroom();bunks();desk()
 assert len(rows)==len(hidden) and sum(m[6] for m in models)<55000
 export()

