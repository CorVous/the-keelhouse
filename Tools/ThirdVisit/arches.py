from pathlib import Path
import numpy as np,sys
cutoff=49 if 'full' in sys.argv else 24
T=Path('Tools/ThirdVisit')
o=T/'Output'/sys.argv[1]
idx=[s.split('\t') for s in (o/'Tree.tsv').read_text(encoding="utf-8-sig").splitlines()]
mesh=np.memmap(o/'Tree.bin',dtype='<f4',mode='r').reshape(-1,3,3)
groups={}
at=0
for r in idx:
    count=int(r[3])
    if r[0].endswith('.0'):key=r[1]
    if not r[0].startswith('D'):groups.setdefault(key,[]).append(mesh[at:at+count])
    at+=count
assert at==len(mesh)
def section(t,h):
    # Intersect horizontal plane with each triangle, yielding x/z edge pairs.
    t=t[(t[:,:,1].min(1)<h)&(t[:,:,1].max(1)>h)]
    x,y=np.nonzero((t[:,:,1]<h)!=(np.roll(t[:,:,1],-1,axis=1)<h))
    a,b=t[x,y],t[x,(y+1)%3]
    p=a+(b-a)*((h-a[:,1])/(b[:,1]-a[:,1]))[:,None]
    return p[:,::2].reshape(-1,2,2)
def crosses(u,v):
    # Segment versus triangle in both directions. Require an interior crossing
    # so touching boxes, parallel folds or an enclosed ring cannot pass.
    for a,b in ((u,v),(v,u)):
        p=a.reshape(-1,3)
        ray=np.roll(a,1,axis=1).reshape(-1,3)-p
        low,high=np.minimum(p,p+ray),np.maximum(p,p+ray)
        left,right=b.min(1),b.max(1)
        i,j=np.nonzero(((low[:,None]<=right)&(high[:,None]>=left)).all(2))
        if not len(j):continue
        e=b[j,1]-b[j,0];f=b[j,2]-b[j,0]
        w=p[i]-b[j,0]
        H=np.cross(ray[i],f);Q=np.cross(w,e)
        dot=lambda u,v:np.einsum('ij,ij->i',u,v)
        det=dot(e,H)
        with np.errstate(invalid='ignore',divide='ignore'):
            x=dot(w,H)/det;y=dot(ray[i],Q)/det;t=dot(f,Q)/det
        if ((np.abs(det)>1e-8)&(x>0)&(y>0)&(x+y<1)&(t>0)&(t<1)).any():return True
    return False
trunks=[k for k in groups if k.startswith('Bloom White trunks ')]
assert len(trunks)==9
support=[]
for l in range(3):
    t=np.concatenate([groups[k][l] for k in trunks])
    t=t[(t[:,:,1].min(1)<cutoff)&(t[:,:,1].max(1)>7.9)]
    support.append((t,t.min(1),t.max(1)))
rows=[]
for group in ['21','42','63','end'] if 'all' in sys.argv else ['21']:
    parts=groups['Bloom Joined branches '+group]
    assert len(parts)==2
    near,far=parts[0].reshape(-1,432,3,3),parts[1].reshape(-1,120,3,3)
    for j,(a,b) in enumerate(zip(near,far,strict=True)):
        tips=a.reshape(18,12,2,3,3)
        x,z=tips[0,:,0,0].mean(0)[::2],tips[-1,:,1,2].mean(0)[::2]
        span=np.linalg.norm(z-x)
        unit=(z-x)/span
        def opening(t):
            widths=[]
            for f in [.12,.30,.50,.70]:
                edges=(section(t,8+f*(a[:,:,1].max()-8))-x)@unit-span*.5
                if not edges.size or (np.prod(np.sign(edges),axis=1)<=0).any() or np.min(edges)>=0 or np.max(edges)<=0:widths.append(0)
                else:widths.append(np.min(edges[edges>0])-np.max(edges[edges<0]))
            return np.array(widths)
        wide,thin=opening(a),opening(b)
        contacts=[]
        for t in (a,b):
            for leg in (t[:len(t)//2],t[len(t)//2:]):
                leg=leg[leg[:,:,1].min(1)<cutoff].astype(float)
                left,right=leg.min((0,1)),leg.max((0,1))
                for tris,lo,hi in support:
                    pieces=tris[((lo<=right)&(hi>=left)).all(1)]
                    contacts.append(int(crosses(leg,pieces.astype(float))))
        rows.append([group,j,round(float(span),4),round(float(min(wide)),4),round(float(min(thin)),4),round(float(max(abs(thin-wide))),4),sum(contacts),''.join(map(str,contacts))])
print('count',len(rows),'open',sum(min(t[3:5])>0 for t in rows),'min width',min(t[4] for t in rows),'max change',max(t[5] for t in rows),'contacts',sum(t[6] for t in rows),'of',12*len(rows))
print([x for x in rows if x[6]<12 or min(x[3:5])==0][:4])
(o/(('ArchesFull.tsv' if cutoff==49 else 'Arches.tsv') if 'all' in sys.argv else 'Pilot.tsv')).write_text(''.join('\t'.join(map(str,x))+'\n' for x in rows),encoding='utf8')

