"""Model the exposed runs of the old reef. Distances in metres."""
from pathlib import Path
from math import sin,cos,pi,sqrt,floor,radians,hypot
import random,struct,sys
root=Path('Tools/Skerries')
out=root/'Output'
out.mkdir(exist_ok=True)
data={}
def clamp(x):return max(0,min(x,1))
def smooth(x):
 x=clamp(x)
 return x*x*(3-2*x)
def blend(a,b,x):return a+x*(b-a)
def at(row,x):
 z=clamp(x)*(len(row)-1)
 i=min(len(row)-2,int(z))
 return blend(row[i],row[i+1],z-i)
def unit(x,y,z):
 r=hypot(x,y,z)
 return (x/r,y/r,z/r)
def add(a,b):return tuple(x+y for x,y in zip(a,b))
def sub(a,b):return tuple(x-y for x,y in zip(a,b))
def mul(a,t):return tuple(x*t for x in a)
def cross(a,b):
 x,y,z=a
 u,v,w=b
 return (y*w-z*v,z*u-x*w,x*v-y*u)
def begin(name):
 global points,tris,group
 group=name
 points,tris=data.setdefault(name,([],[]))
def vertex(p,code=0,ambient=1):
 points.append((*p,code,ambient))
 return len(points)-1
def tri(a,b,c):
 tris.extend((a,b,c))
def quad(a,b,c,d):
 if sum((x-y)**2 for x,y in zip(points[a][:3],points[c][:3]))<sum((x-y)**2 for x,y in zip(points[b][:3],points[d][:3])):
  tri(a,b,c);tri(c,d,a)
 else:tri(a,b,d);tri(b,c,d)
def between(row,old,closed=False):
 for j in range(0 if closed else 1,len(row)):
  quad(old[j-1],old[j],row[j],row[j-1])
# Cross-shore profiles from beach lip to divide. The long asymmetry
# leaves a scarp on one side and a dip slope on the other.
scarp=[(1,-.085),(.915,-.015),(.84,.043),(.77,.054),(.752,.28),(.706,.31),(.69,.495),(.566,.56),(.515,.775),(.393,.81),(.26,.9),(.12,.96),(0,1)]
scree=[(1,-.06),(.94,.028),(.85,.07),(.78,.19),(.65,.28),(.53,.51),(.395,.62),(.37,.729),(.27,.777),(.19,.861),(.1,.944),(0,1)]
steps=[(1,-.12),(.95,-.035),(.85,.02),(.77,.04),(.736,.19),(.60,.207),(.58,.37),(.44,.39),(.409,.63),(.315,.64),(.26,.82),(.19,.867),(.085,.97),(0,1)]
knife=[(1,-.14),(.81,.036),(.71,.114),(.61,.16),(.55,.42),(.566,.56),(.48,.76),(.42,.89),(.205,.962),(0,1)]
def world(x,z,a,u,y,v):
 return x+cos(a)*u-sin(a)*v,y,z+sin(a)*u+cos(a)*v
def ridge(x,z,length,width,angle,height,spine,seed,style=0,n=64,lean=0,curve=.2):
 rng=random.Random(seed)
 a=radians(angle)
 profiles=[(scarp,scree),(steps,scarp),(knife,knife),(scree,steps),(scree,scarp)]
 sec=profiles[style]
 section=[(-1,f,h)for f,h in sec[0]]+[(1,f,h)for f,h in reversed(sec[1][:-1])]
 old=None
 for i in range(n+1):
  t=i/n
  erosion=sin(pi*t)**.65
  u=length*(t-.5)
  centre=width*(curve*sin(4.5*t+seed)+.058*sin(t*14+.4*seed)+.04*sin(t*33+seed+1))
  p=t*len(spine)
  h=at(spine,t)
  spur=.059*sin(3.67*p+seed)+.037*sin(7.4*p+seed)+.019*sin(16.38*p-seed)
  amp=height*(h+erosion*spur*(.33 if style in (3,1) else .72))
  row=[]
  for j,(side,r,y) in enumerate(section):
   t1=seed+2*side
   rattle=.104*sin(1.1*p+t1)+.058*sin(4.07*p+t1+y*.81)+.034*sin(12.11*p+y*2.4)
   span=width*(.17+.83*erosion)*(.5+rattle+.016*rng.random())
   v=centre*(.57+.43*y)+side*r*span+width*.049*sin(p*1.43-2*r+seed)*erosion+width*lean*(amp/height)*max(y,0)
   q=u+length*(.007*sin(.9*p+2*y+seed)*r+.16*(rng.random()-.5)/n)
   k=amp*y+height*(.029*sin(1.71*p+seed+side)*r+.015*sin(p*3.1-j*.72)+.019*(rng.random()-.5))*erosion
   # Fracture facets climb across the grain of the main ridge.
   k+=erosion*min(84,height*.10)*(.62*sin(j*.53+p*3+seed)+.34*sin(j*.95+p*4.71)+.24*sin(j*2.4+p*2.31))
   k=blend(-118,k,smooth(min(i,n-i)/2.15))
   if r==1:k=-125
   pos=world(x,z,a,q,k,v)
   row.append(vertex(pos,1 if style in (1,3) else 0,.81+.155*sin(1.6*p+side+r*1.6)+.055*cos(5.8*p-side)))
  if old:between(row,old)
  old=row
# A shell rib follows an independent profile through the water. A real
# vaulted swim-through stays clear between the two roots.
def rib(x,z,angle,span,height,thick,seed,n=58):
 a=radians(angle)
 rand=random.Random(seed)
 def spine(t):
  w=2*t-1
  return (span*(w*.445+.062*sin(w*pi)+.072*(1-w*w)),height*(1-abs(w)**(1.77 if seed==4 else 2.3))*(.98-.21*w+.06*sin(6*w+seed))-118*abs(w)**8,.043*span*sin(w*4))
 old=None
 for i in range(n+1):
  t=i/n
  u,y,v=spine(t)
  tangent=unit(*sub(spine(t+.0001),spine(t-.0001)))
  # right handed cross section. order along ring then forward points out
  b=unit(*cross((0,0,1),tangent))
  c=cross(tangent,b)
  row=[]
  for j in range(24):
   f=2*pi*j/24
   width=thick*(.92+.52*abs(2*t-1)**3+.095*sin(23*t+seed)+.07*sin(f*4+8*t)+.037*sin(7*f+seed)+.06*rand.random())
   width*=.93+.23*sin(7*t+seed)+.24*cos(13*t+seed)
   width*=1+.144*cos(5*f-1.9*t)+.056*cos(13*f+3.2*t)
   # A serrated outer lip, sheltered feeding cavity and thicker leeward shoulder.
   if j<6 or j>18:
    width+=thick*max(0,cos(f))**8*(.25+.49*abs(sin(t*26+seed))+.2*cos(t*36))
   if seed==32:width*=1-.66*smooth(.5-abs(t-.47)*4)
   if j%4==1:width*=1.105
   dx,dy,dz=add(mul(b,width*cos(f)),mul(c,1.32*width*sin(f)))
   row.append(vertex(world(x,z,a,u+dx,y+dy,v+dz),2,.76+.23*cos(f-.4)))
  if old:between(row,old,True)
  old=row
# Broad shore fans slope through the waterline on the sheltered side.
def fan(x,z,angle,length,depth,rise,seed):
 a=radians(angle)
 old=None
 beach=len(tris);baseID=len(points)
 for i in range(63):
  t=i/62
  w=sin(t*pi)**.58
  row=[]
  for j in range(29):
   f=j/28
   u=length*(t-.5)
   v=depth*(f-.5)*(.08+.92*w)*(.96+.07*sin(14*t+seed)+.036*sin(39*t))
   y=rise*(.95-1.52*f+.043*sin(18*t+seed+f*5)+.022*sin(45*t-7*f)+.035*sin(f*14))-.62
   y=blend(-7,y,smooth(min(j,i,62-i)/5))
   y=blend(-119,y,smooth(min(j,28-j,i,62-i)))
   row.append(vertex(world(x,z,a,u,y,v),3,.86+.1*sin(t*18+seed)))
  if old:between(row,old)
  old=row
 # Tide pools collect worn scutes along the wrack line. The middle stays clear.
 rng=random.Random(seed*176)
 for k in range(12):
  ct=(.163+.245*rng.random())*(1 if k%2 else -1)
  shore=.51+rng.random()*.137
  for item in range(rng.randrange(4,9)):
   t=ct+.5+rng.uniform(-.016,.016)
   f=shore+rng.uniform(-.04,.04)
   u=length*(t-.5)
   v=depth*(f-.5)*(.08+.92*sin(t*pi)**.58)*(.96+.07*sin(14*t+seed)+.036*sin(39*t))
   y=rise*(.95-1.52*f+.043*sin(18*t+seed+f*5)+.022*sin(45*t-7*f)+.035*sin(f*14))-.62
   size=rng.uniform(.78,3.23) if item else rng.uniform(3.8,7.8)
   edge=rng.uniform(.56,1.23)
   base=rng.uniform(0,pi)
   root=None
   for radius,h in [(.97,-1.14),(1,.075),(.79,.36),(.55,.40),(.48,.125)]:
    rim=[]
    for j in range(9):
     phi=j*2*pi/9
     b=size*radius*(1+.138*sin(phi*3+base))
     height=size*(edge*h+.083*sin(phi*2+base)+.044*sin(5*phi))
     rim.append(vertex(world(x,z,a,u+b*cos(phi),y+height,v-b*.714*sin(phi)),4 if item%3 else 5,.6+radius*.4))
    if root:between(rim,root,True)
    root=rim
   centre=vertex(world(x,z,a,u,y-.04*size,v),4 if item%3 else 5,.4)
   for j in range(9):tri(root[j-1],root[j],centre)
 # Drifts of sea glass and red wrack trapped by the larger shells.
 for k in range(19):
  t0=rng.uniform(.09,.91)
  if abs(t0-.5)<.065:continue
  f0=rng.uniform(.32,.646)
  for b in range(12):
   t=t0+rng.gauss(0,.011)
   f=f0+rng.gauss(0,.009)
   # interpolate actual beach triangles so small specimens bear on the sand
   i,j=int(t*62),int(f*28)
   if not 4<i<57 or not 4<j<24:continue
   p,q=t*62-i,f*28-j
   ids=beach+6*(28*i+j)
   for tr in (tris[ids:ids+3],tris[ids+3:ids+6]):
    coord=[divmod(n-baseID,29) for n in tr]
    weights=[1-abs(t*62-A) if sum(c[0]==A for c in coord)==1 else 1-abs(f*28-B) if sum(c[1]==B for c in coord)==1 else -1 for A,B in coord]
    weights[weights.index(-1)]=2-sum(weights)
    if min(weights)>=-1e-7:break
   x0,y0,z0=[sum(points[n][d]*w for n,w in zip(tr,weights)) for d in range(3)]
   if y0<-.87:continue
   size=.08+.79*rng.random()**3
   ring=[]
   for i in range(5):
    angle=i*pi*.4
    ring.append(vertex((x0+size*cos(angle),y0-size*.31,z0-size*.62*sin(angle)),5,.63))
   top=vertex((x0+size*.12,y0+size*.35,z0),5,.93)
   for i in range(5):tri(ring[i-1],ring[i],top)
   if b%3 or y0<.18 or y0>9:continue
   for blade in range(6):
    ang=blade*2.4
    w=rng.uniform(.05,.21)
    up=rng.uniform(.55,1.79)
    ox,oz=cos(ang),sin(ang)
    def leaf(offset,h,s):
     return vertex((x0+ox*offset-s*oz,y0+h,z0+oz*offset+s*ox),6,clamp(.42+h*.49))
    left,right=leaf(.09,-.25,-w*.26),leaf(.09,-.25,w*.26)
    mid,high=leaf(.36,up*.62,-w),leaf(.36,up*.62,w)
    tip=leaf(.87,up,w*.51)
    tri(left,mid,right);tri(right,mid,high);tri(mid,tip,high)
# The seaward wall is an oblique sweep. Avoid concentric rings around the yard.
begin("Longweather")
ridge(-5960,820,7190,3020,76,1745,[.04,.2,.37,.32,.58,.69,.51,.48,.64,.74,.71,.81,.77,.96,1,.72,.61,.65,.52,.48,.43,.36,.25,.27,.09],39,0,196,-.056)
ridge(-4710,1430,4260,1930,114,1160,[.05,.29,.32,.465,.445,.75,.8,.73,.85,.64,.44,.46,.37,.21,.19,.09],24,4,122,.11)
ridge(-6050,-2780,3900,1600,54,1000,[.08,.24,.26,.2,.53,.57,.47,.49,.58,.77,.6,.6,.39,.2,.08],4,0,85)
begin("The comb")
ridge(-3620,-420,2960,1340,69,855,[.09,.39,.41,.57,.59,.54,.75,.86,.91,.88,.63,.61,.56,.4,.28,.26,.09],12,0,114,-.035)
ridge(-3140,630,1260,900,57,456,[.04,.31,.39,.43,.67,.63,.46,.24,.16],72,1,64)
ridge(-2570,1690,1230,566,99,560,[.08,.23,.22,.65,.71,.64,.79,.61,.33,.09],58,2,55,.14)
fan(-2203,1662,-88,820,405,19,61)
begin("Petrels")
for i,(x,z,l,w,h) in enumerate([(-2820,-2800,905,610,598),(-2520,-2240,395,349,445),(-2407,-1930,191,154,220),(-2620,-1640,448,295,367),(-2250,-3060,288,250,113),(-3220,-3260,932,431,351)]):
 ridge(x,z,l,w,45+i*6,h,[.07,.32,.67,.79,.81,.94,.82,.26,.1],19+i,2,35,-.26,.1)
fan(-2195,-2284,-91,672,375,13,27)
begin("The split point")
ridge(-4640,-4840,3050,1280,135,783,[.03,.19,.21,.41,.66,.65,.74,.88,.86,.4,.25,.18,.03],31,1,105)
ridge(-3860,-5540,1750,530,24,422,[.06,.24,.35,.49,.54,.77,.65,.34,.08],84,0,62)
ridge(-3290,-5890,565,366,11,180,[.1,.37,.42,.71,.65,.5,.25,.09],44,2,36,.2)
begin("Old water marks")
ridge(5960,610,6070,2130,108,726,[.03,.19,.24,.31,.34,.28,.36,.45,.57,.61,.58,.57,.72,.88,.86,.86,.73,.65,.38,.3,.25,.1,.03],23,3,174)
ridge(4790,495,3870,1530,62,589,[.05,.19,.2,.46,.45,.47,.76,.82,.56,.58,.73,.77,.74,.42,.21,.22,.05],68,1,118)
ridge(4210,2280,1560,1030,86,317,[.04,.21,.35,.37,.38,.64,.69,.7,.59,.4,.25,.09],12,3,76)
begin("First landing")
ridge(3390,1510,1720,683,105,152,[.04,.17,.21,.41,.69,.75,.74,.68,.55,.36,.39,.25,.16,.04],6,3,82)
fan(2862,1482,108,1030,482,26,47)
ridge(3020,828,464,228,55,71,[.09,.3,.43,.85,.73,.68,.52,.32,.1],64,1,42)
ridge(3185,2304,305,170,129,105,[.04,.31,.7,.67,.75,.38,.1],11,2,32)
begin("The old animal")
rib(3920,-3610,82,1740,610,116,4,90)
rib(4350,-3640,59,1620,398,68,32,77)
ridge(4060,-4370,1410,713,-20,348,[.05,.28,.51,.56,.58,.55,.77,.83,.55,.38,.22,.05],33,1,72)
ridge(4120,-2890,1620,940,23,495,[.05,.21,.6,.62,.75,.78,.89,.65,.53,.39,.41,.32,.08],83,1,82)
fan(3308,-4086,78,582,435,17,3)
fan(3286,-3281,116,452,520,26,11)
begin("Cracked teeth")
for i,(x,z,l,w,h) in enumerate([(3320,-2360,533,260,281),(3590,-2112,399,206,174),(3440,-1680,455,255,101),(3740,-4970,782,450,330),(4170,-5240,610,271,195),(4080,-5520,315,140,121)]):
 ridge(x,z,l,w,64+i*6,h,[.09,.32,.67,.92,.9,.65,.51,.29,.1],24+i,2,36,-.24,.12)
begin("Windward cape")
ridge(5750,-6130,3150,1720,42,757,[.05,.18,.22,.37,.57,.71,.64,.56,.54,.7,.74,.48,.52,.34,.3,.27,.05],79,0,102)
ridge(4740,-6940,1790,688,64,297,[.04,.21,.38,.6,.71,.49,.37,.39,.32,.18,.05],14,3,68)
begin("The far stair")
ridge(1860,7280,4490,2290,-18,938,[.1,.34,.36,.33,.49,.58,.62,.6,.73,.89,.94,.96,.79,.63,.47,.48,.27,.23,.08],8,1,150)
ridge(3020,6140,2930,1270,-40,602,[.04,.19,.49,.69,.76,.6,.48,.32,.31,.28,.23,.1],99,0,86)
ridge(-2500,6690,3100,1360,25,1110,[.04,.33,.38,.58,.48,.72,.85,.92,.69,.55,.41,.21,.26,.1],13,4,90)
begin("The tide gate")
ridge(-760,5350,1370,685,63,335,[.04,.22,.28,.32,.38,.65,.88,.83,.62,.25,.09],43,0,75)
ridge(1770,5060,1080,660,33,241,[.07,.41,.46,.55,.38,.6,.74,.63,.32,.03],22,1,65)
fan(1488,4559,168,590,315,13,6)
ridge(1020,5130,284,175,34,165,[.09,.67,.9,.86,.43,.39,.11],43,2,43,.24)
ridge(810,5050,166,100,66,88,[.1,.46,.76,.81,.46,.1],58,2,25,.14)

# Tide-cut attendant stacks run along the same strike as the larger islands.
r=random.Random(905)
for region,x,z,angle,extent,h,seed,count in [
 ("The comb",-2680,-508,68,1380,160,18,8),("Petrels",-2230,-2010,61,930,103,54,8),
 ("The split point",-3400,-4810,116,1080,213,75,9),
 ("Old water marks",4020,491,84,996,170,28,6),
 ("The old animal",3880,-4510,46,1203,230,50,8),
 ("The old animal",3730,-2790,32,630,126,54,8),
 ("The tide gate",1564,4860,36,432,71,50,5),
 ("The far stair",591,6481,-14,1204,340,96,8),
 ("Windward cape",5310,-5990,43,1921,311,21,9)]:
 begin(region)
 for i in range(count):
  u=extent*((i+r.random())/count-.5)
  v=r.uniform(-extent*.116,extent*.116)
  X,_,Z=world(x,z,radians(angle),u,0,v)
  scale=r.uniform(.12,1.25)*h
  ridge(X,Z,scale*r.uniform(1.26,3.22),scale*r.uniform(.4,1.6),angle+r.uniform(-11,11),scale,[.04,.38,.57,.88,.83,.78,.34,.12],seed+i,2,15,.22,.12)
def emit():
 total=0
 with (out/'Coasts.bin').open('wb')as f:
  f.write(struct.pack('<i',len(data)))
  for name,(p,t) in data.items():
   print(name,len(p),len(t)//3)
   total+=len(t)//3
   assert len(p)<65535 and max(t)<len(p)
   f.write(struct.pack('<i',len(name))+name.encode()+struct.pack('<ii',len(p),len(t)))
   for v in p:f.write(struct.pack('<5f',*v))
   f.write(struct.pack('<%di'%len(t),*t))
 print('total',total)
emit()
