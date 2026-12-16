"""Saltlines. Surface deposits, six sampling windlasses and raised specimen strings."""
import random,sys
from plan import *
sys.path.insert(0,str(here.parent/'Lockwater'/'lockwater'))
import menders as m
from menders import *
m.home=out
salt=['fff7ed','fffaf1','e4daca','ffefd9','f7e3d3','efe2cd']
pale='fff5dd'
silt='c29984'
oxide='184e52'
night='1c3340'
sea='358986'
redlead='ae4126'
grades=['fff0d8','ffe4c1','ffd2a3','ffbaa3','e99080','c76462']
signs=[terms[k] for k in ('one','two','three','four','five','six')]
def shift(i,t=.5):
    global org
    org=V(*at(i,t))
def pnt(i,t,x=0,y=0,z=0):
    return V(*at(i,t,x,y,z))-org
def store(name):
    finish(('Profile 'if far else '')+name,O)
    models[-1]=(*models[-1][:2],*org,*models[-1][5:])
def span(a,b,w,c):
    beam(a,b,w,w,c,X if abs((a-b).unit()[0])<.75 else Z)
def crust(i):
    # Brine falls from six points along each eave. Deposit forms a slim cap,
    # folds over the water side, then beads and tapers down under its own weight.
    for j in range(6):
        r=random.Random(61*i+10019*j)
        u=(1+j*3)/18
        mid=u+r.uniform(.009,.036)
        width=r.uniform(.033,.079)
        age=.52+.46*cos(i*1.267+.884)
        power=(.48+.52*age)*r.uniform(.8,1.22)
        for typ in range(3):
            if typ==2 and (i+j)%4!=2:continue
            if typ==1 and (i+j)%3==0:continue
            if typ==2 and i in rigs and abs(mid-.5)<.105:continue
            c=random.Random(113*i+1011*j+typ*9)
            rad=width*[1,.85,.69][typ]
            x,y,h=[(-3.07,.455,.108),(-4.43,.455,.104),(-1.69,1.121,.066)][typ]
            if typ==2:power*=.54
            hand=-1 if typ!=1 else 1
            n=(3 if far else 9)
            prev=None
            for k in range(n+1):
                v=k/n
                t=mid+(v*2-1)*rad
                q=pnt(i,t,x,y)
                f=(.04+.96*sin(v*pi)**.52)*power
                w=h*(1.04+.32*f)
                ht=(.045+.057*c.random())*f
                run=(.08+.19*c.random())*f
                U=X*hand
                row=[q-U*(w*.89)-Y*.018,q-U*w*.92+Y*ht*.72,q+U*w*.53+Y*ht,q+U*w+Y*ht*.35,q+U*(w-.008)-Y*run,q+U*(h*.54)-Y*(run*.74+.012)]
                if far:row=[row[a]for a in (0,2,4)]
                if prev:
                    for a in range(len(row)-1):
                        col=(pale if a<=1 else ('dcc3b0' if a>2 else 'f8e3cb'))
                        pts=(prev[a],prev[a+1],row[a+1],row[a])
                        face(col,*(pts if hand==1 else pts[::-1]))
                prev=row
                if far or k==0 or k==n:continue
                if k in (3,6) and typ!=2:
                    b=q-U*h*.975+Y*ht*.45
                    frustum(b,b-Y*(.07+1.36*run),.053,.012,'ffe7d9',5,False)
                if k%3==1:
                    b=q+U*(w*.93)
                    depth=run+c.uniform(.081,.47)*f
                    s=.03+c.random()*.062*f
                    frustum(b+Y*ht*.12,b-Y*(depth*.66),s,s*.67,'faebdc',5,False)
                    frustum(b-Y*(depth*.66),b-Y*depth,s*.67,.007,'dfc5b9',5,False)
                a=c.uniform(-1,1)
                b=q+Y*(ht*.71)+U*(w*c.uniform(-.48,.69))
                size=c.uniform(.013,.048)*sqrt(f)
                d=cos(a)*Z+sin(a)*X
                e=(Y+d.cross(Y)*c.uniform(-.76,.76)).unit()
                box(b,d*size,e*size,d.cross(e)*size,c.choice(salt))
def piling(i):
    # Encrust the downstream arris of the wet support, leaving the dry face legible.
    c=random.Random(i**2+916)
    q=pnt(i,0,-2.79,.31)
    for index,(direction,along) in enumerate(((Z,X),(X,-Z),(-Z,-X))):
        old=None
        n=3 if far else 11
        for k in range(n+1):
            t=k/n
            d=.5+.39*sin(i*3+4*t)+.37*c.random()
            p=q+along*(.81*(t-.5))
            run=(.14+.37*c.random())*d
            row=[p+direction*w+Y*y for w,y in ((.34,.16*d),(.41,.122*d),(.41+.156*d,-.054),(.415+.07*d,-run),(.31,-run-.031))]
            if far:row=row[::2]
            if old:
                for a in range(len(row)-1):
                    face([pale,'fcf1df','e6cabb',silt][a],old[a],row[a],row[a+1],old[a+1])
            if not far and 0<k<n:
                a=p+direction*(.41+.07*d)-Y*.073
                frustum(a,a-Y*(run+c.uniform(.11,.27)),.05+.06*d,.008,c.choice(salt),5,False)
                w=c.uniform(.042,.096)
                box(a+Y*.061,along*w,Y*w,along.cross(Y)*w,c.choice(salt))
            old=row
def hopper(q,axis,up,w,tint):
    n=axis.cross(up)
    if far:
        box(q,axis*w,up*w,n*w*.59,tint)
        return
    def edge(s,d):
        return [q+w*((axis*i+up*j)*s+n*d)for i,j in ((-1,-1),(-1,1),(1,1),(1,-1),(-1,-1))]
    rings=[(1,-.54),(1,.45),(.74,.45),(.74,.19),(.46,.19),(.46,-.08),(.23,-.08),(.23,-.31)]
    for ((a,b),(d,e)),col in zip(pairwise(rings),(tint,pale,'d4a492',salt[1],tint,pale,'b37766')):
        strip(edge(a,b),edge(d,e),col)
    face('e3b596',*edge(1,-.54)[3::-1])
    face('8b534d',*edge(.23,-.31)[:4])
def torus(p,u,v,r,t,c,n=20):
    normal=u.cross(v).unit()
    old=None
    for a in steps(n):
        d=u*cos(a)+v*sin(a)
        row=circle(p+r*d,d,normal,t,5 if far else 7)
        if old:strip(row,old,c)
        old=row
def winding(i,k):
    # Rail shoe and cantilever. A triangular stay closes the moment into the post.
    p=V(-1.69,0,0)
    tint=grades[k]
    q=p+.99*Y
    for y in [.58,1.16]:
        cube(p+Y*y-X*.067,.242,.112,.228,oxide)
        if not far:
            for s in sides:
                rod(p+Y*y+s*Z*.11-.12*X,p+Y*y+s*Z*.133-.12*X,.029,brass,6)
    cube(p+.841*Y-.104*X,.12,.755,.156,night)
    for y in (.58,1.16):span(p+Y*y,p-X*.414+Y*y,.109,oxide)
    span(p-X*.114+Y*.58,p-X*.366+Y*1.17,.088,sea)
    p=p-X*.286
    span(p-X*.128+Y*1.16,p-X*.128+Y*.57,.1,oxide)
    a=p-X*.136+Y*1.19
    b=p-X*1.406+Y*2.155
    # Open cast ribs, a row of progressively smaller inspection holes.
    points=[a+X*.04,p-X*.205+Y*1.863,p-X*.41+Y*2.063,p-X*.74+Y*2.155,b]
    for l,h in pairwise(points):span(l,h,.108,oxide)
    span(a,b,.073,sea)
    for t,h in [(.13,1.976),(.28,2.113),(.5,2.155),(.74,2.155)]:
        v=a+(b-a)*t
        span(v,V(v[0],h,0),.04,brass)
    if not far:
        for v in points:
            rod(v-.075*Z,v+.075*Z,.065,night,10)
            rod(v-.084*Z,v+.084*Z,.034,edge,6)
        span(points[2]+Y*.05,b+.05*Y,.022,edge)
    hub=p+Y*1.536-X*.142
    wheel=hub+.275*X
    rod(hub-.154*X,wheel+.049*X,.043,iron,10)
    rod(hub+.072*X,hub+.201*X,.077,teak,12)
    for d in (.065,.196):
        rod(hub+X*d,hub+X*(d+.016),.111,copper,14)
    if not far:
        for j in range(8):
            v=hub+X*(.09+.012*j)
            rod(v,v+X*.011,.082,'d9b662',14,False)
    torus(wheel,Z,Y,.265,.029,redlead,12 if far else 32)
    if not far:torus(wheel+X*.019,Z,Y,.261,.013,edge,32)
    for j in range(6):
        t=tau*j/6+.38*k
        d=Z*cos(t)+Y*sin(t)
        v=wheel+d*.261
        span(wheel,v,.029,oxide)
        if not far:rod(v+X*.016,v+X*.037,.022,edge,8)
        if j==k:
            rod(v+X*.019,v+X*.132,.021,night,8)
            rod(v+X*.05,v+X*.129,.032,teak,10)
            rod(v+X*.127,v+X*.14,.031,brass,8)
    rod(wheel-.032*X,wheel+.06*X,.079,oxide,12)
    rod(wheel+.061*X,wheel+.082*X,.059,brass,8)
    # Stem over the rail with a letter and a solid position mark in the grade colour.
    mark=p+Y*1.992+X*.038
    span(points[1],mark,.057,iron)
    rod(mark-.033*X,mark+.024*X,.161,brass,16)
    rod(mark+.02*X,mark+.031*X,.138,night,16)
    if not far:
        for lo,hi,x,y in strokes(signs[k]):
            rod(mark+.039*X+.159*(Z*lo+Y*hi),mark+.039*X+.159*(Z*x+Y*y),.011,pale,6)
        for j in range(k+1):
            v=mark+Z*((j-k/2)*.031)+Y*.111
            rod(v+X*.028,v+X*.045,.011,tint,6)
    # The reel feeds a turning sheave, then the lower hook. 
    guide=p-.258*X+Y*2.277
    for h in [guide,b]:
        rod(h-Z*.085,h+Z*.085,.124,teak,12)
        rod(h-Z*.099,h+Z*.099,.071,oxide,10)
        rod(h-Z*.111,h+Z*.111,.032,brass,8)
    span(p-X*.258+Y*2.00,guide,.062,iron)
    path([hub+.133*X+.07*Y,guide+.11*X,guide+.109*Y,b+.11*Y,b-.112*X],.012,'efc381',5)
    hook=b-.112*X-Y*[.95,.77,.59,.48,.31,.212][k]
    rod(b-.112*X,hook,.012,edge,6)
    torus(hook,X,Y,.065,.014,brass,12)
    # Samples are drawn at six heights, with tiny square cavities in the largest crystals.
    arm=hook-Y*.18
    for s in sides:rod(hook-.047*Y,arm+.295*Z*s,.014,copper,6)
    rod(arm-.387*Z,arm+.387*Z,.026,oxide,8)
    for j in range(3):
        h=arm+.31*(j-1)*Z
        end=h-Y*(.68+.046*cos(i+j))
        rod(h,end,.011,brass,5)
        frustum(end+.024*Y,end-.054*Y,.023,.04,night,7)
        for l in range(2+k):
            v=(l+.31)/(k+2)
            aa=1.34*j+l*2.39+k*.48
            w=(.045+.045*(.5+.5*cos(l*3.45+i+j)))*(.8+.079*k)
            axis=Z*(-cos(aa))+Y*sin(aa)
            up=Z*sin(aa)+Y*cos(aa)
            angle=.46*sin(2*j+4*l)
            seat=h+(end-h)*(.21+.71*v)
            hopper(seat,axis,up*cos(angle)+X*sin(angle),w,tint)
            if (k+l+j)%2==0:
                side=(axis+up*.75).unit()
                a=(X*.73+up*.35+axis*.21).unit()
                b=a.cross(side).unit()
                box(seat+w*side*.95,a*w*.44,b*w*.45,a.cross(b)*w*.46,tint)
    if not far:
        for s in sides:
            v=arm+Z*(s*.366)
            rod(v-Z*.013,v+Z*.013,.054,edge,10)
        for j in range(5):
            v=p-X*(.78+j*.101)+Y*2.155
            rod(v+Z*.046,v+Z*.061,.018,tint,6)
def outline(i,k):
    p=V(-1.69,0,0)
    span(p+Y*1.16,p-X*.414+Y*1.16,.155,oxide)
    p=p-X*.286
    arm=p-X*1.406+Y*2.155
    shoe=p-X*.136+Y*1.19
    hub=p+Y*1.536-X*.142
    wheel=hub+X*.275
    mark=p+Y*1.992-X*.119
    span(p-X*.104+Y*1.13,mark,.151,oxide)
    span(shoe,arm,.089,sea)
    span(mark,p-X*.62+Y*2.155,.13,oxide)
    span(p-X*.62+Y*2.155,arm,.13,oxide)
    rod(hub-X*.067,wheel+X*.068,.093,teak,6)
    rod(mark-X*.033,mark+X*.028,.159,brass,8)
    for s in sides:rim(wheel+X*s*.019,Z,Y,.296,.068,redlead,12)
    for j in range(3):
        t=tau*j/6+.38*k
        d=(Z*cos(t)+Y*sin(t))*.26
        span(wheel-d,wheel+d,.036,oxide)
    rod(arm-.085*Z,arm+.085*Z,.138,brass,7)
    end=arm-.112*X-Y*([.95,.77,.59,.48,.31,.212][k]+.18)
    rod(arm-.112*X,end,.025,edge,4,False)
    span(end-Z*.38,end+Z*.38,.052,oxide)
    for j in range(3):
        h=end+.31*(j-1)*Z
        b=h-Y*(.68+.046*cos(i+j))
        rod(h,b,.017,brass,4,False)
        for l in range(2+k//3):
            pose=h+(b-h)*(.35+l*(.49/(1+k//3)))
            d=.032+.009*k
            box(pose,(X+Y)*d,(Y-X)*d,Z*(d+.02),grades[k])
if __name__=='__main__':
    for far in (False,True):
        for j in range(0,len(bays),3):
            begin()
            group=bays[j:j+3]
            shift(group[len(group)//2])
            for i in group:crust(i);piling(i)
            store('Salt fringe '+str(j//3+1))
        for k,i in enumerate(rigs):
            begin()
            shift(i)
            (outline if far else winding)(i,k)
            store('Draw '+str(k+1))
    save('Specs',models)
    print('Totals',[(sum(v[5] for v in a),sum(v[6] for v in a))for a in (models[:16],models[16:])])
