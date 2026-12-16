"""Run after build.py. Check sightlines against the triangles Unity receives."""
import math,struct,ast
import build as b
from model import centre
from build import cross,sub

def dot(a,c):return a[0]*c[0]+a[1]*c[1]+a[2]*c[2]

def blocked(o,end,triangles):
    d=sub(end,o)
    for a,e1,e2 in triangles:
        h=cross(d,e2)
        det=dot(e1,h)
        if abs(det)<1e-10:continue
        s=sub(o,a)
        u=dot(s,h)/det
        if not 0<=u<=1:continue
        q=cross(s,e1)
        v=dot(d,q)/det
        if v>=0 and u+v<=1 and 0<dot(e2,q)/det<1:return True
    return False

def local(x,y,z):
    return -f*(z-oz),.8*(y-3.035)+.6*f*(x-ox),.6*(y-3.035)-.8*f*(x-ox)

routes=[]
for line in (b.here.parents[1]/'Concepts/Keelhouse/Lace/Paths.tsv').read_text(encoding='utf-8-sig').splitlines():
    label,*pts=line.split('\t')
    pts=[ast.literal_eval(p) for p in pts if p]
    routes.append((label,pts))

def clearance(verts):
    (a,A),(l,L),(c,C)=[(min(t),max(t)) for t in zip(*verts)]
    best=(math.inf,'')
    for label,pts in routes:
        for p,q in zip(pts,pts[1:]):
            if (max(p[1],q[1])+2<l or min(p[1],q[1])>L or
                min(p[0],q[0])>A+10 or max(p[0],q[0])<a-10 or
                min(p[2],q[2])>C+10 or max(p[2],q[2])<c-10):continue
            n=max(1,math.ceil(math.dist(p,q)*20))
            for j in range(n+1):
                x,y,z=(s+(t-s)*j/n for s,t in zip(p,q))
                best=min(best,(math.hypot(max(a-x,x-A,0),max(c-z,z-C,0)),label))
    print(name,len(routes),'paths, nearest centreline',best)
    assert best[0]>1.25

with (b.out/'Dispatch.bin').open('rb') as file:
    for j in range(8):
        n,k=struct.unpack('<ii',file.read(8))
        raw=[v[:3] for v in struct.iter_unpack('<6f4Bf',file.read(32*n))]
        indices=struct.unpack('<%dH'%k,file.read(k*2))
        assert max(indices)<n and k%3==0
        if j%2:continue
        ox,oz,f,name=b.sites[j//2]
        clearance(raw)
        if j>=4:continue
        pts=[local(*v) for v in raw]
        tris=[]
        for t in range(0,k,3):
            a,c,d=[pts[ix] for ix in indices[t:t+3]]
            if max(a[2],c[2],d[2])>.028:tris.append((a,sub(c,a),sub(d,a)))
        assert len(set(b.tile_location(i,f) for i in range(32)))==32
        for eye in [.82,1.62]:
            hits=[]
            for i in range(32):
                u,v=b.tile_location(i,f)
                x,z,_=centre(i)
                assert u*(-f)*(z-260)>0 and v*f*(x-9)>0 and (abs(x-9)>20)==(abs(v)>.3)
                for dx in [-.061,0,.061]:
                    for dy in [-.052,0,.052]:
                        if blocked((u+dx,v+dy,.028),local(ox-f*1.94,2+eye,oz),tris):hits.append((i,dx,dy))
            print(name,eye,'blocked',len(hits),'of 288',hits[:4])
            assert not hits
    assert not file.read()
