"""Run from here or Nightjar. Uses the same flat-shaded RGB writer as UpperVisit."""
import sys
from pathlib import Path
sys.dont_write_bytecode=True
root=Path(__file__).resolve().parent
sys.path[:0]=[str(root.parent/'UpperVisit'),str(root.parent/'Visit/Output/modules')]
from watch import *
import check
from survey import tri, heights
white='FFF2CE'
scarlet='DF4621'
cobalt='244D6B'
foam='5CBFB9'
mint='B9E4C8'
amber='F9BA46'
def pin(p,r,h,c,n=10):rod(p,p+z*h,r,c,n)
def plate(a,b,c,d,t,col):
    # double wedge, normal corrected for mirrored sides
    p=np.array([a,b,c,d])
    if np.cross(b-a,c-b)[2]<0:p=p[::-1]
    face(col,*(p+t*z));face(col,*(p[::-1]-t*z))
    for j in range(4):face(col,p[j-1]-t*z,p[j]-t*z,p[j]+t*z,p[j-1]+t*z)
def hoop(p,r,t,cols,n=24):
    def ring(i):
        ray=x*cos(2*pi*i/n)+y*sin(2*pi*i/n)
        return [p+(r+t*cos(k*pi/3))*ray+t*sin(k*pi/3)*z for k in range(6)]
    for i in range(n):
        a,b=ring(i),ring(i+1)
        for k in range(6):face(cols(i),a[k-1],b[k-1],b[k],a[k])
def ray(a):return x*sin(a)+y*cos(a)
def needle(p,a,l,c):
    u,v=ray(a),ray(a+pi/2)
    plate(p-.27*u-.089*v,p-.27*u+.089*v,p+u*l+.035*v,p+u*l-.035*v,.032,c)
    plate(p+(l-.23)*u-.155*v,p+(l-.23)*u+.155*v,p+(l+.09)*u+.023*v,p+(l+.09)*u-.023*v,.048,c)
# Dial axles on the inward faces of NORTH's ten largest spirals.
def north():
    for i in range(10):
        sign=(-1)**i
        origin=V(1087.0365+24.9*i,72.335,2846-4.73*sign)
        title='Moon dial %02d'%(i+1)
        site(title,title,origin,(1.18,-2.25,8.44),(0,0,.7),
             'The long hand follows a flood and ebb. The brass moon marks station %d of ten.'%(i+1),90-90*sign)
        p=z*1.023
        pin(z*.42,.227,.86,ink,16)
        pin(z*1.22,.15,.116,gold)
        pin(z*1.32,.079,.052,white)
        hoop(p,2.47,.055,lambda j:gold if j%6 else chalk,36)
        # Seat the scale on the old rim with four feet
        for j in range(4):
            d=ray(j*pi/2)
            pin(2.47*d+z*.21,.083,.876,ink)
            pin(2.47*d+z*1.072,.12,.044,gold)
        for j in range(20):
            d=ray(j*pi/10)
            rod(p+d*(2.13 if j%5==0 else 2.27),p+d*2.46,.054 if j%5==0 else .032,white,6)
        a=i*pi/5
        needle(p+z*.078,a,1.94,scarlet)
        needle(p+z*.166,a/2+.53,1.21,amber)
        u=ray(a/2+.53)
        pin(p+u*1.28+z*.193,.32,.088,ink,16)
        # Show the moon waxing and waning with a curved terminator.
        for j in range(12):
            def phase(k):
                t=pi*k/12
                return p+u*1.28+z*.282+y*.278*cos(t),x*.278*sin(t)*(1 if i<=5 else -1)
            b,v=phase(j);e,w=phase(j+1)
            if i:
                q=[b+cos(a)*v,b+v,e+w,e+cos(a)*w]
                if j==0:q.pop(0)
                if j==11:q.pop()
                if i<=5:q.reverse()
                face(white,*q)
# Carved namesakes hanging from the keels in REEF.
def fit_dials():
    # Keep the bottom rim over 2 m above the walking surface.
    for key in list(meshes):
        if not key.startswith('Moon dial '): continue
        i=int(key[-2:])-1
        anchor=V(1087.0365+24.9*i,72.335,2846-4.73*(-1)**i)
        meshes[key]=[(co,anchor+(v-anchor)*V(.68,.68,1)) for co,v in meshes[key]]
def fish(i,length,h,c,d):
    group='Keel carving %02d'%(i+1)
    mid=1179.8412+25.4*i
    site(group,group,(mid,72.31,-2588),(-length*.63,-2.23,4.85),(-.2,.12,0),
         ['Forktail','Sun bream','Needlefish','Pennant fish','Swordfish','Dory','Striped jack','Butterfly fish','Flying fish','Lantern fish'][i]+' under the ribs of its boat',180*(i%2))
    m=tri('The eight galleries/Gallery REEF '+str(i))
    for j in (-1,1):
        p=x*length*.177*j
        y0=heights(m,mid+p[0]*(-1)**i,-2587.99)
        top=min(y0[y0>72.9])-72.31
        stem(p,top+.031,.018,dark)
        stem(p+y*(top-.07),.09,.071,gold)
    def f(u,v):return length*x*u+h*y*v
    # Faceted elliptical body with pale belly and contrasting flank bars.
    sections=[(-.49,.015,.085),(-.406,.04,.57),(-.3,.065,.875),(-.17,.05,1),(-.09,.04,.97),(.02,.04,.86),(.10,.045,.7),(.19,.05,.455),(.28,.05,.217),(.326,.06,.161)]
    rings=[]
    for u,v,r in sections:
        rings.append([f(u,v)+r*h*(y*cos(k*pi/5)+z*.51*sin(k*pi/5)) for k in range(10)])
    face(dark,*rings[0][::-1]);face(d,*rings[-1])
    for j,(a,b) in enumerate(zip(rings,rings[1:])):
        for k in range(10):
            col=chalk if k in (4,5) else d if k in (0,9) else gold if k in (2,7) and j>1 else c
            if i in (1,3,6,7,9) and j in (3,5,7) and k in (1,2,3,6,7,8):col=ink
            face(col,a[k],a[(k+1)%10],b[(k+1)%10],b[k])
    for s in (-1,1):
        plate(f(.28,0),f(.35,.04*s),f(.5,.87*s),f(.445,1.04*s),.041,d)
        eye=f(-.34,.20)+z*.31*h*s
        pin(eye,.196*h,.131*h*s,white)
        pin(eye+z*.04*h*s-x*.027*h,.124*h,.127*h*s,ink)
        pin(eye+z*.073*h*s+y*.037*h-x*.063*h,.036*h,.124*h*s,white,6)
        # Pectoral fins spread away from the body
        u=f(-.145,-.11)+s*z*h*.36
        loft(u,u+f(.17,-.57)+z*s*h*(1.49 if i==8 else .47),.11,.022,d,5)
    plate(f(-.145,.78),f(-.06,1.52 if i in (3,7) else 1.32),f(.04,1.16),f(.18,.31),.036,d)
    if i in (2,4):loft(f(-.47,0),f(-.75,0),.063,.009,d,6)
    if i==9:
        rod(f(-.26,.73),f(-.36,1.46),.032,dark)
        rod(f(-.36,1.46),f(-.56,1.17),.031,dark)
        loft(f(-.56,1.18),f(-.56,.96),.074,.133,gold)
north()
for i,(l,h,c,d) in enumerate([(3.4,.54,blue,ink),(3.3,.91,amber,rust),(4.7,.37,foam,cobalt),(4,.71,white,clay),(5,.55,cobalt,blue),(3.15,.67,clay,rust),(4.2,.59,green,blue),(3.27,.77,amber,ink),(3.93,.46,blue,foam),(4.36,.74,clay,ink)]):fish(i,l,h,c,d)
def windsock():
    stem(V(0,-.14,0),3.34,.047,ink)
    stem(3.02*y,.2,.083,amber)
    stem(.36*y,.45,.065,white)
    stem(.81*y,.45,.065,scarlet)
    # Bridle points and a hollow, two-colour fabric sleeve. The seams run around the tube.
    rings=[]
    for i in range(6):
        u=V(.55+.431*i,3.14-.031*i-.019*i*i,0)
        r=.36-.042*i
        rings.append([u+r*(cos(k*pi/4)*y+sin(k*pi/4)*z) for k in range(8)])
    for k in (0,3,5):rod(3.15*y,rings[0][k],.014,dark,4)
    for j,(a,b) in enumerate(zip(rings,rings[1:])):
        for k in range(8):
            def inner(p,i):return p-.013*(cos(i*pi/4)*y+sin(i*pi/4)*z)
            c=white if j%2 else scarlet
            face(c,a[k-1],a[k],b[k],b[k-1])
            face(chalk if j%2 else rust,inner(a[k],k),inner(a[k-1],k-1),inner(b[k-1],k-1),inner(b[k],k))
            if not j:face(ink,a[k],a[k-1],inner(a[k-1],k-1),inner(a[k],k))
            if j==4:face(ink,b[k-1],b[k],inner(b[k],k),inner(b[k-1],k-1))
def brake(index):
    # expanding drum on an outboard roller, arms bolted to the launch rail
    p=.68*y
    for i in (-1,1):
        q=x*i*.78+y*(.22*i*.78*np.sign(index)-.18)
        rod(q,p,.091,ink)
        stem(q-.2*y,.41,.15,rust)
    pin(p-z*.21,.46,.46,ink,12)
    pin(p+z*.234,.38,.078,blue,12)
    pin(p+z*.287,.256,.045,amber,12)
    pin(p+z*.31,.11,.41,dark)
    u=p+z*.62
    hoop(u,.665,.072,lambda j:scarlet if j%6 else white)
    for j in range(3):
        d=ray(index*pi/8+j*pi/3)
        rod(u-.665*d,u+.665*d,.046,clay)
    pin(u-.09*z,.144,.201,gold)
    pin(u+.09*z,.073,.063,ink,6)
    q=u+.665*ray(index*pi/8)
    pin(q,.055,.34,ink);pin(q+z*.09,.084,.21,oak)
def cape():
    for i,distance in enumerate((10,40,70,100,130,160,190)):
        y0=48-.22*distance
        sign=(-1)**i
        if i in (0,1,2,4,6):
            # Sock always trails inland, clear of the roller bed.
            p=V(1160+sign*13.06,y0+.655,-3438.84-distance)
            title='Cape crosswind %02d'%(i+1)
            site(title,title,p,(-2.2,3.31,-sign*7.56),(1,2.23,0),
                 'Striped windsock and three-point bridle on the open slip',90)
            windsock()
            box(-y*.17,.34,.48,.39,ink)
            stem(.044*y,.179,.116,gold)
        if i>=2:
            for s in (-1,1):
                title='Cape brake %02d %s'%(i+1,'port' if s>0 else 'starboard')
                p=V(1160+1.94*s,y0+.37,-3440-distance)
                site(title,title,p,(s*1.64,4.15,3.56),(0,.7,.42),
                     'Hand brake, sloped stays and drum on the middle launch way',90*s)
                brake(i*s)
def ring():
    p=V(0,-.355,-.182)
    hoop(p,.347,.079,lambda j: white if j%6<2 else scarlet)
    hoop(p,.452,.017,lambda j:chalk)
    for j in range(4):
        u=ray((j*6-1)*pi/12)
        rod(p+.39*u,p+.46*u,.024,gold)
    for j in (-1,1):
        q=x*.154*j
        box(q-.043*y-.125*z,.061,.061,.352,ink)
        box(q-.107*y-.28*z,.059,.205,.046,gold)
def rack():
    for i in (-1,1):
        p=x*.442*i
        box(p-z*.254,.075,.117,.635,ink)
        rod(p-y*.569,p-z*.5,.028,gold)
    box(-.367*z+.086*y,1.24,.085,.578,oak)
    box(-.367*z+.129*y,1.27,.039,.594,clay)
def funnel():
    p=V(-.185,.134,-.357)
    stem(p,.688,.172,blue,12)
    for i in range(7):
        box(p+y*(.081+i*.079)+z*.172,.129 if i%3==0 else .062,.023,.017,chalk)
    stem(p+.642*y,.092,.197,amber)
    loft(p+.73*y,p+1.045*y,.098,.407,gold,12)
    stem(p+1.039*y,.042,.425,rust,12)
    stem(p+1.078*y,.012,.377,ink,12)
    stem(p+1.088*y,.009,.101,blue,12)
    q=p+.533*x
    stem(q,.459,.096,blue)
    rod(p+.231*y,q+.231*y,.033,ink)
    rod(p+.266*x+.228*y,p+.266*x+.45*y,.021,ink)
    wheel(p+.266*x+.45*y,.087,rust)
    for i in range(4):stem(q+y*(.052+.093*i),.02,.109,chalk)
def bell():
    p=V(0,.14,-.365)
    for j in (-1,1):
        box(p+.481*x*j+.59*y,.084,1.195,.113,dark)
        rod(p+.48*x*j+.887*y,p+.272*x*j+1.179*y,.036,clay)
    box(p+1.215*y,1.161,.102,.152,oak)
    stem(p+.937*y,.265,.077,ink)
    loft(p+.84*y,p+1.009*y,.218,.112,gold,12)
    loft(p+.534*y,p+.845*y,.264,.219,gold,12)
    loft(p+.421*y,p+.541*y,.365,.254,gold,12)
    stem(p+.388*y,.052,.38,rust,12)
    stem(p+.304*y,.128,.087,ink)
    stem(p+.218*y,.126,.023,dark)
    arc(p+.151*y,x,y,.091,.016,clay,n=8)
def telescope():
    p=V(0,.14,-.35)
    stem(p,.117,.211,ink)
    stem(p+.043*y,.31,.068,gold)
    q=p+.411*y
    for j in (-1,1):rod(p+.18*y,q+x*.176*j,.047,ink)
    u=.719*x+.213*y-.66*z
    for a,b,r,col in [(-.52,-.29,.09,dark),(-.47,-.405,.117,ink),(-.345,.423,.145,clay),(-.18,.265,.166,gold),(.41,.68,.205,ink),(.62,.676,.23,gold),(.66,.691,.168,foam)]:
        rod(q+u*a,q+u*b,r,col,12)
    rod(q-.25*x,q+.25*x,.063,ink)
def winch():
    p=V(0,.55,-.354)
    for j in (-1,1):
        box(p+.39*x*j-.16*y,.086,.505,.165,ink)
        rod(p+.32*x*j,p+.362*x*j,.274,gold,10)
    rod(p-.461*x,p+.533*x,.065,dark)
    for j in range(-4,5):
        rod(p+(.07*j-.034)*x,p+(.07*j+.033)*x,.205-.012*cos(j),chalk,10)
    q=p+.513*x
    rod(q,q+.22*y,.038,ink)
    rod(q+.22*y,q+.22*y+.17*x,.047,rust)
def landings():
    for name,sgn,width,tool,desc in [
        ('Rain balance',1,1.162,funnel,'Flared rain collector, drain valve and ruled sample tube'),
        ('Sail hospital',1,2.577,winch,'Hand-cranked reel of sail cord'),
        ('Flight room',-1,1.587,windsock,'Fabric sleeve for checking takeoff winds'),
        ('The archive',-1,2.577,telescope,'Brass telescope in a forked mount'),
        ('Breaker',1,1.162,bell,'Storm bell with hanging clapper ring')]:
        t=tri('The eleven voices/'+name+'/'+name+' landing')
        q=t.reshape(-1,3)
        center=(q.max(0)+q.min(0))*.5
        center[0]=(q[:,0]*sgn).max()*sgn-9.31*sgn
        center[1]=round(q[:,1].max())-1
        for side in (-1,1):
            p=center-16.33*sgn*x-side*width*z+1.056*y
            assert np.min(abs(heights(t,p[0],p[2])-p[1]-.043))<.01
            title=name+(' rescue' if side<0 else ' observation')
            sock=side>0 and tool is windsock
            site(title,title,p,(-3.1,.51,2.49) if sock else (-.67,.51,2.09),(1.11,2.51,0) if sock else (0,-.29 if side<0 else .52,-.19),
                 'Life ring and grab rope on the outer handrail' if side<0 else desc,90-90*side)
            if side<0:ring()
            elif tool is windsock:
                windsock()
                box(-y*.174,.102,.47,.116,ink)
            else:rack();tool()
cape()
landings()

def gauge(i):
    p=.379*z
    pin(.041*z,.095,.32,ink)
    pin(.241*z,.443,.164,ink,24)
    pin(.38*z,.42,.044,gold,24)
    pin(.402*z,.377,.038,white,24)
    for j in range(-7,8):
        u=ray(j*pi/10)
        rod(u*(.235 if j%2==0 else .279)+z*.448,u*.348+z*.448,.016,rust if j>=4 else ink,5)
    u=ray((i-2.5)*.188)
    rod(-u*.086+z*.469,u*.295+z*.469,.021,scarlet)
    pin(.429*z,.052,.069,ink)
    for s in (-1,1):
        q=s*.764*y
        pin(q+.043*z,.063,.263,clay)
        stem(q-.079*y+.271*z,.156,.09,gold)
        rod(q+.267*z,p+s*.36*y,.054,clay)
    q=-.746*y+.322*z
    pin(q,.052,.172,ink)
    hoop(q+.138*z,.154,.024,lambda j:scarlet,n=12)
    for j in (x,y):rod(q+.141*z-.154*j,q+.141*z+.154*j,.017,rust)
for i,(a,b) in enumerate([(-20,0),(-12,.41),(-4,2.19),(4,2.19),(12,.41),(20,0)]):
    name='Forewater seal %d'%(i+1)
    site(name,name,(530+a,-4.632,3217+b),(.65,-2.47,5.12),(0,-.217,.32),
         'Pressure gauge, relief wheel and two lines into the window post',180)
    gauge(i)
def flags():
    # From the tide room, these two signal hoists can be compared through the open bays.
    for side in (1,-1):
        name='Tide room '+('diver' if side==1 else 'return')
        site(name,name,(266.5,7.81,-2938-4*side),(1.48,1.58,3.86),(.09,1.74,.4),
             'Diver flag on twin lines' if side==1 else 'Two signal pennants and their shared halyard',90-90*side)
        box(2.737*y+.276*z,.165,.148,.619,ink)
        pin(1.24*y,.062,.542,ink)
        for j in (-1,1):
            rod(.036*x*j+1.24*y+.478*z,.036*x*j+2.73*y+.478*z,.018,gold)
        rod(-.031*x+2.617*y+.476*z,2.617*y+.476*z+1.24*x,.025,oak)
        if side==1:
            box(.625*x+2.21*y+.478*z,1.203,.813,.043,scarlet)
            plate(V(.026,2.46,.478),V(.026,2.59,.478),V(1.22,1.952,.478),V(1.22,1.821,.478),.025,white)
        else:
            for j in range(2):
                p=(2.38-.52*j)*y+.476*z
                plate(p+.228*y,p-.228*y,p+1.21*x-.018*y,p+1.21*x+.018*y,.029,blue if j else amber)
                box(p+.26*x,.36,.31,.065,white if j else ink)
flags()
fit_dials()
output(root,'Life.bin')
assert check.verify(root/'Life.bin')==0


