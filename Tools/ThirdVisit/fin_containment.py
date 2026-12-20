"""Independent surviving-surface check using containment in the final triangle soup."""
from fin_cover import o,read,close,facing
import numpy as np
assert o.name=='FinRestored'
rows=['profile\tdeleted\tsamples\tuncovered\tmaxPlaneDistance']
steps=16
weights=np.array([[i,j,steps-i-j] for i in range(steps+1) for j in range(steps-i+1)])/steps
total=0;miss=0;worst=0
for line in (o.parent.parent/'Enamel.faces').read_text().splitlines():
    name,key,indices=line.split('\t')
    current=read(name)
    x=current['pos'].astype(float)
    n,_=facing(x)
    previous=np.fromfile(o.parent/'FinPacked'/(name+'.bin'),current.dtype).reshape(-1,3)['pos'].astype(float)
    gone=[int(i) for i in indices.split(',') if i]
    faults=0;peak=0.
    low=x.min(1);high=x.max(1)
    normal,_=facing(previous)
    for i in gone:
        tri=previous[i]
        valid=((low<tri.max(0)+.001)&(high>tri.min(0)-.001)).all(1)&(abs(n@normal[i])>.99999)
        # Intersect rays parallel to the missing face's main axis.
        drop=int(abs(normal[i]).argmax())
        probes=weights@tri
        dist=np.full(len(probes),np.inf)
        for r in np.flatnonzero(valid):
            a,b,c=x[r]
            edges=np.delete(np.stack([b-a,c-a]),drop,axis=1)
            if abs(np.linalg.det(edges))<1e-13:continue
            uv=np.delete(probes-a,drop,axis=1)@np.linalg.inv(edges)
            ok=(uv.min(axis=1)>=-1e-8)&(uv.sum(1)<=1+1e-8)
            d=abs(a[drop]+uv@np.array([b[drop]-a[drop],c[drop]-a[drop]])-probes[:,drop])
            dist[ok]=np.minimum(dist[ok],d[ok])
        faults+=int((dist>.00055001).sum())
        peak=max(peak,dist.max())
    total+=len(gone)*len(weights);miss+=faults;worst=max(worst,peak)
    rows.append('\t'.join(map(str,[name,len(gone),len(gone)*len(weights),faults,peak])))
print('covered samples',total-miss,'of',total,'maximum distance',worst)
(o/'Containment.tsv').write_text('\n'.join(rows)+'\n')
assert miss==0 and total==2064*153

