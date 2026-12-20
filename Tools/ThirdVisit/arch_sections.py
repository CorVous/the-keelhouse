from pathlib import Path
import numpy as np,sys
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
def inside(segments,point):
    (x,z)=point
    line=segments[(segments[:,0,1]>z)!=(segments[:,1,1]>z)]
    a,b=line[:,0],line[:,1]
    u=a[:,0]+(b[:,0]-a[:,0])*(z-a[:,1])/(b[:,1]-a[:,1])
    return (u>x).sum()%2
trunks=[k for k in groups if k.startswith('Bloom White trunks ')]
assert len(trunks)==9
h=8.163
support=[[section(groups[k][l],h) for k in trunks] for l in range(3)]
rows=[]
def sections_inside(legs,tip):
    segments=section(legs,h)
    points=segments.reshape(-1,2)
    points=points[np.linalg.norm(points-tip,axis=1)<4.1]
    points=np.unique(points,axis=0)
    if len(points)<6:raise ValueError('No section')
    for level in support:
        nearby=[seg for seg in level if np.min(np.linalg.norm(seg.reshape(-1,2)-tip,axis=1))<15]
        yield len(points),sum(any(inside(s,v) for s in nearby) for v in points)
for line in (o/'Arches.tsv').read_text().splitlines():
    g,j,span,wide,thin,diff,count,bits=line.split('\t')
    if int(count)==12:continue
    near,far=groups['Bloom Joined branches '+g]
    a=near.reshape(-1,432,3,3)[int(j)]
    b=far.reshape(-1,120,3,3)[int(j)]
    t=a.reshape(18,12,2,3,3)
    tips=t[0,:,0,0].mean(0)[::2],t[-1,:,1,2].mean(0)[::2]
    for n,leg in enumerate((a,b)):
        for end,tip in enumerate(tips):
            for k,(size,inside_count) in enumerate(sections_inside(leg,tip)):
                if bits[n*6+end*3+k]=='0':rows.append([g,j,n,end,k,size,inside_count,float(tip[0]),float(tip[1])])
print('Secondary section tests',len(rows),'fully contained',sum(x[5]==x[6] for x in rows))
print([r for r in rows if r[5]!=r[6]][:6])
(o/'ArchesFoot.tsv').write_text(''.join('\t'.join(map(str,x))+'\n' for x in rows),encoding='utf8')

