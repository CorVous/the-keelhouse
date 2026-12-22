"""Generate a double-sided enamel index correction for the built, reduced gallery models."""
import sys,collections,itertools,hashlib,struct
import numpy as np
from gallery_pairs import o,read,close,facing
import base64

def cross(a,b):return a[0]*b[1]-a[1]*b[0]
def split(polygon,a,b):
    left=[];right=[]
    prev=polygon[-1]
    d0=cross(b-a,prev-a)
    for p in polygon:
        d=cross(b-a,p-a)
        if (d<0<d0 or d0<0<d):
            v=prev+(p-prev)*(d0/(d0-d))
            left.append(v);right.append(v)
        if d>=0:left.append(p)
        if d<=0:right.append(p)
        prev=p;d0=d
    return left,right
def size(p):
    return abs(sum(cross(p[i]-p[0],p[i+1]-p[0]) for i in range(1,len(p)-1)))*.5
def subtract(poly,q):
    if cross(q[1]-q[0],q[2]-q[0])<0:q=q[::-1]
    for i in range(3):
        poly,part=split(poly,q[i-1],q[i])
        if size(part)>1e-13:yield part
        if size(poly)<1e-13:return
def remaining(tri,blockers):
    stack=[list(tri)]
    for q in blockers:
        stack=[p for original in stack for p in subtract(original,q)]
        if not stack:break
    return sum(map(size,stack))

def reduce(v):
    xyz=v['pos'].astype(float)
    normals,area=facing(xyz)
    conflicts=close(xyz,xyz,True)
    graph=collections.defaultdict(set)
    for i,j in conflicts:
        graph[i].add(j);graph[j].add(i)
    deleted=set();worst=0
    for i in sorted(graph,key=lambda a:(area[a],a)):
        blockers=sorted(graph[i]-deleted)
        if not blockers:continue
        axis=int(np.argmax(abs(normals[i])))
        # Plane separation along the projection axis is affine. Its maximum
        # over the common footprint is bounded by the smaller of the maxima
        # over each complete triangle, even for two different sized panels.
        def bound(j):
            a=abs((xyz[i]-xyz[j,0])@normals[j]).max()/abs(normals[j,axis])
            b=abs((xyz[j]-xyz[i,0])@normals[i]).max()/abs(normals[i,axis])
            return min(a,b)
        if max(map(bound,blockers))>.00055:continue
        tri=np.delete(xyz[i],axis,1)
        r=remaining(tri,np.delete(xyz[blockers],axis,2))
        if r<=1e-10:
            deleted.add(i);worst=max(r,worst)
    # Check against final coverage. A later deletion must not reopen a seam.
    for i in deleted:
        blockers=sorted(graph[i]-deleted)
        axis=int(np.argmax(abs(normals[i])))
        r=remaining(np.delete(xyz[i],axis,1),np.delete(xyz[blockers],axis,2))
        assert r<=1e-10,(i,r)
    left=[(i,j) for i,j in conflicts if not {i,j}&deleted]
    return deleted,worst,len(conflicts),left

if __name__=='__main__':
    totals=collections.Counter()
    records=[]
    report=['key\tcount\tpairs\tdrop\tleft\tworst']
    import pathlib
    for line in (o/'Roster.tsv').read_text().splitlines():
        key=line.split('\t')[0]
        v=read(key)
        gone,worst,count,left=reduce(v)
        totals.update(initial=len(v),drop=len(gone),pairs=count,left=len(left))
        original=np.zeros((v['id'].max()+1,3),'<f4')
        original[v['id']]=v['pos']
        assert np.array_equal(original[v['id']],v['pos'])
        digest=base64.b64encode(hashlib.sha256(v['pos'].astype('<f4').tobytes()+v['id'].astype('<i4').tobytes()).digest()).decode()
        records.append('\t'.join([key,digest,','.join(map(str,sorted(gone)))]))
        report.append('\t'.join(map(str,[key,len(v),count,len(gone),len(left),worst])))
        if left: print(key,len(left),left[:12])
    print(totals)
    assert len(records)==38
    (o/'FacesFinal.txt').write_text('\n'.join(records)+'\n')
    (o/'DropsFinal.tsv').write_text('\n'.join(report)+'\n')

