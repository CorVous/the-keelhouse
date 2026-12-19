"""Bore the Whistling Road crossings through the obstructing chords and collars.
Cut both the current surfaces and their independent physics forms. Inputs are
the original Nightjar assets, before this operation. Run a dry pass first.
"""
from pathlib import Path
import sys,re,json,hashlib
from collections import defaultdict
import numpy as np
from frame_mesh import field,replace,Mesh,scene,out,dump

base=Path('Assets/Nightjar/Keelhouse')
targets={
    'shoes':Path(scene[837705820]['asset']),
    'web12':Path(scene[1778447809]['asset']),
    'web16':Path(scene[1169681893]['asset']),
    'west':Path(scene[1651636914]['asset']),
    'web12col':base/'Spool/Keel Arch webs 12.asset',
    'web16col':base/'Running/Archive headers.asset'
}
class Body:
    def __init__(self,path):
        self.path=path
        b=self.raw=path.read_bytes()
        assert b.count(b'--- !u!')==1 and b'--- !u!43 &4300000' in b
        assert field(b,b'm_BakedTriangleCollisionMesh')==b''
        self.dtype=['<u2','<u4'][int(field(b,b'm_IndexFormat'))]
        self.t=np.frombuffer(bytes.fromhex(field(b,b'm_IndexBuffer').decode()),self.dtype).astype('<u4').reshape(-1,3)
        self.a=np.frombuffer(bytes.fromhex(field(b,b'_typelessdata').decode()),'<f4').reshape(-1,7)
        assert int(field(b,b'm_VertexCount'))==int(field(b,b'vertexCount'))==len(self.a)
        assert self.t.size==int(field(b,b'indexCount'))
        assert b'offset: 24\n      format: 2\n      dimension: 4' in b
        self.origin=np.zeros(3)
        self.quads=[]
        self.idx=[]
        self.v=self.a[:,:3]
    quad=Mesh.quad
    box=Mesh.box

class Bore:
    def __init__(self,i,path):
        b=path.read_bytes()
        n=int(field(b,b'm_VertexCount'))
        v=np.frombuffer(bytes.fromhex(field(b,b'_typelessdata').decode()),'<f4').reshape(n,-1)[:,:3].astype(float)
        assert n in [48,80]
        s=v[:-32].reshape(-1,16,3)
        self.i=i
        self.a=s[len(s)//2,8:10].mean(0)
        end=s[len(s)//2,10:12].mean(0)
        d=end-self.a
        self.length=np.linalg.norm(d[[0,2]])
        self.f=d/self.length
        self.w=np.cross([0,1,0],self.f)
        self.w/=np.linalg.norm(self.w)
        self.basis=np.array([self.f,[0,1,0],self.w])
        self.inv=np.linalg.inv(self.basis)
        self.lo=np.array([4.,-1.22,-3.22])
        self.hi=np.array([self.length-4.,4.72,3.22])
    def local(self,v):
        return (v-self.a)@self.inv
    def world(self,v):
        return np.array(v)@self.basis+self.a

def cut(q,x,limit,sign):
    inside=[];outside=[]
    a=q[-1];u=(a[x]-limit)*sign
    for b in q:
        v=(b[x]-limit)*sign
        if (u<0 and v>0) or (u>0 and v<0):
            p=a+(b-a)*(u/(u-v));p[x]=limit
            outside.append(p);inside.append(p)
        if v>=0:inside.append(b)
        if v<=0:outside.append(b)
        a,u=b,v
    return inside,outside

def area(ps):
    return sum(np.linalg.norm(np.cross(b-ps[0],c-ps[0])) for b,c in zip(ps[1:],ps[2:]))

def intersect(m,r):
    local=r.local(m.v)
    q=local[m.t]
    possible=np.where(((q.max(1)>r.lo)&(q.min(1)<r.hi)).all(1))[0]
    for j in possible:
        a=list(q[j])
        pieces=[]
        for x in [2,1,0]:
            for lim,d in [(r.lo[x],1),(r.hi[x],-1)]:
                a,b=cut(a,x,lim,d)
                if len(b)>=3:pieces.append(b)
                if len(a)<3:break
            if len(a)<3:break
        if len(a)>=3 and area(a)>.0000002:
            yield j,a,pieces

roads={int(r['path'][-7:-5]):Bore(int(r['path'][-7:-5]),Path(r['asset'])) for r in scene.values()
       if '/Whistling road ' in r['path'] and r['path'].endswith(' deck')}
assert len(roads)==10
def ranges(parts):
    result=[]
    for a,b in sorted(parts):
        if result and result[-1][1]+.5>=a:
            result[-1][1]=max(b,result[-1][1])
        else:result.append([a,b])
    return np.round(result,2)

def review():
    for name,path in targets.items():
        m=Body(path)
        for i,r in sorted(roads.items()):
            hits=list(intersect(m,r))
            if hits:print(name,i,round(r.length),len(hits),ranges((min(p[0] for p in a),max(p[0] for p in a)) for j,a,ps in hits).tolist())

# Surveyed stations. The outer face of each casing lies just beyond the bore
# (0.16 m minimum steel return), leaving a continuous interior lining.
# Shared crossings have one casing carried by the heavy web instead of two.
cases={
    'shoes':[(1,65,72),(1,116.5,123.5),(2,132,138.5),(3,65,72),(3,122,129),
             (4,73,80),(4,130,137),(5,65,72),(5,122,129),(6,116.5,124),(10,68,79)],
    'web12':[(2,31,48),(2,73.5,87.5)],
    'web16':[(9,204,225)],
    'west':[(6,71.5,97.5),(9,49,69)]
}

def ring(y0,y1,width,chamfer):
    return np.array([(y0,-width+.41),(y0,width-.41),(y0+.31,width),
                     (y1-chamfer,width),(y1,width-chamfer),(y1,-width+chamfer),
                     (y1-chamfer,-width),(y0+.31,-width)],dtype=float)

def section(r,x,shape):
    return r.world(np.column_stack((np.full(len(shape),x),shape)))

def bridge(m,a,b,colors):
    for j in range(len(a)):
        m.quad(a[j-1],b[j-1],b[j],a[j],colors[j%len(colors)])

def casing(m,r,lo,hi,physics):
    # Keep a solid, load-bearing return around every sheared rib. Sloping
    # rings follow the walking line while their uprights stay plumb.
    rust='b65b36'
    rim='cf8742'
    green='395c62'
    dark='243a42'
    iron='435962'
    chalk='bcb3a0'
    heavy=hi-lo>9
    outer=ring(-1.58,5.14,3.65,.53)
    inner=ring(-.91,4.27,2.96,.87)
    fronts=[section(r,lo,outer),section(r,hi,outer)]
    throats=[section(r,lo,inner),section(r,hi,inner)]
    # Outline is clockwise looking along increasing station. Keep the
    # four strips wound consistently even at the steepest descent.
    bridge(m,fronts[1],fronts[0],[iron,dark,iron,iron,rust,iron,rust,iron])
    bridge(m,throats[0],throats[1],[dark,iron,dark,green,iron,green,iron,green])
    bridge(m,fronts[0],throats[0],[rust,iron,rust,rust,rim,rust,rim,rust])
    bridge(m,throats[1],fronts[1],[rust,iron,rust,rust,rim,rust,rim,rust])
    if physics:return
    # Slotted brass throat, paired expansion rings and square rivet heads
    # at the two inspection faces. Longer bores have intermediate stiffeners.
    count=max(1,round((hi-lo)/4.4))
    for k,x in enumerate(np.linspace(lo+.21,hi-.21,count+1)):
        near=k in (0,count)
        a=ring(-.96,4.33,3.02,.88)
        b=ring(-.829,4.08 if heavy else 4.12,2.83,.81)
        d=.097 if near else .065
        start,end=section(r,x-d,b),section(r,x+d,b)
        colors=[rim if near else iron,dark,rust,iron,rim,iron,rim,iron]
        bridge(m,start,end,colors)
        bridge(m,section(r,x-d,a),start,[rim if near else rust])
        bridge(m,end,section(r,x+d,a),[rust])
    for x,sign in [(lo,-1),(hi,1)]:
        for side in (-1,1):
            for h in [.15,1.49,2.83]:
                at=r.world([x+sign*.022,h,side*3.305])
                m.box(at,.13,.126,.134,brass if heavy else chalk,r.f-[0,r.f[1],0],.88)
        # A number of small enamel blocks marks the pipe sequence.
        for j in range(1+r.i%4):
            z=(j-(r.i%4)*.5)*.295
            at=r.world([x+sign*.02,4.57,z])
            m.box(at,.122,.259,.165,chalk if j else rim,r.f-[0,r.f[1],0])
brass='eda64b'

def rewrite(m):
    a=m.a
    t=m.t
    if m.quads:
        a=np.vstack([a]+m.quads)
        t=np.vstack([t,np.array(m.idx,dtype='<u4')])
    # Discard only unreferenced vertices, preserving the order of the rest.
    keep=np.unique(t)
    order=np.zeros(len(a),dtype='<u4')
    order[keep]=np.arange(len(keep))
    a=a[keep]
    t=order[t]
    assert t.max()<np.iinfo(m.dtype).max and np.isfinite(a[:,:6]).all()
    b=m.raw
    for key,val in [(b'm_VertexCount',len(a)),(b'vertexCount',len(a)),(b'indexCount',t.size),(b'm_DataSize',a.nbytes)]:
        b=replace(b,key,str(val).encode())
    b=replace(b,b'_typelessdata',a.tobytes().hex().encode())
    b=replace(b,b'm_IndexBuffer',t.astype(m.dtype).tobytes().hex().encode())
    lo,hi=a[:,:3].min(0).astype(float),a[:,:3].max(0).astype(float)
    for key,values in [(b'Center',(lo+hi)/2),(b'Extent',(hi-lo)/2+.00025)]:
        vec=(', '.join(f'{k}: {val:.10g}' for k,val in zip('xyz',values))).encode()
        b,n=re.subn(rb'(m_'+key+rb': \{)[^}]+',lambda m:m[1]+vec,b)
        assert n==2
    return b,a,t

def fit(name,m):
    changed={}
    extra=[]
    original_count=len(m.t)
    for i,r in roads.items():
        for j,inner,frags in intersect(m,r):
            # Refuse an unlined notch even for a small grazing cut.
            assert any(lo<min(v[0] for v in inner) and hi>max(v[0] for v in inner)
                       for spans in cases.values() for index,lo,hi in spans if i==index)
            assert j not in changed
            changed[j]=True
            src=m.a[m.t[j]]
            assert np.all(src[:,3:].copy().view('u4')==src[0,3:].copy().view('u4'))
            original=r.local(src[:,:3])
            assert abs(area(original)-area(inner)-sum(map(area,frags)))<.00002
            for fragment in frags:
                corners=r.world(fragment).astype('<f4')
                for k in range(2,len(corners)):
                    tri=corners[[0,k-1,k]]
                    if area(tri.astype(float))<.000001:continue
                    attr=src.copy()
                    attr[:,:3]=tri
                    extra.append(attr)
    assert changed and len(extra)>0
    m.t=np.delete(m.t,sorted(changed),axis=0)
    m.t=np.vstack([m.t,np.arange(len(m.a),len(m.a)+3*len(extra),dtype='<u4').reshape(-1,3)])
    m.a=np.vstack([m.a]+extra)
    m.v=m.a[:,:3]
    for i,start,finish in cases[name.removesuffix('col')]:
        casing(m,roads[i],start,finish,name.endswith('col'))
    raw,a,t=rewrite(m)
    print(name,'cut',len(changed),'triangles',original_count,'->',len(t),'vertices',len(a))
    # A second independent clearance check uses a wider envelope than the
    # three lane walks, while excluding the walls of the fitted casing.
    m.t=t
    m.v=a[:,:3]
    for r in roads.values():
        lo,hi=r.lo,r.hi
        r.lo=np.array([4,-.25,-2.65])
        r.hi=np.array([r.length-4,3.3,2.65])
        assert not list(intersect(m,r)),(name,r.i)
        r.lo=lo
        r.hi=hi
    with (out/('portal-'+name+'.bin')).open('wb') as f:
        dump(f,1,m.v,m.t)
    return raw

if __name__=='__main__':
    if '--survey' in sys.argv:review()
    else:
        edits={}
        for name,path in targets.items():
            m=Body(path)
            edits[path]=(m.raw,fit(name,m))
        if '--apply' in sys.argv:
            assert all(p.read_bytes()==a for p,(a,b) in edits.items())
            for p,(a,b) in edits.items():p.write_bytes(b)

