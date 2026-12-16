"""Offline Quiet Market replacements. Generate in place with python market.py."""
from pathlib import Path
import sys,hashlib,re
home=Path(__file__).resolve().parent
source=home.parent/'lockwater'
sys.dont_write_bytecode=True
sys.path.insert(0,str(source))
from meshkit import *
import meshkit as geom
datum=V(39,5,57)
rows=[]
def xyz(token):
 return V(*(round(float(v),4) for v in re.findall(r': ([-+\d.eE]+)',token)))
for line in (source/'original.tsv').read_text(encoding='utf8').splitlines():
 group,label,obj,rid,active,col,mesh,pos,scale,rot=line.split('\t')
 if group=='Nightjar - Lockwater' and label=='Quiet Market - cloth hall':
  assert xyz(pos)==datum and xyz(scale)==V(1,1,1) and xyz(rot)==V(0,0,0,1)
  hall=obj
 if group=='Quiet Market - cloth hall':
  rows.append((label,obj,rid,col,active,xyz(pos)))
assert hall=='2067543196'
models=[];hidden=[]
def begin():
 geom.verts=[];geom.tris=[];geom.lookup={}
def finish(name,o,select,expected):
 name='Vela - '+name
 hits=[(name,label,obj,rid,col) for label,obj,rid,col,active,p in rows if select(label,p) and active=='1']
 assert len(hits)==expected,(name,len(hits))
 hidden.extend(hits)
 assert len(geom.verts)<65535
 def point(v):return V(*struct.unpack_from('<fff',v))
 verts=[struct.pack('<fff',*(point(v)-o))+v[12:] for v in geom.verts]
 pts=list(map(point,verts))
 for a,b,c in geom.tris:
  n=(pts[c]-pts[a]).cross(pts[b]-pts[a])
  assert n.dot(n)>1e-16 and all(isfinite(v) for v in n),(a,b,c)
 data=b''.join(verts)+b''.join(struct.pack('<HHH',*tri) for tri in geom.tris)
 (home/(name+'.bin')).write_bytes(data)
 models.append((name,'Body',*(o+datum),len(verts),len(geom.tris),hashlib.sha256(data).hexdigest()))
 print(name,len(verts),len(geom.tris),len(hits))
# Hand-cut timbers and spun brass.
pitch='162e36'; blue='15515a';jade='27837a';sea='5ca792';bronze='ad6032';brass='db974a';burl='563528';ceramic='efd5a1';wine='9e3927';lit='ffcb7305'
def box(o,u,v,w,c):
 # Cap the negative end in reverse order for outward-facing normals.
 f=[o+w*k+u*i+v*j for k in sides for i,j in [(-1,-1),(-1,1),(1,1),(1,-1),(-1,-1)]]
 strip(f[:5],f[5:],c)
 face(c,*f[3::-1]);face(c,*f[5:9])
def cube(o,x,y,z,c):box(o,X*(x*.5),Y*(y*.5),Z*(z*.5),c)
def beam(a,b,w,h,c,ref=X):
 d=(b-a).unit();v=d.cross(ref).unit()
 box((a+b)/2,v.cross(d)*(.5*w),v*(.5*h),(b-a)*.5,c)
def lathe(p,profile,n=10):
 for (h,r,_),(k,s,col) in pairwise(profile):
  if k==h:
   rim(p+Y*k,X,Z,max(s,r),abs(r-s),col,n)
  else:frustum(p+Y*h,p+Y*k,r,s,col,n,False)
def crest(p,d):
 # Cast shell impost, with ribs folded outwards toward the entry.
 o=p+X*d*.59
 for k in sides:
  beam(p+Z*1.54*k+Y*.95,p+X*d*.674+Y*.63,.138,.125,bronze,X)
  beam(p+Z*.825*k+Y*.93,p+X*d*.76+Y*1.72,.127,.15,pitch,X)
 def petal(i,t):
  a=radians(i*8.5)
  r=t*(2.14+.083*cos(i*pi)-.006*i*i)
  return o+Z*r*sin(a)+Y*r*cos(a)+X*d*(.117*(1-t)+t*(.135+.088*cos(i*pi)))
 for j in range(-8,8):
  for m,n,c in [(.084,.487,bronze),(.487,.519,brass),(.519,.825,jade),(.825,.865,ceramic),(.865,.945,blue),(.945,1,brass)]:
   face(c,petal(j,m),petal(j,n),petal(j+1,n),petal(j+1,m))
  if j%2==0:
   rod(petal(j,.223),petal(j,.782),.024,glass,5,False)
   rod(petal(j,.87),petal(j,1),.038,bronze,6)
 a=o+X*d*.157
 rod(o-X*d*.255,a,.328,pitch,12)
 rod(a,a+X*d*.083,.271,brass,12)
 rod(a+X*d*.081,a+X*d*.135,.183,lit,12)
def roof():
 begin()
 for i in range(6):
  x=-14+5.7*i
  if i in [0,5]:crest(V(x,9.064,-1),-1 if i==0 else 1)
  def arch(t,r=0):return V(x,3.82+(6.21+r)*sin(t),(7.55+r)*cos(t)-1)
  def ring(inner,outer,halfwidth,color,offset=0):
   # continuous extruded arch with shared mitres
   points=[arch(t*pi/24)+X*offset for t in range(25)]
   rings=[[p+X*(halfwidth*w)+V(0,sin(t*pi/24),cos(t*pi/24))*r for t,p in enumerate(points)] for w,r in [(-1,inner),(-1,outer),(1,outer),(1,inner)]]
   for a,b in pairwise(rings+[rings[0]]):strip(a,b,color)
  ring(-.34,.36,.415,blue)
  ring(-.43,-.29,.504,burl)
  ring(.27,.49,.50,jade)
  for s in sides:
   ring(-.19,.11,.028,sea,s*.421)
   ring(-.28,-.223,.03,brass,s*.424)
   p=V(x,0,-1+s*7.55)
   cube(p+Y*1.93,.658,3.86,.65,burl)
   for h,w,r,c in [(0,.80,.33,pitch),(.31,.81,.082,bronze),(.38,.71,.139,blue),(2.78,.746,.132,bronze),(2.91,.78,.52,blue),(3.4,.865,.165,sea),(3.54,1.015,.179,burl)]:
    cube(p+Y*(h+r*.5),w,r,w,c)
   for k in sides:
    for u in [Z,X]:
     cube(p+Y*1.64+u*k*.334,.269 if u==Z else .055,2.31,.269 if u==X else .055,teak)
    if 0<=i+k<6:beam(p+Y*2.58,p+Y*3.79+X*1.33*k,.255,.255,oak,Z)
   # Curved knee from inner shoe up to separated under-rib
   a=p+Y*2.96-Z*s*.19
   for j in range(1,6):
    t=j/5
    b=p+Y*(2.96+t*2.06)-Z*s*(.19+1.1*t*t)
    beam(a,b,.32,.228,jade)
    a=b
  ring(-1.125,-.95,.192,bronze)
  ring(-1.196,-1.105,.226,brass)
  for j in range(13):
   t=pi*j/12
   radial=V(0,sin(t),cos(t))
   tangent=V(0,cos(t),-sin(t))
   box(arch(t),X*.526,radial*.532,tangent*.154,pitch)
   box(arch(t),X*.537,radial*.552,tangent*.052,brass)
   beam(arch(t,-1.14),arch(t,-.4),.282,.177,jade)
   if j<12:
    for k in [0,1]:
     a=t+k*pi/24;b=a+pi/24
     beam(arch(a,(-1.09,-.38)[k]),arch(b,(-.38,-1.09)[k]),.14,.112,blue)
   for s in sides:rod(arch(t)+X*.531*s,arch(t)+X*.59*s,.112,brass,6)
 for s in sides:
  p=V(.25,3.84,-1+s*7.55)
  cube(p,29.3,.52,.74,blue)
  for k in sides:
   cube(p+Y*.22*k,29.41,.106,.828,teak)
   cube(p+Z*k*.38,29.34,.045,.038,brass)
 finish('the six tide ribs',V(0,5,-1),lambda l,p:l in ['Arcade beam','Vault foot','Vesperglass vault'],98)
def lanterns():
 begin()
 for i in range(5):
  x=-11.15+5.7*i
  p=V(x,0,-1)
  cube(p+Y*10.04,5.72,.43,.56,burl)
  cube(p+Y*10.255,5.72,.165,.72,bronze)
  for s in sides:
   cube(p+Y*9.972+Z*s*.284,5.72,.08,.035,brass)
   beam(p+X*s*2.5+Y*8.87,p+Y*10.05+X*s*.65,.134,.173,jade,Z)
   rod(p+X*s*.71+Y*9.9,p+Y*8.09,.035,bronze,6)
  rod(p+Y*5.88,p+Y*9.86,.052,pitch)
  for h in [6.07,8.0,8.19,9.73]:rod(p+Y*h,p+Y*(h+.111),.116,brass,8)
  lathe(p,[(4.77,.068,None),(4.955,.149,brass),(5.043,.307,blue),(5.104,.364,brass),(5.24,.411,lit),(5.65,.348,lit),(5.712,.458,brass),(5.8,.494,blue),(5.955,.232,jade),(6.002,.143,brass),(6.116,.087,burl)],12)
  for a in steps(6)[:-1]:
   u=X*cos(a)+Z*sin(a)
   rod(p+Y*5.064+u*.362,p+Y*5.68+u*.427,.021,bronze,5,False)
  # bias-cut storm blinds stretched separately, with edging and secondary saillets
  for s in sides:
   end=(1.54 if s==1 else [.49,.98,.66,1.22,.56][i])
   colors=([wine,'c04d2c'],['ae683a','cb8649'],[blue,jade],['953628','b6482d'],['23666a','328782'])[i]
   def sail(u,t):
    a=.075+t*(end-.075)
    drape=.38*(1-u*u)*sin(t*pi)
    return p+V(u*2.62,3.82+6.24*cos(a)-drape,s*(7.55*sin(a)-drape))
   for u,v,c in [(-1,-.95,brass),(-.95,-.83,colors[0]),(-.83,-.78,ceramic),(-.78,-.39,colors[1]),(-.39,0,colors[1]),(0,.39,colors[1]),(.39,.78,colors[1]),(.78,.83,ceramic),(.83,.95,colors[0]),(.95,1,brass)]:
    for j in range(10):
     a,b=j/10,(j+1)/10
     face(c,sail(u,a),sail(v,a),sail(v,b),sail(u,b))
   for t in [0,1]:
    rod(sail(-1.088,t),sail(1.088,t),.095,burl)
    for k in sides:rod(sail(k*.913,t),sail(k*.981,t),.13,brass)
 finish('storm blinds and pendant bells',V(0,8,0),lambda l,p:l in ['Woven shade','Drop cord','Bell','Vault crest'],20)
dyes={'pot':('243d60','436a85','9fc3bc'),'cloth':('872c2a','bc4930','e8994f'),'herb':('124d4b','277667','7fac76'),'tone':('994d27','c57a30','efc774')}
def stall(p,s,kind,idx):
 dark,dye,light=dyes[kind]
 f=Z*s
 def at(x,y,z):return p+X*x+Y*y+f*z
 # Painted joinery with a closed face matching the original counter collider.
 cube(at(0,.43,.93),3.98,.84,.973,burl)
 for k in sides:
  cube(at(0,.457,.93+.489*k),3.974,.633,.032,dark)
  for h in [.13,.786]:cube(at(0,h,.93+.512*k),4.04,.097,.051,teak)
  for j in range(5):
   x=.782*(j-2)
   cube(at(x,.459,.93+.514*k),.68,.46,.03,dye)
   cube(at(x,.675,.93+.533*k),.665,.025,.021,light)
   cube(at(x,.461,.93+.539*k),.212,.045,.046,bronze)
   for b in [-.086,.086]:cube(at(x+b,.461,.93+.57*k),.032,.032,.022,brass)
  cube(at(k*1.979,.43,.93),.099,.836,1.042,teak)
  cube(at(k*2,1.55,0),.147,3.1,.15,oak)
  for h in [.135,1.09,2.48,2.984]:cube(at(k*2,h,0),.194,.111,.191,brass if h>1 else blue)
  beam(at(k*2,2.415,0),at(k*2,2.77,1.23),.079,.093,teak)
  beam(at(k*2,2.448,0),at(k*2,3.215,-1.07),.078,.092,teak)
  beam(at(k*2,2.719,1.85),at(k*2,3.328,-1.84),.094,.131,burl)
 for j in range(4):cube(at(0,.887,.527+.269*j),4.12,.106,.265,[teak,'965636','a06940','b8764a'][j])
 cube(at(0,.874,1.473),4.12,.028,.022,brass)
 for h,z in [(2.727,1.757),(3.311,-1.776)]:rod(at(-2.34,h,z),at(2.34,h,z),.073,oak)
 # Draped oilcloth sewn in nine gores. The drop hem stays above 2.3m.
 def canvas(u,t):
  phase=sin(pi*u)**2
  return at((u-4.5)*.52,3.409-.586*t-.115*sin(pi*t)+.045*phase*sin(pi*t),-1.86+3.748*t)
 def hem(u,t):
  a=canvas(u,1)
  return a-Y*(.302+.147*sin(pi*u)**2)*t+f*(.02*sin(pi*u*2)+.025*t)
 for j in range(9):
  color=(dark,dye,dye,ceramic,dye,ceramic,dye,dye,dark)[j] if kind!='cloth' else [dye,dark,light][(j+2)%3]
  for k in range(4):
   a=j+k/4;b=a+.25
   for t in range(4):
    m=t/4;n=m+.25
    face(color,canvas(a,m),canvas(b,m),canvas(b,n),canvas(a,n))
   for m,n,c in [(0,.82,color),(.82,.91,brass),(.91,1,dark)]:
    face(c,hem(a,m),hem(b,m),hem(b,n),hem(a,n))
  if j%2==0:
   a=hem(j+.5,1)
   frustum(a-Y*.087,a,.033,.018,brass,5)
 # Pair of spun pendant lamps with clamped cap.
 for k in sides:
  o=at(k*1.806,2.319,1.288)
  rod(o+Y*.094,o+Y*.528,.018,pitch,5)
  lathe(o,[(-.163,.039,None),(-.12,.096,brass),(.087,.124,lit),(.126,.169,bronze),(.199,.059,blue)],8)
 # Swatches on brass rings between the uprights
 rod(at(-2,2.813,-.127),at(2,2.813,-.127),.031,bronze)
 for m in range((5 if kind=='cloth' else 3)):
  x=(.68*m-1.365)*(1 if idx%2 else -1)
  h=(1.47 if kind=='cloth' else .563)+.075*cos(m*2)
  def panel(u,t):return at(x+u*.263,2.81-h*t,-.121+.054*sin(u*6.3+t*.774)+.054*t*t)
  col=[dark,light,dye][m%3]
  for j in range(8):
   a=j*.25-1;b=a+.25
   for v,w,c in [(0,.822,col),(.822,.86,ceramic),(.86,.943,col),(.943,1,dark)]:
    face(c,panel(a,v),panel(b,v),panel(b,w),panel(a,w))
  for k in sides:
   rod(at(x+.211*k,2.761,-.127),at(x+.211*k,2.858,-.127),.034,brass,6)
  # Align the print to each pleat instead of laying a flat decal over the folds.
  def printpoint(u,t):
   return panel(u,0)*(1-t/.822)+panel(u,.822)*(t/.822)+f*.009
  for k in sides:
   for j in range(3):
    a=k*j/4;b=k*(j+1)/4
    points=[printpoint(a,.18+j*.079),printpoint(a,.654-j*.079),printpoint(b,.654-(j+1)*.079)]
    if j!=2:points.append(printpoint(b,.18+(j+1)*.079))
    face(ceramic,*points)
 for j in range(4):
  o=at(j-1.5,.94,.93)
  if kind=='pot':pots(o,j,idx)
  if kind=='herb':herbs(o,j,idx)
  if kind=='cloth':bolts(o,j,idx,f)
  if kind=='tone':fork(o,.605+j*.1)
def pots(o,j,idx):
 glaze=[ceramic,'82b7ac','28616b','ce633b'][(j+idx)%4]
 # Nested flared soup bowls paired with a narrow glazed salt jar.
 p=o+V(.116,0,-.095)
 for k in range(2+j%3):
  a=p+Y*(k*.089)
  lathe(a,[(0,.14,None),(.055,.149,blue),(.119,.214,glaze),(.23,.265,glaze),(.26,.271,blue),(.265,.249,ceramic),(.208,.231,ceramic),(.062,.127,glaze)],12)
  if k==1+j%3:rod(a+Y*.031,a+Y*.068,.129,glaze,12)
 a=o+V(-.248,0,.191)
 lathe(a,[(0,.093,None),(.076,.145,blue),(.202,.147,glaze),(.245,.118,ceramic),(.299,.067,glaze),(.326,.085,blue),(.351,.086,blue),(.354,.06,ceramic),(.29,.052,pitch)],10)
 rod(a+Y*.212,a+Y*.284,.067,pitch)
def herbs(o,j,idx):
 leaf=['357354','69904b','9ab253','46786a']
 h=.259+.034*j
 lathe(o,[(0,.161,None),(.071,.178,oak),(h-.063,.236,'b7512b'),(h-.054,.261,brass),(h,.262,'cb6e39'),(h+.003,.228,'eb9554'),(h-.056,.218,burl)],10)
 rod(o+Y*(h-.099),o+Y*(h-.025),.222,shade,10)
 for k in range(16):
  t=2.4*k+idx+j
  a=o+Y*(h-.043);d=cos(t)*X+sin(t)*Z;w=Y.cross(d)*.073
  b=a+d*(.233-.011*k)+Y*(.213+.015*k+.064*sin(t))
  c=b+d*(.171-.006*k)+Y*(.023*k-.137)
  for s in sides:
   face(leaf[(j+k)%4],a,b+s*w,b+Y*.046)
   face(leaf[(j+k+1)%4],b+Y*.046,b+s*w,c)
def bolts(o,j,idx,f):
 for m in range(2+j%3):
  a=o+Y*(.108+.212*m)+X*(.023*sin(j+m))
  c=[jade,wine,ceramic,blue,'c9793b'][(j+m+idx)%5]
  cube(a,.741,.201,.551,c)
  for k in sides:
   rod(a+f*k*.271-X*.37,a+f*k*.271+X*.37,.101,c,8)
   for y in [-.043,.021]:
    cube(a+f*k*.371+Y*y,.733,.019,.012,brass if y<0 else burl)
  for k in sides:cube(a+X*k*.226,.037,.21,.76,teak)
def fork(o,h):
 # Hollowed resonator, inset shoulders and brass tuning weights
 def p(x,y):return o+(X*x+Y*y)*h
 lathe(o,[(h*a,(min(r,.115) if h>2 else r)*h,c) for a,r,c in [(0,.248,None),(.056,.255,blue),(.087,.207,brass),(.11,.087,bronze),(.318,.058,teak),(.388,.117,brass)]],10)
 for s in sides:
  a=p(0,.354)
  for k in range(1,5):
   theta=pi*k/8
   b=p(s*.192*sin(theta),.354+.158*(1-cos(theta)))
   beam(a,b,h*.101,h*.068,brass,Z);a=b
  b=p(s*.192,1.31)
  beam(a-Y*h*.009,b,.1*h,.068*h,brass,Z)
  cube(p(s*.192,1.176),.093*h,.154*h,.136*h,blue)
  cube(p(s*.192,1.204),.099*h,.026*h,.142*h,bronze)
  rod(p(s*.192,1.17)-Z*h*.089,p(s*.192,1.17)+Z*h*.089,.023*h,brass,6)
def shops():
 groups=[(-6,1,['tone','herb','pot'],'south arcade'),(4.28,-1,['pot','cloth','herb','tone'],'north arcade'),(-17.52,1,['pot','cloth','herb'],'canal stalls')]
 for idx,(z,s,kinds,name) in enumerate(groups):
  begin()
  stock=['Booth frame','Apron','Canvas','Counter','Folded cloth','Stacked pottery','Grow pot','Herbs','Tuning stem','Tuning yoke','Tine']
  shops=sorted(p for label,_,_,_,_,p in rows if label=='Canvas' and p[2]==z)
  assert len(shops)==len(kinds)
  for j,(p,kind) in enumerate(zip(shops,kinds)):
   stall(V(p[0],0,z),s,kind,idx+j)
  finish(name,V(0,1,z),lambda l,p:l in stock and abs(p[2]-z)<2 and p[2]!=-6.05,sum({'tone':21,'pot':9,'cloth':9,'herb':13}[k] for k in kinds))
 begin()
 fork(V(2,0,-6.05),3.8)
 finish('concert fork',V(2,2,-6),lambda l,p:l in ['Tine','Tuning yoke','Tuning stem'] and p[2]==-6.05,4)
def export():
 assert len(hidden)==len(set(h[2] for h in hidden))
 print('Total',sum(m[6] for m in models),'triangles.',len(hidden),'renderers.',sum(r[-1]=='True' for r in hidden),'colliders.')
 for file,items in [('Hide',hidden),('Models',models)]:
  (home/(file+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n' for r in items),encoding='utf8')
if __name__=='__main__':
 roof();lanterns();shops();export()
