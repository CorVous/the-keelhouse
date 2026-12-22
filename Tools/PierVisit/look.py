from sites import anchors
from pathlib import Path
exec((Path('Tools/BelowWorks/check.py')).read_text(encoding='utf-8-sig').split('entries=')[0])
cache=Path(__file__).parent/'Output'
cache.mkdir(exist_ok=True)
file=cache/'edges.npy'
if not file.exists():
    out=[]
    for k,r in enumerate(renders):
        s=sources.get(r['id'])
        if not s or 'Tidal datum' in r['path'] or 'Root air' in r['path']:continue
        t=np.array(r['matrix']).reshape(3,4)
        p=(np.array(s['lo'])+s['hi'])/2
        b=t[:,:3]@p+t[:,3]
        h=abs(t[:,:3])@(s['hi']-p)
        near=[(x,y,z) for name,x,y,z,dx,dz in anchors if abs(b[0]-x)<h[0]+5 and abs(b[2]-z)<h[2]+5 and abs(b[1]-y)<h[1]+5]
        if not near:continue
        p,i=mesh(r)
        v=p[i]
        a,b=v.min(1),v.max(1)
        keep=np.zeros(len(v),bool)
        for x,y,z in near:
            keep|=(a[:,0]<x+5)&(b[:,0]>x-5)&(a[:,2]<z+5)&(b[:,2]>z-5)&(a[:,1]<y+5)&(b[:,1]>y-5)
        if keep.any():out.append(np.c_[v[keep].reshape(-1,9),np.full(keep.sum(),k)])
    np.save(file,np.vstack(out))
raw=np.load(file)
v=raw[:,:9].reshape(-1,3,3)
lo,hi=v.min(1),v.max(1)
def intersect(a,b):
    u=np.roll(a,-1,axis=1)-a
    w=np.roll(b,-1,axis=1)-b
    axes=[np.cross(u[:,0],u[:,1]),np.cross(w[:,0],w[:,1])]
    axes.extend(np.cross(u[:,i],w[:,j]) for i in range(3) for j in range(3))
    ok=np.ones(len(a),bool)
    for f in axes:
        aa=((a-a[:,:1])*f[:,None]).sum(2)
        bb=((b-a[:,:1])*f[:,None]).sum(2)
        ok&=(aa.min(1)<=bb.max(1))&(aa.max(1)>=bb.min(1))
    return ok
total=0
report=['id\tname\ttriangles\tinboard_m\tattachment_pairs\touter_pairs\tsources']
for i,(name,x,y,z,dx,dz) in enumerate(anchors):
    base=np.array([x,y,z])
    g=np.fromfile(cache/('Over water '+name+'.bin'),'<f4').reshape(-1,3,3).astype(float)
    bounds=g.reshape(-1,3)
    assert np.isfinite(bounds).all()
    total+=len(g)
    keep=(lo<bounds.max(0)).all(1)&(hi>bounds.min(0)).all(1)
    v0=v[keep]
    pairs=[]
    for n in range(0,len(v0),256):
        l,h=lo[keep][n:n+256],hi[keep][n:n+256]
        a,b=np.where((g.min(1)[:,None]<=h).all(2)&(g.max(1)[:,None]>=l).all(2))
        b=b+n
        test=intersect(g[a],v0[b])
        pairs.extend(zip(a[test],b[test]))
    d=(g-base)@np.array([dx,0,dz])
    outer=[renders[int(raw[keep,-1][b])]['path'].split('/')[-1] for a,b in pairs if d[a].min()>.28]
    assert d.min()>(-.35 if i>=26 else -.26)
    report.append('\t'.join(map(str,[i,name,len(g),round(float(-d.min()),3),len(pairs)-len(outer),len(outer),','.join(sorted(set(outer)))])))
    if outer or not pairs:print(report[-1])
print(total,'triangles')
(cache.parent/'Checks.tsv').write_text('\n'.join(report)+'\n')
