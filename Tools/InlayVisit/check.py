"""Use python -B Tools/InlayVisit/check.py from Nightjar."""
import math,re,struct,sys
from pathlib import Path
here=Path(__file__).parent
root=here.parents[1]
assets=root/'Assets/Nightjar/Keelhouse'
scene=(root/'Assets/Scenes/Keelhouse.unity').read_bytes()
source=(here/'InlayVisit.cs.txt').read_text(encoding='utf-8-sig')
assert '/The tide gate crossing/Tide reader' in source
views=[]
samples=0
def site(name,origin,eye,aim,note,point,dims,face=(0,1),file=None,axis=1):
    global samples
    paths=[assets/file] if file else [assets/d/(name+'.asset') for d in ('Outer Works','Winnow','Spool')]
    hits=[scene[m.start():m.start()+7000] for m in re.finditer(('  m_Name: '+name+'\n').encode(),scene)]
    def guid(p):return re.search('guid: (\\w+)',Path(str(p)+'.meta').read_text())[1].encode()
    path=next(p for p in paths if p.exists() and any(b'm_Mesh: {fileID:' in h and guid(p) in h for h in hits))
    text=path.read_text().split('  m_Name: '+name+'\n',1)[1].split('--- !u!',1)[0]
    def field(k):return re.search(r'\b'+k+r': (\w+)',text)[1]
    n=int(field('m_VertexCount'))
    data=bytes.fromhex(field('_typelessdata'))
    verts=[struct.unpack_from('<fff',data,i*(len(data)//n)) for i in range(n)]
    index=bytes.fromhex(field('m_IndexBuffer'))
    triangles=list(struct.iter_unpack('<III' if int(field('m_IndexFormat')) else '<HHH',index))
    j,k=(axis+1)%3,(axis+2)%3
    for x,y in ((-1,-1),(-1,1),(1,-1),(1,1)):
        q=list(point);q[j]+=x*dims[1];q[k]+=y*dims[0]
        def edge(a,b):return (a[j]-q[j])*(b[k]-q[k])-(a[k]-q[k])*(b[j]-q[j])
        for a,b,c in triangles:
            if max(abs(verts[i][axis]-q[axis]) for i in (a,b,c))>.001:continue
            u,v,w=verts[a],verts[b],verts[c]
            e=[edge(u,v),edge(v,w),edge(w,u)]
            if abs(sum(e))>1e-7 and (min(e)>=-1e-6 or max(e)<=1e-6):
                samples+=1;break
        else:raise AssertionError((name,q))
    fx,fz=[v/math.hypot(*face) for v in face]
    def transform(p):
        x,y,z=p
        return origin[0]+x*fz+z*fx,origin[1]+y,origin[2]+z*fz-x*fx
    views.append([name,*[f'{v:.4f}' for v in (*transform(eye),*transform(aim))],'43',note])
for i,(id,s,note) in enumerate([(1,-1,'Two bores for grading seed'),(2,-1,'Draw two strands through the guides'),(3,1,'Two stained brushes left soaking'),(4,-1,'Separate five at a time'),(4,1,'Four standards for the balance'),(5,1,'An empty slot for the last disc')]):
    x=71+15*(id-1)+3.12*s
    z=[-7,9,25,-7,9][id-1]
    site('Inlay Rack '+str(id)+(' east' if s>0 else ' west'),(x,0,z),(-1.29*s,1.39,-2.39),(-.189*s,.85,-2.609),note,(-.189*s,.705,-2.609),(.178,.141))
site('Imprint Spatfall shell table',(-42,1,0),(-2.41,1.6,4.22),(-2.49,1.186,2.928),'Return trays and pierced sorting rings',(-2.49,.9645,2.928),(1.32,.041))
site('Buttons Dry drawers and tea nook',(-163.071,64.712,-1106),(.467,1.55,9.26),(.42,1.15,10.658),'Find the fifth disc beneath its pin',(.42,.943,10.658),(.64,.154))
site('Tide reader',(1489,3.6,4556),(2.78,1.54,.35),(3.174,1.098,1.585),'The eighth compartment fits a gauge',(3.174,.968,1.585),(.088,.028),(.32,.947418),'Transit/Chain ferry.asset')
site('The receiver',(1610.078,3.821,4556.959),(.964,1.51,-1.934),(1.104,1.056,-.931),'Colour comparisons beside the notebook',(1.104,.95,-.931),(.066,.307),(math.sin(math.radians(51)),math.cos(math.radians(51))),'Transit/Chambers.asset')
site('Three transits',(1251,2.02,4610),(.524,1.44,-1.97),(0,.519,-.42),'The three colours recur on weighted strings',(0,.61,-.126),(.014,.014),(-.263,-.965),'Transit/Chambers.asset',2)
assert len(views)==11 and samples==44
report='\n'.join('\t'.join(row) for row in [['site','eyeX','eyeY','eyeZ','aimX','aimY','aimZ','verticalFov','note'],*views])+'\n'
if '--views' in sys.argv:(here/'Views.tsv').write_text(report,encoding='utf8')
assert report==(here/'Views.tsv').read_text(encoding='utf8')
print(samples,'contact points checked on',len(views),'meshes')
