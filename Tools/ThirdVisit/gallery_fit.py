"""Fit passage gallery components in their original, unsloped frame.
DRAFT 1 is the design sample. Use full for the frozen family check.
"""
from pathlib import Path
import numpy as np,sys,collections
from gallery_pairs import read,o,close,facing
def paint(v,rgb):return (v['rgba']==rgb).all(axis=2)
def shape(v):
    x=v['pos'].astype(float);x[:,:,1]=v['uv'][:,:,2];return x
def tint(v,c):return paint(v,c).all(1)
def fit(v):
    x=shape(v)
    delta=np.zeros_like(x)
    reasons=np.zeros(x.shape[:2],int)
    counts=collections.Counter()
    select=lambda a,b: abs(a-b)<.00005
    # Each of two solid 18 mm outer aprons overlaps the middle lane
    # by 8.5 mm. Extend downward only, retaining the top and seam.
    stone=paint(v,[130,133,134,6])
    apron=stone & (abs(x[:,:,2])>=2.9099) & (x[:,:,1]>=-.0001)&(x[:,:,1]<.0181)
    top=select(x[:,:,1],.018)
    if np.sum(apron)==96 and np.sum(apron & top)==40 and np.sum(apron & select(x[:,:,1],0))==40:
        delta[apron,1]=-.014*(1-np.clip(x[apron,1]/.018,0,1))
        delta[apron&top,1]=0
        reasons[apron&~top]=1
        counts['soffit']=2
    # End-centre fans around cylindrical caps. Both cap rings must
    # sit on circles around the same axis, with first and last cap
    # centres repeated by the corresponding number of sectors.
    for code,col,sides in [(2,[222,156,68,2],[4,7]),(3,[40,64,71,0],[7]),(4,[175,73,50,0],[7])]:
        ink=tint(v,col)
        for n in sides:
            ok=ink.copy()
            for d in [1,n-1,n+1,2*n-1]:
                off=0 if d<n else n
                ok&=(np.abs(np.roll(x[:,0],-off,axis=0)-np.roll(x[:,0],-d,axis=0))<.00002).all(1)
            for k in np.flatnonzero(ok):
                start=k-2*n;end=k+2*n
                if start<0 or end>len(v) or not ink[start:end].all():continue
                a=x[k,0];b=x[k+n,0]
                span=np.linalg.norm(b-a)
                if span<.001:continue
                axis=(b-a)/span
                if code==2:
                    if not(select(a[1],.91) and 1.25<b[1]<2.1 and abs(axis[1])>.9999):continue
                    base=x[paint(v,[40,64,71,0]) & select(x[:,:,1],.9095)]
                    if not len(base) or np.min(np.linalg.norm(base[:,::2]-a[::2],axis=1))>.0001:continue
                    radius=.038;offset=(.036,0.)
                elif code==3:
                    if abs(axis[0])>.0001 or abs(axis[1])<.7 or abs(axis[2])<.1 or not(1.4<span<1.8):continue
                    radius=.038;offset=(.024,.024)
                else:
                    if abs(axis[0])<.99999 or not(5.8<span<6.8) or abs(abs(a[2])-5.66)>.001:continue
                    radius=.091;offset=(.183,.183)
                part=x[start:end]
                d=(part-a)@axis
                r=np.linalg.norm(part-a-d[:,:,None]*axis,axis=2)
                if (np.minimum(np.abs(d),np.abs(d-span))>.0001).any() or (np.minimum(r,abs(r-radius))>.00012).any() or (r<.0001).sum()!=2*n:continue
                if code==4:
                    posts=x[paint(v,[40,64,71,0]) & select(x[:,:,1],0) & select(x[:,:,2],a[2])]
                    if not all(len(posts) and np.min(abs(posts[:,0]-point))<.0005 for point in [a[0]+axis[0]*offset[0],b[0]-axis[0]*offset[1]]):continue
                assert not reasons[start:end].any()
                delta[start:end]=np.where(d<span/2,offset[0],-offset[1])[:,:,None]*axis
                reasons[start:end]=code
                counts[{2:'stem',3:'rib',4:'hinge'}[code]]+=1
    # Independent vertex ownership and triangle checks.
    iy,ix=np.where(np.linalg.norm(delta,axis=2)>1e-8)
    edits={}
    for j,k in zip(iy,ix):
        i=int(v['id'][j,k])
        row=[int(reasons[j,k]),*v['pos'][j,k].tolist(),*delta[j,k].tolist()]
        if i in edits:assert np.allclose(row,edits[i],atol=1e-6)
        edits[i]=row
    assert len(iy)==np.isin(v['id'],list(edits)).sum()
    return delta,counts,edits
def pairs(a,b,identical=False):
    n,_=facing(a);m,_=facing(b)
    candidate=close(a,b,identical)
    return [(i,j) for i,j in candidate if n[i]@m[j]>.99998]
def verify(v,delta):
    a=v['pos'].astype(float)
    changed=np.any(abs(delta)>1e-8,axis=(1,2))
    b=a+delta
    s0,area0=facing(a[changed]);s1,area1=facing(b[changed])
    assert (area1>1e-8).all() and ((s0*s1).sum(1)>.99).all()
    def conflicts(positions):
        ii=np.where(changed)[0]
        results=set()
        for i,j in pairs(positions[changed],positions):
            if ii[i]!=j:results.add(tuple(sorted((ii[i],j))))
        return results
    was=conflicts(a);now=conflicts(b)
    return was,now
def pilot():
    for tag in ['Gallery DRAFT 1','Gallery DRAFT 1 distant']:
        v=read(tag);delta,counts,edits=fit(v)
        was,now=verify(v,delta)
        print(tag,counts,len(edits),len(was),len(now),'new',len(now-was))
        remain=pairs(v['pos'].astype(float)+delta,v['pos'].astype(float)+delta,True)
        print('remaining',len(remain),collections.Counter((int(v['rgba'][i,0,0]),int(v['rgba'][j,0,0])) for i,j in remain).most_common(8))
if __name__=='__main__':pilot()
