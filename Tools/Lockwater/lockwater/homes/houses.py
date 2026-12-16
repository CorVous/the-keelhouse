"""Upper Lockwater. All positions correspond to the visible Yoke snapshot."""
from pathlib import Path
import sys,collections
here=Path(__file__).resolve().parent
sys.path.insert(0,str(here.parent))
import menders as m
from menders import *
import details
m.home=here
wash='Between Houses - common court and wash yard'
canal='Canal household - shared rooms and net loft'
rain='Rain Kitchen - common table'
rows=[s.split('\t') for s in (here.parent/'original.tsv').read_text(encoding='utf8').splitlines()]
targets=[s for s in rows if s[0] in [wash,canal,rain] and s[4]=='1' and s[1] not in ['Soak','Basin']]
replacements={}
def pack(title,org,group,labels):
 finish(title,V(*org))
 for label in labels.split('|'):
  assert (group,label)not in replacements,label
  replacements[group,label]=title
def write():
 assert set(replacements)=={tuple(r[:2])for r in targets},set(replacements)^{tuple(r[:2])for r in targets}
 hiddenrows=[(replacements[g,label],label,obj,rid,col) for g,label,obj,rid,active,col,*etc in targets]
 for name,records in [('Models',models),('Hide',hiddenrows)]:
  (here/(name+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in records),encoding='utf8')
 assert len(set(r[3] for r in hiddenrows))==len(hiddenrows)
 print(len(hiddenrows),'renderers;',sum(r[6]for r in models),'triangles')
brick='aa543a';saffron='d8893b';linen='f8e5c5';indigo='364967';rose='cb6850';cream='e4c199';slip='69877d';ivy='899756'
def turned(o,profile,n=10):
 # Lathe profiles wind upward around the outside, downward on the inside.
 last=None
 for height,radius,color in profile:
  pts=circle(o+Y*height,X,Z,radius,n)
  if last:strip(last,pts,color)
  last=pts
def lamp(x,y,z,ceiling,col=patina):
 p=V(x,y,z)
 rod(p+Y*.258,V(x,ceiling,z),.018,iron,6)
 turned(p,[(-.179,.07,''),(-.14,.123,brass),(.033,.17,lit),(.145,.114,lit),(.14,.352,brass),(.279,.083,col),(.314,.024,copper)],12)
 rod(p-Y*.18,p-Y*.162,.074,brass,9)
def bench(x,z,L,forward=Z):
 u=Y.cross(forward);o=V(x,5,z)
 for i in range(3):
  box(o+Y*.432+forward*((i-1)*.24),u*(L/2),Y*.058,forward*.115,wood[1+i])
 for h in [.628,.902]:
  box(o+Y*h-forward*.32,u*(L/2),Y*.118,forward*.051,patina if h<.7 else blue)
 for s in sides:
  q=o+u*(L*.5-.27)*s
  box(q+Y*.194,u*.078,Y*.194,forward*.302,oak)
  box(q+Y*.726-forward*.318,u*.05,Y*.354,forward*.069,copper)
  rod(q+Y*.904-forward*.398,q+Y*.904-forward*.231,.034,brass,6)
def table(x,z,w,d,h):
 p=V(x,5,z)
 for i in range(5):cube(p+Y*(h-.057)+Z*((i-2)*d*.2),w,.114,d*.2-.005,wood[(i+1)%6])
 for s in sides:
  q=p+X*s*(w/2-.222)
  cube(q+Y*(h-.172),.158,.124,d-.15,shade)
  for k in sides:
   r=q+Z*k*(d/2-.204)
   cube(r+Y*(h-.189)*.5,.13,h-.182,.13,teak)
   cube(r+Y*.052,.143,.104,.143,blue)
  cube(q+Y*.191,.098,.116,d-.268,oak)
 cube(p+Y*.205,w-.472,.116,.096,oak)
def cabinet(x,z,L,y,h,d,n,col):
 cube(V(x,y+h/2,z+.032),L-.061,h-.035,d-.075,shade)
 for height in [y+.063,y+h-.058]:cube(V(x,height,z),L,.115,d,col)
 for j in range(n):
  q=V(x+(j+.5-n*.5)*((L-.1)/n),y+h*.5,z-d*.5+.022)
  cube(q,(L-.1)/n-.02,h-.259,.078,wood[(j+2)%6])
  cube(q-Z*.045,(L-.1)/n-.131,h-.35,.03,col)
  cube(q-Z*.072+Y*.154,.158,.043,.047,brass)
def panel(q,u,width,height,col):
 # Inset tile with a glaze diamond.
 n=u.cross(Y)
 box(q,u*(width*.5),Y*(height*.5),n*.034,col)
 box(q+n*.039,u*(width*.42),Y*(height*.42),n*.009,blue)
def curtain(p,u,L,H,count,col,phase=0):
 normal=u.cross(Y)
 for i in range(count):
  start=p+u*((i+.5-count/2)*L/count)
  def point(a,b):
   t=a/8
   return start+u*(t-.5)*L/count*.986 -Y*(b*H*(.95+.055*sin(t*pi)+.042*cos(i+phase)))+normal*(.046*sin(t*4*pi+phase+i)+b*b*.106*sin(i+t*2.1))
  for j,k,c in [(0,.799,col[i%len(col)]),(.799,.848,cream),(.848,1,col[i%len(col)])]:
   for a in range(8):
    face(c,point(a,j),point(a+1,j),point(a+1,k),point(a,k))
def bowl(p,col,food):
 turned(p,[(0,.069,''),(.02,.074,blue),(.046,.095,col),(.121,.136,col),(.146,.138,brass),(.146,.121,linen),(.069,.082,cream)],10)
 rod(p+Y*.068,p+Y*.092,.103,food,10)
 for j in [-1,0,1]:
  q=p+Y*.094+X*.036*j
  rod(q,q+Y*.022,.017,ivy if j else rose,5)
def crock(p,h,r,col):
 turned(p,[(0,r*.72,''),(.03,r*.78,blue),(h*.48,r,col),(h*.86,r*.91,col),(h*.92,r*.77,brass),(h,r*.88,teak),(h+.032,r*.41,warm),(h+.033,.008,teak)])
 rod(p+Y*h,p+Y*(h+.074),.031,blue,7)
def kitchens():
 begin()
 cube(V(5.1,6.96,77.84),10.6,3.92,.32,oak)
 for x in [.15,10.12]:
  cube(V(x,6.96,74.55),.32,3.92,6.55,brick)
  for z in [71.444,74.446,77.556]:
   cube(V(x,6.947,z),.388,3.894,.153,oak)
  for h in [5.221,6.13,8.419]:cube(V(x,h,74.55),.37,.135,6.492,blue)
  for z in [72.991,76.0]:
   cube(V(x,7.382,z),.353,1.674,2.61,shade)
   for j in range(6):
    for k in range(2):
     cube(V(x,7.002+k*.789,z+(j-2.5)*.419),.366,.734,.367,[patina,slip,'88a498'][j%3])
 for x in [.28,10.02]:
  cube(V(x,6.897,71.04),.309,3.794,.29,oak)
  for h in [5.168,5.331,7.42,8.546]:
   cube(V(x,h,71.04),.334,.088,.328,brass)
  beam(V(x,7.462,71),V(x+(.92 if x<1 else -.92),8.589,71),.164,.188,teak)
 # Awning rail and pleated split curtain let both tables read from the yard.
 cube(V(5.1,8.722,71.066),10.61,.285,.34,blue)
 for x in [.28,2.24,5.1,7.83,10.02]:cube(V(x,8.684,74.3),.197,.367,6.71,oak)
 for x in [1.172,3.701,6.499,9.025]:cube(V(x,8.808,74.508),.147,.181,6.62,teak)
 rod(V(-.149,8.598,70.818),V(10.468,8.598,70.818),.052,copper)
 for x in [.28,10.02]:
  rod(V(x,8.598,70.812),V(x,8.598,71.12),.049,brass)
 curtain(V(5.15,8.603,70.815),-X,10.574,.682,13,[indigo,blue,indigo],.07)
 typeplate(V(5.15,8.512,70.633),2.072,.606,terms['rain']+terms['pot'])
 cube(V(5.15,8.544,70.761),1.817,.159,.188,oak)
 cabinet(5,76.9,9.76,5,1.08,1.35,12,blue)
 cube(V(5.1,6.768,77.583),9.62,1.233,.116,shade)
 for j in range(24):
  for i in range(3):
   cube(V(.502+j*.4,6.369+i*.4,77.513),.391,.393,.041,[patina,slip,blue,patina][(i*2+j)%4])
 for j in range(7):
  p=V(1.44+j*1.17,6.08,76.85)
  crock(p,.234+j%3*.086,.211,[patina,brick,indigo,slip][j%4])
  if j in [0,3,6]:
   for k in range(3):
    cube(p+V(.286,.035+.066*k,-.281),.332,.066,.258,[linen,cream,indigo][k])
 cube(V(5.1,7.636,77.378),9.581,.175,.495,teak)
 cube(V(5.1,7.556,77.154),8.6,.077,.167,lit)
 for j in range(13):
  x=.828+j*.701
  cube(V(x,7.966,77.569),.648,.491,.189,blue)
  cube(V(x,7.966,77.468),.538,.387,.035,wood[j%6])
  cube(V(x,7.853,77.431),.165,.048,.047,brass)
 details.supper()
 pack('Yamu - split awning and pantry',(5,7,74),rain,'Service wall|Kitchen gable|Hearth post|Entrance valance|Counter|Tiled splashback|Serving lamp|Crock')
 begin()
 for i,x in enumerate([2.24,7.83]):
  table(x,73.41,2.55,1.2,.8);bench(x,74.67,2.55,-Z)
  p=V(x,5.8,73.41)
  rod(p,p+Y*.051,.417,blue,14)
  turned(p,[(.05,.229,''),(.081,.317,iron),(.234,.373,ink),(.257,.387,brass),(.258,.352,iron),(.17,.309,shade)],14)
  rod(p+Y*.196,p+Y*.22,.344,'bd5b32'if not i else'cc9a59',14)
  for j in range(13):
   t=j*2.39996
   q=p+V(cos(t),0,sin(t))*(.255*sqrt(j/13))+Y*.211
   rod(q,q+Y*(.042+.016*sin(j)),.053,[cream,ivy,rose,'f9cb66'][j%4],6)
  for s in sides:
   q=p+X*.364*s+Y*.187
   path([q-Z*.092,q+X*s*.089-Z*.092,q+X*s*.089+Z*.092,q+Z*.092],.021,copper,6)
   for t in sides:
    q=p+X*.944*s+Z*.271*t
    cube(q+Y*.004,.492,.008,.43,indigo if i else brick)
    bowl(q+Y*.008,linen if s<0 else mint,'f8dfa1')
    for k in sides:
     e=q-X*(s*.188+k*.013)+Y*.018
     rod(e-Z*.148,e+Z*.163,.009,teak,5)
  cube(V(x,8.46,73.421),.24,.157,6.812,blue)
  for s in sides:rod(V(x+.122*s,8.457,70.011),V(x+.122*s,8.457,76.835),.032,copper,6)
  for j in range(4):
   # Increasing bell diameters, suspended from the gutter by copper wire.
   q=V(x,8.26-.211*j,72+.87*j);r=.156+j*.045
   rod(q,V(x,8.421,q[2]),.018,brass,6)
   turned(q,[(-.17,r,''),(-.126,r,brass),(-.04,.739*r,patina if j%2 else cream),(.092,.54*r,blue),(.141,.12*r,brass)])
   rod(q-Y*.229,q+Y*.088,.016,iron,5)
   rod(q-Y*.225,q-Y*.169,.046,lit,8)
  cube(V(x+.253,8.348,73.553),.609,.094,.089,oak)
  lamp(x+.516,7.36,73.553,8.37,brick)
 pack('Yamu - supper and rain bells',(5,7,73),rain,'Dining table|Seat|Backrest|Leg|Bowl|Hot pot|Gutter|Rain bell')


def tub(x,z,w,d,y):
 # A recessed lip retains the existing Soak and Basin surfaces.
 p=V(x,5,z);h=y-5
 cube(p+Y*(h-.144)*.5,w-.02,h-.144,d-.02,blue)
 for s in sides:
  cube(p+X*(w*.5-.071)*s+Y*(h-.043),.132,.173,d-.017,cream)
  cube(p+Z*(d*.5-.072)*s+Y*(h-.042),w-.274,.175,.134,linen)
  for j in range(9):
   cube(p+Z*(d*.5-.022)*s+X*((j-4)*(w-.104)/9)+Y*(h*.5-.04),(w-.104)/9-.009,h-.197,.065,[slip,patina,blue][j%3])
def baths():
 begin()
 cube(V(7.9,7.4,56.17),10.999,4.8,.338,brick)
 cube(V(6.32,7.4,60.43),7.84,4.8,.34,brick)
 for x in [2.56,13.22]:
  cube(V(x,7.4,58.456),.32,4.8,4.212,brick)
  for z in [56.212,58.443,60.413]:cube(V(x,7.312,z),.37,4.62,.241,oak)
  for h in [5.48,7.976,9.353]:cube(V(x,h,58.387),.353,.145,4.368,blue)
 for h in [5.195,6.084,8.242,9.397]:
  cube(V(7.9,h,56.153),11.037,.166,.421,teak if h>7 else blue)
  cube(V(6.32,h,60.43),7.882,.143,.415,blue)
 for i in range(5):
  x=3.59+2.142*i
  # Canal-facing fluted privacy glass and a salt-stained projecting hood.
  cube(V(x,7.169,55.974),1.899,1.819,.116,blue)
  for j in range(7):
   cube(V(x+(j-3)*.241,7.164,55.911),.213,1.588,.078,[slip,patina,'9fb9a3'][j%3])
  for y in [6.281,8.041]:cube(V(x,y,55.886),1.978,.105,.226,copper)
  cube(V(x,7.193,56.37),1.874,1.771,.11,blue)
  for j in range(4):
   cube(V(x+(j-1.5)*.449,7.175,56.448),.399,1.582,.081,slip if j%2 else mint)
 for h in [5.28,5.844,6.407]:
  for i in range(12):
   cube(V(2.972+i*.886,h,56.401),.867,.546,.096,[patina,slip,blue][(i+round(h*3))%3])
 cube(V(7.9,9.74,58.35),11.7,.32,5.5,blue)
 for x in [2.339,4.972,7.552,10.196,13.369]:
  cube(V(x,9.51,58.35),.161,.194,5.478,oak)
 for z in [55.613,61.083]:rod(V(2.05,9.805,z),V(13.75,9.805,z),.091,brass,9)
 for i in range(3):
  x=3.77+2.6*i
  q=V(x,9.9,57)
  turned(q,[(0,.658,''),(.293,.602,blue),(.621,.437,patina),(.717,.328,brass),(1.014,.328,copper),(1.086,.393,brass)],12)
  for j in range(6):
   p=q+V(cos(j*pi/3),0,sin(j*pi/3))*.329
   rod(p+Y*1.02,p+Y*1.413,.033,iron,6)
  turned(q,[(1.369,.58,''),(1.446,.58,brass),(1.69,.183,patina),(1.801,.071,copper),(1.824,.011,gold)],12)
  rod(q+Y*.94,q+Y*1.387,.262,ink,10)
  cube(V(x,10.192,60.443),1.768,.601,.764,blue)
  for j in range(4):cube(V(x,9.991+.133*j,60.839),1.6,.072,.132,teak)
  # Paired pipes lead from cold header to vent and individual spouts.
  for s in sides:
   path([V(x+.226*s,10.23,57.2),V(x+.226*s,10.074,57.8),V(x+.226*s,10.074,60.183)],.082,copper,7)
  cube(V(x,7.227,60.645),2.316,1.587,.128,ink)
  for j in range(5):
   cube(V(x+.423*(j-2),7.198,60.728),.384,1.391,.071,['9eb7ad',mint,slip][(i+j)%3])
  for h in [6.412,7.746,8.036]:cube(V(x,h,60.764),2.399,.063,.15,brass)
  tub(x,61.38,2.596,1.3,5.75)
  p=V(x,6.02,60.777)
  path([p-Z*.24,p,p+Y*.229,p+Y*.229+Z*.429,p+Y*.077+Z*.429],.041,copper,8)
  rod(p+X*.116,p-X*.116,.027,brass,7)
  rod(p+Y*.063+Z*.429,p+Y*.118+Z*.429,.058,brass,8)
  for s in sides:rod(p+X*s*.106-Y*.046,p+X*s*.106+Y*.046,.054,blue,8)
  # Small folded towels, each bath has a different tally.
  for j in range(i+1):
   cube(V(x+.825,5.831+j*.082,61.922),.473,.082,.202,[linen,rose,indigo][j])
 for x in [2.41,5.071,7.669,10.242]:
  rod(V(x,5.069,60.69),V(x,9.711,60.69),.081,copper,8)
  for h in [5.332,6.109,8.222,9.374]:rod(V(x,h,60.69),V(x,h+.086,60.69),.099,brass,8)
 tub(5.02,57.73,4.34,2.28,5.675)
 bench(9.71,57.08,3.6)
 lamp(9.96,8.27,58.65,9.67)
 curtain(V(11.77,9.49,60.43),X,2.984,1.415,5,[patina,blue])
 rod(V(10.147,9.461,60.43),V(13.307,9.461,60.43),.044,brass)
 # From the north the glyphs face the opposite way.
 sign=V(11.721,9.575,61.219)
 cube(sign,1.562,.536,.234,blue)
 for a,b,c,d in strokes(terms['baths']):
  rod(sign+V(-a*.349,b*.349,.119),sign+V(-c*.349,d*.349,.119),.018,cream,6)
 pack('Muku - flues and wash stones',(8,7,58),wash,'Bathhouse back|Steam wall|Wash wall|Hot plunge|Drying terrace|Steam window|Exhaust|Vent|Wash basin|Door curtain')
 begin()
 for x in [2.3,11.7]:
  rod(V(x,9.54,60.661),V(x,9.08,62.3),.047,iron,7)
  rod(V(x,8.482,60.531),V(x,9.08,62.3),.032,copper,7)
 def line(x):return V(x,9.08-.401*sin((x-2.3)/9.4*pi),62.3)
 path([line(2.3+j*9.4/32)for j in range(33)],.019,oak,5)
 for i in range(7):
  x=3.36+i*1.15
  width=[.847,.631,.943,.641,.942,.652,.779][i]
  depth=[1.213,.86,1.58,.67,1.163,.783,1.027][i]
  p=line(x)
  color=[indigo,linen,patina,rose,linen,saffron,indigo][i]
  def pt(t,k):
   return line(x+(t-.5)*width)+V(.092*k*k*sin(i),-depth*k-.048*sin(t*pi)*k,.136*k*sin(i+1)+.076*sin(t*5*pi+i)*(.23+k))
  for s in sides:
   q=line(x+width*.392*s)
   cube(q,.044,.185,.111,warm)
  for j in range(13):
   for k,l in pairwise([0,.321,.697,.76,.865,.901,1]):
    a,b=j/13,(j+1)/13
    face(cream if k in [.697,.865] else color,pt(a,k),pt(b,k),pt(b,l),pt(a,l))
  if i in [1,3,5]:
   for s in sides:
    a=0 if s<0 else 1
    a1=pt(a,0);a2=pt(a,.346)
    face(color,a1,a2,a2+X*s*.144-Y*.079,a1+X*s*.174-Y*.085)
 pack('Muku - family washing',(7,8,62),wash,'Line bracket|Clothesline|Laundry')
def courts():
 begin()
 # Courtyard pavers are flush with the shared household and Loom Lane thresholds.
 cube(V(12,4.739,67),23.996,.298,21.996,shade)
 stones=['9b8266','a48b70','9d826a','988066','a38b6b','ae957c']
 for i in range(24):
  cuts=[0]+[1.5*j+.728*(i%2)for j in range(i%2==0,16)]+[24]
  for j,(a,b)in enumerate(pairwise(cuts)):
   cube(V((a+b)*.5,4.94,56+(i+.5)*22/24),b-a-.012,.12,22/24-.012,stones[(i*7+j*3+j//3)%6])
 for i in range(7):
  p=V(5.1+i*1.28,5.018,69.7)
  cube(p,.78,.035,.78,blue)
  cube(p+Y*.019,.651,.008,.651,cream)
  box(p+Y*.026,(X+Z)*.158,Y*.004,(Z-X)*.158,patina if i%2 else brick)
 cube(V(11.505,2.22,59.81),22.98,4.44,7.58,'43595b')
 for s in sides:
  z=59.81+s*3.764
  for i in range(10):
   p=V(1.026+2.32*i,0,z)
   cube(p+Y*2.178,.397,4.356,.214,blue)
   for h in [.441,3.944]:
    cube(p+Y*h,.521,.288,.261,copper)
  for h in [1.1,3.478,4.229]:cube(V(11.5,h,z),22.999,.119,.177,slip)
 # The Forgotten Platform and tracks occupy the entire space underneath.
 # Keep all of this soffit inside the original deck depth.
 for x in [.34,6.471,12.446,18.618,23.653]:
  cube(V(x,4.539,70.721),.268,.178,14.475,oak)
 for z in [64,67.2,70.4,73.6,76.8]:
  cube(V(12,4.548,z),23.995,.171,.241,blue)
 cube(V(11.5,4.512,59.782),22.979,.164,7.52,blue)
 pack('Muka - quay and welcome tiles',(12,4,67),wash,'Courtyard|Quay foundation|Welcome tiles')
 begin()
 p=V(15.21,5.008,66.8)
 cube(p,.38,.02,20.7,blue)
 for s in sides:cube(p+X*s*.17+Y*.008,.033,.013,20.699,brass)
 for j in range(46):
  cube(V(15.21,5.019,56.681+.45*j),.291,.007,.048,patina)
 pack('Yamu - rain drain',(15,5,67),rain,'Watercourse')
 begin()
 for b in [(5.1,64.5,3,X),(13.05,64.98,2.38,-X),(19,70.6,2.54,-Z),(19,68,2.54,Z)]:bench(*b)
 table(19,69.3,1.75,1.55,.68)
 p=V(19,5.68,69.3)
 cube(p+Y*.013,1.429,.026,1.318,blue)
 for j in range(7):
  for i in range(6):
   cube(p+Y*.029+X*.191*(j-3)+Z*.191*(i-2.5),.182,.009,.182,cream if (i+j)%2==1 else patina)
 for j,k,s in [(1,2,1),(2,3,1),(2,5,-1),(4,1,-1),(5,4,-1)]:
  q=p+Y*.033+X*.191*(j-3)+Z*.191*(k-2.5)
  turned(q,[(0,.073,''),(.047,.066,brass),(.115,.039,indigo if s<0 else shell),(.146,.069,brick if s<0 else cream),(.188,.009,brass)],8)
 cube(V(9,5.065,64.65),4.1,.13,2.7,teak)
 for k in range(9):cube(V(9,5.195,63.45+k*.3),4.092,.13,.294,wood[k%6])
 cube(V(9,5.269,64.63),3.771,.018,2.433,indigo)
 for s in sides:
  cube(V(9,5.28,64.63+s*1.122),3.688,.008,.051,saffron)
 for j in range(4):
  q=V(8+j*.66,5.278,64.6)
  col=[rose,patina,saffron,mint][j]
  cube(q+Y*.168,.485,.336,.459,col)
  cube(q+Y*.352,.543,.042,.506,blue)
  if j in [1,2]:
   frustum(q+Y*.372,q+Y*.543,.257,.024,brick,7)
  else:
   for s in sides:
    beam(q+Y*.363+X*s*.249,q+Y*.528,.051,.49,cream)
    edge=q+Z*.217*s
    face(col,edge+Y*.361-X*.252*s,edge+Y*.531,edge+Y*.361+X*.252*s)
  for s in sides:
   cube(q+Z*s*.233+Y*.124,.102,.244,.024,oak)
   for k in sides:cube(q+Z*s*.237+X*k*.144+Y*.204,.067,.08,.023,gold)
 pack('Muka - house toys and shell game',(13,5,65),wash,'Game board|Marker|Low play island|Play block|Backrest|Leg|Seat')



def house():
 begin()
 # Alongside the slip. Retain the low front-window sight lines.
 for x in [-12.7,-6,0]:
  for z in [50.3,56.4,63.2]:
   rod(V(x,-1.611,z),V(x,4.684,z),.249,blue,9)
   for y in [.361,3.429,4.231]:
    rod(V(x,y,z),V(x,y+.145,z),.278,copper,9)
   if x!=0:
    beam(V(x,3.372,z),V(x+1.332,4.563,z),.168,.226,teak)
   if x!=-12.7:
    beam(V(x,3.372,z),V(x-1.332,4.563,z),.168,.226,teak)
  cube(V(x,4.556,56.75),.354,.266,13.491,shade)
 for z in [50.3,56.4,63.2]:
  cube(V(-6.5,4.569,z),13,.231,.345,teak)
 cube(V(-6.5,4.788,56.75),12.997,.216,13.495,shade)
 for i in range(42):
  z=50+(i+.5)*13.5/42
  cuts=[-13,-9.752+(i%3)*.885,-4.83+(i%3)*.655,0]
  for j,(a,b) in enumerate(pairwise(cuts)):
   cube(V((a+b)*.5,4.945,z),b-a-.008,.11,13.5/42-.006,wood[(i+j+i//3)%6])
 cube(V(-12.87,7,56.75),.26,4,13.5,cream)
 cube(V(-6.496,7,63.362),12.986,4,.274,brick)
 cube(V(-.13,7,54.5),.26,4,9,brick)
 cube(V(-.13,7,63),.26,4,1,brick)
 cube(V(-.13,8.66,60.75),.27,.68,3.502,oak)
 cube(V(-.28,5.016,60.75),1.12,.032,3.25,patina)
 for s in sides:
  cube(V(-.28,5.034,60.75+s*1.542),1.103,.006,.063,brass)
  cube(V(-.134,6.705,60.75+s*1.793),.338,3.409,.164,blue)
 for y in [5.162,6.082,8.678]:
  cube(V(-6.545,y,63.339),12.908,.138,.361,teak)
  cube(V(-12.858,y,56.71),.322,.149,13.39,teak)
  cube(V(-.116,y,54.488),.321,.137,9.02,teak)
 for z in [50.147,53.616,56.718,59.909,63.209]:
  cube(V(-12.86,7,z),.336,3.997,.156,oak)
  if z<59:cube(V(-.142,7,z),.369,3.992,.141,blue)
  cube(V(-6.5,8.872,z),12.981,.243,.219,oak)
 for x in [-12.497,-9.138,-7.323,-.446]:cube(V(x,7,63.337),.158,3.988,.396,blue)
 cube(V(-6.498,5.53,50.141),12.994,1.06,.277,blue)
 for h in [5.078,5.913,6.044,8.392,8.797]:
  cube(V(-6.5,h,50.131),12.987,.115,.334,teak if h<6 else oak)
 for i in range(7):
  x=-12.6+2.05*i
  cube(V(x,7.514,50.14),.142,3.022,.198,teak)
  for h in [6.117,8.461]:
   cube(V(x,h,50.14),.181,.139,.238,copper)
  if i==6:continue
  for j in range(4):
   cube(V(x+.335+j*.459,8.609,50.139),.421,.321,.057,[mint,slip,patina,slip][(i+j)%4])
  cube(V(x+1.025,5.494,49.991),1.817,.591,.073,patina)
  cube(V(x+1.025,5.488,49.95),1.598,.417,.031,blue)
  for s in sides:
   beam(V(x+1.025+s*.147,5.472,49.92),V(x+1.025+s*.722,5.624,49.919),.043,.037,brass)
  if i in [0,2,5]:
   # Split exterior shutters leave the middle open.
   for s in sides:
    anchor=V(x+1.025+s*.907,7.214,50.032)
    u=V(-s*.274,0,-.313);v=u.cross(Y).unit()
    box(anchor+u*.5,u*.5,Y*1.051,v*.033,blue)
    for j in range(9):
     box(anchor+u*.5+Y*(j-4)*.204,u*.432,Y*.073,v*.051,patina)
 # Offset gable roof slopes land above the retained ceiling and below the nearby loft.
 cube(V(-6.655,9.129,56.545),13.986,.298,14.683,shade)
 for z in [49.322,63.809]:
  cube(V(-6.654,9.269,z),13.998,.259,.181,blue)
  for j in range(25):
   x=-13.4+j*.562
   dy=min((x+13.744)*.31,(.46-x)*.171)
   cube(V(x,9.278+dy*.5,z),.556,.079+dy,.161,wood[j%6])
 for s in sides:
  a=V(-8.729,10.876,49.162);b=V(-13.712 if s<0 else .409,9.321,49.162)
  beam(a+Z*7.409,b+Z*7.409,.147,14.809,'205258')
  for j in range(21):beam(a+Z*j*.739+Y*.072,b+Z*j*.739+Y*.072,.069,.086,patina)
  beam(a-Z*.029,b-Z*.029,.223,.131,copper)
  rod(b,b+Z*14.854,.136,teak,10)
  for k in range(4):
   x=-12.89 if s<0 else -.143
   z=50.232+k*4.226
   beam(V(x,8.167,z),V(x+s*.603,9.054,z),.106,.119,oak)
 rod(V(-8.729,10.906,49.043),V(-8.729,10.906,64.089),.138,copper,10)
 # A fixed net dries on a spar on the seaward side, clear of the bay.
 rod(V(-12.667,5.432,49.759),V(-6.624,5.432,49.759),.057,teak,9)
 for x in [-12.48,-9.471,-6.753]:rod(V(x,5.435,49.759),V(x,5.436,50.094),.037,brass)
 def net(i,j):
  t=i/18
  return V(-12.452+t*5.641,5.433-j*.34*(.81+.24*sin(pi*t)),49.765-.156*sin(t*3*pi)*j/6)
 for i in range(19):
  path([net(i,j) for j in range(7)],.011,'d0ae77',4)
  if i%3==0:rod(net(i,6)-X*.104,net(i,6)+X*.104,.079,rose if i%2 else cream,7)
 for j in range(1,7):path([net(i,j)for i in range(19)],.012,warm,4)
 for x in [-10.602,-4.367,-1.308]:lamp(x,8.175,49.599,9.1,brick)
 pack('Naku - drying net and window bays',(-6,6,57),canal,'Home|House pile|West wall|Rear wall|Court wall|Jamb|Lintel|Threshold|Roof|Bay sill|Window stile')
def bedding():
 begin()
 # The long front room sits on storage drawers. Piped cushions are segmented.
 cube(V(-4.6,5.22,50.764),6.591,.44,.861,blue)
 for j in range(8):
  p=V(-7.444+j*.811,5.218,51.192)
  cube(p,.776,.291,.034,teak)
  cube(p+Z*.042,.171,.043,.054,brass)
 for j in range(4):
  p=V(-6.956+j*1.568,5.501,50.75)
  cube(p,1.553,.132,.832,indigo if j%2 else blue)
  cube(p+Z*.416,1.514,.026,.017,cream)
  for s in sides:cube(p+X*s*.694+Y*.067,.052,.006,.794,rose)
 cube(V(-8,7,53.53),.215,4,6.995,linen)
 for h in [5.174,6.239,8.549]:cube(V(-8,h,53.53),.252,.143,6.996,oak)
 for z in [50.561,52.514,54.613,56.939]:cube(V(-8,7,z),.277,3.991,.157,teak)
 for j in range(4):
  p=V(-8,6.29,61.031+j*.64)
  cube(p,.176,2.58,.636,blue)
  cube(p,.215,2.292,.491,cream if j%2 else mint)
  for k in range(6):cube(p+Y*(k-2.5)*.359,.227,.041,.553,wood[k])
 for i,z in enumerate([52.1,54.18,61.74]):
  cube(V(-11.25,5.22,z),2.758,.435,1.642,oak)
  for s in sides:
   p=V(-9.861,5.233,z+.393*s)
   cube(p,.057,.301,.729,teak)
   cube(p+X*.044,.043,.042,.192,brass)
  cube(V(-11.26,5.471,z),2.647,.118,1.543,linen)
  # Gently crown each sleeping mat, turned-down contrasting hem.
  col=[indigo,brick,patina][i]
  def quilt(j,k):
   x=j/14;t=k/12
   return V(-11.958+2.043*x,5.553+.065*sin(t*pi)+.028*sin(5*pi*t+x)*sin(x*pi)-.245*max(0,(x-.93)/.07),z+1.56*(t-.5))
  for j in range(14):
   for k in range(12):
    c=cream if k in [1,10] or j in [1,12] else (rose if (j+2*k)%11==2 else col)
    face(c,quilt(j,k),quilt(j+1,k),quilt(j+1,k+1),quilt(j,k+1))
  # Soft pillows are closed pinched lenses.
  for s in sides:
   def pt(j,k):
    a=j/6;b=k/8
    return V(-12.239+.628*(a-.5),5.599+s*(.027+.096*sin(pi*a)*sin(pi*b)),z+1.232*(b-.5))
   for j in range(6):
    for k in range(8):
     corners=[pt(j,k),pt(j+1,k),pt(j+1,k+1),pt(j,k+1)]
     face(linen if k!=1 else cream,*(corners if s>0 else corners[::-1]))
  cube(V(-12.239,5.598,z),.627,.055,1.231,cream)
  lamp(-12.257,6.629,z-.576,9.016,indigo)
 cube(V(-11.94,5.454,57.65),1.588,.895,2.999,blue)
 cube(V(-11.94,5.853,57.65),1.607,.101,3.016,teak)
 for i in range(4):
  p=V(-12.254,5.907,56.619+i*.427)
  rod(p,p+Y*.309,.091,[indigo,rose,patina,saffron][i],8)
  for h in [.008,.279]:rod(p+Y*h,p+Y*(h+.038),.122,brass,8)
 for j in range(3):cube(V(-11.603,5.938+j*.062,58.596),.753,.062,.598,[cream,rose,indigo][j])
 details.textile()
 pack('Naku - quilts and mending room',(-9,6,56),canal,'Window seat|Window cushion|Old divider|Folding screen|Sleeping platform|Quilt|Pillow|Window worktop')


def family():
 begin()
 table(-4.48,55.78,3.1,1.5,.78)
 bench(-4.48,54.32,3);bench(-4.48,57.18,2.1,-Z)
 p=V(-4.48,5.78,55.78)
 cube(p+Y*.009,.716,.018,1.518,indigo)
 for s in sides:
  cube(p+Z*.756*s-Y*.118,.716,.276,.024,indigo)
  for h in [.153,.209]:cube(p+Z*.771*s-Y*h,.711,.027,.006,cream)
  for k in range(8):
   q=p+X*(k-3.5)*.09+Z*.759*s-Y*.251
   rod(q,q-Y*.079,.012,cream,5)
 crock(p+Y*.018,.382,.184,patina)
 for j in range(3):
  q=p+X*[-.929,.857,.619][j]+Z*[-.453,-.397,.421][j]
  bowl(q,cream,ivy if j==2 else 'ecbb66')
  rod(q+X*.192-Z*.01,q+X*.364+Z*.098,.012,brass,5)
 # A toddler's turned stool and low sewing chair.
 for x,z,h,r in [(-2.77,57,.36,.277),(-1.6,52.21,.6,.362)]:
  p=V(x,5,z)
  for j in range(4):
   q=V(cos(j*pi/2+pi/4),0,sin(j*pi/2+pi/4))*r
   rod(p+q*.944,p+q*.663+Y*(h-.053),.037,teak,7)
  rod(p+Y*(h-.094),p+Y*(h-.021),r,oak,12)
  rod(p+Y*(h-.036),p+Y*h,r*.938,patina if h>.5 else copper,12)
 lamp(-4.5,7.35,55.7,9.017,brick)
 cabinet(-3.79,62.57,6.4,5,.92,1.17,8,patina)
 cabinet(-3.79,62.8,6.4,6.9,1.1,.68,10,blue)
 cube(V(-3.79,6.875,62.46),5.89,.075,.16,lit)
 q=V(-4.342,5.92,62.57)
 cube(q+Y*.046,1.591,.092,.937,linen)
 cube(q+Y*.095,1.42,.014,.773,slip)
 path([q+Z*.404,q+Z*.404+Y*.511,q+Y*.511,q+Y*.381],.039,brass,7)
 for j in range(4):
  p=V(-6.4+j*.334,5.92,62.591)
  crock(p,.259+(j%2)*.082,.154,[patina,indigo,rose,cream][j])
 for j in range(4):
  rod(V(-1.684,5.929+j*.042,62.444),V(-1.684,5.97+j*.042,62.444),.258,linen if j%2 else patina,12)
 # Low and high pegs. Cut hoods and sleeves in different sizes.
 for j in range(4):
  h=1 if j<2 else 1.78
  q=V(-.498,5+h,55.9+j*.8)
  rod(q+X*.289,q-X*.141,.037,brass,7)
  col=[patina,saffron,indigo,brick][j]
  for s in sides:
   beam(q+Z*s*.156-Y*.105,q+Z*s*.302-Y*.515*h,.144,.142,col,X)
   rod(q+Z*s*.279-Y*.478*h,q+Z*s*.301-Y*.536*h,.082,cream,7)
  frustum(q-Y*.658*h,q-Y*.116,.236,.171,col,9)
  frustum(q-Y*.121,q,.18,.062,blue,9)
  for k in range(3):
   a=q-Y*(.259+.127*k)*h
   rod(a-X*.181,a-X*.244,.022,brass,6)
 q=V(-.54,7.36,59.28)
 rod(q+Y*.243,V(-.54,8.728,59.28),.029,copper)
 rod(V(-.54,8.671,59.28),V(-.12,8.671,59.28),.038,brass)
 turned(q,[(-.251,.289,''),(-.205,.287,brass),(-.101,.186,cream),(.158,.148,patina),(.242,.041,brass)],12)
 rod(q-Y*.295,q+Y*.204,.021,iron,7)
 rod(q-Y*.316,q-Y*.225,.059,copper,9)
 q=V(.42,5,59.18)
 rod(q,q+Y*2.297,.064,blue)
 for h,r in [(.008,.129),(.23,.082),(1.999,.106)]:rod(q+Y*h,q+Y*(h+.097),r,brass)
 turned(q+Y*2.35,[(-.266,.134,''),(-.199,.157,brass),(.165,.174,lit),(.19,.235,patina),(.304,.068,blue),(.341,.016,brass)])
 pack('Naku - family tea and oilskins',(-4,6,57),canal,'Family table|Backrest|Seat|Leg|Low stool|Peg|Oilskin|Table runner|Vessel|Sewing chair|House bell|Washing counter|Cupboard|Under cabinet light|Lamp standard|Porcelain shade|Rain cap')
if __name__=='__main__':
 kitchens();baths();courts();house();bedding();family();write()


