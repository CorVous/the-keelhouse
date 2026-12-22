from pathlib import Path
import numpy as np, json, struct
data=Path(__file__).resolve().parents[1]/"SurfaceReview/Output/current"
read=lambda name:map(json.loads,(data/(name+".jsonl")).open())
renders=list(read('renderers'))
sources={i:s for s in read('source') for i in s['ids']}
buf=np.memmap(data/'source.bin',mode='r',dtype='uint8')
def mesh(r):
    offset=sources[r['id']]['offset']
    _,v,i=struct.unpack_from('<iii',buf,offset)
    xyz=np.ndarray((v,3),'<f4',buf,offset+12)
    t=np.array(r['matrix']).reshape(3,4)
    return xyz@t[:,:3].T+t[:,3],np.ndarray((i//3,3),'<i4',buf,offset+12+12*v)
entries=[(293,-3405),(1165,-3683),(1031,-1433),(2058,-796),(700,-605),(86,-17),(71,677),(636,1465),(1504,2886),(575,3278),(530,3913)]
def collect():
    out=[]
    for k,r in enumerate(renders):
        s=sources.get(r['id'])
        if not s or 'Tidal datum' in r['path']: continue
        t=np.array(r['matrix']).reshape(3,4)
        p=(np.array(s['lo'])+s['hi'])/2
        b=t[:,:3]@p+t[:,3]
        h=abs(t[:,:3])@(s['hi']-p)
        if b[1]-h[1]>-.9 or not any(abs(b[0]-x)<h[0]+65 and abs(b[2]-z)<h[2]+65 for x,z in entries):continue
        p,i=mesh(r)
        for j in range(0,len(i),40000):
            v=p[i[j:j+40000]]
            a,b=v.min(1),v.max(1)
            near=np.zeros(len(v),bool)
            for x,z in entries:near|=(a[:,0]<x+65)&(b[:,0]>x-65)&(a[:,2]<z+65)&(b[:,2]>z-65)
            v=v[near&(a[:,1]<-.9)]
            if len(v):out.append(np.c_[v.reshape(-1,9),np.full(len(v),k)])
    return np.vstack(out)
cache=Path(__file__).with_name('Output')
cache.mkdir(exist_ok=True)
file=cache/'local.npy'
if not file.exists():np.save(file,collect())
raw=np.load(file)
verts=raw[:,:9].reshape(-1,3,3)
low,high=verts.min(1),verts.max(1)
def column(x,z,w=0):
    mask=(low[:,0]<=x+w)&(high[:,0]>=x-w)&(low[:,2]<=z+w)&(high[:,2]>=z-w)
    v=verts[mask]
    def cross(a,b):return (a[:,2]-z)*(b[:,0]-x)-(a[:,0]-x)*(b[:,2]-z)
    weight=np.stack([cross(v[:,(k+1)%3],v[:,(k+2)%3]) for k in range(3)],1)
    ok=(weight.min(1)>=0)|(weight.max(1)<=0)
    ok&=abs(weight.sum(1))>1e-8
    y=(weight[ok]*v[ok,:,1]).sum(1)/weight[ok].sum(1)
    return sorted([(round(i,2),renders[int(k)]['path'].split('/')[-1]) for i,k in zip(y,raw[mask,-1][ok])],reverse=True)
import re
base=cache.parent
source=(base/'BelowWorks.cs.txt').read_text(encoding='utf-8-sig')
sites=re.findall(r'\("([^"]+)",(-?\d+),(-?\d+),(-?[\d.]+)f,(-?\d+)\)',source)
assert len(sites)==11
tide=(base.parent/'SoundingLine/Output/Tide.bin').read_bytes()
n,m=struct.unpack_from('<ii',tide)
sea=np.frombuffer(tide,dtype='<f4',offset=8+n*24).reshape(3,m,3).transpose(1,0,2)
def water(x,z):
    def side(a,b):return (a[:,2]-z)*(b[:,0]-x)-(a[:,0]-x)*(b[:,2]-z)
    within=np.stack([side(sea[:,i-1],sea[:,i]) for i in range(3)],1)
    return max(sea[(within.min(1)>=0)|(within.max(1)<=0),0,1],default=-1000)
views=[]
stats=['site\tx\tz\tbedY\tworkY\ttriangles\tclosest ground beneath return column\treturn X\treturn Z']
count=0
for i,(name,x,z,bed,y) in enumerate(sites):
    x,z,bed,y=map(float,(x,z,bed,y))
    v=np.fromfile(cache/('Divers '+name+'.bin'),'<f4').reshape(-1,3,3)
    assert np.isfinite(v).all()
    assert abs(water(x,z)+.608)<.002
    mask=(low[:,0]<=x+8)&(high[:,0]>=x-8)&(low[:,2]<=z+8)&(high[:,2]>=z-8)
    for k in set(raw[mask,-1]):
        label=renders[int(k)]['path'].split('/')[-1]
        assert any(tag in label for tag in ('Root air','Silt shelf','Forewater Shoal bed','Range 05 - Coral')),label
    def ground(a,b):return next(d for d,l in column(a,b) if 'Root air' not in l)
    assert abs(ground(x,z)-bed)<.021
    ax,az=(x+6.7,z) if i==0 else (x,z-6.7)
    assert abs(water(ax,az)+.608)<.002
    assert ((v[:,:,[0,2]]-[ax,az])**2).sum(2).min()>1
    assert (np.abs(v[:,:,[0,2]]-[x,z])<5.8).all()
    floor=ground(ax,az)
    assert floor<y-5
    height=y+(-1.32 if i in (6,7,10) else 1.2)
    look=y+(-1.85 if i in (1,6,7,10) else .65)
    def view(s,*args):
        views.append('\t'.join([f'Dive{i+1:02d}{s}']+[f'{a:g}' for a in args]))
    view('Work',ax,height,az,x,look,z,77)
    view('Float',x+3.2,-1.44,z-3.7,x,-2.42,z,62)
    view('Bed',x+2.1,bed+3.2,z-3.25,x,bed+1.5,z,56)
    count+=len(v)
    stats.append('\t'.join(map(str,[name,x,z,bed,y,len(v),float(floor),ax,az])))
(base/'Views.tsv').write_text('\n'.join(views)+'\n')
(base/'Survey.tsv').write_text('\n'.join(stats)+'\n')
print('Verified',len(sites),'rigs,',count,'triangles,',len(views),'cameras')
