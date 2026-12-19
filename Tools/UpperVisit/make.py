import sys
sys.dont_write_bytecode=True
from watch import *

# RainComb / RainHouse / RainGreen
site('Basket','Line maker',(1237.32,29.33,786),(1.7,.79,0),(0,.22,.22),'Rope feeds a winding drum clamped to the cage workbench')
for s in [-1,1]:
    p=V(.24*s,0,.22)
    box(p+y*.19,.071,.40,.091,blue)
    box(p+y*.012,.139,.032,.234,gold)
    rod(p+y*.33-x*.061,p+y*.33+x*.06,.082,ink)
rod(V(-.335,.33,.22),V(.39,.33,.22),.032,gold)
rod(V(-.18,.33,.22),V(.18,.33,.22),.103,oak,10)
for s in [-1,1]:
    p=V(.173*s,.33,.22)
    rod(p-x*.014,p+x*.014,.148,rust,10)
for j in range(9):
    p=V(-.151+j*.034,.33,.22)
    rod(p,p+x*.026,.115,chalk,10)
rod(V(.38,.33,.22),V(.38,.17,.22),.023,ink)
rod(V(.37,.17,.22),V(.49,.17,.22),.029,clay)
rod(V(0,.37,.12),V(0,.303,-.12),.012,chalk)
site('Basket','Downcomer',(1240,30,789),(1,.12,-3.1),(0,.02,-.6),'Inspection screw and bolted scale trap at the catchpipe elbow')
rod(-z*.12,-z*.81,.196,blue,10)
for d in [.42,.55]:
    rod(-z*d,-z*(d+.106),.307,rust,10)
for i in range(8):
    p=(x*cos(i*pi/4)+y*sin(i*pi/4))*.254
    rod(p-z*.39,p-z*.699,.028,gold)
rod(-z*.71,-z*1.17,.057,ink)
wheel(-z*1.15,.39,gold)
site('Bath','Mesh bench',(1161.82,17.4,762.56),(-1.61,.76,0),(-.23,.19,0),'Four colours of mending thread and a loaded shuttle')
for j,c in enumerate(watches):spool(V(-.42,0,.302*j-.77),c)
for s in [-1,1]:rod(V(-.49,0,.36),V(-.39+s*.08,.019,.73),.017,oak)
rod(V(-.426,.019,.592),V(-.335,.019,.592),.034,rust)
site('Bath','Shared supper',(1156.29,17.35,763.59),(1.99,.84,.9),(.37,.13,.26),'A shared flask and a tally laid between place settings')
tube(V(.43,0,.04),green,.326,.094);tally(V(.35,.013,.49),2,rust)
for i,c in enumerate(watches):
    site('Bath','Watch chest '+str(i+1),(1153.05+i*2.55,20.567,762.37),(0,1.05,1.67),(-.35,.07,0),['Spare clay mug','Net thread wound for later','Corked draught','Twin keepsakes'][i])
    p=V(-.405,0,.045)
    if i==0:pot(p,c,.077)
    if i==1:spool(p,c)
    if i==2:tube(p,c,.19)
    if i==3:
        for s in [-1,1]:tube(p+z*.12*s,c,.16+s*.043,.048)
site('Bath','Wash tank',(1166,17.5,768.78),(2.9,.64,1.92),(.62,.3,-.3),'Gated overflow specimen cock with a second handle facing the wash stones')
# Cistern spout axis at local y=.96, z=-.32.
p=V(0,.96,-.54)
rod(p,p+x*.83,.073,blue);rod(p+x*.75,p+x*.75-y*.59,.061,blue)
rod(p+x*.75-y*.32,p+x*.75-y*.45,.097,gold)
rod(p+x*.44,p+x*.44+z*.44,.043,ink)
wheel(p+x*.44+z*.42,.198,rust)
site('Bywash','Dry seat',(1381,17.04,819.4),(0,1.16,-2.2),(-1.1,.1,0),'A second cup for a companion and a folded towel beside it')
folded(V(-1.24,0,0),blue);pot(V(-1.86,0,-.04),rust,.104)

# SoilWalk, SoilStation. Sample arrays hang outboard of the rails.
def rack(n,c):
    for s in [-1,1]:
        p=x*s*.451
        box(p+y*.66,.094,1.37,.14,oak)
        box(p+y*.19,.143,.16,.155,blue)
        brace(p+y*.54,p+z*.35+y*.91)
    box(y*.918+z*.194,1.036,.059,.45,oak)
    box(y*1.28,1.01,.135,.123,ink)
    for j in range(n):
        p=V((j-(n-1)*.5)*.21,.943,.222)
        tube(p,c,.246+j*.057,.074)
        rod(p+y*.115,p+y*.115-z*.23,.025,gold)
    box(y*1.051+z*.417,.976,.041,.034,gold)
    for s in [-1,1]:rod(V(.443*s,.932,.407),V(.443*s,1.066,.407),.024,ink)
for j,(xx,zz,ang,story) in enumerate([(-47,-24,0,'Return point for empty sampling jars'),(-85,27,0,'Young bank settling samples'),(-88,-5,90,'Western bend sediment comparison'),(-78,-43,0,'Crab trail shell grades')]):
    # Behind the unbroken rail or a wing of the open gate
    a=radians(ang)
    dx=2.12 if j==0 else 0
    site('Silt '+str(j),'Core stop '+str(j+1),(774+xx+dx*cos(a)+3.02*sin(a),.62,-550+zz+dx*sin(a)-3.02*cos(a)),(0,1.62,2.05),(0,1.03,.26),story,ang)
    rack(j+1,[green,clay,dark,chalk][j])
for s in [-1,1]:
    site('Sample house','Sample house '+('west' if s<0 else 'east'),(713+s*4.19,1.603,-564),(-s*1.6,.72,0),(-s*.36,.16,-.18),'Fresh mud knife and blotter' if s<0 else 'Sealed comparison set in watch colours')
    if s<0:
        folded(V(.36,0,-2.026),green)
        rod(V(.46,.025,.57),V(.46,.025,.81),.025,oak)
        box(V(.46,.014,.909),.075,.014,.204,ink)
    else:
        for j,c in enumerate(watches):tube(V(-.46,0,.427+j*.152),c,.213,.056)
site('Sample house','Skiff moorings',(719.924,.62,-564),(-1.48,1.62,1.92),(0,.78,2.968),'Bronze horn cleats tied to both existing painters')
for s in [-1,1]:
    p=z*2.968*s
    stem(p-y*.04,.85,.108,ink);stem(p+y*.62,.131,.119,clay)
    rod(p+y*.803-z*.241,p+y*.803+z*.241,.047,gold)

# White Forest. Mount on the outer ends of known corner piles below the decking.
for j,(xx,yy,zz,dx,dz,story) in enumerate([
 (-43,5,66,1,1,'Steam yard condensation'),(-152,1.2,18,-1,1,'Fen water'),(-43,2.4,-104,1,1,'Fork water'),(-133,14,-135,1,-1,'Crown mist'),(-194,2,-217,-1,1,'Freshwater'),(-262,8,-109,-1,-1,'Outer bark runoff'),(-90,4,-203,1,1,'Listening pier rain')]):
    # Keep the square open. Bolt the funnel beyond the edge and lead it to a rim cup.
    a=45 if dx==1 else 135
    if dz<0:a=-a
    site('Forest '+str(j),'Grove '+str(j+1),(xx+dx*3.74,yy,zz+dz*3.74),(-1.79,1.64,0),(.72,1.11,0),story+' collector with '+str(j+1)+' witness bands',a)
    p=V(.73,0,0)
    rod(-y*.31,p-y*.31,.092,ink)
    rod(-y*.96,p-y*.31,.055,oak)
    rod(p-y*.41,p+y*1.87,.067,blue)
    h=1.87+j%3*.296
    rod(p+y*1.51,p+y*(h+.058),.081,gold)
    # Open petalled funnel
    for k in range(9):
        def rim(i,r):return p+y*h+r*(x*cos(i*2*pi/9)+z*sin(i*2*pi/9)+y*.76)
        for side in [0,1]:
            q=[rim(k,.059),rim(k+1,.059),rim(k+1,.464),rim(k,.464)]
            face((clay,green)[side],*(q if side==0 else [pt-y*.013 for pt in q[::-1]]))
    arc(p+y*(.464*.76),x,z,.464,.022,gold,n=9)
    for i in range(j+1):stem(p+y*(1.13+i*.052),.023,.084,chalk)
    rod(p+y*1.04,p+y*1.04-x*.221,.034,gold)
    rod(p+y*1.04-x*.219,p+y*.971-x*.219,.034,gold)
    rod(p+y*.71,p+y*.71-x*.22,.032,ink)
    pot(p+y*.739-x*.217,watches[j%4],.122)


# RidgeRoof, RidgeRecords. Positive local Z is outward for registry desks.
for i,a in enumerate([0,72,162,236,306]):
    t=radians(a)
    p=V(500,819.1985,2340)+V(cos(t),0,sin(t))*12.61
    site('Perches','Wind seat '+str(a),p,(0,1.12,-2.08),(.9,.25,0),
         ['Split packet of route bands','A spare folded wind cloth','Twine and wax for a letter','A flask and two unequal cups','The last keeper has left all four watch colours'][i],a-90)
    q=x*1.07
    if i==0:
        for j in range(3):tally(q+x*.024*j+y*(.013+.028*j),j,watches[j])
    if i==1:folded(q,rust)
    if i==2:spool(q,blue);tube(q-x*.269,gold,.093)
    if i==3:pot(q,blue);pot(q-x*.34,chalk,.059);tube(q+x*.265,clay,.28)
    if i==4:
        for j in range(4):tube(x*(.52+j*.194),watches[j],.175-.018*j)
    # A brass pigeon ring on the side uprights, progressively longer sets of returns.
    for j in range(i+1):stem(V(-1.64,.615+.112*j,-.09),.066,.103,watches[j%4])
for i in [0,1,2,4,5,6,7]:
    a=135+45*i;t=radians(a)
    h=2.13 if i%2==0 else 1.69
    p=V(500,798+h,2340)+V(cos(t),0,sin(t))*11.51
    site('Registry','Drawer '+str(i+1),p,(0,1.62-h,-1.81),(-.7,.12,.11),'Stamped shore packets and '+str(1+i%3)+' sealed message tubes at the drawer',a-90)
    for j in range(1+i%3):tube(V(-1.4+j*.218,0,.139),watches[(i+j)%4],.224+.069*j,.075)
    tally(V(-.38,.012,.114),i%4,watches[i%4])
    # Corresponding enamel bands on the recessed drawer front.
    for j in range(1+i%4):box(V(-.723+.053*j,.912-h,-.823),.028,.101,.021,watches[i%4])
for s in [-1,1]:
    a=164 if s>0 else 197
    p=V(500,806.432,2340)+V(cos(radians(a)),0,sin(radians(a)))*11.92
    site('Perches','Waiting bench '+str(a),p,(1.63,1.19,0),(0,.15,.72),'Waiting companion with note case' if s>0 else 'Folded cloth and a second cup',0)
    if s>0:pot(z*.78,green);tube(z*.493,rust)
    else:folded(z*.835,blue);pot(z*.471,gold)

# PansItems, PansFoundation and EggDeck
site('Pans','Drain gallery',(577.72,972.59,1414.55),(1.42,.2,1.83),(.15,-.495,.19),'A cleanout valve below the vat discharges into the sloping ceramic outlet',180)
p=V(0,-.495,0)
stem(p-y*.184,.37,.216,blue)
for d in [-.185,.143]:stem(p+y*d,.073,.251,gold)
rod(p,p+z*.43,.074,ink);wheel(p+z*.41,.288,rust)
site('Pans','Keepers cot',(566.69,974.74,1412.74),(1.37,.88,.09),(0,.09,0),'A draught kept by the bed with the empty cup beside it')
tube(V(-.284,0,.13),green,.32,.096);pot(V(.116,0,.114),clay,.099)
site('Pans','Salt store',(568.46,975.38,1416.57),(1.34,.24,-.42),(0,.12,0),'Sliding fill marks at the bin edge with a graduated dip gauge')
box(V(.022,.013,0),.217,.046,.521,ink)
stem(V(.114,-.865,0),1.16,.027,gold)
for j in range(7):stem(V(.114,-.809+j*.124,0),.026,.042,blue if j%2 else chalk)
rod(V(.114,.261,-.124),V(.114,.261,.124),.034,rust)
site('Pans','Drying frames',(574.24,976.506,1409.27),(0,-.88,1.62),(-.33,.01,.14),'Cloths air above the top screen in three watch colours')
for i in range(3):folded(V(-.71+.543*i,0,.13),watches[i])
site('Pans','Vat supply',(576.11,976.21,1416.87),(.53,-.59,3.6),(0,.07,0),'Red shutoff wheel on the high brine feed, above the dipping chair',180)
stem(-y*.168,.336,.143,blue);rod(y*.01,z*.29,.051,ink);wheel(z*.267,.217,rust)
for s in [-1,1]:
    site('Last pond','Sorting shelf '+str(s),(616.84,963.619,1506.27+1.484*s),(1.24,.727,-.39*s),(0,.106,0),'Shell discs sorted against the red tally' if s>0 else 'Spare mesh, a short needle and cotton')
    if s>0:
        for j in range(3):
            for k in range(j+1):stem(V((j-1)*.17,k*.023,0),.024,.069,[chalk,rust,green][j])
    else:
        spool(-x*.134,green);rod(V(.053,.014,-.111),V(.183,.014,.121),.012,gold)

# FleeceSurvey and FleeceBuild. Exact outer rail feet and collector cloth drains.
def bed(t):
    a=t*pi/144
    dz=16*470/(470**2+6**2)**.5
    v=V(138*sin(a),0,264*cos(a))
    zz=1242-138*cos(a)
    h=932+61*(zz-1010-dz)/(470-dz)-10*6*61*470/((470-dz)*(470**2+6**2))-4.1-.066*264*sin(a)
    u=min(1,max(0,(abs(t-36)-6)/15))
    return V(414-264*sin(a),927.3+(h-927.3)*u*u*(3-2*u),zz),v/np.linalg.norm(v)
tank=bed(34)[0]
site('Still','Nursery sorting',tank,(7.46,1.61,2.62),(8.52,1.23,1.01),'Bulb warming jars alternate with the rooted cuttings')
for j in range(5):tube(V(8.357,1.063,-1.788+j*.798),watches[j%4],.21+.046*(j%3),.089)
site('Still','Cistern return',tank,(-2.56,1.62,5.97),(-1.34,1.52,3.31),'A brass gauge connects the low and high bands of the collector tank')
for h in [.51,2.83]:
    rod(V(-1.36,h,2.89),V(-1.36,h,3.461),.097,blue)
    stem(V(-1.36,h-.08,3.461),.19,.137,gold)
stem(V(-1.36,.5,3.461),2.35,.076,green)
for j in range(12):
    box(V(-1.36,.701+.168*j,3.533),.276 if j%3==0 else .187,.039,.053,ink)
stem(V(-1.36,2.031,3.461),.119,.107,rust)
for j,t in enumerate([6,29,53,77,99,119,139]):
    p,v=bed(t)
    from math import atan2,degrees
    angle=degrees(atan2(v[2],v[0]))-90
    site('Seam '+str(j),'Cloth foot '+str(j+1),p-v*4.5+y*13.54,(0,-11.91,-14.5),(0,-.63,0),'Reinforced collector joint '+str(j+1)+' with suspended waste strainer',angle)
    # Collector fittings only on the outside of the row. The second mast already feeds the still.
    box(V(0,-.849,0),3.44,.251,.432,blue)
    for s in [-1,1]:
        box(V(s*1.64,-.72,0),.223,1.28,3.165,blue)
        for k in [-1,1]:
            rod(V(s*1.64,-1.61,k*1.346),V(s*1.64,.142,k*1.346),.086,gold)
    if j!=1:
        p=V(0,-.64,-2.35)
        rod(-y*.64,p,.229,blue)
        rod(p,p-y*1.08,.234,blue)
        loft(p-y*1.02,p-y*1.99,.437,.235,rust)
        for h in [1.09,1.34,1.63,1.95]:stem(p-y*h,.094,.491-(h-1)*.21,gold)
        stem(p-y*2.06,.235,.266,ink)
        for s in [-1,1]:rod(p+x*.31*s-y*1.23,V(s*1.64,-1.04,-1.39),.061,ink)
    # Paired rail gauges on both walks, indexed to the corresponding collector.
    for sign in [-1,1]:
        origin,w=bed(t)
        a=origin+w*(-21.911 if sign<0 else 26.911)+y*.046
        site('Sea '+str(j) if sign<0 else 'Lee '+str(j),('Sea' if sign<0 else 'Lee')+' rain glass '+str(j+1),a,(0,1.62,2.3),(0,1.07,-.083),'Opposed rain glass '+str(j+1)+' records '+str((j*3+sign)%7+1)+' divisions on this side',angle+(180 if sign>0 else 0))
        arm=V(0,.98,-.3)
        rod(y*.979,arm,.036,ink)
        rod(y*.461,arm,.029,blue)
        stem(arm-y*.04,.126,.132,gold)
        stem(arm+y*.08,.433,.089,green)
        stem(arm+y*.499,.035,.103,gold)
        stem(arm+y*.53,.011,.082,ink)
        for k in range((j*3+sign)%7+1):stem(arm+y*(.105+.051*k),.019,.098,ink)
        box(y*1.189,.366,.063,.151,watches[j%4])
        for k in range(j+1):box(V((k-j/2)*.045,1.223,0),.019,.012,.109,chalk)


# LanternWings, LanternSeats. Eastern table covered by the shore pass.
site('Theatre','Stringers bench',(316.21,617.873,100.361),(0,.747,-1.04),(.12,.11,0),'Waxed rigging thread beside the pageant ropes')
spool(V(.21,0,-.166),rust);tube(V(.215,0,.163),blue,.188,.069)
for i,c in enumerate(watches):
    site('Theatre','Tea ledge '+str(i+1),(329.55,618.079,101.08+.47*i),(-1.41,.54,.17),(0,.05,0),'One small numbered seat check for each cup')
    p=V(-.172,0,.076)
    stem(p-y*.002,.021,.088,c)
    for j in range(i+1):box(p+y*.023+x*(j-i/2)*.034,.016,.008,.079,chalk)
for s in [-1,1]:
    p=V(320+s*7.98*sin(.971),617.196,105+7.98*cos(.971))
    site('Theatre','Tile step '+str(s),p,(s,1.43,-.78),(0,.076,0),'Rolled programme in a sleeve' if s<0 else 'Left-behind folded programmes')
    if s<0:
        rod(-x*.187+z*.104+y*.041,x*.187-z*.104+y*.041,.043,chalk)
        rod(-x*.04+z*.021+y*.041,x*.04-z*.021+y*.041,.051,blue)
    else:
        for i in range(3):tally(y*(.012+.029*i)+x*i*.021,i,clay)
# SwiftTea
for i,zz in enumerate([3.58,5.91]):
    site('Swifts','Tea pair '+str(i+1),(233.02,349.295,-808+zz),(1.66,.749,-.03),(.45,.13,0),'Infusion clock with a different charge left in each bulb')
    p=V(.499,0,.142)
    for h in [0,.344]:stem(p+y*(h-.002),.035,.103,oak)
    for s in [-1,1]:stem(p+z*s*.084,.349,.011,gold)
    loft(p+y*.03,p+y*.193,.078,.013,blue if i else chalk)
    loft(p+y*.181,p+y*.35,.014,.079,chalk if i else blue)
site('Swifts','Serving counter',(237.33,349.455,-802.38),(-1.98,.582,0),(-.56,.13,.27),'Stacked cloths and two sealed loose-leaf tins')
folded(V(-.811,0,.232),green)
for i in range(2):tube(V(-.431+i*.227,0,.28),[rust,blue][i],.212+i*.103,.09)
# DialCabin and DialGear
for s in [-1,1]:
    site('Tide office','Cabin desk '+str(s),(520+2.78*s,151.0805,3122.05),(0,.54,1.69),(.806*s,.077,0),'Capped ink vessel with a straightedge' if s<0 else 'Wax and ties for finished predictions')
    if s<0:
        tube(V(-.857,0,.229),ink,.103,.087)
        rod(V(-.83,.012,-.111),V(-.93,.012,-.467),.014,gold)
    else:
        spool(V(.771,0,-.19),rust);tube(V(.816,0,.199),gold,.127)
    site('Tide office','Waiting seat '+str(s),(520+5.85*s,150.6,3124.32),(-1.43*s,1.02,0),(0,.12,.83),'Coastal dispatch case left beside its carrying strap' if s<0 else 'Weather cloth and one kept watch marker')
    if s<0:
        rod(V(0,.111,.451),V(0,.111,1.114),.113,blue,10)
        for d in [.466,1.042]:rod(V(0,.111,d),V(0,.111,d+.066),.119,gold)
        arc(V(0,.141,.777),z,y,.28,.016,oak)
    else:folded(z*.836,clay);tally(z*1.119+y*.011,2,blue)
# Last sounding asset. Two opposite rail uprights on the saved local mesh.
for i,(xx,zz,a) in enumerate([(-10.51,4.88,0),(10.53,1.34,180)]):
    site('Sounding','Sounding reel '+str(i+1),(466+xx,707,2960+zz),(1.83,1.63,0),(-.33,1.21,0),'Outboard sounding drum with short stowed lead' if i==0 else 'Deep lead and indexed sounding line on the opposite rim',a)
    p=V(-.562,1.193,0)
    for s in [-1,1]:
        q=p+z*.233*s
        rod(y*.906,q,.063,blue)
        rod(y*.468,q,.045,oak)
        rod(q-z*.039,q+z*.039,.219,gold,10)
    rod(p-z*.303,p+z*.298,.046,ink)
    rod(p-z*.223,p+z*.225,.147,clay,10)
    for j in range(7):rod(p+z*(j-3)*.051,p+z*(j-3)*.051+z*.036,.171,chalk,10)
    rod(p+z*.29,p+z*.29+x*.215,.027,ink)
    rod(p+z*.29+x*.215,p+z*.463+x*.215,.038,rust)
    q=p-x*.159
    end=q-y*(.69+1.85*i)
    rod(q,end,.017,chalk)
    for j in range(1+4*i):stem(q-y*(.34+j*.46),.081,.028,rust)
    loft(end+y*.04,end-y*.334,.061,.127,ink)
    stem(end-y*.337,.059,.132,gold)

output()
