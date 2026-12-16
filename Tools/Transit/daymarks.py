"""Three daymarks on outboard shoes for the rehearsal pier. Run from Nightjar."""
from pathlib import Path
from math import sin, cos, pi, hypot
import struct, re, hashlib
root=Path(__file__).resolve().parents[2]
dst=root/'Assets/Nightjar/Keelhouse/Transit'
title='Trials daymarks'
navy='122a37'
cream='fff1c4'
brass='efb452'
oxide='a13b22'
ink='171e22'
teal='187477'
v={}
idx=[]
def sub(a,b):return [x-y for x,y in zip(a,b)]
def normal(a,b,c):
    x,y,z=sub(b,a)
    l,m,n=sub(c,a)
    t=(y*n-z*m,z*l-x*n,x*m-y*l)
    size=hypot(*t)
    assert size>.000001
    return tuple(round(j/size,6) for j in t)
def face(col,*points):
    norm=normal(*points[:3])
    ids=[v.setdefault((*map(lambda x:round(x,6),p),*norm,col),len(v)) for p in points]
    for a,b in zip(ids[1:],ids[2:]):idx.extend((ids[0],a,b))
def loop(n,r,x=0,y=0,phase=0):
    return [(x+r*sin(phase+i*2*pi/n),y+r*cos(phase+i*2*pi/n))for i in range(n)]
def extrude(col,outline,back,front,plane='xy',side=None):
    def point(a,b,c):return (a,b,c) if plane=='xy' else (a,c,-b)
    f=[point(a,b,front) for a,b in outline]
    g=[point(a,b,back) for a,b in outline]
    face(col,*f)
    face(col,*reversed(g))
    for i in range(len(f)):
        face(side or col,f[i-1],g[i-1],g[i],f[i])
def box(col,x,y,z,w,h,d):
    a=w/2;b=h/2
    extrude(col,[(x-a,y+b),(x+a,y+b),(x+a,y-b),(x-a,y-b)],z+d/2,z-d/2)
def post(x,y,h,r,col):
    extrude(col,loop(12,r,x),y+h,y,'xz')
def bar(col,x,y,a,b,z,w,d):
    dx=a-x;dy=b-y
    size=hypot(dx,dy)
    u=-dy*w/size*.5;v=dx*w/size*.5
    extrude(col,[(x+u,y+v),(a+u,b+v),(a-u,b-v),(x-u,y-v)],z+d/2,z-d/2)
for j,x in enumerate((-17,0,17)):
    # Local z=0 is 0.39 m beyond the edge. Cast feet grip both faces of the deck.
    color=[teal,oxide,navy][j]
    for y in (.038,-.358):
        box(navy,x,y,-.33,.86,.076,1.14)
    box(oxide,x,-.16,-.292,.84,.32,.17)
    for k in (-1,1):
        for z in (-.75,-.525):
            extrude(brass,loop(6,.042,x+k*.328,-z),.115,.076,'xz')
        bar(teal,x+k*.298,.076,x+k*.064,.455,0,.061,.098)
    for low,hi,r,col in [(.076,.197,.19,brass),(.197,.534,.104,navy),(.534,.595,.134,brass),(.595,.826,.071,cream),(.826,1.07,.071,color),(1.07,1.14,.092,brass),(1.14,1.77,.069,ink)]:
        post(x,low,hi-low,r,col)
    # Triangle, roundel and diamond. Small tally marks identify each line.
    y=1.845
    n=[3,32,4][j]
    radius=[.86,.597,.728][j]
    for r,z,c in [(1,-.101,navy),(.92,-.12,brass),(.86,-.139,color)]:
        extrude(c,loop(n,radius*r,x,y),z+.032 if r<1 else .106,z,side=ink)
    for r,z,c in [(.281,-.148,cream),(.185,-.16,ink),(.08,-.172,brass)]:
        extrude(c,loop(20,r,x,y),z+.017,z)
    for k in (-1,1):
        for m in range(j+1):
            dx=k*(.335+m*.066)
            box(cream,x+dx,y-.104,-.15,.034,.121,.025)
    box(teal,x,.244,-.33,.442,.336,.112)
    for k in (-1,1):
        box(brass,x+k*.167,.248,-.33,.062,.344,.129)
    for k in (-1,0,1):
        box(cream,x+k*.09,.242,-.387,.047,.19,.043)
if __name__=='__main__':
    stock=(root/'Assets/Nightjar/Keelhouse/Tidewalk/Nest.asset').read_text()
    data=b''.join(struct.pack('<6f4s',*p,bytes.fromhex(c+'ff'))for *p,c in v)
    indices=struct.pack('<%dH'%len(idx),*idx)
    stock=stock.replace('m_Name: Nest','m_Name: '+title)
    def replace(k,t):
        global stock
        stock,count=re.subn(r'(?m)^( +'+k+': ).*',lambda m:m[1]+str(t),stock)
        assert count
    for k,t in [('indexCount',len(idx)),('vertexCount',len(v)),('m_VertexCount',len(v)),('m_IndexBuffer',indices.hex()),('m_DataSize',len(data)),('_typelessdata',data.hex())]:replace(k,t)
    def xyz(vals):return '{x: %.6f, y: %.6f, z: %.6f}'%tuple(vals)
    bounds=[(min(t),max(t)) for t in list(zip(*v))[:3]]
    replace('m_Center',xyz((a+b)/2 for a,b in bounds))
    replace('m_Extent',xyz((b-a)/2 for a,b in bounds))
    mesh=dst/(title+'.asset')
    meta=Path(str(mesh)+'.meta')
    guid=hashlib.sha256(('Nightjar/'+title).encode()).hexdigest()[:32]
    assert not mesh.exists() or (meta.exists() and guid in meta.read_text())
    mesh.write_bytes(stock.encode())
    if not meta.exists():
        meta.write_bytes(('fileFormatVersion: 2\nguid: '+guid+'\nNativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 4300000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n').encode())
    print(len(v),'vertices',len(idx)//3,'triangles',bounds)

