"""Run with Python 3.10+, no third-party modules. Scene inputs are read only."""
from pathlib import Path
import math, re, struct
from math import sin, cos, tau
ROOT=Path(__file__).resolve().parent
ASSETS=ROOT.parents[1]/'Assets/Nightjar/Keelhouse'
def source(file,identifier=4300000):
    text=(ASSETS/file).read_text().split('--- !u!43 &'+str(identifier)+'\n')[1].split('--- !')[0]
    def value(key):return re.search(key+': (.*)',text)[1]
    raw=bytes.fromhex(value('_typelessdata')); count=int(value('m_VertexCount'))
    stride=len(raw)//count
    assert stride in (12,28) and int(value('m_IndexFormat'))==0
    vertices=[(struct.unpack_from('<fff',raw,i),raw[i+24:i+28]) for i in range(0,len(raw),stride)]
    triangles=list(struct.iter_unpack('<HHH',bytes.fromhex(value('m_IndexBuffer'))))
    return vertices,triangles
def add(a,b):return tuple(i+j for i,j in zip(a,b))
def sub(a,b):return tuple(i-j for i,j in zip(a,b))
def scale(a,k):return tuple(i*k for i in a)
def norm(a):return math.hypot(*a)
def unit(a):return scale(a,1/norm(a))
def cross(a,b):
    x,y,z=a;u,v,w=b
    return y*w-z*v,z*u-x*w,x*v-y*u
def mix(a,b,t):return add(a,scale(sub(b,a),t))
X,Y,Z=(1,0,0),(0,1,0),(0,0,1)
class Mesh:
    def __init__(self): self.v=[];self.t=[]
    def face(self,pts,c):
        start=len(self.v)
        self.v.extend((p,bytes.fromhex(c+'ff')) for p in pts)
        self.t.extend((start,start+i,start+i+1) for i in range(1,len(pts)-1))
    def save(self,name):
        with (ROOT/'Output'/(name+'.dat')).open('wb') as f:
            f.write(struct.pack('<ii',len(self.v),len(self.t)*3))
            for p,c in self.v:f.write(struct.pack('<3f4s',*p,c))
            for tri in self.t:f.write(struct.pack('<iii',*tri))
        print(name,len(self.v),'vertices',len(self.t),'triangles')
# Read the actual collider rim, cross-check that its vertices agree with the visible deck.
deck=source('Outer Works/East service gallery deck.asset')[0]
grade=source('Evenfall/Grades.asset',-2207246013792229560)[0]
def anchor(z):
    p=next(p for p,c in deck if abs(p[0]-1471.5)<.03 and abs(p[2]-z)<.01 and abs(p[1]-{704:45,736:35,768:25,801.7:17.5}[z])<.01)
    assert any(norm(sub(p,q))<.0005 for q,c in grade)
    return p
A,B,C,D=map(anchor,[704,736,768,801.7])
def rim(z):
    a,b=(A,B) if z<=768 else (C,D)
    return mix(a,b,(z-a[2])/(b[2]-a[2]))
gates=(715.2,784.85)
width=1.42
def reframe(file,out):
    """Clip the two long rail tubes only. Leave the rim beams, posts and bents in place."""
    vs,ts=source(file); m=Mesh();m.v=vs;cuts=[0,0]
    for tri in ts:
        lo=min(vs[i][0][2] for i in tri);hi=max(vs[i][0][2] for i in tri)
        for j,zc in enumerate(gates):
            if lo>=zc+width or hi<=zc-width:continue
            def onrail(p):
                x,y,z=p;u,v,_=rim(z)
                return abs(x-u)<.12 and .30<y-v<1.23
            if not all(onrail(vs[i][0]) for i in tri):continue
            cuts[j]+=1
            for side in (-1,1):
                limit=zc+side*width; poly=[]
                for k,i in enumerate(tri):
                    a,ca=vs[tri[k-1]];b,cb=vs[i]
                    if (side*(a[2]-limit)>=0)!=(side*(b[2]-limit)>=0):
                        t=(limit-a[2])/(b[2]-a[2])
                        poly.append(len(m.v));m.v.append((mix(a,b,t),bytes(round(x+(y-x)*t)for x,y in zip(ca,cb))))
                    if side*(b[2]-limit)>=0:poly.append(i)
                m.t.extend((poly[0],poly[n],poly[n+1])for n in range(1,len(poly)-1))
            break
        else:m.t.append(tri)
    print('cut triangles',cuts)
    if cuts!=[0,0]:m.save(out)
    return m
if __name__=='__main__':
    for f,k in [('Spool/East service gallery frames.asset','frames_near'),('Reach/Models/555f2ff77a0168347915d64b0a27d404.asset','frames_mid'),('Gossamer/Distance 04.asset','frames_far')]:
        m=reframe(f,k)
        for zc in gates:
            print('entrance',rim(zc))
            for inds in m.t:
                p=[m.v[i][0] for i in inds]
                if min(v[2] for v in p)<zc+1.4 and max(v[2] for v in p)>zc-1.4 and min(v[0]for v in p)<1471.9 and any(v[1]-rim(v[2])[1]>.05 for v in p):raise AssertionError(('rail obstruction',p))
# All local west offsets u point out of the wall. v follows world +Z.
ink='213946';dark='142d34';iron='38535a';sea='287470';teal='42938a';patina='73ada0'
red='a64c32';orange='da713b';gold='efad58';pale='f1dbb0';wood='9c6342';oak='c28a55';lit='ffde91'
def beam(a,b,w,h,c,solid=False):
    n=unit(sub(b,a));u=scale(unit(cross(n,Y if abs(n[1])<.97 else X)),w*.5);v=scale(unit(cross(n,u)),h*.5)
    ring=[sub(sub(a,u),v),add(sub(a,v),u),add(add(a,u),v),add(sub(a,u),v)]
    shell(ring,[add(p,sub(b,a))for p in ring],c,solid)
def shell(a,b,c,solid=False):
    for m in ([art,coll]if solid else [art]):
        m.face(a[::-1],c);m.face(b,c)
        for j in range(len(a)):m.face([a[j-1],a[j],b[j],b[j-1]],c)
def rod(a,b,r,c,n=8,r2=None):
    if not near:n=min(6,n)
    d=unit(sub(b,a));u=unit(cross(d,Y if abs(d[1])<.97 else X));v=cross(d,u)
    ring=[add(scale(u,cos(tau*i/n)),scale(v,sin(tau*i/n)))for i in range(n)]
    shell([add(a,scale(q,r))for q in ring],[add(b,scale(q,r2 or r))for q in ring],c)
def disk(p,n,r,h,c,N=10):rod(add(p,scale(n,-h/2)),add(p,scale(n,h/2)),r,c,N)
def floor(top,depth,c,edges):
    # The two visible triangles and collision triangles use the same diagonal.
    lower=[sub(a,scale(Y,depth))for a in top]
    for m in (art,coll):
        m.face(lower[::-1],c)
        m.face(top,c)
        for j in edges:
            if j==0:
                lo,hi=top[0][2],top[3][2]
                z=min(gates,key=lambda q:abs(q-lo))
                if lo<z+width and hi>z-width:
                    for a,b in [(lo,min(hi,z-width)),(max(lo,z+width),hi)]:
                        if a<b:
                            t0,t1=(a-lo)/(hi-lo),(b-lo)/(hi-lo)
                            m.face([mix(lower[0],lower[3],t1),mix(lower[0],lower[3],t0),mix(top[0],top[3],t0),mix(top[0],top[3],t1)],c)
                    continue
            m.face([lower[j-1],lower[j],top[j],top[j-1]],c)
def guard(pts):
    for p in pts:
        beam(add(p,scale(Y,-.11)),add(p,scale(Y,1.11)),.095,.095,iron)
        if near:
            disk(add(p,scale(Y,.09)),Y,.097,.17,sea)
            disk(add(p,scale(Y,.94)),Y,.075,.067,gold)
    for p,q in zip(pts,pts[1:]):
        beam(add(p,scale(Y,1.085)),add(q,scale(Y,1.085)),.112,.088,oak)
        beam(add(p,scale(Y,.48)),add(q,scale(Y,.48)),.055,.055,sea)
        beam(add(p,scale(Y,.05)),add(q,scale(Y,.05)),.087,.10,ink)
        # Continuous safety wall, collision only.
        a,b=add(p,scale(Y,-.025)),add(q,scale(Y,-.025))
        t=[a,b,add(b,scale(Y,1.1)),add(a,scale(Y,1.1))]
        coll.face(t,ink);coll.face(t[::-1],ink)
        if near:
            for k in range(1,math.ceil(norm(sub(p,q))/.46)):
                r=mix(p,q,k/math.ceil(norm(sub(p,q))/.46))
                beam(add(r,scale(Y,.10)),add(r,scale(Y,1.06)),.024,.028,iron)
def station(zc,house):
    x,y,z=rim(zc)
    def P(u,h,v):return x-u,y+h,z+v
    def T(u,v):
        p=rim(z+v)
        return mix(p,P(2.4,0,v),u/2.4)
    def B(a,b,w,h,c,s=False):beam(P(*a),P(*b),w,h,c,s)
    extent=6.18 if house else 5.76
    span=3.46 if house else 2.62
    n=8
    for i in range(n):
        for j in range(8):
            u=.3*i;v=-width+j*width*.25;vv=v+width*.25
            floor([T(u,v),T(u+.3,v),T(u+.3,vv),T(u,vv)],.22,wood if i%3==0 else oak,([1]if j==0 else [])+([3]if j==7 else []))
    for s in [-1,1]:
        foot=T(0,width*s)
        beam(add(foot,scale(Y,-.08)),add(foot,scale(Y,1.15)),.146,.146,sea)
        disk(add(foot,scale(Y,1.15)),Y,.108,.064,gold)
        guard([foot,T(1.2,s*width),T(2.4,s*width),P(2.4,0,s*span)])
        beam(T(0,s*width),T(2.4,s*width),.14,.19,red)
        if near:
            for i in range(1,8):
                a,b=T(.30*i,-1.36),T(.30*i,1.36)
                beam(add(a,scale(Y,.004)),add(b,scale(Y,.004)),.015,.009,wood)
    # Broad timber landing, clipped outer corners and a dark rolled edge.
    count=24 if near else 6
    for j in range(count):
        v=span*(2*j/count-1);w=span*(2*(j+1)/count-1)
        def end(t):return extent-max(0,abs(t)-span*2/3)
        floor([P(2.4,0,v),P(end(v),0,v),P(end(w),0,w),P(2.4,0,w)],.24,[wood,'ae744b','b57b4a','a66e47'][j%4],[0,2]+([1]if j==0 else [])+([3]if j==count-1 else []))
        if near:
            B((2.44,.001,v),(end(v)-.04,.001,v),.012,.008,'6f4738')
            for u in [2.53,end(v)-.19]:disk(P(u,.004,v+.083),Y,.017,.01,iron,6)
    outline=[(2.4,-span),((extent+2.4-span/3)/2,-span),(extent-span/3,-span),(extent,-2*span/3),(extent,0),(extent,2*span/3),(extent-span/3,span),((extent+2.4-span/3)/2,span),(2.4,span)]
    guard([P(u,0,v)for u,v in outline])
    for (u,v),(a,b) in zip(outline,outline[1:]):
        B((u,-.20,v),(a,-.2,b),.19,.37,sea)
        B((u,-.30,v),(a,-.3,b),.215,.06,orange)
    # Twin triangular cantilever frames seated across the existing slab.
    for s in [-1,1]:
        v=s*1.15
        B((-.16,-.68,v),(extent-.12,-.45,v),.29,.39,ink)
        B((-.16,-.97,v),(2.73,-2.36,v),.25,.31,red)
        B((2.73,-2.36,v),(extent-.13,-.49,v),.26,.32,sea)
        B((2.73,-2.36,v),(2.73,-.48,v),.22,.22,iron)
        B((1.25,-.61,v),(2.73,-2.36,v),.15,.16,teal)
        disk(P(2.73,-2.36,v),Z,.31,.38,ink)
        disk(P(2.73,-2.36,v+s*.21),Z,.18,.09,gold)
        B((2.73,-.41,v),(3.83,-.41,span*s),.20,.25,iron)
    B((2.73,-2.36,-1.15),(2.73,-2.36,1.15),.18,.20,iron)
    # Hooded enamel dial. The paired needles register head and peak.
    def meter(u,h,v,r):
        center=P(u,h,v)
        def point(d,t=0,a=0):return add(center,(d,t*cos(a),t*sin(a)))
        for d,k,t,c in [(0,1,.19,ink),(.095,.928,.054,gold),(.126,.835,.022,pale)]:
            disk(point(d),X,k*r,t,c,24 if near else 10)
        if near:
            for j in range(21):
                a=(j-10)*.232
                beam(point(.142,r*(.55 if j%5==0 else .675),a),point(.142,r*.79,a),.018,.017,red if j>=17 else ink)
            for a,c,d in [(.94,orange,.155),(-.54,ink,.177)]:
                beam(point(d,-.13*r,a),point(d,.67*r,a),.033,.031,c)
            disk(point(.19),X,.048,.06,red)
    if not house:
        # Pressure tap and paired sight glasses on the header side.
        u=4.91;v=1.02
        B((u,0,v),(u,1.47,v),.31,.27,sea,True)
        meter(u,1.43,v,.46)
        for k in [-1,1]:
            a=v+k*.59
            rod(P(u,-.35,a),P(u,1.79,a),.066,iron)
            rod(P(u,.31,a),P(u,1.49,a),.072,patina)
            rod(P(u,.31,a),P(u,1.01+k*.20,a),.077,orange)
            for h in [.28,1.52]:disk(P(u,h,a),Y,.104,.079,gold)
            if near:
                for j in range(10):disk(P(u,.39+.109*j,a),Y,.081,.016,ink)
            rod(P(u,1.78,a),P(u,1.78,v),.064,iron)
            rod(P(u,-.34,a),P(u,-.34,v),.065,iron)
        rod(P(u,-.34,v),P(u,-1.86,v),.121,teal)
        rod(P(u,-1.86,v),P(7.85,-1.86,9.16),.121,teal)
        for f in [.02,.4,.75,.97]:
            a,b=P(u,-1.86,v),P(7.85,-1.86,9.16)
            disk(mix(a,b,f),unit(sub(b,a)),.165,.13,red)
        # Small ruled brass reading table and an open field ledger.
        B((4.38,.91,-1.97),(4.38,.91,-.44),.63,.11,oak,True)
        for a in [-1.85,-.56]:B((4.38,.02,a),(4.38,.91,a),.13,.14,iron,True)
        if near:
            for a in [-1.57,-1.31]:
                B((4.39,.987,a-.124),(4.39,.987,a+.124),.347,.042,pale)
                for i in range(6):B((4.27+i*.043,1.01,a-.08),(4.27+i*.043,1.01,a+.078),.005,.005,ink)
            disk(P(4.4,1.04,-.7),Y,.078,.147,teal)
            disk(P(4.4,1.115,-.7),Y,.061,.006,dark)
        return
    # Two unequal folded wings shed to a copper valley. Turned-up edges frame the view.
    def roof(u,v):
        return P(u,2.94+.36*abs(u-3.42)+.058*(v+3.84)+.18*(v/3.84)**2,v)
    ns=16 if near else 4
    for i in range(ns):
        a=7.68*i/ns-3.84;b=a+7.68/ns
        for lo,hi in [(1.46,3.42),(3.42,6.73)]:
            t=[roof(lo,a),roof(hi,a),roof(hi,b),roof(lo,b)]
            shell([sub(p,scale(Y,.086))for p in t],t,[sea,teal,'39897f','358379'][i%4])
            if near:beam(roof(lo,a),roof(hi,a),.051,.069,patina)
            if i==0:beam(roof(lo,a),roof(hi,a),.125,.175,orange)
            if i==ns-1:beam(roof(lo,b),roof(hi,b),.125,.175,orange)
        for u,c in [(1.46,red),(3.42,ink),(6.73,red)]:
            beam(roof(u,a),roof(u,b),.17,.198,c)
            if near and u!=3.42:
                beam(add(roof(u,a),scale(Y,.071)),add(roof(u,b),scale(Y,.071)),.184,.044,gold)
    for s in [-1,1]:
        v=s*2.84
        B((3.42,0,v),(3.42,3+.14*s,v),.20,.20,sea,True)
        for u in [1.46,6.73]:
            beam(sub(roof(3.42,v),scale(Y,.125)),sub(roof(u,v),scale(Y,.125)),.18,.226,wood)
            beam(P(3.42,2.08,v),sub(roof(u,v),scale(Y,.23)),.142,.184,red)
        disk(P(3.42,.18,v),Y,.22,.33,iron)
        disk(P(3.42,2.09,v),Y,.185,.11,orange)
        # Two short benches face each other across the uninterrupted viewing line.
        for u in [3.96,5.13]:
            B((u,.03,v*.876),(u,.48,v*.876),.36,.135,iron,True)
            B((u,.30,v*.982),(u,.98,v*1.038),.104,.093,iron)
        B((3.70,.478,v*.876),(5.35,.478,v*.876),.503,.093,oak,True)
        for h in [.74,.94]:B((3.70,h,v*1.018),(5.35,h,v*1.018),.08,.139,wood,True)
        if near:
            for off in [-.087,.087]:B((3.70,.525,v*.876+off),(5.35,.525,v*.876+off),.012,.006,ink)
            for h in [.09,.345,1.98,2.22]:disk(P(3.42,h,v),Y,.164,.04,gold)
        # Caged task lights hanging clear of head height.
        p=roof(5.14,v*.66)
        rod(p,sub(p,scale(Y,.51)),.022,ink)
        rod(sub(p,scale(Y,.45)),sub(p,scale(Y,.60)),.09,red,10,.263)
        disk(sub(p,scale(Y,.706)),Y,.12,.23,lit)
        disk(sub(p,scale(Y,.834)),Y,.143,.05,ink)
        if near:
            for k in range(6):
                a=add(p,(.13*sin(k*tau/6),0,.13*cos(k*tau/6)))
                rod(sub(a,scale(Y,.594)),sub(a,scale(Y,.834)),.011,iron,5)
    # Spill chain with funnel cups into a collector. Pipe continues to the sloped main.
    start=roof(3.42,-3.84)
    q=P(3.42,-.14,-3.84)
    rod(q,start,.028,iron)
    for j in range(0,8,1 if near else 2):
        h=.34+j*.315
        rod(P(3.42,h,-3.84),P(3.42,h+.156,-3.84),.044,orange,8,.132)
        if near:disk(P(3.42,h+.157,-3.84),Y,.14,.023,gold)
    rod(q,add(q,scale(Y,.354)),.103,teal,10,.314)
    rod(q,P(3.42,-.78,-3.84),.103,sea)
    rod(P(3.42,-.78,-3.84),P(.52,-.967,-3.84),.103,sea)
    rod(P(.52,-.967,-3.84),P(.52,-1.43,-3.84),.103,sea)
    B((3.42,-.22,-3.84),(3.42,-.22,-3.32),.13,.18,iron)
    # Reading staff and two-tone visibility markers facing the valley.
    for i in range(12):
        B((extent+.06,-.18-i*.211,0),(extent+.06,-.391-i*.211,0),.098,.23,orange if i%2 else pale)
    B((extent,-2.68,0),(extent-.16,-.18,0),.13,.14,iron)
    if near:
        for s in [-1,1]:
            B((2.46,1.53,2.87*s),(3.42,1.53,2.87*s),.049,.075,ink)
            for k in range(5):
                a=2.51+.157*k
                B((a,1.45,s*2.87),(a,1.61,s*2.87),.061,.09,gold if k<3 else red)
def run():
    def pipe(z):return add(rim(z),(-.52,-1.43,0))
    a=pipe(711.36);b=pipe(768);c=pipe(793.97);d=(1463.70,c[1]-.17,793.97)
    for p,q in [(a,b),(b,c),(c,d)]:
        rod(p,q,.176,sea,10 if near else 6)
        disk(p,unit(sub(q,p)),.24,.214,red)
        disk(q,unit(sub(q,p)),.24,.214,red)
        k=math.ceil(norm(sub(q,p))/5.8)
        for i in range(1,k):
            r=mix(p,q,i/k)
            disk(r,unit(sub(q,p)),.206,.103,gold)
            if p!=c:beam(r,add(r,(.535,.6,0)),.093,.13,iron)
    # Scaled outriggers with a paired upper tie at each major socket.
    for i,z in enumerate([677,689.6,702.4,723.2,739.2,755.2,771.064,795.57]):
        p=rim(z)
        def R(u,h,v=0):return add(p,(-u,h,v))
        beam(R(-1,-1.58),R(.47,-.67),.19,.22,red)
        beam(R(.47,-.67),R(-.08,-.22),.19,.25,sea)
        beam(R(-1,-1.58),R(-1,-1.03),.27,.32,ink)
        disk(R(.47,-.67),Z,.195,.292,teal)
        if near:
            disk(R(.47,-.67),Z,.109,.343,gold)
            for s in [-1,1]:beam(R(.47,-.67),R(-.05,-.46,s*1.54),.083,.094,iron)
        # Range marks mounted outboard of the uphill rail.
        q=R(-5.17,0)
        beam(add(q,(0,-.68,0)),add(q,(0,1.73,0)),.113,.131,sea)
        beam(add(q,(0,-.44,0)),add(q,(.0,1.18,0)),.145,.156,iron)
        beam(add(q,(-.32,-.53,0)),add(q,(0,-.53,0)),.15,.174,iron)
        disk(add(q,(0,1.61,0)),Y,.104,.27,lit)
        disk(add(q,(0,1.79,0)),Y,.141,.099,red)
        if near:
            for j in range(1+i%3):disk(add(q,(0,1.32-.092*j,0)),Y,.094,.046,gold)
if __name__=='__main__':
    for near in [False,True]:
        art=Mesh();coll=Mesh()
        for z,house in zip(gates,[True,False]):station(z,house)
        run()
        art.save('gallery_high' if near else 'gallery_low')
        if near:coll.save('gallery_collision')
