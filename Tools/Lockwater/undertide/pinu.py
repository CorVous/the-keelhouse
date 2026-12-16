"""Pinu. Visual replacements for original Lockwater Undertide only. Run python -B pinu.py."""
from pathlib import Path
import sys,hashlib,re
sys.dont_write_bytecode=True
home=Path(__file__).resolve().parent
source=home.parent/'lockwater'
sys.path.insert(0,str(source))
from meshkit import *
import meshkit as geo
group="Undertide - pipe walk and angler's garden"
datum=V(40,0,46)
def vec(s):return V(*map(float,re.findall(r': ([-.0-9]+)',s)))
rows={}
for line in (source/'original.tsv').read_text(encoding='utf8').splitlines():
 g,l,oid,rid,on,col,mesh,pos,scale,rot=line.split('\t')
 if g=='Nightjar - Lockwater' and l==group:
  assert oid=='1361995317' and vec(pos)==datum and vec(rot)==V(0,0,0,1) and vec(scale)==V(1,1,1)
 if g==group and on=='1': rows.setdefault(l,[]).append((oid,rid,col,datum+vec(pos),vec(scale)))
models=[];hidden=[]
def begin():geo.verts=[];geo.tris=[];geo.lookup={}
def end(title,o,labels):
 name='Pinu - '+title
 vv=[]
 for raw in geo.verts:
  p=V(*struct.unpack_from('<3f',raw))-o
  vv.append(struct.pack('<3f',*p)+raw[12:])
 assert len(vv)<65535
 for tri in geo.tris:
  a,b,c=[V(*struct.unpack_from('<3f',vv[i]))for i in tri]
  n=(c-a).cross(b-a)
  assert n.dot(n)>1e-16,(a,b,c)
 data=b''.join(vv)+b''.join(struct.pack('<3H',*tri) for tri in geo.tris)
 (home/(name+'.bin')).write_bytes(data)
 print(name,len(vv),len(geo.tris))
 models.append((name,'Body',*o,len(vv),len(geo.tris),hashlib.sha256(data).hexdigest()))
 for label in labels.split('|') if labels else []:
  for a,b,c,*_ in rows[label]:hidden.append((name,label,a,b,c))
def export():
 assert len(hidden)==len({r[3] for r in hidden})==sum(map(len,rows.values()))
 for key,items in [('Hide',hidden),('Models',models)]:
  (home/(key+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in items),encoding='utf8')
 print('total',len(hidden),'hidden',sum(r[4]=='True'for r in hidden),'colliders kept',sum(m[6]for m in models),'triangles')
def path(pts,r,c,n=5):
 for a,b in pairwise(pts):rod(a,b,r,c,n,False)
def disc(p,d,r,t,c,n=10):rod(p-d*t*.5,p+d*t*.5,r,c,n)
def lathe(o,profile,n=10,u=Y):
 for (a,r,_),(b,s,c) in pairwise(profile):
  frustum(o+u*a,o+u*b,r,s,c,n,False)
def beam(a,b,w,h,c,ref=Z):
 d=b-a;u=ref.cross(d).unit()
 box((a+b)/2,u*w*.5,d.cross(u).unit()*h*.5,d*.5,c)
def bandring(p,d,r,t,c,n=12):
 u=d.cross(X if abs(d[0])<.8 else Z).unit()
 path(circle(p,u,d.cross(u),r,n),t,c,5)
old='935c37';brick='9f3924';blue='194f55'; sky='42998d'; deep='132f37'; teal='357b70'; aqua='83cfb7'; gold='edbd6d'; brass='cc914d'; bronze='91633c'; rust='914628'; clay='ba522a'; lemon='ffd98005'; pearl='ffebc6'; glow='96ecd305'; woven='c28c56'; soot='412f29'
planks=['865339','986346','88513a','85513b','96573c','905944','774832']
stone=['596061','616764','626968','556263','656c68']
def deck():
 begin()
 def floor(a,b,w,count,colors):
  d=b-a;v=d.unit();u=Y.cross(v).unit();n=v.cross(u)
  box((a+b)/2-n*.18,u*(w*.5-.003),n*.139,d*.49987,soot)
  for j in range(count):
   q=a+d*((j+.5)/count)
   box(q-n*.028,u*(w*.5-.007),n*.028,d*((.5-.004*count/dist(a,b))/count),colors[(j*3+j//4)%len(colors)])
  for s in sides:
   box((a+b)/2+u*s*(w*.5-.097)+n*.003,u*.061,n*.005,d*.4997,brass)
 floor(V(24,0,46),V(37,0,46),4,42,planks)
 floor(V(39,0,50),V(39,0,65),4,49,planks)
 floor(V(41,.02,38.8),V(41,.02,41),1.58,10,planks)
 floor(V(45,0,45.5),V(46,0,45.5),5,4,stone)
 floor(V(46,0,45.5),V(62,5,45.5),4.38,55,planks)
 # Stone paved landing surrounding a worn timber footing at the ledge.
 cube(V(41,-.185,45.5),7.994,.267,8.993,iron)
 for j in range(12):
  left=37
  for i in range(6):
   right=min(45,left+(1.6 if i>0 else 1.6-(.8 if j%2 else 0)))
   if right<=left:break
   cube(V((left+right)/2,-.033,41.375+.75*j),right-left-.013,.066,.737,stone[(i*3+j*2+j//2)%5])
   left=right
 for s in sides:
  cube(V(41,-.172,45.5+4.496*s),7.991,.187,.039,oak)
  for z in [39.071,40.717]:
   p=V(41+.651*s,0,z)
   rod(p-Y*1.366,p+Y*.171,.092,oak)
   disc(p+Y*.126,Y,.098,.076,bronze)
 for _,__,___,p,k in rows['Ramp pier']:
  x,y,z=k
  cube(p,x-.008,y,z-.009,blue)
  for s in sides:
   cube(p+Z*s*1.897,.524,y-.106,.073,oak)
   cube(p+Z*s*1.942+Y*(.5*y-.235),.413,.168,.036,bronze)
 # Enameled fish compass in the landing paving, marking the turning to the sluices.
 p=V(40.47,.001,46.317)
 disc(p,Y,1.047,.009,brass,48)
 disc(p+Y*.004,Y,1.015,.007,blue,48)
 disc(p+Y*.008,Y,.831,.006,deep,48)
 for j in range(32):
  d=V(cos(j*pi/16),0,sin(j*pi/16));u=d.cross(Y)
  box(p+Y*.009+d*.921,u*.017,Y*.004,d*(.079 if j%4==0 else .035),gold if j%4==0 else bronze)
 for j in range(3):
  d=V(cos(j*tau/3),0,sin(j*tau/3));u=Y.cross(d)
  q=p+d*.391+Y*.014
  def fish(i,a):
   return q+u*(i*.079-.379)+d*(.145*sin(i*pi/9)*a+.061*cos(i*.625))
  for i in range(9):
   for k in sides:
    a=fish(i,0);b=fish(i+1,0);c=fish(i+1,k);e=fish(i,k)
    col=(aqua,pearl,brass)[j] if k==1 else (sky,brass,clay)[j]
    if i>0:face(col,*((a,b,e) if k==1 else (e,b,a)))
    if i<8:face(col,*((e,b,c) if k==1 else (c,b,e)))
  r=fish(9,0)
  face(brass,r,r+u*.15-d*.097,r+u*.14+d*.085)
  disc(fish(2,0)+Y*.004,Y,.026,.006,ink,8)
 end('inspection boards and incline',V(42,1,47),"Inspection walk|North walk|Angler's ledge|Promenade|Edge stripe|Ramp landing|Ramp pier|Rod rest")
def frame():
 begin()
 # Grounding straps and girder shoes. Support tops terminate at the underside of the rebuilt quays.
 for _,__,___,p,k in rows['Pile']:
  a=V(p[0],0,p[2]);x,y,z=a
  cube(a+Y*.014,1.218,1.737,1.218,stone[round(x+z)%5])
  cube(a+Y*.476,1.249,.129,1.249,'b1b29b')
  cube(a+Y*.873,1.23,.116,1.23,'706d62')
  cube(a+Y*2.5,.549,3.2,.548,blue)
  cube(a+Y*1.049,.7,.24,.702,ink)
  cube(a+Y*1.188,.597,.076,.597,bronze)
  cube(a+Y*3.871,.709,.231,.685,oak)
  cube(a+Y*3.735,.592,.078,.594,brass)
  for s in sides:
   beam(a+V(.224*s,3.082,0),a+V(s*(.871 if (x==25 and s<0) or (x==67 and s>0) else 1.144),4.021,0),.155,.19,rust)
  if x in (25,31,43) and z in (40,49,56,63):
   for s in sides:
    for h in [1.059,3.88]:disc(a+V(0,h,s*.35),Z,.064,.046,brass,6)
 for _,__,___,p,k in rows['Floor girder']:
  cube(p,43.991,.553,.619,soot)
  for h in [-.246,.176]:
   cube(p+Y*h,43.993,.091,.663,oak)
  for j in range(8):
   x=25+6*j
   if x!=37:cube(V(x,4.215,p[2]),.546,.444,.681,blue)
 end('salt boots and knees',V(46,2,51),'Tide footing|Pile|Salt line|Floor girder')
def ways():
 begin()
 # West joins both Mero posts, including the existing corner post at 23.91,48.
 for _,__,___,p,k in rows['Stanchion']:
  a=p-Y*.52
  if abs(a[0]-24)<.01:continue
  lathe(a,[(0,.093,None),(.126,.087,iron),(.171,.058,bronze),(.918,.047,blue),(.96,.074,brass),(1.044,.068,ink),(1.104,.059,bronze),(1.128,.012,brass)],7)
 for start,stop in [((24,0,44.1),(36,0,44.1)),((23.91,0,47.9),(35,0,47.9)),((37.1,0,50),(37.1,0,64)),((40.9,0,50),(40.9,0,64)),((46,0,43.43),(62,5,43.43)),((46,0,47.57),(62,5,47.57))]:
  a=V(*start);b=V(*stop)
  if a[0]<24:
   for h,r,c in [(.42,.034,iron),(1.04,.053,teak)]:rod(a+Y*h,a+Y*h+Z*.114,r,c,8)
  for h,r,c in [(.42,.034,iron),(1.04,.053,teak),(.952,.02,bronze)]:
   rod(a+Y*h,b+Y*h,r,c,8)
  for j in range(ceil(dist(a,b)/2.6)):
   n=ceil(dist(a,b)/2.6)
   p=a+(b-a)*((j+.5)/n)+Y*1.04
   disc(p,(b-a).unit(),.058,.175,brass if j%2 else teal,8)
 for _,__,___,p,k in rows['Lamp standard']:
  a=V(p[0],0,p[2])
  lathe(a,[(0,.126,None),(.214,.102,ink),(.324,.072,brass),(1.886,.057,blue),(1.97,.099,bronze),(2.066,.117,ink),(2.208,.175,lemon),(2.476,.18,lemon),(2.56,.147,lemon),(2.603,.247,bronze),(2.711,.083,teal),(2.76,.012,brass)],10)
  for j in range(4):
   d=X*cos(pi*j/2)+Z*sin(pi*j/2)
   path([a+Y*y+d*r for y,r in [(2.05,.118),(2.21,.183),(2.551,.183),(2.6,.156)]],.017,bronze,5)
 end('lantern walk',V(41,1,48),'Stanchion|Handrail|Rail infill|Lamp standard|Rain cap|Porcelain shade')
def net():
 begin()
 # A tidal square dip net. The catch pocket sits under the real waterline
 # at -0.65 m while floats mark the four corners and an arched rattan frame.
 centre=V(37.45,0,38.413)
 def knot(t,u):
  return centre+V(1.53*t,-.808+.437*(t*t+u*u)+.026*sin(6*t+3*u),1.53*u)
 for i in range(17):
  v=(i-8)/8
  for d in [0,1]:
   pts=[knot(v,t/6) if d else knot(t/6,v) for t in range(-6,7)]
   path(pts,.023 if i in (0,16) else .008,(woven if i in (0,16) else '528177'),4)
  if i%4==2:
   for s in sides:
    q=knot(s,v)
    lathe(q,[(-.071,.013,None),(-.034,.064,old),(.047,.061,pearl),(.084,.016,clay)],7)
 hub=centre+Y*1.615
 for s in sides:
  for t in sides:
   q=knot(s,t)
   def bow(j):
    v=j/9
    return hub+(q-hub)*v+Y*.411*sin(pi*v)
   path([bow(j)for j in range(10)],.031,woven if s==1 else brass,6)
   for j in [2,5,8]:disc(bow(j),(bow(j+1)-bow(j-1)).unit(),.037,.116,rust,7)
   disc(q,Y,.089,.081,old,8)
   rod(hub+Y*.254,bow(5),.014,ink,5,False)
 lathe(hub,[(-.145,.054,None),(-.084,.137,old),(.083,.129,blue),(.16,.067,brass),(.32,.052,ink)],10)
 # Built against the south edge. The two cheeks pin the pivot through an iron saddle.
 foot=V(37.45,0,40.813)
 for s in sides:
  q=foot+X*s*.224
  rod(q-Y*1.42,q+Y*3.437,.102,oak,9)
  for h in [-.18,.353,1.46,2.755,3.21]:disc(q+Y*h,Y,.115,.107,brass if h>2 else teal,8)
  beam(q+Y*.021+Z*.111,q+Y*.032+Z*.319,.196,.172,iron,X)
  beam(q+Y*1.834,q+V(0,2.961,-1.29),.112,.134,teak,X)
  beam(q+Y*3.06+Z*.462,q+Y*3.218-Z*2.656,.175,.137,oak,X)
  for j in range(5):cube(q+V(0,3.073+.032*j,.253-.65*j),.168,.214,.083,bronze)
  for h in [2.971,3.258]:disc(q+Y*h+X*s*.095,X,.056,.065,brass,6)
 # Sheave and hoist line drop to the bound central knot.
 pulley=centre+Y*3.202
 disc(pulley,X,.209,.239,ink,16)
 for s in sides:disc(pulley+X*s*.134,X,.246,.05,brass,16)
 disc(pulley,X,.065,.794,bronze,9)
 q=foot+Y*1.003
 disc(q,X,.217,.442,iron,14)
 for j in range(7):disc(q+X*((j-3)*.043),X,.246,.037,woven,12)
 for s in sides:disc(q+X*s*.192,X,.294,.059,teal,14)
 disc(q,X,.074,.86,brass,10)
 path([hub+Y*.26,pulley-Z*.212,pulley+V(0,.174,-.139),pulley+Y*.217,foot+Y*3.421,foot+V(0,3.213,.206),q+Z*.242],.026,woven,7)
 disc(foot+Y*3.235,X,.166,.329,bronze)
 p=q+X*.417
 beam(p,p+V(0,.243,.177),.069,.049,brass,X)
 disc(p+V(.079,.243,.177),X,.052,.223,oak,10)
 # Two lines of hand-knotted floats and dyed cloth offcuts under the south girder.
 def rope(t):
  return V(37.592+5.389*t,3.48-.594*sin(pi*t),40.348)
 rod(rope(0)-Y*.281,rope(0)+Y*.054,.044,bronze)
 rod(rope(0)-Y*.236,foot+V(.224,3.244,0),.051,brass)
 rod(rope(1)-Z*.174,rope(1)+Z*.059,.041,brass)
 path([rope(j/22)for j in range(23)],.021,woven)
 for j in range(9):
  s=(j+1)/10
  q=rope(s)
  size=.211+.163*(1+sin(j*2.356))
  if j%3:
   profile=[(-.21,.041,None),(-.17,.096,teal),(-.122,.133,bronze),(.081,.139,lemon if j%2 else glow),(.149,.116,old),(.21,.059,blue)]
   lathe(q-Y*(size*.47),profile,8)
   rod(q,q-Y*(size*.47-.1),.013,woven,5)
  else:
   for k in range(4):
    def fabric(v,f):
     return rope(s+(v-2)*.017)+V(.081*f,-size*f*(1-.06*v),.071*f*sin(v*1.7+j))
    pts=[fabric(k,0),fabric(k+1,0),fabric(k+1,1),fabric(k,1)]
    face(pearl if k==1 else clay,*pts)
 end('four bow lift net',V(38,1,40),'')
def seat():
 begin()
 # Split bamboo rod, bound ferrules, ceramic guides, cork handle and brass reel.
 start=V(39.9,.19,42.6);tip=V(40.48,1.57,38.5)
 d=(tip-start).unit()
 u=Y.cross(d).unit();v=d.cross(u)
 def pole(t):return start+(tip-start)*t+Y*.164*sin(t*pi)
 for j in range(12):
  a=j/12;b=(j+1)/12
  frustum(pole(a),pole(b),.034-.021*a,.034-.021*b,woven,7,False)
  disc(pole(a),(pole(b)-pole(a)).unit(),.039-.02*a,.057,teal if j%3 else brick,7)
 for j in range(8):disc(pole(j*.015),d,.049,.071,bronze if j in [0,5,7] else 'dcb677',9)
 reel=pole(.101)-v*.119
 disc(reel,u,.091,.093,ink,14)
 for s in sides:disc(reel+u*s*.055,u,.126,.027,brass,14)
 rod(reel,pole(.103),.033,bronze)
 disc(reel+u*.087+v*.081,u,.019,.087,oak,7)
 guide=[reel+d*.094]
 for t in [.185,.421,.628,.792,.916,.999]:
  q=pole(t)-v*(.064-.026*t)
  bandring(q,d,.033,.007,brass,9)
  rod(q+v*.03,pole(t),.009,bronze,5,False)
  guide.append(q)
 path(guide+[V(40.48,-.703,38.5)],.006,'b3dbb5',5)
 lathe(V(40.48,-.538,38.5),[(-.18,.01,None),(-.081,.053,teal),(.004,.061,pearl),(.054,.036,clay),(.171,.013,lemon)],9)
 for t in [.016,.283]:
  q=pole(t)
  p=V(q[0],.003,q[2])
  rod(p,q-Y*.055,.034,iron,7)
  for s in sides:rod(q-Y*.088,q+u*.072*s+Y*.051,.019,brass,6)
  disc(p+Y*.021,Y,.088,.042,iron)
 # Seat and ebonized battens face the water, with a creel sheltered under one end.
 p=V(41,0,43.74)
 for s in sides:
  a=p+X*s*.75
  cube(a+Y*.158,.173,.314,.584,deep)
  cube(a+Y*.124,.181,.064,.601,brass)
  cube(a+Y*.697+Z*.347,.094,.69,.113,oak)
 for j in range(4):
  cube(p+V(0,.408,j*.18-.27),2.036,.164,.174,planks[j])
  if j<3:
   cube(p+V(0,.58+.187*j,.321),2.04,.178,.119,planks[j+1])
   for s in sides:disc(p+V(.75*s,.58+.187*j,.255),Z,.019,.019,brass,6)
 # Rope-bound creel with slats and a sprung handle.
 q=p+X*.285
 lathe(q,[(.008,.159,None),(.101,.199,bronze),(.226,.193,woven),(.239,.151,teak),(.259,.14,old),(.253,.001,ink)],12)
 for j in range(4):disc(q+Y*(.059+.052*j),Y,.203,.023,teak if j%2 else oak,12)
 for a in steps(10)[:-1]:
  n=X*cos(a)+Z*sin(a)
  rod(q+n*.159+Y*.011,q+n*.202+Y*.203,.012,woven,5,False)
 # Keepsake enamel flask and cup, placed to leave the center seat clear.
 q=p+V(.841,.49,-.087)
 lathe(q,[(0,.071,None),(.024,.085,brass),(.263,.082,blue),(.311,.067,old),(.363,.066,pearl),(.372,.001,brass)],12)
 disc(q+Y*.166,Y,.084,.044,teal)
 q-=X*.186
 lathe(q,[(0,.049,None),(.101,.063,brick),(.107,.057,pearl),(.083,.052,clay),(.084,.001,soot)],12)
 # A salted catch in an open slatted fish box beside the winch, at the deck edge.
 q=V(38.475,0,41.38)
 cube(q+Y*.05,.979,.098,.617,soot)
 for s in sides:
  for j in range(3):
   cube(q+V(0,.088+j*.098,s*.301),1.002,.088,.041,planks[j+2])
   cube(q+V(s*.478,.087+j*.098,0),.036,.086,.55,planks[j])
  for t in sides:cube(q+V(s*.445,.164,t*.257),.046,.332,.041,old)
 for j in range(4):
  p=q+V(-.087+.04*sin(j),.203,.121*(j-1.5))
  d=(X+Z*.077)*((-1)**j)
  if j%2:p+=X*.15
  def body(t):return p+d*t+Z*.023*sin(7*t+j)
  for (a,r),(b,s) in pairwise([(-.269,.013),(-.167,.069),(-.061,.08),(.099,.051),(.177,.024),(.237,.072)]):
   frustum(body(a),body(b),r,s,[aqua,'bfba78',sky,'df9561'][j],8)
  for t in sides:disc(body(-.193)+V(0,.044,t*.033),Y,.012,.021,ink,7)
 end('creel and bamboo rod',V(41,1,42),'Backrest|Leg|Seat|Fishing pole|Line')
def drains():
 begin()
 # Lifted water mains, with turns into the basin at both ends and yokes tied to the quay.
 for j in range(3):
  h=3.7-.26*j;z=43-.55*j
  a=V(23.048,h,z);b=V(38,h,z)
  c=[blue,bronze,'486465'][j]
  rod(a,b,.147,c,10,False)
  for x in [23.28,23.83,27.8,31.87,35.94,37.73]:
   q=V(x,h,z)
   disc(q,X,.187,.143,ink,10)
   disc(q,X,.193,.06,brass,10)
  for s,q in [(-1,a),(1,b)]:
   pts=[q+V(.349*s*sin(pi*k/14),.349*(cos(pi*k/14)-1),0) for k in range(8)]
   path(pts,.147,c,10)
   p=pts[-1]
   rod(p,V(p[0],-.909,p[2]),.147,c,10,False)
   for y in [h-.383,1.62,.326]:
    disc(V(p[0],y,p[2]),Y,.193,.098,brass,10)
  for x in [25,31,36.3]:
   q=V(x,h,z)
   rod(q,q+Y*(4.533-h),.029,iron,6,False)
   disc(q,X,.178,.131,old,10)
 for x in [25,31,36.3]:
  # Strut above the mains, across the outside edge of the upper walkway opening.
  cube(V(x,4.436,42.434),.134,.184,1.514,oak)
 # Three local isolating handles are visible on the downstream risers.
 for j in range(3):
  p=V(38.349,1.62,43-.55*j)
  disc(p+X*.221,X,.055,.292,brass,8)
  q=p+X*.364
  bandring(q,X,.184,.024,clay,12)
  for i in range(3):
   d=Y*sin(pi*i/3)+Z*cos(pi*i/3)
   rod(q+d*.175,q-d*.175,.019,bronze,5,False)
  disc(q,X,.062,.066,gold,8)
 end('feed elbows and stopcocks',V(31,2,42),'Water supply')
def blooms():
 begin()
 # The five surviving runoff casts refract in layers around their old stone collars.
 for j in range(5):
  p=V(42,0,51+3*j)
  lathe(p,[(-.846,.326,None),(.01,.33,ink),(.123,.362,blue),(.38,.354,bronze),(.477,.317,brass),(2.66,.312,teal),(2.724,.351,bronze),(2.86,.346,ink),(3.881,.315,blue),(3.928,.402,brass),(4.437,.38,soot),(4.527,.467,oak)],10)
  lathe(p,[(-.18,.331,None),(-.084,.683,teal),(.028,.763,sky),(.101,.738,brass),(.143,.644,blue),(.148,.342,deep)],16)
  # Engraved count on each standpipe and a clear tide index visible from the path.
  cube(p+V(-.318,1.628,0),.057,1.518,.193,ink)
  for n in range(14):
   cube(p+V(-.354,1+n*.094,0),.017,.026,.156 if n%3==0 else .075,pearl if n<11 else clay)
  for n in range(j+1):
   disc(p+Y*(2.972+.09*n),Y,.328,.038,brass,10)
  disc(p+V(-.374,.991+.21*(j%3),0),X,.055,.043,lemon,8)
  for i in range(11):
   a=tau*i/11+.3*j
   d=X*cos(a)+Z*sin(a);u=Y.cross(d)
   h=.393+.15*sin(i*5+j*2)+.115*cos(3*a)
   def facet(k,b):
    t=k/4;flare=sin(pi*t)**.7
    return p+d*(.414+.263*t+.042*t*t+.034*flare*(1-abs(b)))+Y*(.132+h*t)+u*(b*(.011+.115*flare)+.087*t*t)
   for k in range(4):
    for b in [-1,0]:
     pts=[facet(k,b),facet(k,b+1),facet(k+1,b+1),facet(k+1,b)]
     face([blue,sky,aqua,glow if i%3==0 else pearl][k],*pts)

  for i in range(6):
   a=tau*i/6
   q=p+V(.522*cos(a),.143,.522*sin(a))
   h=.342+.068*sin(i+j)
   lathe(q,[(0,.05,None),(h*.58,.086,teal),(h*.83,.076,glow),(h,.005,pearl)],6)
 # Each pair drives a small undershot wheel. Upper parts stay clear of the collision rail.
 for z in [52.5,58.5]:
  p=V(42,.109,z)
  for s in sides:
   q=p+X*.358*s
   rod(q-Z*1.535+X*(-.081*s),q+Z*1.535+X*(-.081*s),.085,blue,8)
   disc(q,X,.144,.117,old,10)
   disc(q+X*s*.073,X,.074,.056,brass,8)
   for j in range(12):
    def point(t):return q+Y*cos(t*pi/6)*.83+Z*sin(t*pi/6)*.83
    rod(point(j),point(j+1),.054,oak,6,False)
    if j%2==0:rod(q,point(j),.044,teak,6,False)
    if s==1:
     d=(point(j)-q).unit()
     box(p+d*.823,X*.328,d*.118,X.cross(d)*.036,teal if j%3 else clay)
  disc(p,X,.09,.87,ink,8)
 end('glass lilies and paddle wheels',V(42,1,57),'Glass growth|Runoff duct')
def garden():
 begin()
 for j in range(3):
  p=V(43.64,0,42.22+j)
  cube(p+Y*.224,1.598,.423,.712,soot)
  for s in sides:
   for k in range(3):
    cube(p+V(0,.099+k*.128,.37*s),1.66,.121,.048,planks[(k+j)%7])
    cube(p+V(.816*s,.099+k*.128,0),.042,.124,.671,oak)
   for t in sides:
    q=p+V(.731*s,0,t*.392)
    cube(q+Y*.227,.066,.448,.036,blue)
    for k in [.101,.374]:disc(q+Y*k+Z*(t*.018),Z,.017,.024,brass,6)
   cube(p+V(0,.438,.37*s),1.691,.051,.076,teak)
  # Distinct varieties per bed: branching peppers, bronze-tipped rushes and tender basil.
  for k in range(9):
   a=p+V((k%5-1.979)*.287,.43,-.115 if k<5 else .139)
   a+=X*(.068*sin(k*3)+.051)
   h=.331+.164*sin(4*k+j)+(.36 if j==1 else .059)
   root=a+Y*h+V(.081*cos(k),0,.039*sin(k))
   rod(a,root,.012,'749255',5,False)
   for n in range(7):
    t=n*2.402+k*.4
    d=X*cos(t)+Z*sin(t);u=Y.cross(d)
    o=a+(root-a)*(.04+n*.11)
    width=.055+.019*sin(2*n+k+j)
    length=.193+.063*cos(n+k)
    def leaf(v,r):
     return o+d*(length*v)+Y*((.181+.098*j)*v+.096*sin(pi*v)-.028*abs(r))+u*(width*r)
    a0=leaf(0,0);b=leaf(.54,0);c=leaf(1,0)
    for s in sides:
     w=leaf(.54,s)
     for f in [(a0,b,w),(b,c,w)]:
      top=['8aa762','bcc45a','57a078','3e9170','769650'][(k+n+s)%5]
      face(top,*(f if (f[2]-f[0]).cross(f[1]-f[0])[1]>0 else reversed(f)))
   if j<2:
    q=root
    lathe(q,[(-.055,.017,None),(.004,.049,red if j==0 else warm),(.077,.027,clay if j==0 else gold),(.106,.003,brass)],6)
 # Split-cane cold frame and training wires stitched only around the three beds.
 for s in sides:
  p=V(44.399,0,43.22+s*1.33)
  rod(p-Y*.006,p+Y*1.694,.039,woven,8)
  for y in [.39,.884,1.564]:disc(p+Y*y,Y,.045,.077,teal,7)
 for j in range(3):
  q=V(44.399,.88+.343*j,43.22)
  rod(q-Z*1.389,q+Z*1.389,.032 if j==2 else .012,brass if j==2 else bronze,6)
 for j in range(5):
  p=V(44.399,.47,42.06+j*.561)
  rod(p,p+Y*1.124,.008,woven,5)
 end('pepper boxes',V(43,0,43),'Planter|Greens')
if __name__=='__main__':
 deck();frame();ways();net();seat();drains();blooms();garden();export()

