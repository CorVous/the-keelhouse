"""Forgotten Platform and West ramp | Lockwater.

Portable offline build: uses ../original.tsv and the Mender's geometry library.
The tools emit only local mesh buffers and renderer lists. They never touch a scene.
"""
from pathlib import Path
import sys,random,re
sys.dont_write_bytecode=True
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base.parent))
import menders as m
from menders import *
m.home=base
platform="Forgotten Platform - lending library and night shift window"
west="West ramp - weather canopy"
source=[s.split('\t') for s in (base.parent/'original.tsv').read_text(encoding='utf8').splitlines()]
eligible=[r for r in source if r[0]in (platform,west) and r[4]=='1'and r[6] in ('10202','10206')]
ids={}
def save(name,center,labels,group=platform):
 finish('Teku - '+name,V(*center))
 for label in labels.split('|'):
  assert (group,label)not in ids
  ids[group,label]=models[-1][0]
def export():
 assert set(ids)=={tuple(r[:2])for r in eligible}
 assignments=[(ids[g,label],label,obj,rid,col)for g,label,obj,rid,active,col,*rest in eligible]
 assert len(assignments)==len({r[3]for r in assignments})==236
 for name,records in [('Models',models),('Hide',assignments)]:
  (base/(name+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n'for r in records),encoding='utf8')
 print(len(assignments),'individual replacements;',sum(r[6]for r in models),'triangles')
# Twilight slate, pewter enamel and a few amber pools of light.
night='192538';coal='14212c';steel='364554';smoke='57677a';sea='365e70';jade='388079'
pewter='91a5a6';putty='d1c6aa';frost='a1c3c7';corn='e5aa46';scarlet='bb5637'
plum='67354c';planks=['6a4839','82523b','68412f','946243','754634']
books=['78919a','344961','beb391','923c32','354354','79553a','145961','db9840','617361','5b3853','98724f']
cool='b7e6ed05';amber='ffbd5f05'
def lathe(p,profile,n=10):
 prev=None
 for h,r,c in profile:
  ring=circle(p+Y*h,X,Z,r,n)
  if prev:strip(prev,ring,c)
  prev=ring
def sign(p,word,w,h,bright=False):
 # Painted enamel plates face the train (+Z), so right points to -X.
 cube(p,w,h,.105,night)
 cube(p+Z*.058,w-.034,h-.031,.018,brass)
 cube(p+Z*.073,w-.081,h-.077,.018,sea)
 size=min((w-.13)/(len(word)*.585),h*.666)
 for a,b,c,d in strokes(word):
  rod(p+V(-a*size,b*size,.09),p+V(-c*size,d*size,.09),size*.046,amber if bright else shell,5)
def saucer(p,hue,diameter=.26):
 r=diameter*.5
 lathe(p,[(0,.43*r,''),(.026,.53*r,blue),(.061,.89*r,hue),(.126,r,hue),(.126,r*.91,brass),(.052,.53*r,cream)],9)
 rod(p+Y*.067,p+Y*.084,.826*r,'aa5c31',9)
 for j in range(3):
  q=p+V((j-1)*.036,.085,sin(3.7*j)*.037)
  rod(q,q+Y*.018,.023,['e7cdae','7b8644','eab56e'][j],6)
cream='e7dabc'
def cup(p,col):
 frustum(p,p+Y*.122,.047,.063,col,9)
 rod(p+Y*.117,p+Y*.127,.062,brass,9)
 rod(p+Y*.126,p+Y*.129,.052,shade,9)
 path([p+V(.041,.02,0),p+V(.083,.029,0),p+V(.091,.09,0),p+V(.048,.098,0)],.012,col,5)
def lamp(p):
 # Library shades sit on a pivot off the wall, not a free-floating tube.
 rod(p,p+Y*.039,.124,oak,9)
 rod(p+Y*.028,p+Y*.427,.025,brass,7)
 frustum(p+Y*.246,p+Y*.447,.185,.098,amber,10)
 for y,r in [(.246,.191),(.45,.103)]:rod(p+Y*y,p+Y*(y+.022),r,copper,10)
def sheet(p,slope):
 # Two stacks of leaf edges and a gutter. No Latin print.
 for s in sides:
  side=X*s
  a=p+side*.011+Y*.023;b=p+side*.117+Y*slope;c=p+side*.259+Y*.039
  beam(p+side*.009+Y*.016,p+side*.272+Y*.016,.026,.349,plum)
  for start,end in [(a,b),(b,c)]:
   beam(start,end,.024,.328,cream)
  for k in range(6):
   z=(k-2.5)*.035
   q=b+Z*z+Y*.014
   beam(q-(b-a)*.78,q-(b-a)*.095,.002,.006,steel)
   beam(q+(c-b)*.03,q+(c-b)*(.67+.07*sin(k)),.002,.006,steel)
 rod(p+Z*.172+Y*.023,p-Z*.263+Y*.019,.009,scarlet,5)
def archive():
 begin()
 rng=random.Random(715)
 # Eight framed bays standing on the retained 9 m stack footprint.
 cube(V(16,1.67,64.586),8.99,3.34,1.729,night)
 cube(V(16,.178,65.593),9.039,.354,.606,steel)
 for x in [11.584,20.416]:
  for j in range(5):
   cube(V(x,1.743,63.912+.311*j),.201,2.97,.267,sea)
  cube(V(x,1.629,65.603),.179,3.218,.631,sea)
  for h in [.154,3.211]:cube(V(x,h,65.598),.198,.132,.664,copper)
 for j in range(9):
  x=11.84+j*1.04
  # The double-width returns bay interrupts the divider above the card drawers.
  for low,high in ([(.305,1.012),(1.551,3.235)] if j==7 else [(.305,3.235)]):
   cube(V(x,(low+high)/2,65.576),.068,high-low,.604,planks[2])
   cube(V(x,(low+high)/2,65.89),.073,high-low-.026,.033,teak)
 for i in range(5):
  y=.42+i*.56
  stop=18.13 if i==1 else 20.537
  cube(V((11.463+stop)/2,y,65.602),stop-11.463,.061,.609,oak)
  cube(V((11.481+stop)/2,y,65.909),stop-11.481,.029,.013,brass)
  for j in range(8):
   x=12.36+j*1.04
   if i!=1 or j<6:cube(V(x,y,65.922),.132,.044,.024,pewter)
   # A couple of bays have been cleared for the returns window.
   if (i,j) in [(1,6),(1,7),(2,6),(2,7)]:continue
   foot=y+.031
   if (i*5+j)%8==1:
    for k in range(4):
     w=.511-rng.uniform(0,.097)
     p=V(x+.138+.023*sin(k),foot+.042+.085*k,65.658)
     cube(p,w,.083,.306,books[(i+k)%11])
     cube(p+Z*.154,w-.057,.055,.021,putty)
    for k in range(2):
     cube(V(x-.388+.114*k,foot+.19,65.657),.11,.38,.337,books[(i+k+5)%11])
    continue
   # Bindings have their own shoulders, gilt bars and tiny colour-coded tickets.
   left=x-.478
   while left<x+.336:
    w=rng.uniform(.075,.137);h=rng.uniform(.282,.438)
    tilt=left>x+.227 and (i+2*j)%4==2
    angle=.226 if tilt else 0
    u=V(cos(angle),-sin(angle),0);v=V(sin(angle),cos(angle),0)
    q=V(left+w*.5,foot+.5*w*sin(angle),65.749+rng.uniform(.009,.079))+v*h*.5
    box(q-Z*.14,u*(w*.5-.002),v*h*.5,Z*.14,rng.choice(books))
    # The gilt detail sits just in front of the spine.
    for a in [-.344,.337]:
     box(q+v*h*a+Z*.002,u*w*.46,v*.006,Z*.0025,brass if i%2 else putty)
    if rng.random()<.45:box(q+v*h*.094+Z*.003,u*w*.297,v*.032,Z*.003,cream)
    left+=w+.004
    if tilt:break
 # Keeper's hutch: a pulled book and tea left by the return slot.
 cube(V(19.115,1.16,65.562),1.937,1.049,.204,sea)
 cube(V(19.115,1.253,65.683),1.117,.203,.081,night)
 cube(V(19.115,1.304,65.733),.974,.058,.054,copper)
 for j in range(7):
  p=V(18.298+.275*j,.819,65.701)
  cube(p,.26,.211,.071,planks[j%5]);cube(p+Z*.052,.073,.03,.042,brass)
 # Only the short counter projects to the old shelf limit.
 cube(V(19.119,1.003,65.713),1.991,.07,.383,teak)
 sheet(V(18.893,1.038,65.714),.061)
 lamp(V(19.832,1.038,65.714))
 cup(V(18.509,1.038,65.804),cream)
 cube(V(16,3.139,65.624),9.152,.192,.663,oak)
 cube(V(16,3.297,65.665),9.27,.142,.721,sea)
 for j in range(8):
  cube(V(12.36+j*1.04,3.04,65.847),.806,.024,.069,amber)
 sign(V(15.991,3.231,66.042),terms['archive'],1.743,.489,True)
 # Seating pads cover the existing bench, with a reading copy laid open on one end.
 for j in range(4):
  cube(V(13.5+j,.425,66.641),.984,.13,.711,sea if j in [0,3]else jade)
  cube(V(13.5+j,.419,66.998),.937,.019,.011,brass)
 for y in [.604,.822,1.0]:cube(V(15,y,66.32),4,.137,.117,planks[1])
 for x in [13.27,16.73]:
  cube(V(x,.175,66.64),.16,.35,.598,steel)
  cube(V(x,.732,66.327),.08,.68,.146,copper)
 cube(V(15,.326,66.64),4,.076,.68,oak)
 sheet(V(16.664,.49,66.746),.074)
 save('late returns',(16,2,65),'Stacks|Shelf|Book run|Seat|Backrest|Leg')


def window():
 begin()
 cube(V(5.5,1.98,63.728),9,3.96,.211,night)
 for i in range(18):
  for j in range(6):
   col=[sea,'557a82','507882','48717c'][(i*5+j*3+i//5)%4]
   cube(V(1.25+.5*i,.969+j*.444,63.849),.493,.437,.038,col)
 for h in [.828,2.141,3.434]:cube(V(5.5,h,63.892),8.971,.045,.072,pewter)
 # Boiler, four burner griddle and utensil rack over glazed tile.
 cube(V(5.5,.413,64.055),6.487,.826,.605,steel)
 for j in range(7):
  p=V(2.725+j*.922,.447,64.367)
  cube(p,.873,.61,.048,sea)
  cube(p+Y*.102+Z*.033,.695,.244,.036,night)
  cube(p+Y*.168+Z*.057,.483,.034,.037,brass)
 cube(V(5.5,.842,64.052),6.5,.076,.605,coal)
 for j in range(4):
  x=3.382+j*1.023
  p=V(x,.88,64.096)
  rod(p,p+Y*.038,.217,copper,10)
  frustum(p+Y*.038,p+Y*.14,.143,.213,iron,10)
  rod(p+Y*.139,p+Y*.146,.199,'cb8842',10)
  rod(p+Y*.108+X*.171,p+V(.372,.178,.097),.023,teak,6)
  if j%2:
   frustum(p+Y*.139,p+Y*.219,.216,.033,brass,10)
   rod(p+Y*.206,p+Y*.251,.051,ink,8)
 q=V(7.739,.88,64.104)
 lathe(q,[(0,.19,''),(.128,.212,blue),(.17,.236,brass),(.731,.236,copper),(.772,.26,brass),(.898,.138,copper),(.962,.025,oak)],14)
 path([q+Y*.273,q+Y*.273+Z*.349,q+Y*.159+Z*.349],.036,brass)
 for s in sides:rod(q+Y*.39+Z*.268,q+Y*.39+Z*.268+X*s*.105,.013,cream,6)
 rod(q+Y*.265+Z*.268,q+Y*.394+Z*.268,.014,brass,7)
 for x in [7.739,4.775]:
  path([V(x,1.759,64.012),V(x,2.897,64.012),V(x,3.121,64.229),V(x,4.491,64.229)],.114,copper,9)
  for h in [2.182,2.758]:
   rod(V(x,h,64.012),V(x,h+.1,64.012),.126,brass,9)
 cube(V(4.775,1.99,64.134),3.813,.369,.486,steel)
 cube(V(4.775,1.824,64.129),3.856,.092,.547,copper)
 cube(V(4.775,1.771,64.336),3.2,.034,.112,amber)
 rod(V(2.644,1.642,64.031),V(7.312,1.642,64.031),.026,brass,7)
 for j in range(9):
  q=V(2.849+.52*j,1.637,64.038)
  rod(q,q-Y*.283,.021,oak,6)
  rod(q-Y*.307,q-Y*.307+Z*.038,.088,putty if j%3 else copper,9)
 # A serving hatch with remnants of the brass ticket grille overhead.
 for x in [1.58,9.42]:
  cube(V(x,2.026,66),.161,4.052,.161,blue)
  for y in [.17,.918,2.421,2.837,3.879]:cube(V(x,y,66),.207,.089,.211,brass)
  cube(V(x,3.907,65.037),.17,.112,2.09,oak)
 cube(V(5.5,2.609,66),7.746,.379,.351,steel)
 cube(V(5.5,2.598,66.213),6.595,.257,.117,night)
 for j in range(6):
  p=V(2.774+1.091*j,2.599,66.267)
  cube(p,.963,.128,.046,amber)
  cube(V(p[0],3.295,66.023),1.007,.88,.076,sea if j%2 else smoke)
  for s in sides:
   beam(V(p[0]-.46,3.271-.412*s,66.083),V(p[0]+.46,3.271+.412*s,66.083),.024,.048,copper)
 cube(V(5.5,3.811,66.023),7.738,.171,.184,oak)
 cube(V(5.5,3.911,65.107),7.981,.124,2.096,steel)
 for x in [1.58,9.42]:
  cube(V(x,4.188,65.87),.127,.558,.141,steel)
  beam(V(x,3.527,66),V(x,4.38,65.144),.118,.112,steel,X)
 sign(V(5.55,3.209,66.143),terms['hot']+terms['tea'],2.054,.596)
 for j in range(5):
  cube(V(5.5,.982,65.548+j*.225),8.341,.136,.222,planks[j])
 cube(V(5.5,.899,66.541),8.35,.076,.043,brass)
 for x in [1.58,3.956,6.782,9.42]:
  cube(V(x,.434,66),.131,.878,.878,sea)
  cube(V(x,.104,66),.196,.182,.977,coal)
 for i in range(4):
  x=2.48+i*1.61
  p=V(x,0,67)
  lathe(p,[(0,.284,''),(.048,.272,steel),(.104,.109,brass),(.39,.077,steel),(.482,.286,coal),(.531,.336,brass),(.596,.322,scarlet)],12)
  rod(p+Y*.587,p+Y*.602,.324,plum if i%2 else scarlet,12)
  path(circle(p+Y*.179,X,Z,.232,12),.021,brass,5)
  rod(p-X*.226+Y*.179,p+X*.226+Y*.179,.021,brass)
  q=V(x,1.05,66.27)
  cube(q,.716,.021,.477,night)
  if i!=1:
   saucer(q+Y*.011,putty,.341)
   for s in sides:rod(q+V(.203+s*.011,.019,-.134),q+V(.231+s*.011,.019,.151),.009,brass,5)
  if i%2:cup(q-X*.211+Y*.012+Z*.041,cream)
  else:
   cup(q+V(-.264,.012,.025),jade)
  if i==1:sheet(q+V(.062,.011,.012),.048)
 for j in range(4):
  p=V(8.393+.221*j,1.05,65.852)
  for k in range(3):
   frustum(p+Y*(k*.043),p+Y*(k*.043+.079),.053,.094,cream if k%2 else jade,9)
 lamp(V(1.733,1.05,66.181))
 # Folded kitchen linen hangs towards the empty end of the bar.
 for j in range(10):
  def at(a,h):return V(8.531+.063*a,h,66.616+.033*sin(a*2.41))
  for h,k,col in [(1.063,.553,putty),(.553,.515,scarlet),(.515,.463,cream)]:
   face(col,at(j,h),at(j+1,h),at(j+1,k),at(j,k))
 cube(V(8.846,1.059,66.391),.631,.018,.448,putty)
 save('night hatch',(5,2,66),'Stool|Night window|Griddle|Counter|Canteen tiles|Window frame|Header')


def bracket(p,d,length,height):
 # Rolled iron brackets with circular piercings at the spring.
 n=d.cross(Y).unit()
 points=[p+d*(1-cos(t*pi/14))*length-Y*(1-sin(t*pi/14))*height for t in range(8)]
 for a,b in pairwise(points):
  beam(a,b,.098,.182,steel,n)
  beam(a+n*.093,b+n*.093,.033,.027,pewter,n)
  beam(a-n*.093,b-n*.093,.033,.027,pewter,n)
 center=p+d*(.177*length)-Y*(.17*height)
 path(circle(center,d,Y,.158*min(length,height),12),.025,copper,5)
def structure():
 begin()
 for i in range(5):
  x=1+5.49*i
  p=V(x,0,72.36)
  cube(p+Y*2.24,.347,4.482,.349,steel)
  for s in sides:
   cube(p+Y*2.07+X*.157*s,.074,3.891,.386,sea)
   for h in [.36,.507,2.933,3.102]:
    rod(p+X*.21*s+Y*h-Z*.134,p+X*.176*s+Y*h-Z*.134,.034,brass,7)
  for h,r,d,col in [(.138,.448,.289,night),(.323,.419,.099,copper),(3.29,.409,.133,teak),(3.51,.45,.204,cool),(3.672,.463,.1,steel),(3.856,.523,.199,steel)]:
   cube(p+Y*h,r,d,r,col)
  for sign0 in sides:bracket(p+Y*3.95,Z*sign0,1.764,1.39)
  cube(V(x,4.164,70.94),.252,.429,13.712,smoke)
  for y in [3.983,4.364]:cube(V(x,y,70.94),.437,.064,13.713,steel)
  for z in [68.667,75.469]:
   cube(V(x,3.884,z),.246,.147,1.667,night)
   cube(V(x,3.802,z),.116,.043,1.549,cool)
   for s in sides:cube(V(x,3.836,z+s*.794),.196,.112,.083,brass)
 # Beam is hung under the kitchen and under the long track wall soffit.
 for z,h,r,c in [(72.36,4.216,.152,coal),(69.091,4.228,.088,steel),(76.669,4.094,.106,copper)]:
  rod(V(-.064,h,z),V(23.872,h,z),r,c,8)
 for i in range(4):
  x=3.745+5.49*i
  cube(V(x,4.207,72.36),5.24,.328,.211,night)
  cube(V(x,4.036,72.36),5.257,.052,.23,pewter)
  for j in range(2):
   # A mild sag makes the span read as a cable instead of a straight lance.
   path([V(x-2.744+k*.686,4.07-(.277+j*.092)*sin(pi*k/8),72.254+j*.061) for k in range(9)],.018,iron if j else copper,5)
 # Circular bridge clocks suspended from the midline, with readable hands on both sides.
 for x in [1,17.47]:
  p=V(x,3.027,70.732)
  rod(p+Y*.424,p+Y*1.088,.041,brass)
  rod(p-X*.113,p+X*.113,.472,night,20)
  for s in sides:
   q=p+X*.121*s
   rod(q-X*.013*s,q+X*.019*s,.43,putty,20)
   for j in range(12):
    u=Y*cos(j*tau/12)+Z*sin(j*tau/12)
    rod(q+u*.318+X*.022*s,q+u*.392+X*.022*s,.012,night,5)
   rod(q+X*.032*s,q+X*.032*s+Y*.269+Z*.139*s,.017,night,5)
   rod(q+X*.047*s,q+X*.047*s-Y*.066-Z*.231*s,.018,scarlet,5)
   rod(q,q+X*.072*s,.037,copper,7)
 # Last departures board, each row made of real hinged cards.
 for s in sides:rod(V(10.31,3.328,69.04+s*.762),V(10.31,4.555,69.04+s*.762),.022,iron)
 p=V(10.31,2.946,69.04)
 cube(p,.206,1.069,1.85,steel)
 for s in sides:
  for j,term in enumerate(['lockwater','quay','loom','archive']):
   q=p+X*.111*s+Y*(.362-j*.24)
   cube(q,.047,.213,1.695,night)
   for a,b,c,d in strokes(terms[term]):
    def xy(i,k):return q+Z*s*(i*.153-.196)+Y*(k*.153)+X*.031*s
    rod(xy(a,b),xy(c,d),.0076,cream,5)
   cube(q+Z*.544*s+X*.026*s,.018,.091,.282,amber if not j else jade)
 save('iron arcade',(12,3,71),'Column|Light band|Awning rib')
def platforms():
 begin()
 # Copings follow the old edge. Terrace-sized slabs have dark recessed joints.
 shades=['526572','5c6974','596973','63717a','62737c','69767d']
 for left,right,front,cols in [(-23,-16,62,10),(-16,24,64,8)]:
  width=right-left
  cube(V((left+right)*.5,-.208,(front+72)/2),width-.002,.224,72-front-.003,coal)
  for i in range(cols):
   cuts=[left]+[left+1.956*j+(i%2)*.907 for j in range(1,21) if 1.956*j+(i%2)*.907<width-.4]+[right]
   for j,(a,b)in enumerate(pairwise(cuts)):
    cube(V((a+b)*.5,-.051,front+(i+.5)*(71.91-front)/cols),b-a-.009,.102,(71.91-front)/cols-.007,shades[(i+2*j+j//3)%6])
  cube(V((left+right)/2,-.102,71.953),width-.003,.204,.093,pewter)
 # Worn service stripe and short diagonal insets reference the old ticket entrance.
 for i in range(46):
  p=V(-22.307+i*1.015,.007,71.59)
  cube(p,1.01,.014,.28,corn if i%7 else 'b38947')
  if i in [3,4,5,24,25,26,27,28,41,42]:
   for j in range(4):
    q=p+X*(j-1.5)*.25
    beam(q+Z*.128+Y*.007-X*.052,q-Z*.128+Y*.007+X*.052,.111,.003,night,Y)
 for j in range(18):
  p=V(-21.73+2.568*j,.005,70.926)
  cube(p,.909,.01,.048,putty)
 save('island paving',(1,0,68),'West landing|Island platform|Platform edge')
 begin()
 cube(V(-3.5,-.528,75),54.998,.544,5.999,coal)
 for i in range(55):
  cube(V(-30.5+i,-.224,74.991),.993,.048,5.968,[steel,'303e49','2e3941'][i%3])
 for i in range(53):
  x=-30+i
  cube(V(x,-.183,75),.272,.104,3.601,planks[i%5])
  for z in [74,76]:
   cube(V(x,-.131,z),.297,.046,.324,coal)
   for s in sides:cube(V(x,-.099,z+.137*s),.063,.047,.055,copper)
 for z in [74,76]:
  cube(V(-3.5,-.114,z),54,.063,.071,iron)
  cube(V(-3.5,-.074,z),54,.028,.132,pewter)
  cube(V(-3.5,-.146,z),54,.027,.168,steel)
 # Spring buffers face the sealed fly loft. Existing track stop remains solid.
 cube(V(23.631,.42,75),.567,1.2,5.597,night)
 for z in [74,76]:
  cube(V(23.407,.446,z),.226,1.193,.666,scarlet)
  rod(V(23.296,.591,z),V(23.19,.591,z),.183,steel,10)
  rod(V(23.191,.591,z),V(23.124,.591,z),.252,ink,10)
  rod(V(23.124,.591,z),V(23.106,.591,z),.167,brass,10)
 for z in [72.606,75,77.397]:
  cube(V(23.314,.742,z),.082,.286,.452,cream)
 save('old railway',(-4,0,75),'Track bed|Rail|Sleeper|Track stop')
 begin()
 cube(V(-3.5,1.89,78.013),54.99,5.376,.628,night)
 for j in range(14):
  x=-29.025+j*3.93
  for h,col in [(.059,steel),(1.141,sea),(2.221,sea),(3.301,steel)]:
   cube(V(x,h,77.686),3.829,1.063,.063,col)
  cube(V(x-1.875,2.114,77.634),.181,4.468,.16,iron)
  # A painted tidal chart turns into a line of wild shoals seen along the tracks.
  if j in [1,4,8,11]:
   typeplate(V(x,2.22,77.529),2.633,.76,terms['lockwater'])
  else:
   for i in range(8):
    h=1.684+.378*sin((j*8+i)*.324)
    cube(V(x+(i-3.5)*.424,h,77.642),.116,.075,.043,mint)
    cube(V(x+(i-3.5)*.424,h-.16,77.635),.382,.037,.051,patina)
 for h,r,c in [(.338,.091,iron),(.619,.057,copper),(3.137,.089,copper),(3.396,.116,night),(4.023,.167,iron)]:
  rod(V(-30.306,h,77.458),V(24,h,77.458),r,c,8)
 for j in range(13):
  x=-28.384+j*4.241
  for h in [.513,3.253]:
   cube(V(x,h,77.498),.088,.537,.344,steel)
  if j%2:
   cube(V(x,3.842,77.519),1.717,.217,.319,coal)
   cube(V(x,3.812,77.331),1.534,.091,.084,cool)
 cube(V(-30.596,2.348,74.969),.556,5.979,5.989,steel)
 cube(V(24.159,2.25,75),.501,5,5.996,steel)
 for x,s in [(-30.323,1),(23.909,-1)]:
  for j in range(12):cube(V(x+.025*s,.174+.317*j,74.979),.076,.259,4.625,sea if j%2 else smoke)
  for z in [72.551,74.993,77.413]:cube(V(x+.068*s,2.067,z),.141,4.492,.149,copper)
  for z in [73.67,76.33]:cube(V(x+.056*s,2.661,z),.099,.118,.493,amber)
 cube(V(-20.5,4.779,74.897),20.998,.442,6.191,steel)
 for j in range(8):cube(V(-29.794+j*2.625,4.484,74.899),.349,.091,6.178,sea)
 cube(V(-26.8,1.99,72),.326,5.078,.236,iron)
 for h in [.112,3.739,4.217]:cube(V(-26.8,h,72),.392,.173,.284,copper)
 save('sealed tunnel',(-4,2,75),'Rear wall|Sealed end wall|Tunnel portal|Covered approach|Platform end')


def approaches():
 begin()
 # Surface coincides with the old four-metre ramp from the platform to the baths.
 axis=V(16,5,0);u=axis.unit();v=Z.cross(u)
 start=V(-16,0,66)
 box(start+axis*.5-v*.208,axis*.5,v*.112,Z*1.996,coal)
 for j in range(42):
  q=start+axis*((j+.5)/42)
  box(q-v*.051,axis*(.496/42),v*.051,Z*1.999,[steel,'485868','526470'][j%3])
  if j%2:
   box(q+v*.002,axis*.00093,v*.002,Z*1.783,pewter)
 for s in sides:
  box(start+axis*.5+Z*1.88*s,axis*.49998,v*.009,Z*.07,corn)
  box(start+axis*.5+Z*1.964*s-v*.195,axis*.49989,v*.066,Z*.036,sea)
 for i in range(6):
  h=.19+.48*i;x=-14.35+1.54*i
  cube(V(x,h*.5,66),1.525,h,3.919,night)
  if i==0:
   cube(V(x,.081,67.964),1.349,.133,.04,sea)
   cube(V(x,.111,67.994),.336,.041,.041,brass)
   continue
  n=ceil(h/.76)
  for j in range(n):
   for s in sides:
    p=V(x+s*.365,(j+.5)*h/n,67.964)
    cube(p,.699,h/n-.038,.052,sea if (i+j)%2 else smoke)
    cube(p+Z*.028,.576,h/n-.149,.013,steel)
    cube(p-Y*.079+Z*.044,.17,.042,.036,brass)
    cube(p+Y*.052+Z*.037,.214,.087,.018,putty if i!=4 else corn)
    for t in sides:cube(p+X*.331*s+Y*.108*t+Z*.036,.036,.072,.024,iron)
 # The panel on the under-stair end shows the shape of the old route.
 p=V(-5.875,1.351,66)
 cube(p,.041,1.662,2.994,steel)
 cube(p+X*.024,.015,1.481,2.831,sea)
 path([p+V(.042,-.421,-1.243),p+V(.042,-.421,-.523),p+V(.042,.239,-.019),p+V(.042,.239,1.219)],.026,corn,6)
 for z,h in [(-1.144,-.421),(-.533,-.421),(-.251,-.061),(.314,.239),(.968,.239)]:
  q=p+V(.051,h,z)
  rod(q-X*.022,q+X*.021,.079,cream,8)
  rod(q+X*.009,q+X*.028,.041,night,7)
 for j in range(6):
  q=p+V(.049,.487,-1.136+j*.13)
  rod(q,q+Z*.062,.013,pewter,5)
 # Diagonal joists and bearings sit within the deck depth.
 for j in range(5):
  q=start+axis*(.643+j*.08)-v*.253
  box(q,u*.107,v*.064,Z*1.967,smoke)
 save('left luggage',(-8,2,66),'Promenade|Edge stripe|Baggage store|Locker latch')
 begin()
 # Restore all ten existing guard runs. Duplicate stanchions at coincident joins
 # were already disabled in the source scene.
 occupied=[]
 for a,b in [((-16,0,64.12),(0,5,64.12)),((-16,0,67.88),(0,5,67.88)),
             ((-16,0,64.09),(-5.6,0,64.09)),((-16,0,67.91),(-5.6,0,67.91)),
             ((-22.86,0,62),(-22.86,0,65.5)),((-22.86,0,65.5),(-22.86,0,70.5)),
             ((-22.86,0,70.5),(-22.86,0,72)),((-23,0,62.13),(-16,0,62.13)),
             ((-15.9,0,64),(-15.9,0,62)),((-30.5,0,72.1),(-23,0,72.1))]:
  a,b=V(*a),V(*b)
  span=b-a;count=ceil(dist(a,b)/2.6)
  for j in range(count+1):
   p=a+span*(j/count)
   if any(dist(p,q)<.13 for q in occupied):continue
   occupied.append(p)
   rod(p,p+Y*1.014,.055,sea,7)
   for y,r in [(.024,.078),(.394,.066),(.951,.069)]:
    rod(p+Y*y,p+Y*(y+.051),r,brass,7)
   frustum(p+Y*1.014,p+Y*1.119,.068,.034,copper,7)
  inset=span.unit()*.007
  rod(a+inset+Y*1.04,b-inset+Y*1.04,.055,teak,9)
  rod(a+inset+Y*.421,b-inset+Y*.421,.034,steel,7)
  for j in range(count):
   p=a+span*((j+.5)/count)
   axis=V(span[0],0,span[2]).unit()
   if dist(a,b)/count<1.1:continue
   path([p+Y*.42,p+Y*.696-axis*.149,p+Y*1.03,p+Y*.696+axis*.149,p+Y*.42],.018,brass,5)
 for x,z in [(-19,63.7),(-9,71.1),(22.3,65)]:
  p=V(x,0,z)
  lathe(p,[(0,.128,''),(.229,.12,steel),(.292,.067,brass),(2.02,.051,sea),(2.123,.131,brass),(2.539,.131,cool),(2.566,.213,iron),(2.711,.016,sea)],9)
  for s in sides:
   rod(p+Y*2.083+X*.127*s,p+Y*2.55+X*.127*s,.019,copper,6)
 save('weather rails',(-4,2,68),'Stanchion|Handrail|Rail infill|Lamp standard|Rain cap|Porcelain shade')
 begin()
 # A rain canopy fitted into the same slab. Keep the upper landing open.
 cube(V(-10.65,8.544,67.965),21.293,.212,8.924,night)
 for j in range(27):
  p=V(-20.899+j*.788,8.369,67.968)
  cube(p,.775,.137,8.915,sea if j%2 else steel)
  cube(p-X*.354,.054,.081,8.91,pewter)
 for z in [63.523,72.391]:
  rod(V(-21.28,8.444,z),V(-.041,8.444,z),.158,steel,9)
  rod(V(-21.28,8.339,z),V(-.041,8.339,z),.069,copper,7)
 for j in range(4):
  x=-19+5.5*j
  rod(V(x,-.556,71.68),V(x,8.229,71.68),.188,steel,9)
  for h in [.21,3.618,5.273,6.927,7.715]:
   rod(V(x,h,71.68),V(x,h+.16,71.68),.211,copper,9)
  cube(V(x,8.142,67.875),.197,.346,8.781,smoke)
  cube(V(x,8.002,67.876),.313,.082,8.783,iron)
  bracket(V(x,7.984,71.68),-Z,2.485,1.843)
  # Cross-braced cantilever transfers the long overhang back to the post.
  beam(V(x,7.972,64.299),V(x,7.263,70.031),.086,.11,steel,X)
  beam(V(x,7.263,70.031),V(x,7.076,71.68),.086,.11,steel,X)
  for i in range(5):
   z=64.434+i*1.091
   beam(V(x,7.983,z+1.093),V(x,7.977-(z-64.297)*.124,z),.056,.079,copper,X)
  cube(V(x,7.81,66.21),.227,.136,1.387,ink)
  cube(V(x,7.731,66.21),.122,.046,1.23,cool)
  rod(V(x,7.842,66.21),V(x,8.026,66.21),.039,brass)
 save('western weather shed',(-11,5,68),'Colonnade|Canopy strut|Canopy',west)
if __name__=='__main__':
 archive();window();structure();platforms();approaches();export()


