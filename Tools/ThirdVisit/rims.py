"""Check whether each arch rim is enclosed by its own individual trunk loop."""
from pathlib import Path
import numpy as np, sys
from collections import defaultdict
T=Path(__file__).resolve().parent
o=T/'Output'/sys.argv[1]
mesh=np.memmap(o/'Tree.bin',dtype='<f4',mode='r').reshape(-1,3,3)
groups={}
offset=0
for line in (o/'Tree.tsv').read_text(encoding='utf-8-sig').splitlines():
    r=line.split('\t')
    n=int(r[3])
    if r[0].endswith('.0'):group=r[1]
    if not r[0].startswith('D'):groups.setdefault(group,[]).append(mesh[offset:offset+n])
    offset+=n
assert len(mesh)==offset
def loops(t,h):
    # Use original oriented edge coordinates to stitch each contour. Always
    # interpolate from bottom to top so a shared edge has one exact result.
    mask=t[:,:,1]<h
    i,j=np.nonzero(mask!=np.roll(mask,-1,axis=1))
    a,b=t[i,j].astype(float),t[i,(j+1)%3].astype(float)
    v=a[:,1]>b[:,1]
    a[v],b[v]=b[v].copy(),a[v].copy()
    p=a+(b-a)*((h-a[:,1])/(b[:,1]-a[:,1]))[:,None]
    nodes=defaultdict(list)
    for u,w in p[:,::2].reshape(-1,2,2):
        x,z=tuple(u),tuple(w)
        if x!=z:nodes[x].append(z);nodes[z].append(x)
    seen=set()
    for first in nodes:
        if first in seen:continue
        chain=[first]
        while True:
            q=chain[-1]
            seen.add(q)
            if len(nodes[q])!=2:break
            dest=nodes[q][0] if len(chain)==1 or nodes[q][0]!=chain[-2] else nodes[q][1]
            if dest in seen:
                if dest==first and len(chain)>=4:yield np.array(chain)
                break
            chain.append(dest)
def point_in(a,b,x,z):
    cross=(a[:,1]>z)!=(b[:,1]>z)
    a,b=a[cross],b[cross]
    return np.count_nonzero(a[:,0]+(b[:,0]-a[:,0])*(z-a[:,1])/(b[:,1]-a[:,1])>x)%2==1
def depth(boundary,foot):
    # An enclosed centre with no intersecting edges proves rim containment.
    a,b=boundary,np.roll(boundary,-1,axis=0)
    u,v=foot,np.roll(foot,-1,axis=0)
    c=u.mean(axis=0)
    if not point_in(a,b,*c) or not point_in(a,b,*u[0]):return -1
    def orient(r,s,t):
        d,e=s-r,t-r
        return d[...,0]*e[...,1]-d[...,1]*e[...,0]
    def side(r,s,t,w):
        return orient(r,s,t)*orient(r,s,w)<=0
    if (side(a,b,u[:,None],v[:,None])&side(u[:,None],v[:,None],a,b)).any():return -1
    def separation(x,r,s):
        d=s-r
        vec=x[:,None]-r
        w=np.clip((vec*d).sum(2)/(d*d).sum(1),0,1)
        return np.linalg.norm(vec-w[:,:,None]*d,axis=2).min()
    return min(separation(u,a,b),separation(a,u,v))
trunks=[k for k in groups if k.startswith('Bloom White trunks ')]
assert len(trunks)==9
rings=[]
for k in range(3):
    level=[]
    for g in trunks:
        for j,ring in enumerate(loops(groups[g][k],8.0)):
            level.append((g,j,ring,ring.min(0),ring.max(0)))
    rings.append(level)
print('Loops',list(map(len,rings)))
from itertools import product
rows=[]
edits=[]
def propose(feet):
    centre=feet[0].mean(axis=0)
    hull=[]
    for level in rings:
        candidates=[(float(np.linalg.norm(c.mean(0)-centre)),s,j,c) for s,j,c,lo,hi in level if np.linalg.norm(c.mean(0)-centre)<7 and len(c)>=20 and point_in(c,np.roll(c,1,axis=0),*centre)]
        dist,s,j,r=min(candidates,key=lambda x:x[0])
        assert dist<4
        hull.append((r,s,j))
    anchor=hull[0][0].mean(0)
    assert all(point_in(p,np.roll(p,1,axis=0),*anchor) for p in feet+[r for r,s,j in hull])
    # Homothety about a shared interior point leaves both silhouettes inside
    # their original footprint and places both rims inside one trunk.
    def scale(f):
        return [anchor+f*(u-anchor) for u in feet]
    def margins(feet):
        return [depth(r,p) for p in feet for r,s,j in hull]
    before=margins(feet)
    f=1.
    if min(before)<.12:
        lo,hi=0.,1.
        for it in range(12):
            mid=(lo+hi)/2
            if min(margins(scale(mid)))>.16:lo=mid
            else:hi=mid
        f=lo
    assert f>.1
    return scale(f),f,before,margins(scale(f)),hull
for g in (['21','42','63','end'] if 'all' in sys.argv else ['21']):
    parts=groups['Bloom Joined branches '+g]
    near,far=parts[0].reshape(-1,18,12,2,3,3),parts[1].reshape(-1,10,6,2,3,3)
    for j,(a,b) in enumerate(zip(near,far,strict=True)):
        for end in [0,1]:
            rims=[np.array(t[-1,:,1,2] if end else t[0,:,0,0],float) for t in (a,b)]
            assert all(np.max(abs(rim[:,1]-8))<.00002 for rim in rims)
            feet=[r[:,::2] for r in rims]
            update,f,old,new,source=propose(feet)
            if f<1:
                for tier,foot in enumerate(update):
                    for i,(x,z) in enumerate(foot):
                        edits.append([g,j,tier,end,i,*rims[tier][i],x,z])
            for k in range(6):
                jx=k%3
                rows.append([g,j,k//3,end,jx,source[jx][1],source[jx][2],round(old[k],5),round(f,5),round(new[k],5)])
print('Cases',len(rows),'already enclosed',sum(r[-3]>0 for r in rows),'minimum clearance after',min(r[-1] for r in rows),'min scale',min(r[-2] for r in rows),'tapered ends',len(edits)//18)
if 'all' in sys.argv:assert len(rows)==948
def put(key,data):
    (o/(key+'.tsv')).write_text(''.join('\t'.join(map(str,r))+'\n' for r in data),encoding='utf8')
put('Rims' if 'all' in sys.argv else 'PilotRims',[['group','index','arch','end','trunk','groupName','loop','margin','scale','after']]+rows)
put('Changes' if 'all' in sys.argv else 'PilotChanges',edits)

