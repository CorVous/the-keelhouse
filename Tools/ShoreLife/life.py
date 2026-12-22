"""Hardware for the central shore. Dimensions in metres, fronts face -Z."""
import sys
from pathlib import Path
root=Path(__file__).resolve().parent
sys.path.insert(0,str(root.parent/'UpperVisit'))
from watch import *
from survey import trades, market
steel='96B7C1'; enamel='DF4E27'; rope='D4A363'; plum='753649'
both=(-1,1)
def pin(p,r=.018,d=.045,c=gold):
    rod(p+z*.006,p-z*d,r,c,8)
def path(c,r,*pts):
    for a,b in zip(pts,pts[1:]):
        rod(a,b,r,c)
def rail(p,w,d,r,c):
    for s in both:
        a=p+s*x*w
        rod(a,a-z*d,r,c,7)
    rod(p-x*(w+r)-z*d,p+x*(w+r)-z*d,r,c)
def gauge(p,r,angle):
    pin(p,r,.043,ink)
    pin(p-z*.04,.91*r,.025,gold)
    q=p-z*.07
    pin(q,.79*r,.006,chalk)
    for i in range(9):
        u=x*cos(i*pi/5-pi*.3)+y*sin(i*pi/5-pi*.3)
        rod(q+u*.55*r-z*.007,q+u*.73*r-z*.007,.036*r,enamel if i==0 else ink,5)
    u=x*cos(angle)+y*sin(angle)
    rod(q-.17*r*u-.012*z,q+.63*r*u-.012*z,r*.05,ink)
    pin(q-z*.002,.105*r,.021,rust)
def scissor(p,c):
    # Blade points face down. Two blades pass on different planes.
    for s in both:
        a=p+.008*s*z
        q=a+x*.074*s+y*.202
        arc(q,x,y,.065,.015,c,n=10)
        rod(q-y*.055-x*.03*s,a,.018,ink)
        loft(a,a-y*.294-x*.059*s,.026,.003,steel,5)
    pin(p+z*.035,.029,.07,gold)
def brush(p,c):
    loft(p+y*.262,p-y*.059,.032,.023,oak)
    box(p-y*.071,.151,.07,.046,c)
    box(p-y*.104,.162,.034,.052,gold)
    for j in range(-3,4):
        q=p+.021*j*x-.115*y
        loft(q,q-y*(.13+.003*j)+x*.004*j,.011,.014,rope if j%2 else chalk,5)
    stem(p+.182*y,.048,.035,c)
def mallet(p,c):
    rod(p+.259*y,p-y*.19,.03,oak)
    stem(p+.035*y,.198,.037,c)
    stem(p+.229*y,.039,.041,gold)
    a=p-y*.158
    rod(a-.14*x,a+.14*x,.071,dark,8)
    for s in both:
        loft(a+x*.11*s,a+x*.161*s,.075,.068,gold if s==1 else steel)
def ladle(p,c):
    rod(p+y*.288,p-y*.187,.019,steel)
    stem(p+y*.067,.19,.031,oak)
    stem(p+.25*y,.039,.036,c)
    a=p-.188*y
    loft(a+.061*z,a-.034*z,.054,.134,c,12)
    pin(a-.029*z,.139,.017,gold)
    pin(a-.046*z,.117,.005,dark)
def reel(p,c):
    # Two stepped wooden ends, line under tension, a crank and grip.
    rod(p+.061*z,p-.051*z,.149,c,12)
    for d in (-.036,.024):arc(p+d*z,x,y,.149,.016,rope)
    pin(p+.062*z,.182,.027,oak)
    pin(p-.042*z,.179,.023,dark)
    q=p-z*.065
    pin(q,.152,.007,oak)
    pin(q-z*.002,.053,.028,gold)
    a=q+.11*y+.066*x
    rod(q-z*.038,a-z*.038,.016,ink)
    pin(a-z*.036,.024,.076,c)
    pin(q-z*.022,.028,.036,steel)
def lantern(p,c):
    arc(p+y*.174,x,y,.087,.014,ink,n=10)
    loft(p-y*.136,p+y*.126,.092,.071,'FFC670')
    for s in both:
        path(ink,.014,p+x*s*.074+y*.14,p+x*s*.132,p+x*s*.086-y*.162)
    loft(p+y*.11,p+y*.193,.125,.05,c)
    stem(p+y*.188,.035,.051,gold)
    loft(p-y*.225,p-y*.119,.127,.094,c)
    pin(p-y*.17-z*.095,.027,.052,gold)
def floatline(p,c):
    # A blown float in a knotted carrying sling
    arc(p+y*.204,x,y,.063,.015,rope,n=8)
    stem(p+y*.112,.077,.043,blue)
    for a,b,r1,r2 in [(-.208,-.146,.074,.153),(-.146,-.029,.153,.184),(-.029,.076,.184,.147),(.076,.136,.147,.063)]:
        loft(p+a*y,p+b*y,r1,r2,c,10)
    for j in range(6):
        d=x*cos(j*pi/3)+z*sin(j*pi/3)
        path(rope,.01,p+y*.163,p+.187*d-y*.025,p+.106*d-y*.205,p-y*.245)
    arc(p-y*.025,x,z,.188,.01,chalk,n=12)
def hose(p,c):
    for i in range(3):
        arc(p+z*.042*i,x,y,.174,.022,c,n=15)
    for s in both:
        box(p+.174*x*s+.041*z,.06,.061,.133,rope)
    path(c,.021,p+.17*x,p+x*.142-y*.203,p-y*.242)
    rod(p+x*.058-y*.242,p-x*.08-y*.242,.033,gold)
    loft(p-x*.079-y*.242,p-x*.154-y*.242,.027,.048,ink)
def saw(p,c):
    arc(p+y*.19,x,y,.084,.019,c,n=9)
    box(p+y*.111,.165,.061,.038,oak)
    box(p-y*.11,.123,.399,.019,steel)
    for j in range(12):
        q=p+x*.061+y*(.064-j*.032)
        loft(q,q+.024*x-.012*y,.014,.002,steel,4)
    for s in both:pin(p+x*.052*s+y*.107,.011,.026)
def beater(p,c):
    stem(p-.185*y,.461,.029,oak)
    stem(p+y*.206,.076,.033,c)
    box(p-.076*y,.335,.07,.057,c)
    for j in range(-5,6):
        a=p-.106*y+j*x*.029
        loft(a,a-.163*y,.012,.006,rope,5)
    for s in both:pin(p-y*.076+s*x*.13,.014,.037)
def strainer(p,c):
    stem(p-y*.025,.29,.017,steel)
    stem(p+y*.123,.151,.029,c)
    q=p-.134*y
    arc(q,x,y,.164,.017,ink,n=14)
    for u,v in ((x,y),(y,x)):
        for i in range(-4,5):
            r=(.164**2-(i*.036)**2)**.5
            a=q+v*i*.036
            rod(a+u*r,a-u*r,.005,steel,5)
def scale(p,c):
    arc(p+y*.193,x,y,.065,.013,gold,n=8)
    gauge(p+z*.041,.168,1.23 if c==blue else 2.46)
    stem(p-y*.224,.074,.016,ink)
    arc(p-y*.224-x*.048,x,y,.048,.013,c,155,360,7)
items={
0:(scissor,'Sail shears'),1:(reel,'Waxed cord reel'),2:(beater,'Blue warp comb'),3:(hose,'Wash hose'),
5:(ladle,'Enamel soup ladle'),6:(scissor,'Fleece shears'),7:(beater,'Heddle comb'),
9:(scale,'Spring balance for fruit'),10:(lantern,'Caged oil lamp'),11:(brush,'Broad paste brush'),
12:(hose,'Coiled rinse hose'),13:(reel,'Splicing reel'),14:(lantern,'Late watch lamp'),
16:(brush,'Silk brush'),17:(scissor,'Tailor shears'),18:(scale,'Balance for bulk orders'),
19:(saw,'Core saw'),20:(mallet,'Glazing mallet'),23:(reel,'Binding cord'),
24:(strainer,'Landing net'),25:(floatline,'Net float in its rope sling'),
27:(ladle,'Copper dipper'),28:(beater,'Ticking comb'),29:(reel,'Hand winder'),31:(strainer,'Tea sieve')}
for i,(tool,desc) in items.items():
    anchor,h=market(i)
    side=1 if i<16 else -1
    arm=x*.296*side
    c=[enamel,blue,plum,green,clay][i%5]
    depth={floatline:.204,lantern:.16,reel:.106,ladle:.103,hose:.139}.get(tool,.088)
    p=arm-depth*z
    site('Pitch %02d'%(i//2),trades[i],anchor,arm+.235*y-1.32*z,p,desc+' on the second aisle post',90*h)
    # Clamp and bracket behind the implement. The sign and order are at the other end.
    box(y*.199,.161,.139,.156,ink)
    box(y*.236,.167,.027,.163,gold)
    box(arm*.94+y*.19,.48,.093,.051,oak)
    rod(arm*.92+y*.154,y*-.078,.021,dark)
    pin(-y*.076,.029,.087)
    pin(y*.176-z*.076,.024,.017)
    top=.19 if tool not in (reel,hose) else .143
    u=arm+top*y
    if tool==scissor:u+=.076*x+.045*y
    if tool==reel: u-=.143*y
    if tool==scale:u+=.048*y
    if tool==saw:u+=.068*y
    if tool==floatline:u+=.063*y
    if tool==lantern:u+=.057*y
    if tool==reel:box(arm+.09*y,.06,.177,.04,ink)
    if u[1]>.23:box(u-y*.02,.051,.068,.044,ink)
    rod(u+z*.018,u-z*(depth+.036),.017,gold)
    pin(u-z*(depth+.031),.027,.018,ink)
    tool(p,c)



# A row of pattern cupboards. Leave the existing handles, samples and brush row.
for i,(tool,name) in enumerate(zip((saw,brush,scissor,beater,mallet),
        ('Saw','Glue brush','Dividers','Comb','Mallet'))):
    # Missing pegs at indices 0, 3 and 6 in cupboard zero, 2 and 5 in number three.
    xpos=3+i*3+[0,1.128,1.12,-.315,-1.128][i]
    site('Pattern wall','Pattern '+name,(xpos,1.472,54.521),(.14,.124,-1.174),(0,-.016,-.105),
         name+' in a brass clip on the pattern wall')
    c=(blue,enamel,gold,green,rust)[i]
    # Short grips on the outside rails, tools with wide heads clear of the sample row.
    p=-z*.148
    if i==2:
        # Pointed dividers fit the narrow space at the end.
        a=p+.102*y
        for s in both:
            q=p+x*s*.071-.284*y
            loft(a+z*s*.011,q,.017,.004,steel)
        pin(a+.042*z,.041,.085)
        stem(a+.031*y,.109,.019,ink)
        stem(a+.129*y,.042,.032,c)
        rod(p-.064*x,p+.064*x,.01,gold)
        stem(p+x*.057,.041,.014,ink)
    elif i==4:
        a=p-.206*y
        stem(a,.421,.024,oak)
        box(a,.17,.084,.078,dark)
        for s in both:box(a+x*s*.076,.029,.089,.086,steel)
        stem(p+y*.148,.073,.029,c)
    else:tool(p,c)
    py=.107 if i==2 else .07
    rod(y*.003+z*.022,p+y*py,.022,gold)
    pin(p+y*py+z*.026,.028,.075,ink)
    pin(p+y*py-z*.049,.013,.009)
    rail(p+z*.031+y*py,.046,.065,.009,gold)

# Submerged corrugated boards lean up against the rear rim beside the original taps.
for i,xx in enumerate((3.77,6.37,8.97)):
    c=[blue,rust,green][i]
    site('Wash house','Wash stone '+str(i+1),(xx,5.75,61.38),(-.248,.86,1.55),(-.362,.55,-.124),
         ('Washboard and long handled dipper','Washboard and bristle brush','Washboard and drying comb')[i])
    # local axes flipped on Z by choosing a positive-Z approach.
    u=.8*y-.6*z
    p=V(-.603,-.071,.009)
    for s in both:
        a=p+.227*s*x
        loft(a,a+u*1.003,.049,.051,oak,0)
        rod(a+u*.918,a+u*.918+z*.042,.016,gold)
    for j in range(14):
        q=p+(.086+j*.048)*u
        rod(q-x*.215,q+x*.215,.023,steel if j%2 else green,8)
    for h in (.038,.773,.924):
        a=p+u*h
        rod(a-x*.222,a+x*.222,.037,c if h==.773 else oak,8)
    # Back stays tied to wall, lower end sitting in the wash water.
    for s in both:
        q=p+u*.889+s*x*.227
        rod(q,q-z*.221,.017,ink)
        rod(q-z*.093,q-z*.153,.026,gold)
    a=V(.604,1.12,-.442)
    (ladle,brush,beater)[i](a,c)
    rod(a+y*.188-z*.247,a+y*.188,.023,gold)
    rod(a+y*.188,a+y*.188+z*.058,.031,ink)

# Draw-off valves below the existing fabric rollers. All pipework hugs the vat staves.
for i,xx in enumerate((17.05,22.48)):
    c=(blue,plum)[i]
    site('Dye works','Dye bleed '+str(i+1),(xx,5.0,76.11),(-.77,1.44,-1.789),(-.19,.67,-.938),
         'Sample spout and shutoff under the '+('indigo' if not i else 'madder')+' roller')
    p=V(0,.47,-.826)
    pin(p,.153,.076,ink)
    pin(p-.071*z,.123,.031,gold)
    for j in range(6):
        a=j*pi/3
        pin(p+.097*(x*cos(a)+y*sin(a))-.1*z,.014,.018,dark)
    q=p-z*.383
    rod(p-z*.09,q,.049,oak)
    rod(p-z*.174,p-z*.251,.071,gold)
    stem(q,-.109,.051,gold)
    stem(q-.094*y,-.035,.062,ink)
    stem(q-.126*y,-.009,.039,c)
    a=p+.242*y-.21*z
    rod(a-.242*y,a+.016*y,.033,ink)
    arc(a,x,z,.144,.016,enamel if i else blue,n=16)
    for v in (x,z):rod(a+v*.14,a-v*.14,.012,gold,7)
    stem(a+.013*y,.029,.036,gold)
    b=V(-.433,.65,-.71)
    rod(b+.13*z,b-z*.107,.043,gold)
    gauge(b-.101*z,.115,.61+1.43*i)

# Blank split fronts in Bloom Seed collection, with the original worktops left clear.
from survey import rect
fronts=list(rect('The living banks/Bloom Seed collection',.6))[::2]
for i,(center,size,d) in enumerate([(a,b,c) for a,b,c in fronts if c[2]<-.99][1::2]):
    assert np.allclose(size,[3.46,.46,0],atol=.001)
    c=(blue,rust,green,plum,blue,clay)[i]
    site('Cooler '+str(i+1),'Seed chest '+str(i+1),center,(.47,.875,-2.545),(.08,-.146,-.036),
         'Split seed cooler with insulated hatches, seals and a thermometer')
    for s in both:
        a=x*1.039*s-.226*y
        box(a,.998,.802,.048,ink)
        box(a-.028*z,.927,.749,.036,c)
        for h in both:
            q=a+y*.267*h+x*.453*s
            box(q-z*.052,.171,.087,.033,oak)
            stem(q-.063*y-.081*z,.126,.027,gold)
            for j in both:pin(q+j*.058*x-.066*z,.01,.011,steel)
        q=a-.327*s*x-z*.046
        for h in both:
            pin(q+h*.147*y,.046,.017,gold)
            pin(q+h*.147*y-z*.004,.022,.093,ink)
        rod(q+.17*y-.092*z,q-.17*y-.092*z,.023,rope)
        for j in range(4):
            box(a+.068*s*x+y*(.068*j-.247)-z*.051,.471,.031,.022,ink)
            box(a+.068*s*x+y*(.068*j-.226)-z*.058,.488,.012,.033,green)
        box(a+.077*s*x+.19*y-z*.054,.32,.079,.023,dark)
        for j in range(2+(i+(s==1))%4):
            pin(a+.077*s*x+.19*y-z*.061+x*(.059*j-.118),.019,.016,chalk)
    q=-y*.221
    box(q,.833,.811,.045,dark)
    box(q,.742,.723,.069,blue)
    gauge(q+y*.092-z*.028,.209,.86+i*.38)
    for j in range(3):
        a=q+x*(j-1)*.177-y*.219-z*.026
        pin(a,.061,.036,ink)
        pin(a-.03*z,.044,.032,(enamel,gold,green)[j])



# Keep the collection frame clear. Hang a throw ring and short boat hook
# on the outer cheek of the eastern upright, facing along the wharf.
racks=[a for a,b,c in list(rect('The living banks/Bloom Seed collection',.38))[::2]
       if c[2]<-.9 and abs(b[0]-3.42)<.001]
assert len(racks)==6
for i,a in enumerate(racks):
    p=V(0,0,-.225)
    site('Rescue '+str(i+1),'Throw ring '+str(i+1),a+V(1.63,-1.1,.06),
         (.36,.35,-2.02),p,'Throw ring with grab line and a hooked boat pole',90)
    c=(blue,green,rust,blue,plum,rust)[i]
    for s in both:
        q=y*.269*s
        stem(q-y*.063,.126,.094,ink)
        stem(q+y*.023,.027,.097,gold)
        box(q-z*.109,.125,.089,.142,oak)
        box(q-x*.192-z*.107,.42,.054,.056,ink)
        pin(q-x*.385-z*.11,.044,.074,gold)
        pin(q-z*.165,.029,.045,c)
    arc(p,x,y,.288,.071,enamel,n=24)
    for j in range(4):
        angle=j*pi*.5+pi*.25
        u=x*cos(angle)+y*sin(angle)
        v=-x*sin(angle)+y*cos(angle)
        arc(p,u,v,.288,.076,chalk,-10,10,2)
        # Grab line passes through each band. Four loops sag under their own weight.
        q=p+u*.357
        rod(p+.329*u,q+.024*u,.018,rope)
        path(rope,.012,q,u*.36+v*.154+p-.019*y,u*.13+v*.365+p-.029*y,p+v*.357)
    # Ash pole with an upturned hook, clipped to the side of the same frame.
    b=V(-.385,0,-.151)
    stem(b-.84*y,1.594,.025,oak)
    stem(b-.845*y,.312,.031,c)
    for h in (-.831,-.583,.599):stem(b+y*h,.03,.034,gold)
    stem(b+y*.635,.194,.028,steel)
    loft(b+y*.82,b+y*.956,.029,.004,steel)
    arc(b+y*.743-x*.066,x,y,.066,.02,steel,0,187,8)
    loft(b+y*.738-x*.132,b+y*.644-x*.109,.021,.003,steel)
if __name__=='__main__':
    output(root,'Life.bin')



