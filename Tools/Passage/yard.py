"""Wickspan, a ropewalk leading down from the two Meridian roads."""
from ports import *
import menders as m
from collections import Counter
m.home=out
dist=b.dist
paint='186668';navy='153542';lime='c1d7a6';cinnabar='bf492c';fibre='eee3bd';jade='539b91'
decks=[];runs=[];views=[];rails=[];sizes=[]
middle=V(666,48,1518)
def record(title):
    # Keep local vertices close to each segment.
    pts=[struct.unpack_from('<fff',v) for v in geom.verts]
    center=V(*[(max(s)+min(s))*.5 for s in zip(*pts)])
    if far:center=V(*next(v[2:5]for v in models if v[0]==title))
    finish(('Distant ' if far else '')+title,center)
    begin()
def plate(a,b,c,d,col):
    if (c-a).cross(b-a)[1]<0:a,b,c,d=d,c,b,a
    face(col,a,b,c);face(col,a,c,d)
    if not far:decks.extend([(a,c,b),(a,d,c)])
def truss(a,b,t,c):
    beam(a,b,t,t,c,X if abs((b-a).unit()[0])<.8 else Z)
def support(p,rad=1):
    foot=V(p[0],-7,p[2])
    frustum(foot,p-Y*.91,rad*1.41,rad,navy,8)
    for y,w,c in [(-2,1.27,cinnabar),(-1.43,1.39,brass),(-1.08,1.76,paint)]:
        rod(p+Y*y,p+Y*(y+.33),rad*w,c,8)
    rod(foot+Y*5,foot+Y*9,rad*1.62,'53676d',8)
def test(label,points):
    if far:return
    for a,d in pairwise(points):
        n=ceil(dist(d-a)/.117)
        for j in range(n):runs.append((label,*(a+(d-a)*(j/n))))
    runs.append((label,*points[-1]))
def photo(key,p,target,lens=70):
    if not far:views.append((key,*p,*target,lens))
def guard(a,d,col=paint):
    if not far:
        b.cutbox(a,d,1)
        rails.append((*a,*d))
    if far:
        n=Y.cross(level(d-a).unit())*.055
        face(edge,a+Y*1.112+n,d+Y*1.112+n,d+Y*1.112-n,a+Y*1.112-n)
        face(edge,a+Y*1.112,d+Y*1.112,d+Y*.973,a+Y*.973)
        face(col,a-Y*.013,d-Y*.013,d+Y*.189,a+Y*.189)
        face(col,a-n,a+n,a+n+Y,a-n+Y)
        return
    beam(a+1.077*Y,d+1.077*Y,.117,.092,edge,Y)
    beam(a+.141*Y,d+.141*Y,.083,.147,col,Y)
    if not far:
        for h in [.475,.795]:beam(a+h*Y,d+h*Y,.051,.058,jade,Y)
    n=ceil(dist(d-a)/(6 if far else 3.15))
    for k in range(n):
        e=a+(d-a)*(k/n)
        cube(e+Y*.51,.103,1.08,.103,col)
def join(l,r,ll,rr,col,side1=True,side2=True,detail=True):
    # Cross sections left/right edge. Advance forward to ll,rr.
    plate(l,r,rr,ll,col)
    face(navy,l-Y*.36,ll-Y*.36,rr-Y*.36,r-Y*.36)
    for a,d,other,end,present in [(l,ll,r,rr,side1),(r,rr,l,ll,side2)]:
        m=(other-a).unit()
        u=(end-d).unit()
        face(iron,a,d,d-Y*.36,a-Y*.36)
        if present:
            guard(a,d)
            beam(a-Y*.27,d-Y*.27,.156,.235,cinnabar,Y)
            if detail and not far:
                q=a+m*.295+Y*.012
                t=d+u*.295+Y*.012
                beam(q,t,.063,.012,brass,Y)
def ruled(l,r,ll,rr,title,spacing=6):
    length=dist((l+r-ll-rr)*.5)
    n=max(1,ceil(length/spacing))
    def pair(t):return (l+(ll-l)*t,r+(rr-r)*t)
    for j in range(n):
        a,d=pair(j/n)
        u,v=pair((j+1)/n)
        join(a,d,u,v,['455e65','415963','405860','495f67'][j%4])
        if not far and j:
            beam(a+(d-a)*.06+Y*.009,a+(d-a)*.94+Y*.009,.047,.012,navy,Y)
    for f in [.20,.5,.8]:
        test(title+str(f),[l+(r-l)*f,ll+(rr-ll)*f])
def joint(k):
    p,j,t,u,f,g,r=gate(k)
    u=-u
    E=p+u*(r-.092)+Y*.047
    # The grade across the old road is retained at the join.
    l=E-(f+g*Y)*3.22
    h=E+(f+g*Y)*3.22
    if l[2]>h[2]:l,h=h,l
    w=V(184 if k==8 else 912,p[1]+.037,1480)
    ll=w-Z*3.22;hh=w+Z*3.22
    ruled(l,h,ll,hh,str(k)+' shoulder ')
    for v in (.19,.39,.5,.61,.81):
        d=l+(h-l)*v
        test(str(k)+' seam '+str(v),[d-u*4-Y*.047,d,ll+(hh-ll)*v])
    for a,d in ((l,ll),(h,hh)):
        truss(a-Y*.566,d-Y*.566,.56,paint)
    photo('West turn'if k==8 else 'East turn',p+Y*1.68-f*8,E+Y*.9)
    photo('Gauge'if k==8 else 'Spring',p+Y*1.68,w+Y*1.07)
    photo('Return west'if k==8 else 'Return east',w+Y*1.59,E+Y)
    record('Gauge turn'if k==8 else 'Spring turn')
    return w
def straight():
    a=joint(8);e=joint(6)
    nodes=[a,V(262,73,1480),V(344,67,1480),V(426,61,1480),V(510,54,1480),V(594,48,1480),V(650,48,1480),V(685.5,48,1480),V(690.5,48,1480),V(709,48,1480),V(779,65,1480),V(847,82,1480),e]
    for i,(p,q)in enumerate(pairwise(nodes)):
        t=Z*3.22
        if i==7:
            join(p-t,p+t,q-t,q+t,teak,True,False)
            test('Opening',[p,q])
        else:ruled(p-t,p+t,q-t,q+t,'Span '+str(i)+' ')
        for side in sides:
            b0=p+Z*side*3.02
            b1=q+Z*side*3.02
            beam(b0-Y*.92,b1-Y*.92,.49,1.11,paint,Y)
            if dist(q-p)<15:continue
            n=ceil(dist(q-p)/10)
            for j in range(n):
                left=b0+(b1-b0)*(j/n)
                right=b0+(b1-b0)*((j+1)/n)
                def bottom(j):return b0+(b1-b0)*(j/n)-Y*(1.34+min(7,dist(q-p)/11)*sin(pi*j/n))
                truss(bottom(j),bottom(j+1),.38,cinnabar)
                truss(left-Y*.96,bottom(j),.23,paint)
                truss((left if j<n/2 else right)-Y*.96,bottom(j+1 if j<n/2 else j),.25,paint)
                if side==1:truss(left-Y*.645,left-Y*.645-Z*6.04,.48,iron)
        if i not in (7,8):
            support(p,1.45)
            for side in sides:
                truss(p-Y*5,p+Z*side*3-Y*.74,.76,paint)
        if i==11:support(q,1.45)
        if i in (1,3,5,8,10,11):record('Tension deck '+str(i))
        if i in (0,2,4,6,9,11):
            photo('Span '+str(i),p+Y*1.62+Z*.86,q+Y*2)
    for x in (1.5,0,-1.5):test('Length '+str(x),[p+Z*x for p in nodes])
    photo('Fork',V(680,49.62,1479),V(688,49,1486))
    photo('From the fields',V(632,5.7,1354),V(653,29,1505),68)
    photo('From the water',V(767,3,1603),V(647,38,1502),68)
    photo('From Bell',V(924,124,1747),V(559,55,1480))
    photo('Crossing',V(551,212,1115),V(554,49,1480),74)
def curl():
    n=120
    def helix(i,r=22):
        t=i/n;a=t*3*pi
        return middle+V(r*cos(a),-45.58*t,r*sin(a))
    # Start on the outside of the upper road, walk north, then wind down to the lip.
    z0=1483.22
    for side in sides:
        p=V(688+side*2.5,48,z0)
        u=p-Z*.15
        if side>0:guard(u,p)
        else:guard(p,u)
    ruled(V(685.5,48,z0),V(690.5,48,z0),helix(0,19.5),helix(0,24.5),'Line ')
    photo('Top',V(688,49.66,1481),helix(5)+Y)
    photo('Winder',V(688,49.66,1508),V(666,43,1518))
    record('Cord intake')
    for i in range(n):
        l=helix(i,19.5);r=helix(i,24.5)
        a=helix(i+1,19.5);h=helix(i+1,24.5)
        join(l,r,a,h,['855039','855640','8b563b','925d41','7b4a35'][i%5])
        beam(l-Y*.455,a-Y*.455,.285,.425,paint,Y)
        beam(r-Y*.455,h-Y*.455,.285,.425,cinnabar,Y)
        if i%4==0:
            hub=helix(i,12.75)
            truss(hub-Y*.57,r-Y*.57,.48,navy)
            truss(hub-Y*5,r-Y*.71,.348,paint)
            if not far:
                for w in (19.53,24.47):
                    p=helix(i,w)
                    rod(p+Y*1.103,p+Y*1.217,.137,brass,8)
                    rod(p+Y*1.214,p+Y*1.418,.091,lit,8)
                    frustum(p+Y*1.405,p+Y*1.53,.147,.051,navy,8)
        if not far:
            for j in (1,2,3,4,5):
                t=j/6
                beam(l+(a-l)*t+Y*.011,r+(h-r)*t+Y*.011,.023,.012,shade,Y)
        if i%24==23:record('Winding '+str(i//24+1))
    for k in (-1.56,-.8,0,.8,1.56):
        test('Spiral '+str(k),[V(688+k,48,1477.5),V(688+k,48,z0)]+[helix(i,22+k) for i in range(n+1)]+[V(644-k,2.42,1444.8)])
    for k in (3,13,28,39,58,70,81,95,112):
        photo('Turn '+str(k),helix(k)+Y*1.68,helix(k+6)+Y*1.51)
    photo('Look up',helix(100)+Y*1.5,V(665,37,1518),82)
    photo('Yard',helix(31)+Y*1.57,V(659,36,1518))
    photo('Brook',helix(58)+Y*1.67,V(624,6,1426))
    # Lower tangent. The final approach has a flat 90 degree landing
    # and the existing slip continues straight out into the sea.
    h=2.42
    p=V(644,h,1444.54)
    ruled(helix(n,19.5),helix(n,24.5),p+X*2.5,p-X*2.5,'Rushes ')
    q=V(644,h,1442.39)
    join(p-X*2.5,p+X*2.5,q-X*2.5,q+X*2.5,teak,False,True)
    guard(q-X*2.5,q+X*2.5)
    def shore(z):
        return V(636.5+1.661-(z-1444.901)*.11425,2.462,z)
    a=shore(q[2])-X*.092;d=shore(p[2])-X*.092
    ruled(a,d,q-X*2.5,p-X*2.5,'Foot ')
    for z in (1443.04,1443.51,1443.92):
        test('Slip '+str(z),[V(636.65,h,z),shore(z),V(641.5,h,z),V(644,h,z),V(644,h,1448)])
    test('Existing slip',[V(637,2.42,1440),V(636.5,2.42,1444.901),V(636.5,1.449,1448.9)])
    for z in [1443.28,1457,1474,1492,1508]:
        p=V(644,h,z)
        support(p,.56)
        truss(p-X*2.5-Y*.63,p+X*2.5-Y*.63,.51,paint)
        for s in sides:truss(p-Y*2.8,p+X*s*2.4-Y*.63,.32,copper)
    for s in sides:
        beam(V(644+s*2.29,h-.51,1442.44),V(644+s*2.29,h-.51,1518),.185,.451,navy,Y)
        beam(V(688+s*2.29,47.31,1483.22),V(688+s*2.29,47.31,1518),.31,.801,navy,Y)
    truss(V(638,1.98,1443.54),V(644,1.98,1443.54),.363,navy)
    for s in sides:
        truss(V(638,1.99,1443.54),V(638,1.99,1443.54+s),.25,iron)
    photo('Swim',V(636.49,3.98,1440),V(639,3.06,1444.84))
    photo('Shore',V(636.77,4.06,1443.53),V(644,3.19,1443.53))
    photo('Slip',V(644.25,4.08,1443.45),V(635,3.36,1444))
    photo('Exit',V(636.55,2.04,1452),V(637.5,3.5,1443))
    photo('Tangent',V(644.4,4.01,1457),V(666,23,1518),75)
    photo('Threads',V(644,4.04,1487),V(644,6.53,1523))
    record('Rope landing')
def ring(o,axis1,axis2,r,t,c,n=32,m=6):
    # Faceted pipe around a curved hoop, using shared smooth normals at the joins.
    n=n//2 if far else n
    normal=axis1.cross(axis2)
    prev=None
    for a in steps(n):
        d=axis1*cos(a)+axis2*sin(a)
        row=[]
        for p in steps(4 if far else m):
            u=d*cos(p)+normal*sin(p)
            row.append(vertex(*(o+d*r+u*t),*u,rgb(c)))
        if prev:
            for j in range(1,len(row)):geom.tris.extend([(prev[j-1],prev[j],row[j]),(prev[j-1],row[j],row[j-1])])
        prev=row
def spool():
    o=V(666,0,1518)
    # Fixed core, broad brass flanges and an open lantern with counterwound stays.
    n=22 if far else 44
    for lo,hi,a,d,c in [(-8,2.9,14,14,navy),(2.9,5.2,14,11.3,paint),(5.2,48,11.3,11.3,shade),(48,50,13,15,cinnabar),(50,52,15,12,paint),(52,55,10,8,navy),(55,69,2,2,brass),(69,84,2.4,.33,navy)]:
        frustum(o+Y*lo,o+Y*hi,a,d,c,n)
    for y,r,w,c in [(2.7,14,.48,cinnabar),(5,13,.7,copper),(48,14,.83,navy),(50,15,.61,brass),(54,9,.64,edge),(69,4.8,.56,cinnabar),(82.5,1.39,.21,edge)]:
        ring(o+Y*y,X,Z,r,w,c,56)
    for i in range(20):
        a=tau*i/20
        d=Z*sin(a)+X*cos(a)
        e=X*(-sin(a))+Z*cos(a)
        p=o+d*12.75
        truss(p-Y*4,p+Y*50,.76,paint)
        for h in (8,19,30,41):
            truss(p+Y*h-d*.22,o+d*10+Y*(h+4),.49,navy)
            if not far:
                rod(p+Y*h,p+Y*(h+.67),.632,brass,8)
                rod(p+Y*(h+.313)+d*.57,p+Y*(h+.313)+d*.76,.217,copper,6)
        q=o+Y*51+d*11
        t=o+Y*70+d*4.19+e*1.63
        truss(q,t,.293,navy)
        truss(q,o+Y*70+d*3.33-e*2.81,.189,edge)
        truss(o+Y*54+d*9.2,o+Y*54,.247,paint)
        # Pleated skirt of the beacon.
        r=V(cos(a+tau/20),0,sin(a+tau/20))
        v=o+Y*52
        u=o+Y*60
        face(cinnabar if i%4 else copper,v+d*11.7,v+r*11.7,u+r*5.86,u+d*5.86)
        if not far:truss(v+d*11.68,u+d*5.85,.108,brass)
    for y,r in [(61,4.3),(63,5.5),(65,4.3),(67,3.35)]:
        ring(o+Y*y,X,Z,r,.79,lit,32)
    for s in sides:
        truss(o+Y*76,o+Y*76+X*s*7.5,.245,edge)
        truss(o+Y*73,o+Y*76+X*s*6.48,.148,paint)
        rod(o+Y*76+X*s*6.95,o+Y*77.7+X*s*6.95,.408,lit,8)
    rod(o+Y*83,o+Y*84.7,.469,lit,10)
    record('Wick light')
    # Continuous rope around the core. Side by side ribbons make a three-lay cable.
    for half in range(2):
        N=8*(18 if far else 60)
        prev=None
        for k in range(N+1):
            t=half*8+k*8/N
            a=t*tau
            d=X*cos(a)+Z*sin(a)
            centre=o+d*(11.68+.28*sin(a*2+.61*t))+Y*(5.48+2.606*t)
            row=[]
            count=6 if far else 15
            for j in range(count+1):
                v=j*tau/count
                u=d*cos(v)+Y*sin(v)
                r=1.36 if far else 1.29+.159*cos(v*3+t*21)
                col=[fibre,'c9915a','efd5a2','f5d598','db8a56','edd1a9'][int((j/count*6+t*3.5)%6)]
                row.append(vertex(*(centre+u*r),*u,rgb(col)))
            if prev:
                for j in range(count):geom.tris.extend([(prev[j],row[j],row[j+1]),(prev[j],row[j+1],prev[j+1])])
            prev=row
        record('Wick coils '+str(half+1))
def pulley(p,u,v,r):
    a=u.cross(v)
    rod(p-a*.27,p+a*.27,r*.276,navy,8)
    rod(p-a*.33,p+a*.33,r*.158,edge,8)
    for s in sides:ring(p+a*s*.112,u,v,r,r*.091,cinnabar,22)
    for k in range(8):
        x=u*cos(k*pi/4)+v*sin(k*pi/4)
        truss(p,p+x*r,.103*r,brass)
def lines():
    # Strands lead through enclosed sizing rings and form a single rope to the east.
    stops=[(184,80.316),(262,73),(344,67),(426,61),(510,54),(594,48),(650,48),(709,48),(779,65),(847,82),(912,98.088)]
    for i,(x,y) in enumerate(stops):
        o=V(x,y,1480)
        h=10 if i in (3,5,7) else 6.5
        for side in sides:
            base=o+Z*(3.54*side)-Y*.85
            crown=base+Y*(h+.85)
            truss(base,crown,.44,paint)
            truss(base+Y*.337,o-Y*.513,.441,navy)
            truss(crown-Y*2,crown-Z*side*1.91,.208,cinnabar)
            for j in [1.84,h+.46]:
                cube(base+Y*j,.62,.31,.61,brass)
            rod(crown,crown+Y*.76,.204,lit,8)
            frustum(crown+Y*.77,crown+Y*1.08,.304,.065,cinnabar,9)
            if not far:
                for z in (.26,-.26):
                    truss(base+Z*z,base+Z*z+Y*h,.061,copper)
        top=o+Y*h
        truss(top-Z*3.66,top+Z*3.66,.48,navy)
        if i in (3,5,7):
            pulley(top+Y*.88,Z,Y,2.18)
            for sign in sides:truss(top+Z*sign*2.82,top+Y*3.37,.196,edge)
        for k in range(3):
            g=o+Z*(k-1)*1.42+Y*5.08
            truss(g+Y*.59,top+Z*(k-1)*1.42,.109,brass)
            ring(g,Y,Z,.586,.101,copper,16)
            if i in (0,10):
                # Termination socket clamped to frame with a keeper nut on the outside.
                u=X*(1 if i==10 else -1)
                rod(g-u*.164,g+u*.137,.513,navy,12)
                frustum(g-u*.468,g-u*.162,.189,.416,edge,10)
                rod(g+u*.133,g+u*.24,.242,brass,8)
                rod(g+u*.235,g+u*.294,.109,cinnabar,8)
        if i:
            x0,y0=stops[i-1]
            for k,col in enumerate(['db995a',fibre,'cf5329']):
                a=V(x0,y0+5.08,1480+(k-1)*1.42)
                d=o+Z*(k-1)*1.42+Y*5.08
                n=4 if far else 16
                def hang(t):
                    v=a+(d-a)*t-Y*(.81*4*t*(1-t))
                    if 5<=i<=8:
                        v+=Z*((k-1)*1.42*(cos(t*tau)-1))+Y*((k-1)*.7*sin(t*tau))
                    return v
                for j in range(n):rod(hang(j/n),hang((j+1)/n),.117,col,5 if far else 8,False)
        if i in (2,5,7,10):record('Drawing frames '+str(i))
def label(p,w,u,word,h):
    d=u.cross(Y)
    box(p,u*w*.5,Y*h*.5,d*.058,navy)
    truss(p+Y*h*.48-u*w*.5,p+Y*h*.48+u*w*.5,.06,brass)
    truss(p-Y*h*.48-u*w*.5,p-Y*h*.48+u*w*.5,.06,brass)
    if not far:
        for side in sides:
            for a,c,e,f in strokes(terms[word]):
                def at(x,y):return p+(u*x*side+Y*y)*(h*.62)-d*(.081*side)
                rod(at(a,c),at(e,f),h*.031,fibre,6)
def fixture():
    # Wayfinding, from both elevated roads to the bed and the reverse direction.
    for t,v,word in ((184,80.316,'ropewalk'),(912,98.088,'ropewalk')):
        o=V(t,v+3.49,1480)
        label(o,3.66,Z,word,1.16)
        for s in sides:
            truss(o+Z*s*1.75,o+Z*s*3.55,.118,teak)
            truss(o+Z*s*2.3,o+Z*s*3.55+Y*.798,.088,brass)
        photo(word+str(t),o+X*(8 if t==912 else -8)-Y*1.7,o)
    for z,v,word in ((1489,48,'reed'),(1464,2.42,'ropewalk')):
        a=V(688 if v>12 else 644,v,z)
        for s in sides:
            p=a+X*s*2.62
            truss(p-Y*.58,p+Y*4.63,.227,paint)
            rod(p+Y*4.56,p+Y*4.94,.165,lit,9)
            truss(p+Y*3.1,a+X*s*1.36+Y*4.38,.138,edge)
            truss(a-Y*.505,p-Y*.505,.338,navy)
        truss(a-X*2.75+Y*4.38,a+X*2.75+Y*4.38,.231,cinnabar)
        label(a+Y*3.85,2.79,X,word,.85)
        photo(word+str(z),a+Y*1.63-Z*6,a+Y*2.82)
    record('Lettersea gates')
    # The lay plate sends the finished bundle down a guide into the crown of the drum.
    for w in (X,-X):
        truss(V(688,47.47,1498)+w*2.53,V(688,57,1498)+w*2.53,.255,navy)
        truss(V(688,57,1498)+w*2.53,V(688,54,1498)+w*1.04,.172,edge)
    truss(V(685.33,57,1498),V(690.67,57,1498),.291,cinnabar)
    truss(V(688,56.97,1498),V(688,53.52,1498),.19,paint)
    pulley(V(688,54.23,1498),X,Y,1.1)
    truss(V(678,48,1518),V(678,53.55,1518),.47,navy)
    pulley(V(678,53.66,1518),X,Y,1.01)
    path([V(678,46.95,1518),V(678,54.42,1518),V(682,53.88,1508),V(688,55.32,1498),V(697,55.9,1488),V(709,58.89,1480)],.306,fibre,6 if far else 10)
    record('Payoff')
    stations=[(V(266.8,72.649,1480),1,'Comb',0),(V(429,60.75,1480),-1,'Twist',1),(V(606,48,1480),1,'Splice',2),(V(776,64.27,1480),-1,'Test',3)]
    for index,(o,side,key,style) in enumerate(stations):
        # Each frame clamps to the outer stringer. The awnings leave the upper strands clear.
        U=X*side
        N=Z*side
        base=o+N*3.54
        for end in sides:
            foot=base+U*end*1.83
            truss(foot-Y*.975,foot+Y*3.45,.119,navy)
            truss(foot-Y*.636-N*1.05,foot-Y*.636+N*.472,.24,paint)
            truss(foot+Y*2.09,foot+Y*3.29-N*1.72,.074,copper)
            truss(foot+Y*3.4+N*.84,foot+Y*3.19-N*2.16,.129,paint)
            truss(foot+Y*.56,foot+N*.71+Y*1.13,.085,edge)
            if not far:
                for h in (1.46,2.92,3.39):
                    rod(foot+Y*h,foot+Y*(h+.101),.108,brass,8)
        for h,z in [(1.178,.07),(2.54,.42),(3.18,-2.07)]:
            truss(base+N*z+Y*h+U*1.89,base+N*z+Y*h-U*1.89,.095,navy)
        for i in range(10):
            c=[jade,cinnabar,'e59735','386483'][style] if i%2 else fibre
            d=base+U*((i-5)*.422)
            a=d+N*.84+Y*3.49
            e=d-N*2.214+Y*3.263
            v=U*.422
            face(c,a,a+v,e+v,e)
            f=e-Y*.158
            face(c,e,e+v,f+v,f)
            face(c,f,f+v,f+v*.5-Y*.156)
        cube(base+N*.17+Y*1.184,3.76,.094,1.026,teak)
        cube(base+N*.59+Y*1.844,3.583,1.24,.083,navy)
        for h in (1.25,2.468):cube(base+N*.545+Y*h,3.625,.06,.084,brass)
        photo(key,o+N*.52+Y*1.59,base+Y*1.643,61)
        photo(key+' detail',o+U*.49+N*1.92+Y*1.68,base+Y*1.797+N*.35,44)
        if style==0:
            # Uncombed sheaves turn into a line of separate fibres over the brass teeth.
            for i in range(4):
                p=base-U*(1.37-i*.375)+N*.19+Y*1.224
                for j in range(3 if far else 11):
                    a=tau*j/11
                    e=p+U*.066*cos(a)+N*.062*sin(a)
                    rod(e,e+Y*(.82+.12*cos(j*3+i))+U*.11*cos(a)+N*.12*sin(a),.016 if not far else .04,lime if i<2 else fibre,5)
                rod(p+Y*.31,p+Y*.411,.135,copper,8)
            q=base+Y*1.417+U*.824+N*.09
            truss(q-U*.71,q+U*.71,.145,paint)
            for j in range(17):
                p=q+U*((j-8)*.08)
                frustum(p,p+Y*.712,.032,.007,edge,5)
            for f in (-.53,.53):truss(q+U*f,q+U*f-Y*.23,.088,iron)
        if style==1:
            for t in steps(3)[:3]:
                p=base+N*.207-U*.962+Y*1.809+U*.334*cos(t)+Y*.334*sin(t)
                rod(p+N*.4,p-N*.292,.071,copper,8)
                for r in (-.188,.037):rod(p+N*r,p+N*(r+.049),.168,teak,10)
                rod(p-N*.143,p+N*.042,.143,fibre,12)
                rod(p+N*.11,p+N*.262,.311,brass,12)
            p=base+N*.301+U*.74+Y*1.832
            rod(p,p+N*.331,.174,copper,8)
            pulley(p,U,Y,.495)
        if style==2:
            for j in range(3):
                old=None
                n=24 if far else 96
                for k in range(n+1):
                    a=k*6*pi/n+j*tau/3
                    v=base+N*(.299+.104*cos(a))+Y*(1.87+.13*sin(a))+U*((k/n-.5)*3.1428)
                    tangent=(U*3.1428+tau*3*(-N*.104*sin(a)+Y*.13*cos(a))).unit()
                    normal=N*cos(a)+Y*sin(a)
                    section=tangent.cross(normal).unit()
                    cross=section.cross(tangent)
                    row=[]
                    for t in steps(5 if far else 10):
                        norm=cross*cos(t)+section*sin(t)
                        row.append(vertex(*(v+norm*.092),*norm,rgb([fibre,edge,cinnabar][j])))
                    if old:
                        for m in range(1,len(row)):geom.tris.extend([(old[m-1],old[m],row[m]),(old[m-1],row[m],row[m-1])])
                    old=row
            for s in sides:
                p=base+U*1.554*s+Y*1.874+N*.299
                rod(p-U*.069,p+U*.069,.234,paint,10)
                truss(p-Y*.64,p,.085,edge)
        if style==3:
            p=base+N*.33+Y*1.867
            rod(p+N*.241,p,.524,brass,24)
            rod(p,p-N*.036,.461,ink,24)
            for j in range(17):
                a=(j-8)*pi/14
                d=Y*cos(a)+U*sin(a)
                truss(p-N*.049+d*(.287 if j%4==0 else .34),p-N*.049+d*.407,.027,edge if j<14 else red)
            truss(p-N*.086,p-N*.086+.17*U+Y*.296,.047,lit)
            rod(p-N*.035,p-N*.123,.077,brass,8)
            for side in sides:
                d=p+U*side*1.093
                truss(d-N*.11+Y*.59,d+N*.223+Y*.59,.066,copper)
                truss(d-N*.11+Y*.37,p+U*side*.386+Y*.285,.029,edge)
                truss(d-N*.11+Y*.332,d-N*.11+Y*.59,.031,iron)
                frustum(d-N*.11+Y*.341,d-N*.11-Y*.36,.108,.228,copper,8)
        record('Wick '+key)
def export():
    save('Specs',models)
    for k,p in enumerate(b.pool):
        if k==6:p=p+Z*2.52-X*.58
        views.append(('Map '+b.names[k],*(p+Y*4.13-Z*.05),*p,69))
    save('Views',views)
    save('Samples',runs)
    save('Rails',rails)
    with (out/'Surface.bin').open('wb')as stream:
        for tri in decks+b.contact:
            for q in tri:stream.write(struct.pack('<fff',*q))
    print(len(decks),len(b.contact),len(runs),len(views),len(models),[sum(v[6]for v in group)for group in (models[:len(models)//2],models[len(models)//2:])])
if __name__=='__main__':
    for far in (False,True):
        begin()
        straight()
        curl()
        spool()
        lines()
        fixture()
    export()
