"""Offline verification of both generated mesh streams, no Unity imports."""
import struct,sys
from pathlib import Path
from collections import defaultdict
import numpy as np
here=Path(__file__).resolve().parent
def verify(path):
    groups=0;triangles=0;problems=[]
    with path.open('rb') as f:
        def read(fmt):return struct.unpack('<'+fmt,f.read(struct.calcsize('<'+fmt)))
        for _ in range(read('i')[0]):
            label=f.read(read('B')[0]).decode()
            origin=np.array(read('fff'))
            n,k=read('ii')
            v=np.frombuffer(f.read(12*n),dtype='<f4').reshape(n,3).astype(float)
            f.read(3*n)
            t=np.frombuffer(f.read(2*k),dtype='<u2').reshape(-1,3)
            assert np.isfinite(v).all() and np.isfinite(origin).all() and t.max()<len(v)
            groups+=1;triangles+=len(t)
            p=v[t]
            e=np.roll(p,-1,axis=1)-p
            norms=np.cross(e[:,0],e[:,1])
            area=np.linalg.norm(norms,axis=1)
            assert np.all(area>1e-7)
            norms/=area[:,None]
            buckets=defaultdict(list)
            for i,u in enumerate(norms):buckets[tuple(np.rint(u*1000).astype(int))].append(i)
            lo=p.min(1);hi=p.max(1)
            for bucket in buckets.values():
                if len(bucket)==1:continue
                bucket=np.array(bucket)
                a=lo[bucket];b=hi[bucket]
                ai,bi=np.where(np.triu(((a[:,None]-b[None,:]<.0005)&(a[None,:]-b[:,None]<.0005)).all(2),1))
                for i,j in zip(bucket[ai],bucket[bi]):
                    if np.max(np.abs((p[i]-p[j,0])@norms[j]))>.0005:continue
                    axes=np.cross(np.vstack([e[i],e[j]]),norms[j])
                    axes/=np.linalg.norm(axes,axis=1)[:,None]
                    u=p[i]@axes.T;v2=p[j]@axes.T
                    if np.min(np.minimum(u.max(0),v2.max(0))-np.maximum(u.min(0),v2.min(0)))>.001:
                        problems.append((label,int(i),int(j),np.round(p[i].mean(0)+origin,4).tolist()))
        assert not f.read()
    print(path.name,groups,'groups',triangles,'triangles',len(problems),'coplanar candidates')
    for key in {q[0] for q in problems}:
        rows=[q for q in problems if q[0]==key]
        print(len(rows),*rows[0],rows[-1])
    return len(problems)
if __name__=='__main__':
    for f in [here/'Upper.bin',here.parent/'FleeceVisit'/'Fleece.bin']:
        if f.exists():verify(f)
