"""Sanity tests against the surveyed opaque meshes, in Nightjar coordinates."""
from survey import *
import life
from check import verify
assert verify(home/'Life.bin')==0
for i in life.items:
    p,h=market(i)
    n=next(n for n in r if n.endswith('Lace Exchange '+trades[i]))
    a,t=mesh(n)
    v=a[np.all(np.abs(np.abs(a[:,[0,2]]-p[[0,2]])-.066)<.001,axis=1)]
    assert len(v)>=8 and v[:,1].min()<3.15 and v[:,1].max()>3.65
def ray(q,d,tri):
    a,b,c=tri.transpose(1,0,2)
    e1=b-a;e2=c-a
    v=np.cross(d,e2)
    det=np.sum(e1*v,axis=1)
    det[np.abs(det)<1e-9]=np.nan
    u=np.sum((q-a)*v,axis=1)/det
    w=np.cross(q-a,e1)
    s=(w@d)/det
    t=(w*e2).sum(1)/det
    return t[(s>=0)&(u>=0)&(s+u<=1)&(t>0)]
rows=list(csv.reader(open(home/'Sites.tsv'),delimiter='\t'))[1:]
views=np.array([row[2:8] for row in rows],float).reshape(-1,2,3)
bounds=[]
for row in rows:
    pts=np.vstack([v for col,v in life.meshes[row[0]]])
    bounds.append((pts.min(0),pts.max(0)))
    assert np.linalg.norm(np.ptp(pts,axis=0))<20
    assert (pts.min(0)>[-500,-20,-350]).all() and (pts.max(0)<[550,250,550]).all()
bounds=np.array(bounds)
for row in csv.DictReader(open(home.parent/'Visit/Output/all.tsv',encoding='utf8'),delimiter='\t'):
    n=row['path']
    if n not in r or row['mesh']=='-' or 'Horizon detail' in n or 'Gossamer' in n or n.startswith('Keelhouse - '):continue
    c,s=[np.array([float(row[k+j]) for j in 'xyz']) for k in 'cs']
    test=((views.min(1)<c+s*.5)&(views.max(1)>c-s*.5)).all(1)
    if not test.any() or (r[n]['lod'] and min(l[1] for l in r[n]['lod'])>0):continue
    p,t=mesh(n);tri=p[t];lo=tri.min(1);hi=tri.max(1)
    for j in np.where(test)[0]:
        a,b=views[j]
        near=tri[((lo<np.maximum(a,b)+.002)&(hi>np.minimum(a,b)-.002)).all(1)]
        if len(near):
            hits=ray(a,b-a,near)
            assert not len(hits) or hits.min()>=.94,(rows[j][1],n,hits.min())
print(len(rows),'views checked')

# Each fitting crosses the surface of the corresponding source mesh.
def intersects(one,other):
    lo=other.min(1);hi=other.max(1)
    for tri in one:
        candidates=other[((hi>=tri.min(0))&(lo<=tri.max(0))).all(1)]
        if not len(candidates):continue
        for j in range(3):
            t=ray(tri[j],tri[j-1]-tri[j],candidates)
            if (t<1).any():return True
    return False
fixtures={'Dye works':'Vela - indigo winches and pattern loom','Pattern wall':'Mero - pattern cupboards','Wash house':'Muku - flues and wash stones'}
for row,(a,b) in zip(rows,views):
    group,name=row[:2]
    if group.startswith('Pitch'):source='Lace Exchange '+name
    else:source=fixtures.get(group,'Bloom Seed collection')
    n=next(k for k in r if k.endswith('/'+source))
    p,t=mesh(n)
    # Isolate one assembly from each shared group.
    radius=[2,.95,1] if group.startswith('Cooler') else ([1.25,1,1] if group=='Wash house' else [.91,1.1,.96])
    made=np.array([[v[0],v[j-1],v[j]] for c,v in life.meshes[group] for j in range(2,len(v)) if (abs(v.mean(0)-b)<radius).all()])
    orig=p[t]
    orig=orig[((orig.max(1)>=made.min((0,1)))&(orig.min(1)<=made.max((0,1)))).all(1)]
    assert intersects(orig,made) or intersects(made,orig),(group,name,n)
print(len(rows),'fixture contacts checked')
