"""Companion pass. The mesh writer is shared with UpperVisit."""
import sys
from pathlib import Path
folder=Path(__file__).resolve().parent
sys.path.insert(0,str(folder.parent/'UpperVisit'))
sys.dont_write_bytecode=True
from watch import *

# BellBuild, BellShop, BellLoft, BellChimes and the saved placement of Pour.
def found(a,h,b):return V(1989+a,68.5+h,1748+b)
def gauge(p,n,r=.15):
    rod(p-z*r*.42,p,r,ink,12)
    rod(p-z*r*.06,p+z*r*.077,r*.82,chalk,12)
    for j in range(7):
        u=V(cos(j*pi/6),sin(j*pi/6),0)
        rod(p+r*(u*.54+z*.082),p+r*(u*.766+z*.082),r*.043,ink,4)
    u=V(cos(n*pi/6),sin(n*pi/6),0)
    rod(p+z*.117*r,p+r*(z*.117+u*.712),r*.059,rust)
    rod(p,p+z*.19*r,r*.162,gold)
for i,(guild,zz,r) in enumerate(zip(['Tern','Skate','Gull','Ray'],[-35,37,94,142],[22,17,13.8,10.1])):
    site(guild,guild+' brake',found(90.13,1.18,zz-.866*r-1.04),(1.28,.44,1.59),(-.49,.19,.035),'Return spring and '+str(i+1)+' coloured bands on the pull cable behind the lever')
    p=-x*.62
    for h in [.48,1.02]:stem(p+y*h,.075,.158,blue)
    for k in range(28):
        def turn(t):return p+y*(.533+.018*t)+.127*(x*cos(t*pi/3.5)+z*sin(t*pi/3.5))
        rod(turn(k),turn(k+1),.018,gold,5)
    for k in range(i+1):stem(p+y*(1.21+k*.065),.036,.103,watches[i])
    # Cast four progressively smaller bronze tuning forks to pair with the keys upstairs.
    site('Score',guild+' fork',found(50.72+(1 if i>1 else -1)*3.012,16.88,-74.51+(i%2-.5)*.67),(1.63 if i>1 else -1.63,.74,.23),(0,.085,0),'Fork '+str(i+1)+' matches the colour and number of bands at '+guild)
    box(y*.026,.257,.057,.55,oak)
    p=y*.078-z*.041
    rod(p-z*.196,p,.018,gold)
    arc(p,x,-z,.067,.022,gold,0,180,6)
    for s in [-1,1]:rod(p+x*.067*s,p+x*.067*s+z*(.254-i*.029),.021,gold)
    box(V(0,.023,-.273),.181,.034,.011,watches[i])
    for k in range(i+1):box(V((k-i/2)*.038,.026,-.281),.014,.021,.009,chalk)
for s in [-1,1]:
    site('Score','Shell bench '+str(s),found(50.74+s*2.086,16.485,-72.82),(0,1.135,1.413),(.68*s,.1,0),'Felt muffler folded after class' if s<0 else 'A cup on the other bench and spare ear plugs')
    if s<0:folded(s*x*.684,blue)
    else:
        pot(x*.772,gold)
        for d in [-1,1]:rod(V(.463,.023,.058*d),V(.554,.023,.058*d),.025,chalk)
site('Score','Mallet case',found(46.775,16.92,-64.73),(1,.70,-1.66),(0,.082,-.11),'Replacement felt pads in four thicknesses')
for i in range(4):
    stem(V(.154,0,.22-.212*i),.032+i*.021,.084,watches[i])
for i in range(2):
    site('Moulds','Loam '+str(i),found(42.37+11.77*i,.74,18),(0,.881,-5.49),(.91,.13,-3.84),'Radial keys along the joint of the '+['core','cope'][i])
    for j in range(10):
        a=(j-4.5)*pi/17
        u=x*sin(a)-z*cos(a)
        p=u*3.898
        rod(p-y*.118,p+y*.126,.082,ink)
        stem(p+y*.116,.063,.117,[gold,rust][i],6)
        rod(p-u*.237+y*.072,p+u*.085+y*.072,.042,blue)
site('Crane','Tern cradle',found(48.5,.86,36),(1.71,.76,-4.55),(2,.52,-1.16),'Adjustable stops and pinned shoes on the screw cradle')
for s in [-1,1]:
    p=V(s*1.961,0,-1.349)
    box(p+y*.09,.577,.192,.758,ink)
    stem(p+y*.131,.742,.103,blue)
    for i in range(6):stem(p+y*(.274+i*.072),.031,.136,gold,6)
    loft(p+y*.814,p+y*1.128,.134,.269,rust)
    stem(p+y*1.121,.114,.282,oak)
    rod(p+y*.226-z*.461,p+y*.226+z*.42,.048,gold)
site('Kiln','Pour bucket',found(52.67,0,-15),(3.227,1.62,-1.32),(.24,.79,-1.528),'Twin bearing cheeks seat the pouring bucket and a handwheel turns its shaft')
for s in [-1,1]:
    p=z*1.54*s
    box(p+y*.09,1.76,.196,.408,ink)
    for d in [-1,1]:rod(p+x*.729*d+y*.157,p+y*.724,.086,blue)
    rod(p+y*.72-z*.142,p+y*.72+z*.142,.198,gold)
    if s<0:
        rod(p+y*.72,p+y*.72-z*.57,.075,ink)
        wheel(p+y*.72-z*.49,.436,rust)

# DewWalk, DewRooms, DewTools. Riser heights measured on the Four mouths mesh.
for i,(t,h) in enumerate([(151,63.63577),(174,66.322014),(197,69.008255),(310,82.20589)]):
    sign=-1 if t==310 else 1
    site('Mist '+str(t),'Mouth '+str(t),(t-345.4,h,1745+3.73*sign),(.78,1.62,2.46),(0,1.47,.348),'Pressure take-off and witness scale for basket line '+str(i+1),180 if sign>0 else 0)
    p=y*1.31
    stem(p-y*.14,.292,.385,blue,10)
    rod(p,p+z*.505,.088,gold)
    gauge(p+z*.555,[4,3,2,5][i],.211)
    for j in range(i+1):stem(y*(.61+j*.097),.036,.356,watches[i],12)
    # Two hangers tie the existing chain eye back into the riser.
    for s in [-1,1]:
        q=y*3.47-z*2.56
        rod(y*2.13+x*.26*s,q+x*.186*s,.053,blue)
        rod(y*1.31+x*.33*s,q+x*.18*s,.034,gold)
    rod(q-x*.27,q+x*.27,.104,rust)
for s in [-1,1]:
    for d in [-1,1]:
        site('Scour','Pool '+str(s)+' '+str(d),(-163.4+s*4.232+d*.899,58,1768.15),(.09,1.62,1.84),(.116,.907,.407),'A graded wash bar spans the outer rim and catches '+str(2+d)+' seed baskets')
        box(V(0,.981,.43),.939,.047,.157,oak)
        for j in range(2+d):
            p=V(.184*(j-(1+d)*.5),1,.431)
            loft(p,p+y*.085,.048,.078,watches[(j+s)%4])
            stem(p+y*.079,.015,.069,dark)
    site('Propagating','Nursery shelf '+str(s),(-37.4,82.353,1726+3.179*s),(0,.67,-2*s),(0,.36,.51*s),'Gravity watering header with six marked feed gates above the germination trays')
    for d in [-1,1]:
        rod(V(d*1.224,-.023,s*.531),V(d*1.224,.74,s*.531),.032,ink)
    p=y*.73+z*.531*s
    rod(p-x*1.288,p+x*1.288,.078,blue)
    loft(p+x*1.24,p+x*1.24+y*.243,.058,.167,rust)
    for j in range(6):
        q=p+x*(-1.07+.432*j)
        rod(q,q-z*s*.48,.023,gold)
        rod(q-z*s*.48,q-z*s*.48-y*.143,.026,ink)
        stem(q+y*.061,.058,.043,watches[j%4])
    for i in range(3):
        site('Prints','Print '+str(s)+' '+str(i),(95.6+s*(2.71+1.22*i),101.6,1768.91),(0,1.62,-2.46),(0,1.15,0),'A clean brush for the blank frame' if s<0 and i==2 else 'Pinned swatch and pigment brush under the printed frond')
        p=y*.97
        rod(p,p-z*.24,.049,blue)
        rod(p-z*.21-x*.21,p-z*.21+x*.21,.038,gold)
        rod(p-z*.21+x*.129-y*.074,p-z*.21+x*.129+y*.369,.022,oak)
        loft(p-z*.21+x*.129+y*.354,p-z*.21+x*.129+y*.453,.042,.019,chalk if i==2 and s<0 else watches[(i+s)%4])
        if s>0 or i!=2:
            box(p-z*.21-x*.076-y*.041,.14,.208,.027,watches[(i+s)%4])
            for j in range(i+1):box(p-z*.227-x*.076-y*(.024+j*.042),.083,.016,.012,chalk)
site('Nook','Tea nook',(-163.4,57.324,1729.653),(-1.32,1.096,1.62),(-1.914,.132,0),'The dry end of the bench holds a tin and a pair of folded covers')
folded(-x*1.943,rust);tube(-x*1.543,blue,.261,.093)
site('Prints','Print balcony',(95.6,102.124,1769.39),(0,1.096,-1.98),(.716,.073,0),'A stack of blank drying squares and two rolls of cloth')
folded(x*.643,chalk)
for j in range(2):
    rod(V(.95,.072,j*.171-.09),V(1.51,.072,j*.171-.09),.073,[rust,blue][j])
    for d in [.996,1.372]:rod(V(d,.072,j*.171-.09),V(d+.033,.072,j*.171-.09),.079,gold)


# WeatherBuild, WeatherSurvey and SoundingsSurvey. All offsets are beyond the cambered approach.
def platform(j,d,b,h=0):
    zz=[-323,-184,-41][j];u=(zz+519)/609
    return V(258+27*u-9.48-d,429+190*u-.008+.045-9.48*27*190/(609**2+27**2)+h,zz+b)
for j,dist in enumerate([34,42,28]):
    if j!=1:
        for side in ([-1,1] if j==0 else [1]):
            site('Kite seats '+str(j),'Kite seat '+str(j)+' '+str(side),platform(j,dist-2.17,4.57*side,.5595),(1.721,1.06,.42),(.08,.094,.971*side),
                ('New kite cloth and a partly wound bobbin' if side==1 else 'An old wind vane in two pieces, laid aside for repair') if j==0 else 'Printed weather strip with two personal cups')
            p=x*.061+z*.964*side
            if j==2:
                for s in [-1,1]:pot(p+z*s*.268,blue if s==1 else rust,.084)
                tally(p+y*.014,2,green)
            elif side>0:spool(p-z*.306,blue);folded(p,rust)
            else:
                rod(p-z*.432+y*.021,p+y*.021,.023,ink)
                rod(p+z*.056+y*.017,p+z*.341+y*.017,.022,oak)
                for k in range(3):box(p+z*(.299+.059*k)+y*.027,.122+.07*k,.021,.054,watches[k])
    else:
        site('Kite sight','High sight',platform(1,43.475,0),(.94,1.62,.53),(0,1.08,0),'Graduated azimuth collar on the spotting scope')
        stem(y*.989,.074,.206,blue,12)
        for k in range(12):
            u=x*cos(k*pi/6)+z*sin(k*pi/6)
            rod(y*1.064+u*.118,y*1.064+u*.193,.012 if k%3 else .019,gold)
        rod(y*1.088,y*1.088+x*.243-z*.031,.014,rust)
for i,d in enumerate([15,27]):
    site('Rib loft','Rib bench '+str(i),platform(0,d,8.69,.9635),(-2.49,.656,-1.68),(-2.926,.179,0),'A screw press grips the end stop with '+('spare brass bushes' if i==0 else 'discarded test joints'))
    p=-x*2.913
    box(p+y*.063,.338,.133,.723,ink)
    for s in [-1,1]:
        stem(p+z*s*.284,.69,.041,blue)
        stem(p+z*s*.284+y*.601,.127,.073,gold,6)
    box(p+y*.565,.224,.093,.719,rust)
    stem(p+y*.195,.689,.048,ink)
    stem(p+y*.153,.059,.12,blue)
    rod(p+y*.87-z*.221,p+y*.87+z*.224,.024,gold)
    rod(p+y*.143,p+x*.44+y*.143,.052,oak)
    for k in range(3):
        q=V(2.93,0,.257*k-.224)
        if i==0:
            stem(q-y*.002,.13,.096,gold);stem(q+y*.129,.013,.053,ink)
        else:
            for s in [-1,1]:rod(q+y*(.025+.003*s),q+y*.023+x*s*.177+z*.065,.027,clay)
for j,d,b in [(1,15.75,5.14),(2,18,3.99)]:
    site('Logger '+str(j),'Barograph '+str(j),platform(j,d,b,.9495),(1.13,.675,-1.72),(1.056,.219,-.14),'Removable paper winding key and '+('two ink refills' if j==1 else 'spent paper rolls'))
    p=V(1.092,.476,0)
    rod(p-x*.296,p,.043,gold)
    rod(p-y*.23,p+y*.011,.029,ink)
    rod(p-y*.217,p-y*.217+x*.191,.044,rust)
    for sign in [-1,1]:
        if j==1:tube(V(-1.146,0,.183*sign),[blue,rust][int(sign>0)],.207)
        else:
            q=V(-1.161+sign*.097,.074,0)
            rod(q-z*.37,q+z*.37,.076,chalk)
            rod(q+z*.18,q+z*.247,.084,rust)
for i,(scale,zz) in enumerate([(1.44,7.4),(1.13,12.13)]):
    site('Winch','Winch '+str(i),platform(1,32,zz,1.77*scale),(1.95,1.62-1.77*scale,-2.996),(.127,.067,-1.43*scale),'Oil reservoir and bleed tube to the '+('spare' if i else 'loaded')+' bearing')
    q=-z*1.278*scale
    rod(q,q+y*.571,.06,gold)
    loft(q+y*.421,q+y*.669,.131,.19,blue,10)
    stem(q+y*.661,.08,.209,clay,10)
    stem(q+y*.73,.069,.064,ink)
    rod(q+y*.22,q+y*.22+z*.115+x*.403,.026,gold)
    rod(q+y*.22+z*.115+x*.403,q+z*.178+x*.395-y*.51,.027,gold)
# The Last Mat
site('Reed room','Repair stool',(-227.9,2.032,-44.48),(1.01,1.139,-.75),(0,.09,0),'Cotton cord in mid-repair with a single loose tail')
spool(V(0,0,0),blue)
rod(V(0,.071,-.073),V(.069,.019,-.24),.011,chalk)
rod(V(.069,.019,-.24),V(.057,-.154,-.289),.011,chalk)
site('Reed room','Reed sorting',(-228.78,2.0045,-41.7),(.98,1.166,-1.051),(.437,.081,0),'Two distinct lengths of reed, cut and banded')
for i in range(2):
    q=x*.504+z*(.172*i-.087)
    for k in range(3):
        a=q+y*(.022+.019*(k==2)+.003*k)+z*((k-1)*.033)
        rod(a-x*(.271-.013*k),a+x*(.271+i*.081+k*.037),.023,oak if i else gold)
    for s in [-1,1]:
        a=q+y*.041+x*s*.193
        rod(a-x*.026,a+x*.026,.063,blue if i else rust)
site('Reed room','Lashing rack',(-229.716,3.24,-45.35),(1.423,-.067,.09),(.151,-.092,0),'Working gap in the rack carries a sharpened fid and spare eye')
rod(-x*.072,x*.232,.023,gold)
rod(x*.184+y*.086,x*.184-y*.177,.028,blue)
loft(x*.184-y*.148,x*.184-y*.397,.023,.005,oak)
arc(x*.184+y*.078,z,y,.055,.013,gold,n=9)

# FleeceBuild. Gravity feed drawn from the existing high band of the tank,
# pitched along the south end of the shelter above the working floor.
from math import atan2
c=V(414-264*sin(34*pi/144),927.3,1242-138*cos(34*pi/144))
site('Canvas','Nursery header',c,(5.66,1.62,1.8),(5.02,2.814,-2.827),'Bypass from the collector to a six-outlet watering rail')
a=V(2.11,2.874,-2.456);b=V(4.54,2.78,-3.4);d=V(9.826,2.373,-3.4)
rod(a,b,.105,blue)
rod(b,d,.093,blue)
for t in [.034,.493,.923]:
    q=b+(d-b)*t
    rod(q-x*.09,q+x*.09,.142,gold)
    rod(q,V(q[0],2.956+.55*(2-abs((q[0]-4.54)/1.43-2)),-3.4),.038,ink)
rod(b+x*.415-y*.031,b+x*.415-y*.031+z*.369,.064,gold)
wheel(b+x*.415-y*.031+z*.349,.227,rust)
site('Canvas','Watering rail',c,(6.91,1.62,-.19),(9.37,1.602,-.235),'Six paired nozzles for the two staggered rows of nursery stock')
a=V(9.826,1.912,-3.4)
rod(d,a,.098,blue);rod(a,V(9.826,1.734,2.514),.072,blue)
for i in range(6):
    zz=-1.962+.792*i
    q=V(9.826,1.912-.178*(zz+3.4)/5.914,zz)
    for j in range(2):
        k=i*2+j
        p=V(9.472-(k%3)*.28,1.743-.018*i,-2.16+.396*k)
        rod(q,p,.019,gold);rod(p,p-y*.078,.026,blue)
    stem(q,.081,.047,ink)
    box(q+y*.097,.157,.045,.048,watches[i%4])
for zz in [-2.4,.18,2.54]:
    rod(V(9.87,.984,zz),V(9.826,1.911-.178*(zz+3.4)/5.914,zz),.038,ink)
site('Canvas','Cloth drying',c,(6.31,1.62,2.09),(7.278,2.35,-3.045),'Four swatches from the collector cloth retained for patching')
for k in range(4):
    q=V(5.62+.81*k,2.69-.407*(1.08+.81*k)/5.286,-3.4)
    for sign in [-1,1]:rod(q+x*.22*sign+y*.093,q+x*.22*sign+z*.236-y*.216,.019,ink)
    rod(q-x*.291+z*.236-y*.218,q+x*.291+z*.236-y*.218,.021,oak)
    for j in range(6):
        p=q+z*(.248+.053*sin(j*.94))+y*(-.206-j*.093)
        box(p,.463-.005*j,.109,.064,watches[k] if j!=4 else chalk)
output(folder,'Fleece.bin')
