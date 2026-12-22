"""Read saved Keelhouse support triangles. Run python -B Tools/ShellStudio/supports.py from Nightjar."""
import re,struct,math
from pathlib import Path
root=Path('Assets/Nightjar/Keelhouse')
scene=Path('Assets/Scenes/Keelhouse.unity').read_text(encoding='utf-8-sig')
def mesh(name):
    entry=scene.split('  m_Name: '+name+'\n',1)[1].split('--- !u!1 &',1)[0]
    guid=re.search(r'm_Mesh: .*guid: (\w+)',entry)[1]
    path=next(p for d in ['Spool','Outer Works','Winnow','Lockwater','Ripple'] for p in (root/d).glob('*.asset.meta')
              if p.name in (name+'.asset.meta','Pool margins.asset.meta') and guid in p.read_text())
    data=path.with_suffix('').read_text()
    def field(key):return re.search(r'\b'+key+r': (\w+)',data)[1]
    count=int(field('m_VertexCount'))
    verts=bytes.fromhex(field('_typelessdata'))
    stride=len(verts)//count
    v=[struct.unpack_from('<fff',verts,i*stride) for i in range(count)]
    index=bytes.fromhex(field('m_IndexBuffer'))
    return v,list(struct.iter_unpack('<III' if int(field('m_IndexFormat')) else '<HHH',index))
tide=max(y for x,y,z in mesh('13  Tidal datum')[0])
print('Highest static water vertex',round(tide,4))
def check(name,points,reverse=False):
    v,idx=mesh(name)
    def hit(a,b,c,x,y,z):
        if max(abs(w[1]-y) for w in (a,b,c))>.008:return False
        if reverse:b,c=c,b
        def edge(a,b):return (b[2]-a[2])*(x-a[0])-(b[0]-a[0])*(z-a[2])
        return min(edge(a,b),edge(b,c),edge(c,a))>=-1e-6 and max(edge(a,b),edge(b,c),edge(c,a))>1e-6
    for p in points:
        assert any(hit(v[a],v[b],v[c],*p) for a,b,c in idx),(name,p)
    print(name,len(points),'points passed')
def corners(x,y,z,w,d):
    return [(x+a*w,y,z+b*d) for a in (-1,1) for b in (-1,1)]
check('Slings Far awning',corners(452,141,-1663.6,.54,1.12))
check('Slings Drafting tables',corners(427,165.83,-1444.66,1.02,.31))
check('Slings Nursery frames',corners(627,104,-966.86,1.2,.39))
houses=Path('Concepts/Keelhouse/Lace/Houses.txt').read_text().splitlines()
for i,row in enumerate(houses):
    if i%6==0:points=[]
    x,y,z=map(float,row.strip('()').split(','))
    points.append((x+.118,y,z+.415))
    if i in (0,4,14,20,11,17,33,35):
        x+=(-1)**i*3.24
        z+=(1 if i%4<2 else -1)*2.62
        points+=corners(x,y,z,.765,.362)
        print(f'{i:02d} eye {x:.3f} 3.58 {z+(-2.16 if i%4<2 else 2.16):.3f} aim {x:.3f} 3.26 {z:.3f}')
    if (i+1)%6==0:check('Wash Lace doorstep '+str(i+1),points)
check('Naku - quilts and mending room',corners(-2.584,-.0965,1.277,.315,.3885),reverse=True)
