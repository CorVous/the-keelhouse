"""Hand-scale stages on existing furniture. All units are metres."""
from math import sin,cos,pi
routes={
 'Red sail':[(169,'Fresh roots bound in pairs under two white ties'),(91,'Dye pan and a sample drying on a bent copper handle'),(12,'Two tied skeins wait on the outbound tray'),(13,'One skein is wound into a bobbin at the loom stop'),(79,'Warp and first rows of the two-stripe weave'),(68,'Window boat with a two-stripe sail'),(99,'Salvaged sailcloth with a darn and needle')],
 'Choir fish':[(120,'Unglazed body and a tail mouthpiece on the shaping board'),(9,'Clay fish with two open finger holes and a cobalt test dip'),(8,'A glazed fish on a travelling cradle'),(75,'Adult and child whistles in the same glaze'),(62,'The smaller fish beside a sleepy fry'),(35,'Two tuning pipes by the whistle at Voice'),(107,'Fish under repair with a new brass seam and a shaping tool')],
 'Spat basket':[(249,'Pearl spat sorted in an open sample fan'),(253,'A split cane base with the first turns of braid'),(3,'Slatted nursery with a line and green float'),(2,'The same nursery now weighted with spat'),(82,'Open cage and separated shell fans'),(66,'The empty cage has become a window planter'),(87,'New binding on a damaged float trap and a spare buoy')]
}
stages={i:(route,j+1,desc) for route,rows in routes.items() for j,(i,desc) in enumerate(rows)}
def make(f,i):
 box,disk,rod,p,bar,face=f.box,f.disk,f.rod,f.p,f.bar,f.face
 red='BC2730';cream='FFF4D1';copper='BC6B35';w='60382B';blue='1D567F';turq='48ACB2';black='15222D';brass='F9B957';green='28A589';shell='FFE8BA'
 def line(a,b,r,c):rod(a,b,r,c,6)
 def solid(a,b,d,c):bar(p(*a),p(*b),d,d,c)
 def plank(x,y,z,a,b,d,c):box(x,y,z,a,b,d,c)
 def reel(x,z):
  disk(x,-.001,z,.044,.012,w)
  disk(x,.01,z,.038,.132,red)
  for y in [.046,.085]:disk(x,y,z,.039,.011,cream)
  disk(x,.139,z,.044,.012,w);disk(x,.149,z,.012,.016,copper)
 def tie(x,z):
  for k in range(3):
   off=k*.022
   line((x-.022+off,.012,z-.073-k*.002),(x-.022+off,.012,z+.073-k*.002),.013,red)
  for b in [-1,1]:
   bar(p(x,.012,z+.036*b-.006),p(x,.012,z+.036*b+.006),.033,.017,cream,10)
 def cloth(x,y,z,width,h):
  # A pair of horizontal white picks recurs on the sail.
  for j in range(9):
   plank(x,y+(j+.5)*h/9,z,width,h/9,.013,cream if j in (3,5) else red)
 if i==169:
  disk(0,-.001,0,.068,.049,w,.082)
  disk(0,.046,0,.078,.007,black)
  for k in range(-3,4):
   a=k*.023
   line((a*.43,.049,0),(a,.175+.023*cos(k*2),.012*sin(k)),.012,red if k%2 else copper)
   line((a,.169+.023*cos(k*2),.012*sin(k)),(a*1.37,.194+.023*cos(k*2),0),.005,red)
  disk(0,.076,0,.049,.01,cream);disk(0,.103,0,.056,.01,cream)
  for a in [-1,1]:
   for n in [-1,0,1]:
    base=p(a*.032,.17,.005*n);end=p(a*(.131-.021*abs(n)),.22+.08*n,.052*n)
    mid=(base+end)*.5+f.Y*.024
    bar(base,mid,.005,.005,green,7,.023)
    bar(mid,end,.023,.023,green,7,.0015)
 elif i==91:
  disk(0,-.001,0,.064,.073,copper,.091,16);disk(0,.071,0,.083,.005,red)
  for s in [-1,1]:line((s*.08,.063,0),(s*.074,.223,0),.006,brass)
  line((-.079,.221,0),(.079,.221,0),.006,brass);cloth(-.016,.116,0,.072,.108)
 elif i in (12,13):
  tie(-.052,0)
  if i==13:reel(.047,0)
  else:tie(.043,0)
 elif i==79:
  plank(0,.01,0,.202,.022,.125,w)
  for s in [-1,1]:plank(.083*s,.114,-.014,.018,.196,.022,copper)
  for y in [.04,.195]:plank(0,y,-.014,.156,.019,.021,w)
  for a in range(-4,5):line((a*.015,.053,-.007),(a*.015,.191,-.007),.0028,cream)
  cloth(0,.031,.001,.139,.087)
  line((-.079,.114,.014),(.081,.138,.012),.006,brass)
 elif i==68:
  plank(0,.008,0,.113,.017,.054,w)
  for j in range(3):plank(0,.025+j*.013,0,.162+j*.026,.013,.062+j*.009,blue if j!=1 else cream)
  line((.044,.055,0),(.044,.248,0),.0055,w)
  for j in range(11):
   h=.014
   a=.045+(11-j)*.0087
   plank(.044-a*.5,.078+(j+.5)*h,0,a,h,.009,cream if j in [3,5] else red)
  line((-.108,.056,0),(.044,.233,0),.002,brass)
 elif i==99:
  plank(0,.011,0,.166,.024,.156,w)
  plank(0,.025,0,.15,.009,.144,red)
  for x in [-.022,.018]:plank(x,.031,0,.013,.005,.14,cream)
  plank(-.016,.035,.012,.073,.006,.064,'CB7255')
  for j in range(6):line((-.054+j*.014,.039,-.023),(-.05+j*.014,.039,-.013),.0025,cream)
  line((-.012,.036,.036),(.09,.053,.059),.003,brass)
 def fish(x,y,z,s,body,tail,fix=False):
  # Oval ocarina. Flaring tail is the windway. Finger holes sit on its shoulders.
  def at(a,b,c):return p(x+s*a,y+s*b,z+s*c)
  rings=[]
  for a,r in [(-.1,.008),(-.081,.037),(-.044,.053),(-.012,.055),(.035,.042),(.069,.017),(.102,.026)]:
   rings.append([at(a,r*cos(j*pi/6),r*.83*sin(j*pi/6)) for j in range(12)])
  face(rings[0][::-1],body);face(rings[-1],tail)
  for k,(aa,bb) in enumerate(zip(rings,rings[1:])):
   for j in range(12):
    col=tail if k>=4 else (cream if j in (6,7) else body)
    face([aa[j-1],aa[j],bb[j],bb[j-1]],col)
  for a,r in [(-.024,.055),(.008,.049)]:
   bar(at(a,r-.007,0),at(a,r+.003,0),.009*s,.009*s,black,9)
  for sign in [-1,1]:
   for m,r,c in [(0,.011,brass),(.003,.006,black)]:
    bar(at(-.067,.012,(.026+m)*sign),at(-.067,.012,(.037+m)*sign),r*s,r*s,c,9)
  bar(at(.101,0,0),at(.104,0,0),.015*s,.009*s,black,9)
  if fix:bar(at(-.052,0,0),at(-.042,0,0),.055*s,.046*s,brass,12)
  for a in [-.053,.017]:
   plank(x+a*s,y-.036 if fix else y*.43+.01,z,.018*s,.035 if fix else y*.86,.071*s,w)
 if i in (120,9,8,75,62,35,107):
  plank(0,.006,0,.218,.014,.158 if i!=35 else .176,w)
  twin=i in (75,62)
  fish(-.01,.388 if i==107 else .072,-.031 if twin else .012,.79 if twin else .97,copper if i in (9,120) else blue,copper if i==120 else turq,i==107)
  if twin:fish(.021,.051,.046,.55 if i==75 else .36,turq,blue)
  if i==107:
   # Raise the fish to working height above the two spools, with a screw vise.
   disk(-.004,.011,.0,.051,.04,blue,.037)
   disk(-.004,.047,.0,.025,.235,blue,.018)
   disk(-.004,.272,.0,.032,.035,brass)
   plank(0,.322,.0,.171,.036,.111,blue)
   
   line((-.123,.324,.0),(.123,.324,.0),.008,brass)
   line((-.113,.269,.0),(-.113,.377,.0),.005,w)
   for j in [0,1]:
    line((-.05,.041,-.05),(-.05+.033*j,.222,-.053),.0045,brass)
   disk(-.033,.012,-.055,.021,.115,copper)
   # A vertical magnifier on a hinged stand above the seam.
   line((.087,.009,-.052),(.087,.599,-.043),.006,brass)
   line((.087,.598,-.043),(-.025,.573,.013),.006,brass)
   for j in range(18):
    def pt(a):return p(-.027+.057*cos(a),.516+.057*sin(a),.013)
    def side(a):return [pt(a)+(f.X*cos(a)+f.Y*sin(a))*.005*cos(b*pi/3)+f.Z*.005*sin(b*pi/3) for b in range(6)]
    u,v=side(j*pi/9),side((j+1)*pi/9)
    for t in range(6):face([u[t-1],v[t-1],v[t],u[t]],brass)
  if i==35:
   for a,h in [(-.069,.163),(-.031,.128)]:
    disk(a,.012,-.058,.016,h,brass);disk(a,h+.01,-.058,.012,.004,black)
  if i in (120,107):
   line((-.082,.019,.062),(.079,.021,.062),.006,cream if i==120 else brass)
   disk(.078,.009,.058,.014,.017,brass)
 def scallop(x,y,z,s):
  for a in range(-3,4):
   bar(p(x,y,z),p(x+.064*s*sin(a*.31),y+.08*s*cos(a*.31),z),.005*s,.005*s,cream if a%2 else 'E59475',6,.012*s)
 def hoop(y,r,c):
  for j in range(12):
   def pt(k):return (r*cos(k*pi/6),y,r*sin(k*pi/6))
   line(pt(j),pt(j+1),.005 if j%2==0 else .004,c)
 if i==249:
  disk(0,-.001,0,.075,.022,blue,.086);disk(0,.019,0,.078,.005,black)
  for k in range(3):scallop((k-1)*.045,.023,.035*(1-k%2),.65+.16*k)
 if i in (253,3,2,82,66,87):
  disk(0,-.001,0,.061,.016,w)
  low=i in (253,82)
  for j in range(12):
   a=j*pi/6
   high=.064+.013*sin(j*2.) if low else .144
   if i==87 and j in [2,3]:high=.089
   line((.054*cos(a),.011,.054*sin(a)),(.076*cos(a),high,.076*sin(a)),.004,copper)
  for y in [.021,.034] if low else [.024,.072,.127,.141]:
   hoop(y,.056+.145*y if not low else .055+y*.41,green if y>.1 else brass)
  if i in (3,2,87):
   for a in [-1,1]:line((a*.075,.141,0),(0,.22,0),.004,cream)
   disk(0,.205,0,.022,.041,green,.018,8);disk(0,.225,0,.023,.007,cream)
  if i in (2,82):
   for j in range(-1,2):scallop(j*.027,.014,j*.018,1.15 if not low else .87)
  if i==66:
   disk(0,.015,0,.044,.114,'493535',.065)
   for j in range(7):
    a=2*pi*j/7
    bar(p(0,.123,0),p(.085*cos(a),.21+.041*sin(j*3.9),.075*sin(a)),.019,.009,green if j%2 else '9FAC54',5,.002)
  if i==87:
   disk(.091,-.001,.043,.021,.043,green);disk(.091,.025,.043,.022,.006,cream)
   for a in [.06,.074,.088]:line((.013,a,.076),(.06,a+.046,.041),.003,red)

