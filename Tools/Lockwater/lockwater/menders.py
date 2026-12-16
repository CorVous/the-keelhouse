"""Generate visual replacements for the original Mender's house. Offline, no project writes."""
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
def typeplate(p,w,h,word):
 cube(p,w,.98*h,.109,ink)
 cube(p-Z*.057,w-.066,h*.86,.022,brass)
 cube(p-Z*.07,w-.107,h*.79,.018,blue)
 for a,b,x,y in strokes(word):
  def at(i,j):return p+(X*i+Y*j)*h*.56-Z*.081
  rod(at(a,b),at(x,y),h*.024,shell,6)
def well():
 # Asymmetric living shell. The wave ridges continue across the mouth
 # onto its inner wall and contract as they spiral toward the stern.
 begin()
 def lip(t,a,th=0):
  r=1.14+.188*cos(2*pi*t)+.22*sin(pi*t)-.76*t**3+.198*exp(-t*23)
  r+=.105*cos(5*a+4*t)+.061*sin(3*a-3*t)+.043*cos(10*a+8*t)+.045*cos(14*t*pi-1.5*sin(a))
  r+=th
  return V(5+.12*sin(t*7)+r*cos(a),2.105+.135*t+.1*cos(a*2)+.85*r*sin(a),42.69+5.62*t+(.28*cos(a*5)+.26*sin(a))*exp(-6*t))
 palette=['ffebc1','ebd8bd','cec7c1','a8bfc4','96b6af','b7cfc3','ebe0c8','fff1cc']
 inner=['244654','4d7174','728784','7e999b','465869']
 angles=steps(56)
 for j in range(56):
  a,b=angles[j:j+2]
  for k in range(42):
   t=k/42;v=(k+1)/42
   idx=round(3.5+2.2*cos(t*14*pi-1.5*sin(a))+.94*sin(a*5+t*4))
   face(palette[idx],lip(t,a),lip(v,a),lip(v,b),lip(t,b))
   face(inner[min(4,k//4)],lip(v,a,-.136),lip(t,a,-.136),lip(t,b,-.136),lip(v,b,-.136))
  for t in (0,1):
   rimpts=[lip(t,a),lip(t,b),lip(t,b,-.136),lip(t,a,-.136)]
   face(gold,*(rimpts if t==0 else rimpts[::-1]))
 for t in [0,.016,.071,.215,.51,.79]:
  path([lip(t,a,.009)for a in angles],.036 if not t else .018,shell if t<.2 else 'eed6ac',5)
 # Underbelly slings wrap all the way underneath. Each falls from its own trolley.
 for z in [44,47]:
  p=V(5,4.68,z)
  cube(p,.56,.235,.54,ink)
  for s in sides:
   w=p+X*s*.236+Y*.166
   rod(w-X*.068,w+X*.068,.167,copper,14)
   rod(w-X*.079,w+X*.079,.099,brass,12)
   d=p+X*s*.19-Y*.253
   rod(d-X*.039,d+X*.039,.176,iron,12)
   rod(d-X*.046,d+X*.046,.07,brass,10)
  rod(p-Y*.25-X*.25,p-Y*.25+X*.25,.053,gold)
  # Lower convex envelope joins both ends of the strap to every contact point.
  candidates=[lip((z-42.69)/5.62,a,.036) for a in steps(52)[:-1]]
  ends=[p+V(-.19,-.25,0),p+V(.19,-.25,0)]
  hull=[]
  for q in sorted(candidates+ends):
   while len(hull)>1 and (hull[-1]-hull[-2]).cross(q-hull[-1])[2]<=0:hull.pop()
   hull.append(q)
  hull2=[]
  for q in sorted(candidates+ends,reverse=True):
   while len(hull2)>1 and (hull2[-1]-hull2[-2]).cross(q-hull2[-1])[2]<=0:hull2.pop()
   hull2.append(q)
  cycle=hull[:-1]+hull2[:-1]
  start=cycle.index(ends[0])
  strap=cycle[start:]+cycle[:start]
  assert strap[-1]==ends[1]
  for a,b in pairwise(strap):beam(a,b,.062,.19,'472c26')
  for s in sides:path([q+Z*.093*s for q in strap],.016,brass,5)
 for x in [4.84,5.16]: cube(V(x,4.97,45.5),.09,.28,10,iron)
 cube(V(5,4.858,45.5),.49,.073,10,copper)
 for z in [40,47,54]:cube(V(5,5.03,z),.46,.17,.44,brass)
 cube(V(5,4.98,45.25),.19,.23,10.63,ink)

 finish('Mero - shell and sling',V(5,2,46),Shell_in_repair=18,Sling=2,Winch_track=1)
 begin()
 # Shallow, square-sterned lighter. Transverse frames bear the coamings.
 for i in range(26):
  u=(i+.5)/13-1
  cube(V(5,.251,45.5+3.96*u),3.19-.59*u**6,.098,.299,wood[i%6])
 for s in sides:
  def strake(t,y):
   return V(5+s*(1.596-.3*t**6+.29*min(0,y-.24)),y+.142*t**6,45.5+3.99*t)
  for i in range(12):
   a=i/6-1;b=(i+1)/6-1
   for j,col in enumerate([ink,blue,patina,oak,teak,brass]):
    y=-.609+.185*j
    beam(strake(a,y),strake(b,y),.189,.1,col,X)
   beam(strake(a,.447),strake(b,.447),.061,.146,warm,X)
   p=strake(a,.23)
   rod(p+s*X*.032,p+s*X*.068,.032,gold,7)
   if i%2==1:cube(strake(a,.323)-X*s*.07,.12,.23,.11,oak)
  for j in range(5):
   cube(V(5,-.354+j*.195,45.5+s*3.947),2.59,.194,.119,[ink,patina,blue,red,teak][j])
  cube(V(5,.547,45.5+s*3.947),2.72,.091,.21,brass)
 for a,z in [(3.57,41.43),(6.43,49.57)]:
   rod(V(a,.39,z),V(a+(.55 if a<5 else -.55),.56,z+(.32 if z<45 else -.32)),.033,teak)
 for x in [3.9,6.1]:
  for z in [41.92,49.03]:
   rod(V(x,.27,z),V(x,.654,z),.088,iron)
   rod(V(x-.21,.614,z),V(x+.21,.614,z),.047,brass)
   for j in range(4):path(circle(V(x,.354+j*.046,z),X,Z,.125,10),.025,warm,5)
 typeplate(V(5,.23,41.426),1.16,.399,terms['lockwater'])
 finish('Mero - lapped lighter',V(5,0,46),Punt=1,Loading_lip=1)

def loft():
 begin()
 # A raised smoke clerestory over the work tables. The low western
 # roof stays beneath the neighbouring canal household's bay window.
 for i in range(25):
  cube(V(.96+i*.65,5.605,47.7),.644,.35,16.6,wood[i%6])
 for x in [1.1,2,5,8.7,12.7,16]:
  cube(V(x,5.212,47.8),.234,.353,16.2,shade)
 for z in [40,47,54]:
  cube(V(9,5.26,z),14.56,.39,.37,oak)
  cube(V(9,5.091,z),14.59,.059,.406,warm)
  cube(V(9,5.401,z),14.59,.105,.407,iron)
  for x,s in [(2,1),(16,-1)]:
   cube(V(x,2.46,z),.35,5.1,.35,teak)
   for h in [.14,.56,2.92,3.42,4.86,5.015]:
    cube(V(x,h,z),.411,.101,.411,iron)
    rod(V(x,h,z-.211),V(x,h,z-.244),.038,gold,7)
   cube(V(x,.31,z),.388,.623,.395,blue)
   # Bent knees. Both laminations spring from a common saddle.
   for j in range(6):
    def knee(n):
     a=pi*.5*n/6
     return V(x+s*2.42*(1-cos(a)),2.78+2.31*sin(a),z)
    beam(knee(j),knee(j+1),.25,.273,wood[j%6])
    beam(knee(j)-Z*.14,knee(j+1)-Z*.14,.07,.04,brass)
    rod(knee(j)-Z*.156,knee(j)-Z*.178,.048,gold,7)
   for off in [-.13,.13]:
    beam(V(x,3.56,z+off),V(x+s*1.54,5.21,z+off),.122,.096,iron)
   for sign in sides:
    if 39.6<z+sign*2<55.4:beam(V(x,3.69,z),V(x,5.12,z+sign*1.68),.19,.205,oak,X)
 for i in range(17):
  z=39.24+i*.998
  for j,((x1,y1),(x2,y2)) in enumerate([((.34,5.808),(7.6,6.615)),((7.6,6.615),(11.25,7.65)),((11.25,7.65),(17.15,5.808))]):
   a=V(x1,y1,z);b=V(x2,y2,z)
   beam(a+Z*.499,b+Z*.499,.124,.994,['245455','285957','285854','245354'][i%4])
   beam(a+Y*.086,b+Y*.086,.066,.074,patina)
   if i==0:
    beam(a,b,.338,.193,blue)
    beam(a-Y*.118-Z*.091,b-Y*.118-Z*.091,.066,.06,brass)
 for x,y in [(.34,5.8),(11.25,7.64),(17.15,5.8)]:
  rod(V(x,y,39.1),V(x,y,56.28),.135,copper,10)
 for z in [39.54,55.86]:
  for j in range(41):
   x=.6+j*.401
   y=min(7.65-(x-11.25)*.312,5.81+(x-.34)*.111 if x<=7.6 else 6.615+(x-7.6)*.284)
   cube(V(x,(y+5.701)/2,z),.394,y-5.701,.147,wood[j%6])
  for x in [8.41,9.89,11.37,12.85,14.33]:
   h=1.031-abs(11.37-x)*.219
   cube(V(x,6.18+.5*h,z-.091),1.309,h,.099,ink)
   for j in range(5):
    cube(V(x,6.18+(j+.5)*h/5,z-.15),1.204,h*.14,.085,patina)
   cube(V(x,6.18,z-.199),1.38,.07,.136,brass)
 # Roofed steam flues at unequal heights over the glue pots.
 for x,z,h in [(14,51,8.79),(14,52,8.12),(11,52,9.35)]:
  def at(y):return V(x,y,z)
  rod(at(5.65),at(h),.197,iron,10)
  for y in [7.44,h-.55,h-.16]:rod(at(y),at(y+.083),.231,copper,10)
  for s in sides:rod(at(h-.04)+X*.17*s,at(h+.21)+X*.17*s,.036,brass)
  frustum(at(h+.17),at(h+.36),.393,.054,patina,12)
 for x in [7.92,10.08]:
  cube(V(x,5.779,39.391),.117,.135,.46,iron)
  rod(V(x,5.77,39.305),V(x,4.564,39.305),.029,brass)
 typeplate(V(9,4.57,39.305),3.105,.957,terms['menders']+terms['slip'])
 for x in [3.5,14.5]:
  for z in [40,47,54]:
   p=V(x,3.89,z)
   rod(p+Y*.21,p+Y*1.36,.029,iron)
   frustum(p+Y*.17,p+Y*.395,.351,.093,patina,12)
   rod(p+Y*.14,p+Y*.18,.36,brass,12)
   frustum(p-Y*.16,p+Y*.152,.107,.174,lit,12)
   rod(p-Y*.188,p-Y*.136,.154,brass,12)
 # The track end continues to a crosspiece instead of hanging in air.
 cube(V(5.35,5.123,50.475),6.77,.158,.202,iron)
 finish('Mero - copper ridge and knees',V(9,4,48),Post=6,Gantry=3,Knee_brace=6,Hoist_loft=1)

def bench():
 begin()
 for i in range(8):
  cube(V(11.798+i*.275,.862,45.2),.271,.156,5.25,wood[(i+1)%6])
 for x in [11.86,13.66]:
  for h in [.225,.746]:
   cube(V(x,h,45.2),.12,.121,5.016,oak)
  for z in [42.828,45.2,47.555]:
   cube(V(x,.397,z),.187,.794,.187,teak)
   cube(V(x,.063,z),.216,.126,.216,blue)
   rod(V(x-.138,.226,z),V(x+.138,.226,z),.045,brass,8)
 for z in [42.828,45.2,47.555]:
  cube(V(12.76,.226,z),2.006,.14,.126,oak)
  cube(V(12.76,.745,z),2.006,.14,.126,oak)
 for i in range(5):
  p=V(12.59,.94,43.374+i*.825)
  # Graduated, hollow shell trials. The top is open, showing wall thickness.
  r=.303-.025*i
  cube(p+Y*.028,.695,.056,.688,blue)
  rings=[(.054,r*.68),(.124,r*.71),(.17,r),(.226+i*.046,r*.89),(.263+i*.05,r*1.032),(.262+i*.05,r*.876),(.204+i*.05,r*.712),(.123,r*.602)]
  for j,((h,u),(k,v)) in enumerate(pairwise(rings)):
   col=[brass,patina,mint if i%2 else shell,'c4a583',gold,blue,ink][j]
   if j<4:frustum(p+Y*h,p+Y*k,u,v,col,14,False)
   else:strip(circle(p+Y*h,X,Z,u,14),circle(p+Y*k,X,Z,v,14),col)
  rod(p+Y*.059,p+Y*.13,r*.599,ink,14)
  for s in sides:
   rod(p+V(s*.32,.057,-.31),p+V(s*.32,.075,-.31),.019,gold)
 # Copper binding wire, a hanging oilskin and small dye brushes.
 for j in range(3):
  p=V(13.414,.94,46.43+.373*j)
  rod(p,p+Y*.268,.094,oak)
  for k in range(7):rod(p+Y*(.033+k*.028),p+Y*(.059+k*.028),.132,copper if j%2 else warm,10)
  for h in [0,.229]:rod(p+Y*h,p+Y*(h+.039),.16,teak)
 for j in range(6):
  p=V(11.83,.982,43.63+j*.114)
  u=(X+Z*(.043*sin(j))).unit()
  rod(p,p+u*.31,.042,[teak,blue,red][j%3],7)
  rod(p+u*.302,p+u*.368,.043,brass,7)
  frustum(p+u*.364,p+u*(.482+.013*j),.033,.043,'e6ce99',7)
 for j in range(18):
  def cloth(t,k):
   return V(11.631+.046*sin(1.3*t)+max(0,k)*.69,.954+min(0,k)*(.455+.032*sin(t))+.007*sin(t),45.24+.062*t)
  for k,l in [(-1,0),(0,1)]:
   face(brass if j in [1,16]else ['b95732','a44b2b','994a30'][j%3],cloth(j,k),cloth(j,l),cloth(j+1,l),cloth(j+1,k))
 finish('Mero - shell trials and brush roll',V(13,1,45),Trestle=1,Test_blank=5)
def export():
 rows=[]
 for line in (home/'original.tsv').read_text(encoding='utf8').splitlines():
  group,label,obj,rid,active,col,*rest=line.split('\t')
  if group.startswith("Mender's house -") and label in hidden:
   assert active=='1'
   rows.append((hidden[label][0],label,obj,rid,col))
 for label,(_,cnt) in hidden.items():assert sum(row[1]==label for row in rows)==cnt,label
 for file,items in [('Hide',rows),('Models',models)]:
  (home/(file+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n' for r in items),encoding='utf8')
if __name__=='__main__':
 well();loft();bench();export()




