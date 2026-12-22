"""Wear, hand tools and paired repairs that remain after the watch changes."""
import sys
from pathlib import Path
sys.dont_write_bytecode=True
folder=Path(__file__).resolve().parent
sys.path.insert(0,str(folder.parent/'UpperVisit'))
from watch import *

# ChorusRooms.BenchWork. Local +Z points toward the approaching player, -w.
# Top centres from the original mesh bounds, verified by check.py.
benches=[
 ('Reed beds',-315.855,16,1137.230,0),
 ('Coral hammers',-558.930,5,1295.770,180),
 ('Sounding room',-318.070,28,1439.230,0),
 ('Bone loft',-546.930,18,1597.770,180),
 ('The lung',-357.770,46,1709.070,-90),
 ('Sail hospital',-537.439,30,1899.770,180),
 ('Flight room',-238.248,9,2043.230,0),
 ('Rain balance',-396.501,17,2201.770,180),
 ('The archive',-60.028,35,2345.230,0),
 ('Breaker',-195.538,12,2503.770,180)]
def bench(i,focus,story):
    name,xx,h,zz,angle=benches[i-1]
    site(name,name,(xx,h+.967,zz),(focus[0]*.53,.653,1.895),focus,story,angle)
def stitches(p,u,v,n,space,c):
    for k in range(n):
        a=p+u*((k-(n-1)*.5)*space)
        rod(a-v*.026-u*.011,a+v*.026+u*.011,.0053,c,4)
def cleat(p):
    box(p,.098,.143,.051,blue)
    for s in [-1,1]:rod(p+y*s*.046,p+y*s*.046+z*.036,.015,gold)
def dovetail(p,scale=1):
    for sign in [-1,1]:
        a=p+sign*x*.014*scale
        b=p+sign*x*.092*scale
        loft(a,b,.019*scale,.045*scale,gold,4)
    for s in [-1,1]:stem(p+s*x*.068*scale,.034*scale,.011*scale,ink)
def ferrule(a,b,c=gold):
    rod(a,b,.039,c,8)
def tack(p):stem(p-y*.004,.017,.016,gold,6)

# First Voice uses the existing keeper's narrow tea shelf. A broken return peg
# sits beside its replacement, close to the organ but outside the valve bank.
site('Interval','First Voice',(-477.84214,7.2225,988.93),(1.239,.397,-.547),(-.078,.081,0),'Spare return key and its snapped wooden twin beside the tea cup')
for i in range(2):
    q=V(-.096,.021,.142*i-.061)
    rod(q-z*.042,q+z*(.049+.083*i),.021,oak if not i else gold)
    ferrule(q-z*.068,q-z*.036,blue if i else rust)
    box(q-z*.078,.086,.039,.026,oak if not i else ink)

bench(1,(-1.241,.124,.24),'A split reed sleeve is tied shut while a fresh cutting roots in the spare socket')
p=V(-1.357,0,.147)
box(p+y*.018,.235,.047,.826,oak)
for j in range(3):
    q=p+z*(.249*j-.253)+y*.039
    loft(q,q+y*.084,.081,.097,blue,9)
    stem(q+y*.081,.012,.072,ink)
    if j==1:
        for k in range(5):
            a=q+y*.086
            b=a+y*(.159+.038*k)+x*(.043*sin(k*3))+z*(.066*cos(3*k))
            rod(a,b,.008,green,5)
            loft(b,b+y*.068,.015,.007,gold,5)
    elif j==0:
        for s in [-1,1]:
            rod(q+y*.091+s*x*.022,q+y*.328+x*s*.028,.021,oak)
        for k in [0,1,3]:stem(q+y*(.131+.041*k),.016,.056,chalk)
cleat(V(-1.337,-.056,.621))

bench(2,(.965,.179,.281),'Two mallet heads wait for new striking faces. The third is held under the repair screw')
p=V(.991,0,.207)
box(p+y*.035,.471,.076,.437,ink)
for s in [-1,1]:
    q=p+x*.172*s
    stem(q,.389,.021,gold)
    stem(q+y*.369,.074,.037,rust,6)
box(p+y*.357,.449,.076,.158,blue)
stem(p+y*.177,.384,.038,ink)
rod(p+y*.528-x*.203,p+y*.528+x*.153,.017,gold)
stem(p+y*.073,.119,.127,oak)
stem(p+y*.184,.053,.139,rust)
for i in range(2):
    q=V(.661+i*.244,0,-.183)
    stem(q-y*.003,.08,.104,oak)
    stem(q+y*.073,.012,.066,dark)

bench(3,(-1.014,.091,.418),'A curved brush clears the salt from a listening bell. Rings on the handle echo the flares')
p=V(-1.338,.034,.489)
rod(p,p+x*.378,.032,oak,8)
for i in range(3):ferrule(p+x*(.094*i+.02),p+x*(.094*i+.049),blue)
rod(p+x*.365,p+x*.613+z*.032,.013,gold)
q=p+x*.611+z*.032
for i in range(8):
    t=i*pi/4
    rod(q,q+x*.146+(y*cos(t)+z*sin(t))*.033,.009,chalk,4)
dovetail(V(.953,-.01,.51))

bench(4,(-1.13,.098,.206),'Dividers straddle a recovered vertebra. A second drilled joint shows how the skeleton fits')
p=V(-1.221,0,.172)
for i in range(2):
    q=p+z*(.248-i*.412)
    stem(q-y*.003,.029,.085,chalk)
    loft(q+y*.026,q+y*.11,.061,.052,green)
    stem(q+y*.108,.038,.093,chalk)
    stem(q+y*.145,.008,.028,dark)
for s in [-1,1]:
    q=p+z*.256+x*s*.103
    rod(q+y*.025,p-z*.079+y*.023,.013,gold)
    rod(q+y*.025,q-x*.032*s+y*.017+z*.068,.013,gold)
stem(p-z*.079,.054,.034,ink,8)

bench(5,(.862,.144,.364),'A leather test bellows has one new rib and a stitched seam')
p=V(.746,0,.376)
box(p+y*.024,.825,.051,.278,oak)
for i in range(5):
    a=p-x*(.343-.009*i)+y*(.049+.014*i);b=p+x*(.317-.005*i)+y*(.059+.047*i)
    loft(a,b,.252-.009*i,.054,blue if i==3 else dark,0)
    rod(a+z*(.127-.0045*i)+x*.009,b+z*(.127-.0045*i)-x*.01,.012,clay,5)
loft(p-x*.377+y*.118,p+x*.372+y*.315,.298,.038,oak,0)
rod(p+x*.257+y*.292,p+x*.523+y*.369,.023,ink)
loft(p-x*.312+y*.085,p-x*.61+y*.095,.066,.017,gold)
for i in range(4):
    q=p+x*(.041*i+.163)+z*.133
    rod(q+y*.033,q+y*.154+x*.013-z*.017,.006,chalk,5)

bench(6,(1.273,.161,.297),'A folded patch under a sailmakers palm. Its bronze thimble has three worn dimples')
p=V(1.317,0,.244)
for j in range(3):box(p+y*(.009+.022*j),.263-.013*j,.026,.485-.029*j,[chalk,blue,rust][j])
stitches(p+z*.153+y*.067,x,z,5,.038,chalk)
q=p+y*.141
arc(q,x,y,.081,.022,oak,n=14)
rod(q-x*.077,q+x*.082,.021,dark)
rod(q+z*.005,q+z*.046,.059,gold,9)
for j in range(3):
    a=q+x*(j-1)*.026+y*(.016 if j==1 else -.008)
    rod(a+z*.043,a+z*.051,.01,ink)

bench(7,(.901,.189,.214),'A tide bird wing fits a hinge jig. Its shorter replacement feather has a fresh brass tip')
p=V(.927,0,.12)
box(p+y*.023,.437,.052,.611,oak)
stem(p+y*.029,.215,.033,blue)
stem(p+y*.213,.064,.054,gold)
for j in range(5):
    a=p+y*(.116+.016*j)
    b=p+V(.081*(j-2),.087,.334-.084*(j==4))
    loft(a,b,.016,.039,green if j%2 else chalk,5)
    if j==4:loft(b,b+(b-a)*.19,.044,.006,gold,5)
    else:loft(b,b+(b-a)*.19,.039,.004,ink,5)

bench(8,(-.92,.196,.409),'Two unequal condensate cups hang from a beam tipped toward the full one')
p=V(-.907,0,.402)
box(p+y*.019,.652,.044,.191,blue)
stem(p,.386,.024,ink)
rod(p+y*.362-z*.047,p+y*.362+z*.058,.043,gold)
for s in [-1,1]:
    q=p+V(.286*s,.362-.033*s,0)
    rod(p+y*.362,q,.018,oak)
    a=q-y*.181
    for d in [-1,1]:rod(q,a+x*.071*d,.007,gold,5)
    loft(a-y*.053,a,.043,.081,rust if s<0 else gold)
    stem(a-y*.002,.007,.064,ink if s<0 else blue)
cleat(V(-1.301,-.064,.617))

bench(9,(-1.05,.072,.253),'Two new tide stamps and one trial impression are drying on a wax pad')
p=V(-1.179,0,.234)
box(p+y*.021,.411,.047,.625,oak)
for j in range(3):
    q=p+y*.041+z*(j-1)*.207
    stem(q,.048,.078,[blue,rust,clay][j])
    if j<2:
        loft(q+y*.039,q+y*.189,.054,.029,oak)
        stem(q+y*.181,.026,.076,gold)
    else:
        for i in range(3):box(q+V((i-1)*.029,.092,0),.013,.009,.06+i*.019,chalk)

bench(10,(.638,.112,.442),'A sprung intake slat gets a copper splint. Twin dovetails mend the keeper bench')
p=V(.746,0,.456)
box(p+y*.037,.996,.083,.124,oak)
a=p-x*.113+y*.082
loft(a,a+x*.508+y*.086,.091,.027,clay,0)
for s in [-1,1]:
    q=p+x*.26*s
    box(q+y*.098,.072,.218,.147,blue)
    tack(q+y*.206)
for j in range(2):dovetail(V(-1.229+.286*j,-.011,.488),.96)


# The Gills. World-space seat and post vertices from the saved meshes.
site('Siphon','Watch seat',(438.717,11.76460,2565.55),(1.532,1.084,.35),(.07,.048,.963),'Salt-worn seat gets a scarfed insert and another pair of keeper mitts')
# One board among four receives a thin facing, with a tiny pinned scarf joint.
box(V(.195,.006,-.922),.111,.02,.91,oak)
for s in [-1,1]:
    tack(V(.195,.016,-.922+s*.37))
for i in range(2):
    q=V(-.068+i*.131,0,.989+i*.036)
    box(q+y*.021,.104,.048,.209,blue if i else green)
    box(q-z*.108+y*.026,.121,.059,.047,clay)
    rod(q+x*.032+y*.023,q+x*.069+y*.027+z*.061,.018,oak)
    for k in [-1,0,1]:
        rod(q+x*.03*k+y*.026+z*.077,q+x*.034*k+y*.027+z*(.166-.019*abs(k)),.014,green)
site('Siphon','Tide reader',(441.11158,11.2276,2571.53),(.641,1.62,-1.738),(.59,1.168,-.071),'A hand tally pinches pairs of polished float beads against the tide reader post')
p=y*1.087
stem(y*.747,.554,.05,blue)
rod(p,p+x*1.167,.024,oak)
rod(y*.756,p+x*1.112,.028,gold)
for i in range(6):
    q=p+x*([.164,.269,.491,.593,.689,1.037][i])
    rod(q-x*.041,q+x*.041,.072,green if i==5 else clay if i<2 else chalk)
    rod(q-x*.011,q+x*.011,.078,gold)
rod(p+x*1.113-y*.087,p+x*1.113+y*.079,.034,ink)

# CapeRoom. The six patch patterns belong to the labelled boot slots in order.
# Two adjoining crew use the same cloth. Only the three absent crew left studs in the rack.
crews=['Tern','Cod','Fin','Skate','Gull','Ray']
colours=[clay,clay,green,green,gold,gold]
for i,name in enumerate(crews):
    d=[12.42,15.15,17.88][i//2]
    j=i%2
    origin=V(1178.126,51.362+j*1.21,-3417-d)
    site('Storm room',name+' berth',origin,(-1.713,1.058-j*1.21,-.087),(-.367,.169,-.581),
        'Stitched '+name+' repair matches the '+('vacant' if i in [0,2,5] else 'occupied')+' boot slot')
    # The patch follows the original ruled quilt strips, including the dipped edge.
    def point(k,u):
        return V(u,.139+.021*sin(k*1.73+d*3)+.013*cos(k*3),-1.12+k*.086)
    first=3+i%3
    def cloth(k,u):return point(k+first,u)+y*.0046
    for k in range(4):
        a=cloth(k,-.564);b=cloth(k+1,-.564)
        c=cloth(k+1,-.254);e=cloth(k,-.254)
        face(colours[i],a,b,c,e)
        for l,r in [(a,b),(c,e)]:face(dark,l,l-y*.009,r-y*.009,r)
        for side in [-.561,-.257]:
            q=cloth(k,side);r=cloth(k+1,side)
            rod(.38*q+.62*r-x*.021,.62*q+.38*r+x*.021,.005,chalk,4)
    for k in [0,4]:
        q=cloth(k,-.564);r=cloth(k,-.254)
        face(dark,*([q,r,r-y*.009,q-y*.009] if k==0 else [r,q,q-y*.009,r-y*.009]))
    for k in range(1+i%3):
        u=-.407+(k-(i%3)*.5)*.069
        for l in range(2):
            a=cloth(1+l,u)+y*.007
            b=cloth(2+l,u)+y*.007
            left=a-x*.011;right=b-x*.011
            face(ink if i%2 else chalk,left,right,b+x*.011,a+x*.011)
    # Alternate a brass stud and a through-worn ring at the rack.
    p=V(1171.37+i*.895,51.68,-3428.61)
    site('Storm room',name+' roll call',p,(.026,.74,-1.619),(0,.034,-.112),name+' keeps a '+('tied heel strap' if i in [0,2,5] else 'spare boot fastener')+' at the named station')
    q=-z*.15
    if i in [0,2,5]:
        for k in range(2):arc(q+y*(.021+.031*k),x,z,.124,.018,oak if k else colours[i],n=12)
        box(q+x*.123+y*.036,.066,.085,.091,gold)
    else:
        stem(q-y*.003,.04,.074,colours[i])
        stem(q+y*.031,.036,.038,gold)
        stem(q+y*.066,.011,.014,ink)
    for k in range(1+i%3):
        q=V(.20,.028,(k-(i%3)*.5)*.07)
        stem(q-y*.033,.054,.025,ink if i%2 else chalk,6)

# SpindleLoft. The visit ledger already occupies the east watch cot and the
# child's foot. Use the outer faces of the visible endboards and hanging rail.
for i,(west,side,size,width,hand) in enumerate([(33.28,11.91,2.47,1.62,1),(37.77,12.42,1.72,1.17,1),(40.31,8.47,2.47,1.62,-1),(44.67,8.47,2.47,1.62,-1)]):
    p=V(-354-west,741.9,1745+side)
    inward=-1 if i%2==0 else 1
    site('Spindle','Spindle berth '+str(i+1),p,(inward*(width*.5+1.082),1.62,0),(inward*width*.454,.524,.35*hand),
         ['A tiny bent sailboat hook and netted pocket for the paper fleet','A boat-shaped toy echoes the mobile hung overhead','An open book sling with two missing volumes','A canvas repair pocket with a fresh spool'][i])
    q=x*inward*(width*.5+.041)+y*.407+z*hand*.25
    # Fastened through the wooden base below the bedding. Keep all edges close.
    box(q,.086,.293,.582,blue if i%2 else rust)
    for s in [-1,1]:
        a=q+z*s*.243
        rod(a-x*.086,a+x*.087,.021,gold)
        box(a+y*.041+x*.044*inward,.024,.382,.044,oak)
    q+=x*inward*.026+y*.134
    if i==0:
        for k in [-1,0,1]:
            rod(q+z*k*.126,q+z*k*.126+y*.104,.015,gold)
            arc(q+z*k*.126+y*.104+x*inward*.029,x*inward,y,.029,.013,gold,0,180,6)
    elif i==1:
        loft(q-z*.178+y*.084,q-z*.098+y*.024,.032,.043,oak,5)
        rod(q-z*.103+y*.023,q+z*.107+y*.023,.039,oak)
        loft(q+z*.101+y*.023,q+z*.174+y*.084,.041,.019,oak,5)
        rod(q,q+y*.221,.009,ink,5)
        a=q+y*.073;b=q+y*.193;c=q+y*.08+z*.119
        face(chalk,a,b,c);face(chalk,a+x*.004,c+x*.004,b+x*.004)
    elif i==2:
        for k in [-1,1]:
            a=q+z*k*.131
            box(a+y*.059,.061,.153,.073,chalk)
            box(a+y*.066+x*inward*.024,.024,.164,.085,clay if k>0 else ink)
    else:
        rod(q-y*.017,q+y*.098,.04,clay)
        for h in [.01,.078]:stem(q+y*h,.021,.052,gold)
output(folder,'Keeper.bin')

