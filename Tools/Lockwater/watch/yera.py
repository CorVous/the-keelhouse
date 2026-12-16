"""Generate visual replacements for the original Listening station. Offline, no project writes."""
from pathlib import Path
import hashlib,sys
from meshkit import *
import meshkit as geom
home=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(home.parent))
from lettersea import terms,strokes
models=[];hidden={}
wood=['753f2c','8b5238','844934','945738','774532','895033']
brass='d69a4c';lit='ffce7905';blue='17474d';copper='b76436'
def begin():
 geom.verts=[];geom.tris=[];geom.lookup={}
def finish(name,origin,**names):
 verts=[]
 for row in geom.verts:
  p=V(*struct.unpack_from('<fff',row))-origin
  verts.append(struct.pack('<fff',*p)+row[12:])
 assert len(verts)<65535
 for tri in geom.tris:
  a,b,c=[V(*struct.unpack_from('<fff',verts[i]))for i in tri]
  n=(b-a).cross(c-a)
  assert n.dot(n)>1e-16,(tri,a,b,c)
 data=b''.join(verts)+b''.join(struct.pack('<HHH',*tri) for tri in geom.tris)
 (home/(name+'.bin')).write_bytes(data)
 models.append((name,'Body',*origin,len(verts),len(geom.tris),hashlib.sha256(data).hexdigest()))
 print(name,len(verts),len(geom.tris))
 for s,cnt in names.items():hidden[s.replace('_',' ')]=(name,cnt)
def path(points,r,col,n=6):
 for a,b in pairwise(points):rod(a,b,r,col,n,False)
def beam(a,b,width,height,col,normal=Z):
 w=(b-a).unit();u=normal.cross(w).unit()
 box((a+b)/2,u*width*.5,w.cross(u)*height*.5,(b-a)*.5,col)
brick='9b4025'; clay='bf582f'; green='266c69'; pale='ffe5af'; soot='472827'; rust='854128'; old='9d6a36'; milk='ffe6b005'
verd=['235653','33706b','306761','30726b','326d70','366765','295555']
source=[l.split('\t') for l in (home.parent/'lockwater/original.tsv').read_text(encoding='utf8').splitlines() if l.startswith('Listening station - watch room and tide gauge\t')]
def disc(p,w,r,t,c,n=20):rod(p-w*t/2,p+w*t/2,r,c,n)
def turned(p,profile,n=16,up=Y):
 for (h,r,_),(y,s,c) in pairwise(profile):
  frustum(p+up*h,p+up*y,r,s,c,n,False)
def clock(p,w,r):
 u=Y.cross(w)
 for a,d,c in [(0,1.04,soot),(.07,1,brass),(.109,.93,ink),(.133,.868,pale),(.144,.62,blue)]:
  disc(p+w*a,w,d*r,.088 if a<.11 else .051,c,40)
 q=p+w*.167
 for j in range(32):
  d=u*sin(j*pi/16)+Y*cos(j*pi/16)
  beam(q+d*r*(.648 if j%4==0 else .732),q+d*r*.858,.032 if j%4==0 else .014,.014,brick if j%8==0 else ink,w)
 for j in [-1,0,1]:
  path([q+w*.008+u*(k*.024)+Y*(.057*j-.093+.019*sin(.91*k+j)) for k in range(-7,8)],.009,gold,4)
 beam(q+w*.03+V(0,-.11,0)-u*.095,q+w*.03+(u*.514+Y*.54)*r,.032,.02,clay,w)
 disc(q+w*.05,w,.063,.069,brass,10)
 disc(q+w*.093,w,.032,.032,ink,8)
def roof():
 begin()
 # Traditional folded verdigris seam, pitches taken directly from the gable colliders.
 for s in sides:
  d=X*(s*cos(pi/12))-Y*sin(pi/12)
  n=Y*cos(pi/12)+X*(s*sin(pi/12))
  q=V(s*2.65,4.54,-7.95)
  box(q,d*s*2.825,n*.112,Z*4.8,soot)
  for j in range(23):
   z=9.6/23
   a=q+Z*(j-11)*z+n*.125
   box(a+d*.046,d*s*2.77,n*.021,Z*(z*.5-.002),verd[(j*3+s)%7])
   box(a+d*.044+Z*z*.5+n*.03,d*s*2.78,n*.025,Z*.026,blue)
  for k in sides:
   a=q+Z*k*4.824
   box(a,d*s*2.83,n*.181,Z*.064,oak)
   box(a+Z*k*.066+n*.072,d*s*2.831,n*.055,Z*.027,copper)
   box(a+Z*k*.072-n*.129,d*s*2.833,n*.017,Z*.028,brass)
  a=q+d*2.792
  rod(a-Z*4.91,a+Z*4.91,.112,blue,12)
  for j in range(10):disc(a+Z*(j-4.5)*1.043,Z,.126,.066,brass,10)
  for j in range(9):
   b=V(s*4.69,3.46,-11.88+j*.969)
   beam(b,b+X*(s*.506)+Y*.332,.108,.107,oak)
   beam(b+Y*.317-X*.19*s,b+X*s*.586+Y*.317,.104,.129,wood[j%6])
 # Roll cap, front and rear pediments.
 rod(V(0,5.376,-12.94),V(0,5.376,-2.96),.157,blue,14)
 for j in range(11):disc(V(0,5.376,-12.89+j*.987),Z,.165,.058,brass,14)
 for s in sides:
  p=V(0,0,-8+s*4)
  for j in range(6):
   y=3.93+j*.205
   cube(p+Y*(y+.102),2*(5.174-y)/tan(pi/12),.203,.244,verd[(j+1)%7])
  cube(p+Y*3.992+Z*s*.136,9.462,.172,.109,oak)
  cube(p+Y*4.042+Z*s*.196,9.42,.036,.037,brass)
  for a in sides:
   beam(p+V(a*.75,4.897,s*.161),p+V(a*3.814,4.055,s*.161),.078,.072,copper)
   for j in range(6):
    x=(.94+j*.432)*a
    cube(p+V(x,4.112+(5.08-.267*abs(x)-4.112)/2,s*.159),.05,5.08-.267*abs(x)-4.112,.059,brass)
  clock(p+V(0,4.512,s*.141),Z*s,.505)
 # Octagonal beacon with open gallery, hood and asymmetric torn edge pennant.
 p=V(0,0,-6.13)
 turned(p,[(4.88,1.01,None),(5.602,1.01,blue),(5.653,1.22,oak),(5.746,1.226,copper),(5.773,1.19,brass),(5.829,.767,green),(5.992,.786,blue),(6.047,.804,brass),(6.91,.804,lit),(6.968,.822,brass),(7.039,1.153,oak),(7.114,1.19,copper),(7.226,.826,green),(7.511,.323,patina),(7.674,.16,blue),(7.75,.055,brass)],8)
 for j in range(8):
  def r(a):return X*cos(pi*a/4)+Z*sin(pi*a/4)
  d=r(j)
  rod(p+d*.812+Y*5.93,p+d*.812+Y*7.03,.059,oak,8)
  rod(p+d*1.135+Y*5.74,p+d*1.135+Y*6.27,.028,ink,6)
  rod(p+d*1.135+Y*6.27,p+r(j+1)*1.135+Y*6.27,.033,brass,6)
  path([p+d*radius+Y*y for y,radius in [(7.108,1.175),(7.223,.824),(7.506,.326),(7.66,.16)]],.024,brass)
  rod(p+d*.814+Y*6.674,p+r(j+1)*.814+Y*6.674,.027,blue,6)
 rod(p+Y*7.65,p+Y*8.914,.046,brass)
 disc(p+Y*8.907,Y,.079,.12,copper)
 def pennant(i,t):
  a=i/14
  return p+V(.039+1.844*a,8.46+.11*sin(a*6)-.15*a+t*(.282-.194*a),.24*sin(a*7))
 for j in range(14):
  pts=[pennant(j,1),pennant(j+1,1),pennant(j+1,-1),pennant(j,-1)]
  face(pale if j in (2,3,10) else clay,*pts);face(pale if j in (2,3,10) else brick,*reversed(pts))
 # A pair of rear flue cowls counterbalance the forward lamp.
 for j in range(2):
  p=V(3.42-j*.55,4.001,-11.1)
  y=5.812+j*.439
  turned(p,[(0,.203,None),(.74,.203,ink),(.794,.149,copper),(y-4,.149,soot),(y-3.927,.19,brass),(y-3.83,.19,ink),(y-3.81,.24,copper),(y-3.715,.025,green)],12)
 finish('Yera - copper lantern and tide clocks',V(0,5,-8),Gabled_roof=2,Weatherboard=10)
def house():
 begin()
 # Retain visible Imprint instrument frames, cabling, signs and ceiling rails.
 cube(V(0,3.952,-8),9.43,.178,8.4,soot)
 for j in range(30):cube(V((j-14.5)*.314,3.851,-8),.311,.026,8.38,wood[(3*j+j//3)%6])
 cube(V(0,2,-12),9.5,4.012,.2,'3c6862')
 cube(V(0,2.24,-11.85),3.72,2.98,.17,oak)
 cube(V(0,3.65,-11.26),3.92,.16,.95,oak)
 cube(V(0,3.579,-10.809),3.908,.041,.116,brass)
 cube(V(0,3.55,-10.88),3.68,.07,.14,lit)
 cube(V(0,3.51,-4),4.1,.86,.328,blue)
 cube(V(0,3.113,-4),4.086,.067,.354,oak)
 # Lift the existing sign with narrow trim. Keep the painted face at z -3.824 clear.
 for s in sides:
  cube(V(s*1.374,3.525,-3.809),1.417,.5,.088,oak)
  cube(V(s*1.374,3.525,-3.748),1.341,.395,.057,green)
  for j in range(5):cube(V(s*(.872+j*.248),3.526,-3.711),.132,.049+j*.045,.032,brass)
 cube(V(0,3.339,-3.806),1.448,.146,.202,lit)
 for j in range(9):cube(V((j-4)*.177,3.339,-3.802),.023,.17,.23,old)
 for s in sides:
  cube(V(s*4.7,1.96,-8),.26,3.929,8,'3e7069')
  for j in range(19):
   y=.104+.203*j
   cube(V(4.842*s,y,-8),.05,.199,8.007,verd[(j+s)%7])
   if s==1:cube(V(0,y,-12.112),9.612,.198,.047,verd[(j*2)%7])
  for z in (-11.967,-9.28,-6.7,-4.047):
   cube(V(s*4.867,1.912,z),.113,3.817,.154,oak)
   cube(V(s*4.882,.277,z),.147,.555,.194,ink)
   for y in [.538,3.39]:cube(V(s*4.885,y,z),.154,.061,.205,brass)
  for y in [.245,1.132,3.472]:
   cube(V(s*4.881,y,-8),.071,.126,8.018,oak)
   if s==1:cube(V(0,y,-12.159),9.629,.113,.084,oak)
  cube(V(s*3.35,.51,-4),2.76,1.02,.22,blue)
  cube(V(s*3.35,3.37,-4),2.76,1.05,.22,blue)
  cube(V(s*2,1.95,-4),.18,3.904,.3,oak)
  cube(V(s*2,.289,-4),.184,.58,.332,ink)
  cube(V(s*2,.566,-4),.191,.101,.34,brass)
  for j in range(12):
   x=(2.199+.218*j)*s
   cube(V(x,.504,-3.873),.212,.908,.052,verd[j%7])
   cube(V(x,3.363,-3.879),.211,.957,.059,verd[(j+2)%7])
  for h in [.14,1.006,2.85,3.815]:
   cube(V(3.392*s,h,-4),2.609,.099,.333,oak)
   cube(V(3.392*s,h+.029,-3.831),2.614,.031,.026,copper)
  for x in [3.4,4.653]:
   cube(V(x*s,1.949,-4),.083,1.795,.137,oak)
   cube(V(x*s,1.949,-3.918),.041,1.791,.034,brass)
  cube(V(s*3.394,2.432,-4),2.57,.058,.11,old)
  for j in range(3):cube(V(s*(2.759+.635*j),2.635,-3.986),.035,.371,.043,brass)
  p=V(s*2.24,0,-3.75)
  turned(p,[(0,.128,None),(.178,.114,ink),(.27,.078,brass),(1.96,.055,blue),(2.05,.088,brass),(2.105,.148,ink),(2.529,.166,lit),(2.57,.192,old),(2.603,.254,green),(2.706,.076,blue),(2.751,.021,brass)],10)
  for j in range(5):
   d=X*cos(j*tau/5)+Z*sin(j*tau/5)
   rod(p+Y*2.08+d*.149,p+Y*2.562+d*.177,.014,old,5)
 finish('Yera - painted watch room',V(0,2,-8),Windbreak=2,Window_sill=2,Window_head=2,Door_jamb=2,Glazing_bar=2,Ceiling=1,Porch_lintel=1,Porch_light=1,Chart_wall=1,Chart=1,Chart_hood=1,Chart_light=1,Lamp_standard=2,Porcelain_shade=2,Rain_cap=2)
def interior():
 begin()
 # Lockers under the existing hydrophones. The center Reedphone is a prefab.
 cube(V(-3.30,.46,-4.80),2.464,.872,1.244,soot)
 cube(V(-3.30,.897,-4.8),2.50,.086,1.297,wood[1])
 cube(V(-3.30,.864,-5.455),2.469,.019,.023,brass)
 for j in range(3):
  x=-4.1+.77*j
  for k in range(2):
   q=V(x,.298+k*.345,-5.439)
   cube(q,.737,.317,.061,wood[(j+k)%6])
   cube(q-Z*.041,.66,.244,.029,blue)
   cube(q-Z*.07,.208,.077,.058,brass)
   cube(q-Z*.104,.16,.048,.014,shell)
  if j==1:continue
  p=V(x,1.21,-4.64)
  cube(p,.715,.626,.443,ink)
  cube(p-Z*.231,.663,.57,.029,green)
  disc(V(x,1.22,-4.9),Z,.218,.089,old,26)
  for d in sides:
   cube(p+X*.337*d,.05,.64,.456,oak)
   for h in [-.203,0,.203]:
    v=p+V(.274*d,h,-.259)
    disc(v,Z,.043,.041,brass if h else brick,10)
    disc(v-Z*.027,Z,.021,.028,pale,8)
  for n in range(6):cube(p+V(0,(n-2.5)*.066,.23),.44,.026,.021,iron)
 # Watch book, cups and existing pencil sit 4 mm above the original wood top.
 p=V(2.2,0,-9)
 for j in range(5):cube(p+Y*.731+Z*((j-2)*.24),1.6,.098,.238,wood[j])
 cube(p+Y*.352,1.462,.684,1.099,soot)
 for u in [-X,X]:
  for k in range(4):
   q=p+u*.737+Y*(.169+.141*k)
   cube(q,.064,.128,1.012,wood[k])
   cube(q+u*.039,.028,.104,.89,blue)
   for s in sides:
    disc(q+u*.057+Z*(s*.305),X,.032,.034,old,8)
    disc(q+u*.094+Z*(s*.305),X,.023,.052,brass,8)
 for s in sides:
  cube(p+Z*s*.558+Y*.366,1.416,.535,.042,oak)
  for k in range(6):cube(p+Z*s*.581+Y*.367+X*((k-2.5)*.216),.207,.461,.029,wood[k])
  cube(p+Z*s*.602+Y*.713,1.573,.017,.013,brass)
 # Seating on the original footprints, including the existing indoor cushions.
 for o,u,width in [(V(3.9,0,-8.4),Z,4),(V(2.88,0,-11.26),X,2.41),(V(4.5,0,2.17),Z,1.97)]:
  d=u.cross(Y)
  for j in range(4):box(o+Y*.419+d*(.18*j-.27),u*width*.5,Y*.071,d*.088,wood[(j+1)%6])
  for j in range(3):box(o-d*.32+Y*(.584+.185*j),u*width*.5,Y*.088,d*.058,wood[j])
  for s in sides:
   a=o+u*s*(width*.5-.27)
   box(a+Y*.18,u*.087,Y*.177,d*.292,ink)
   box(a+Y*.142,u*.095,Y*.038,d*.304,brass)
   box(a-d*.337+Y*.69,u*.053,Y*.346,d*.068,oak)
   for j in range(3):disc(a-d*.256+Y*(.583+.185*j),d,.023,.042,brass,6)
 # Keeper's folded salt-striped oilcloth on the back bench, with loose tassels.
 o=V(2.568,0,-11.26)
 for j in range(3):cube(o+Y*(.514+j*.049),.815+.027*sin(j*4),.051,.498+.028*cos(j*3),[brick,clay,'ba4e27'][j])
 for j in range(21):
  x=(j-10)*.038
  path([o+V(x,.633,.223),o+V(x,.616,.302),o+V(x,.606,.344),o+V(x,.559,.39),o+V(x,.333+.034*cos(j*2),.416)],.022,pale if j in [2,4,16,18] else clay,5)
  if j%2==0:rod(o+V(x,.333+.034*cos(j*2),.416),o+V(x+.015,.213+.022*sin(j),.423),.012,brass,5)
 finish('Yera - handover and receiver cases',V(0,1,-8),Hydrophone_console=1,Receiver=2,Station_dial=2,Watch_table=1,Seat=3,Leg=6,Backrest=3)
def gauge():
 begin()
 o=V(-4,0,1.8)
 turned(o,[(0,.487,None),(.144,.469,ink),(.2,.397,old),(.343,.346,blue),(.39,.341,brass),(.506,.247,old),(2.112,.249,blue),(2.16,.321,brass),(2.228,.321,copper),(2.288,.261,brass),(2.706,.279,old),(2.85,.39,brass)],18)
 for j in range(10):
  a=o+Y*(.566+.155*j)
  for s in sides:cube(a+Z*.247*s,.137 if j%2 else .308,.034,.019,pale if j<8 else clay)
 # Continuous swept curved fork shoulders and striped shoulders. Upper tips align to originals.
 rings=[]
 for i in range(25):
  a=pi*i/24
  d=X*cos(a)-Y*sin(a)
  q=o+Y*3.883+d*1.102
  rings.append(circle(q,d,Z,.237+.058*sin(a)**6,14))
 for s in sides:
  t=o+X*s*1.102
  for h,r in [(4.08,.23),(6.79,.21),(6.88,.226),(6.932,.227),(7.007,.226),(7.326,.211),(7.478,.185),(7.544,.097)]:
   ring=circle(t+Y*h,X*s,Z,r,14)
   if s==1:rings.insert(0,ring)
   else:rings.append(ring)
  for j in range(3):disc(t+Y*(6.524+.077*j),Y,.218,.044,green,14)
  disc(t+Y*7.542,Y,.103,.017,old,14)
 for i,(a,b) in enumerate(pairwise(rings)):
  for k in range(14):
   c=[old,brass,brass,gold,brass,copper,old,'826037','ab753d',brass,gold,brass,'b98746','ac7039'][k]
   if i in [3,5,34,36]:c=blue
   face(c,a[k],b[k],b[k+1],a[k+1])
 for s in sides:clock(o+Y*2.717+Z*s*.245,Z*s,.354)
 # A flat braided hawser around the foot of the mooring bitt.
 p=V(-2.8,0,2)
 turned(p,[(0,.337,None),(.144,.328,ink),(.179,.306,brass),(.74,.239,blue),(.802,.276,brass),(.912,.29,brick),(.975,.33,old),(1.018,.281,brass),(1.043,.001,pale)],18)
 path([p+V(.32*cos(j*pi/9),.157+j*.004,.32*sin(j*pi/9))for j in range(75)],.039,'d2a26b',5)
 finish('Yera - brass sounding fork',V(-4,3,2),Tine=2,Tuning_stem=1,Tuning_yoke=1,Mooring_buoy=1)
def pier():
 begin()
 import re
 def vec(row):return V(*map(float,re.findall(r': ([-.0-9]+)',row)))
 for group,label,obj,rid,active,col,mesh,pos,scale,rot in source:
  if active!='1':continue
  o=vec(pos)-Z*7
  if label=='Stanchion':
   if dist(o,V(-5.85,.52,-2.506))<.05:continue # Spatfall iron gate post here
   p=o-Y*.52
   turned(p,[(0,.119,None),(.127,.114,ink),(.193,.067,old),(.856,.057,blue),(.887,.079,brass),(1.04,.079,ink),(1.113,.098,old),(1.154,.042,brass),(1.16,.001,gold)],8)
  if label.endswith('Handrail') or label.endswith('Rail infill'):
   d=X if abs(vec(rot)[1])>.1 else Z
   h=vec(scale)[2]*.5
   top=label.endswith('Handrail')
   rod(o-d*h,o+d*h,.061 if top else .037,teak if top else iron,8)
   if top:
    for s in sides:disc(o+d*s*(h-.149),d,.067,.118,brass,8)
  if label=='Pier':
   p=V(o[0],0,o[2])
   turned(p,[(-2,.224,None),(-.781,.255,iron),(-.527,.263,blue),(-.493,.267,old),(-.32,.24,oak),(-.24,.266,ink)],10)
 for s in sides:
  cube(V(s*5.832,-.346,-4.5),.253,.286,16.971,oak)
  cube(V(s*5.967,-.166,-4.5),.121,.156,16.956,blue)
  cube(V(0,-.361,-4.5+8.404*s),11.414,.246,.206,soot)
 for z in [-12,-7,-2,3]:
  cube(V(0,-.426,z),11.806,.239,.25,oak)
  for s in sides:beam(V(4.7*s,-1.258,z),V(5.802*s,-.401,z),.144,.179,wood[1])
 finish('Yera - rails and tide piles',V(0,0,-4),Pier=8,Stanchion=24,Handrail=7,Rail_infill=7,Spatfall_Handrail=1,Spatfall_Rail_infill=1)
def keeper():
 begin()
 # Oilskin by the window, on the clear section between the charts and the door.
 p=V(4.268,0,-4.941)
 sun='eea231'; saff='ce6a1b'; seam='884017'; lining='572f23'
 cube(p+V(.246,2.241,0),.126,.134,.987,oak)
 for j in [-1,0,1]:
  q=p+V(.219,2.24,j*.366)
  path([q,q-X*.135,q-X*.162+Y*.066],.026,brass)
  disc(q-X*.008,X,.046,.04,old,8)
 path([p+V(.061,2.102,0),p+V(.066,2.28,0),p+V(.081,2.301,.043),p+V(.094,2.225,.046)],.013,oak)
 # Cloth widths along the shoulder taper, across the front gathering at the hem.
 def cut(y,r,d,a,fl=0):
  crease=.009*cos(7*a+.74*y)+(.012+.011*fl)*sin(12*a-.68*y)+.023*fl*sin(a*5)
  return p+V(.035+(d+crease)*cos(a),y+fl*.034*sin(a*4+.61),r*sin(a)+crease*.65)
 rings=[(.666,.32,.141,1),(.722,.318,.142,.92),(1.053,.31,.125,.62),(1.445,.274,.114,.34),(1.69,.259,.121,.24),(1.91,.308,.132,.15),(1.981,.251,.127,.08),(2.066,.134,.096,0),(2.148,.113,.086,0)]
 angles=steps(40)
 for j,(a,b) in enumerate(pairwise(rings)):
  for n,(v,w) in enumerate(pairwise(angles)):
   c=([saff,'da781e','e88c27',sun,'f6a92d','f29f23',sun,'df8421'][(n*3+n//3)%8] if j else seam)
   if n in [19,20]:c='b96417'
   face(c,cut(*a[:3],v,a[3]),cut(*a[:3],w,a[3]),cut(*b[:3],w,b[3]),cut(*b[:3],v,b[3]))
 for j in range(7):
  y=.799+j*.176
  a,b=next((a,b)for a,b in pairwise(rings)if a[0]<=y<=b[0])
  h=(y-a[0])/(b[0]-a[0])
  q=cut(*[a[i]*(1-h)+b[i]*h for i in range(3)],pi,a[3]*(1-h)+b[3]*h)
  disc(q-X*.01,X,.022,.033,old,8)
 for s in sides:
  a=p+V(.026,1.933,s*.234)
  b=p+V(-.019,1.504,s*.331)
  c=p+V(-.096,1.054,s*.374)
  frustum(a,b,.102,.084,sun,10)
  frustum(b+Y*.027,c,.091,.073,'e38422',10)
  for dist0,col in [(.101,pale),(.056,saff),(.01,seam)]:
   disc(c+Y*dist0,(b-c).unit(),.081,.045,col,10)
  path([p+V(-.087,1.31,s*.122),p+V(-.046,1.222,s*.235)],.018,seam,6)
  path([p+V(-.064,2.042,s*.119),p+V(-.128,1.896,s*.064),p+V(-.12,1.776,0)],.014,pale,6)
 # Hood folded back over the hook, with a dark gap inside.
 for j,(a,b) in enumerate(pairwise(steps(24))):
  def hood(t,f):
   return p+V(.033-.129*f+.094*cos(t)*(1-f),2.148+.101*f+(.078+.05*f)*cos(t),(.117+.023*f)*sin(t))
  face(saff if j%4 else sun,hood(a,0),hood(b,0),hood(b,1),hood(a,1))
  face(lining,hood(a,1)+X*.003,hood(b,1)+X*.003,p+V(.014,2.233,0))
 path([hood(t,1)for t in steps(24)],.012,sun,5)
 # Boot soles, vamps and open welts.
 for s in sides:
  o=p+V(.041*s,0,.103*s)
  def boot(y,r,w,h):
   return circle(o+Y*y-X*h,X*r,-Z*w,1,12)
  outlines=[(.001,.171,.082,.068),(.047,.172,.081,.067),(.109,.155,.082,.066),(.163,.098,.077,.015),(.334,.083,.071,0),(.376,.087,.074,0),(.385,.074,.063,0),(.263,.068,.057,0)]
  for j,(a,b) in enumerate(pairwise(outlines)):
   strip(boot(*b),boot(*a),[soot,ink,iron,blue,brass,old,ink][j])
  disc(o+Y*.264,Y,.063,.008,soot,10)
 finish('Yera - oilskin and sea boots',p)
def mural():
 begin()
 # The rear bargeboard gets a relief of the wetland egret. All layers sit
 # inside the depth of the existing sill, away from the narrow service walk.
 p=V(0,2.34,-12.144)
 def point(a,f):return p+V(a[0],a[1],-f)
 def line(c,r,pts,f=.026):path([point(v,f)for v in pts],r,c,5)
 def fan(c,cen,pts,f):
  for a,b in pairwise(pts+[pts[0]]):
   v=[point(k,f)for k in [cen,a,b]]
   if (v[1]-v[0]).cross(v[2]-v[0])[2]<0:v.reverse()
   face(c,*v)
 disc(p+V(.35,.187,-.006),Z,.761,.009,brick,48)
 for j in range(7):
  y=-.74-.064*j
  for s in sides:line('77ac98' if j%2 else brass,.015,[(s*(.69+.144*(j%3)+.163*i),y+.032*sin(i*.83+j)) for i in range(19-j)],.014)
 for s in sides:
  for j in range(9):
   x=(2.851+.154*j)*s
   y=-.341+.761*sin(j*.45)+.064*cos(j*3)
   line('80ab93',.015,[(x,-.834),(x-.071*s,y*.51-.364),(x-.115*s,y)],.019)
   line(old if j%2 else brass,.041,[(x-.115*s,y-.093),(x-.129*s,y+.099)],.022)
   fan(green,(x+.059*s,-.551),[(x,-.742),(x+.221*s,-.09+.165*cos(j)),(x+.121*s,-.55)],.024)
 for j in [-1,1]:
  line(gold,.021,[(j*.138,-.163),(j*.16,-.501),(j*.187,-.865),(j*.199-.13,-.89)],.026)
 fan(pale,(0,-.076),[(-.535,.02),(-.406,.118),(-.195,.184),(.291,.233),(.767,.089),(.363,-.182),(.141,-.281),(-.296,-.232)],.03)
 # Neck and head.
 for j in range(18):
  def neck(t):
   return point((-.394+.184*sin(t*5.2),.009+.679*t),.033)
  a=neck(j/18);b=neck((j+1)/18);r=X*(.115-.066*j/18);t=X*(.115-.066*(j+1)/18)
  face(pale,a-r,a+r,b+t,b-t)
 disc(point((-.605,.671),.046),Z,.104,.031,shell,16)
 disc(point((-.63,.702),.071),Z,.028,.021,ink,10)
 fan(brass,(-.796,.659),[(-1.174,.643),(-.672,.707),(-.682,.619)],.053)
 # Primary feathers overlap in a fan angled with the tide.
 for j in range(8):
  a=j/7;tip=(.616+1.257*a,.926-.712*a*a)
  fan([shell,'a8d2bd',pale,'c8ceb0'][j%4],(.33+.24*a,.345-.31*a),[(-.188,.02),(.228,.518-.34*a),tip,(.579,.088-.158*a)],.053+.003*j)
 for j in range(2):
  x=-1.84-.48*j;y=.175+.251*j
  line(gold,.019,[(x-.342,y+.135),(x-.128,y+.113),(x,y),(x+.167,y+.131),(x+.278,y+.16)],.039)
 # Circular louver covers set into the painted side bays.
 for s in sides:
  for j in range(3):
   q=V(s*4.865,2.281,-10.623+2.626*j)
   for d,r,c in [(0,.677,oak),(.014,.645,old),(.028,.597,blue),(.04,.564,ink)]:disc(q+X*d*s,X,r,.015,c,24)
   for k in range(-4,5):
    y=k*.111
    cube(q+V(s*.051,y,0),.029,.069,2*sqrt(.291-y*y),verd[(k+j)%7])
   for k in range(8):
    a=tau*k/8
    disc(q+V(.031*s,.622*cos(a),.622*sin(a)),X,.027,.026,brass,6)
 finish('Yera - heron panel and louvers',V(0,2,-9))

def export():
 rows=[]
 for group,label,obj,rid,active,col,*rest in source:
  if active=='1' and label in hidden:rows.append((hidden[label][0],label,obj,rid,col))
  elif active=='1':assert label=='Station deck',label
 for label,(_,cnt) in hidden.items():assert sum(r[1]==label for r in rows)==cnt,label
 assert sum(r[6]for r in models)<45000
 print('triangles',sum(r[6]for r in models),'hide',len(rows),'colliders retained',sum(r[4]=='True'for r in rows))
 for file,items in [('Hide',rows),('Models',models)]:
  (home/(file+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in items),encoding='utf8')
if __name__=='__main__':
 roof();house();interior();gauge();pier();keeper();mural();export()


