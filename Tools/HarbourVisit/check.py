"""Run python -B Tools/HarbourVisit/check.py from Nightjar. No third party packages."""
import re, struct, math, csv, functools, sys
from pathlib import Path
here=Path(__file__).parent
source=(here/'HarbourVisit.cs.txt').read_text(encoding='utf-8-sig')
root=here.parents[1]
assets=root/'Assets/Nightjar/Keelhouse'
scene=(root/'Assets/Scenes/Keelhouse.unity').read_bytes()
specs={}
for name in ('Specs.tsv','Lower/Specs.tsv'):
    for row in (here.parent/'Lockwater'/name).read_text().splitlines():
        fields=row.split('\t')
        specs[fields[0]]=tuple(map(float,fields[2:5]))
@functools.lru_cache(None)
def mesh(name):
    entry=scene.index(('  m_Name: '+name+'\n').encode())
    guid=re.search(rb'm_Mesh: .*?guid: (\w+)',scene[entry:entry+8000])[1].decode()
    meta=next(f for d in ('Lockwater','Outer Works','Spool') if (f:=assets/d/(name+'.asset.meta')).exists() and guid in f.read_text())
    raw=meta.with_suffix('').read_text()
    def field(key):return re.search(r'\b'+key+r': (\w+)',raw)[1]
    n=int(field('m_VertexCount'))
    data=bytes.fromhex(field('_typelessdata'))
    stride=len(data)//n
    origin=specs.get(name,(0,0,0))
    verts=[tuple(p+q for p,q in zip(struct.unpack_from('<fff',data,i*stride),origin)) for i in range(n)]
    idx=bytes.fromhex(field('m_IndexBuffer'))
    return verts,list(struct.iter_unpack('<III' if int(field('m_IndexFormat')) else '<HHH',idx))
views=[]
count=0
def test(name,point,axis=1):
    global count
    v,idx=mesh(name)
    j,k=(axis+1)%3,(axis+2)%3
    def edge(a,b):return (a[j]-point[j])*(b[k]-point[k])-(a[k]-point[k])*(b[j]-point[j])
    for a,b,c in idx:
        if abs(v[a][axis]-point[axis])>.001 or abs(v[b][axis]-point[axis])>.001 or abs(v[c][axis]-point[axis])>.001:continue
        vals=edge(v[a],v[b]),edge(v[b],v[c]),edge(v[c],v[a])
        if abs(sum(vals))>1e-7 and (min(vals)>=-1e-6 or max(vals)<=1e-6):
            count+=1
            return
    raise AssertionError((name,point))
def view(title,eye,aim,note,fov=45):
    views.append([title,*[f'{i:.4f}' for i in (*eye,*aim)],str(fov),note])
homes=(root/'Concepts/Keelhouse/Lace/Houses.txt').read_text().splitlines()
rooms=(here.parent/'Drawleaf/Rooms.tsv').read_text().splitlines()
def notes(block):
    return {int(i):n for i,n in re.findall(r'case (\d+):.*?// (.+)',block)}
house_notes=notes(source.split('public void Court()')[0])
shop_notes=notes(source.split('public void Shops()')[1])
assert len(rooms)==len(homes)==len(house_notes)==36
for i,row in enumerate(homes):
    x,y,z=map(float,row.strip('()').split(','))
    sign=(-1)**i
    face=1 if i%4<2 else -1
    label='Lace '+f'{i:02d} '+rooms[i].split('\t')[1]
    a=x+sign*3.61
    b=z-face*2.757
    for h in (.974,1.243):test('Wash '+label+' joinery',(a,y+h,b+face*.058),2)
    view(label,(a-.3*sign,y+1.56,b+face*1.38),(a,y+1.365,b+face*.428),house_notes[i])
for title,row,x,z,s,item in re.findall(r'Shop\("([^"]+)","([^"]+)",([\d.]+)f,([\d.]+)f?,(-?1),(\d+)\)',source):
    x,z,s=float(x),float(z),int(s)
    b=z+1.387*s
    for dx in (-.041,.041):test('Vela - '+row,(x+dx,5.94,b))
    view(row+' / '+title,(x+.23,6.53,b+s*.84),(x,6.041,b),shop_notes[int(item)])
assert len(views)==46
def site(name,pt,eye,note,height=.12,w=.04,d=.04,fov=46):
    x,y,z=pt
    for u in (-w,w):
        for v in (-d,d):test(name,(x+u,y,z+v))
    view(name if 'Yamu' not in name else name+(' west' if x<5 else ' east'),eye,(x,y+height,z),note,fov)
site('Yera - handover and receiver cases',(2.2,.78,-9),(2.24,1.54,-7.64),'Two fishing birds mark the model crossing to the scarlet stalls.',.09,.51,.34,52)
site('Mero - shell trials and brush roll',(13.46,.94,44.84),(14.81,1.55,45.09),'Crank and eccentric pins lift the two unfinished wings.',.36,.231,.318,49)
site('Lantern Archive',(324.074,617.876,100.361),(323.75,618.58,101.75),'The players fitted a head and ivory flight feathers.',.36,.316,.23,49)
site('Vela - organ rack and chime testing',(59.6,6.03,56.9),(60.937,6.54,56.93),'Pitch pipes and casting samples beside the struck set.')
site('Vela - pattern cards and draw table',(7.668,10.68,72.29),(7.833,11.36,73.33),'Follow the new yarn over the guide to the crank reel.',.13,.132,.21)
site('Vela - dial bank and shift record',(43.413,1.08,75.465),(44.435,1.53,75.64),'Two colours of thread for the eleven plates.')
site('Teku - late returns',(19.392,1.038,65.78),(19.264,1.526,66.66),'Three books back after hours.')
site('Teku - night hatch',(8.025,1.05,66.263),(8.063,1.551,67.285),'An egret guards the last three dishes.')
site('Naku - family tea and oilskins',(-5.387,5.78,56.107),(-5.692,6.52,57.24),'A toy sailboat marks the empty place.')
site('Muka - house toys and shell game',(19.4775,5.7135,69.7775),(19.409,6.51,70.737),'A winged piece on the last square.')
site('Muku - flues and wash stones',(8.366,5.49,57.117),(8.44,6.51,58.288),'The ferry waits on the towel pile.',.21,.228,.145)
site('Yamu - supper and rain bells',(2.805,5.8,73.4),(2.939,6.51,72.319),'Fresh herbs for a full table.')
site('Yamu - supper and rain bells',(7.265,5.8,73.4),(7.095,6.51,72.319),'The next family has only a single stem left.')
c=math.sqrt(.75)
def heel(r,h,s):return 125+r*c-s*.5,25+h,-3250+.5*r+c*s
for s in (0,-.41,.411,.704,.997,1.29):test('Shift galley',heel(41.27,1.1,s))
view('Shift galley',heel(39.64,1.56,.49),heel(41.27,1.239,.49),'Three meals and a missing garnish. The gold bird holds the orders.',51)
assert len(views)==len(set(r[0] for r in views))==60
report='\n'.join('\t'.join(row) for row in [['site','eyeX','eyeY','eyeZ','aimX','aimY','aimZ','verticalFov','note'],*views])+'\n'
if '--views' in sys.argv:(here/'Views.tsv').write_text(report,encoding='utf8')
assert report==(here/'Views.tsv').read_text(encoding='utf8')
print(f'{len(views)} views, {count} support samples, {mesh.cache_info().currsize} saved meshes')
