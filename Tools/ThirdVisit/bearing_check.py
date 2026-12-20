"""Locate the actual bearing surfaces beyond each adjusted cap centre."""
from gallery_fit import *
from pathlib import Path
def intercept(verts,p,r):
    a,b,c=verts.transpose(1,0,2)
    e=b-a;f=c-a
    h=np.cross(r,f);z=p-a;q=np.cross(z,e)
    dot=lambda x,y:(x*y).sum(1)
    det=dot(e,h)
    with np.errstate(invalid='ignore',divide='ignore'):
        u=dot(z,h)/det;v=dot(q,r)/det;d=dot(q,f)/det
    return d[(abs(det)>1e-9)&(u>=-.0001)&(v>=-.0001)&(u+v<=1.0001)&(d>.001)]
out=[]
for row in (o.parent/'GalleryAll/JointRules/Test.tsv').read_text().splitlines():
    key,n,*_=row.split('\t')
    if int(n)==0:continue
    v=read(key);xyz=shape(v);color=v['rgba'][:,0];norm,_=facing(xyz)
    changes=np.loadtxt(o.parent/'GalleryAll/JointRules'/(key+'.tsv'),ndmin=2)
    lookup=np.zeros(v['id'].max()+1,int)
    lookup[changes[:,0].astype(int)]=changes[:,1]
    which=lookup[v['id']]
    cap=(which>0).all(1)
    for k in [2,3,4]:
        # Each fan has one common centre. Group in the physical frame rather
        # than assuming a particular vertex index or fixed triangle stride.
        if k==2:capface=(norm[:,1]<-.9999)
        elif k==3:capface=(abs(norm[:,1])>.7)&(abs(norm[:,0])<.0001)
        else:capface=abs(norm[:,0])>.9999
        cand=np.nonzero(cap&(which[:,0]==k)&capface)[0]
        means=collections.defaultdict(list)
        for i in cand:means[tuple(np.round(xyz[i,0],4))].append(i)
        for ids in means.values():
            if len(ids)<4:continue
            i=ids[0];pt=xyz[i,0];r=norm[i]
            filt=np.isin(color[:,0],[158,222] if k==3 else [40])&(norm@r>.999)
            dist=intercept(xyz[filt],pt,r)
            expected={2:.0365,3:.024,4:.085}[k]
            err=min(abs(dist-expected),default=100)
            out.append([key,k,i,len(ids),*pt,expected,err])
d=collections.Counter(r[1] for r in out)
bad=[r for r in out if r[-1]>.0002]
print(d,'missing',len(bad),bad[:2])
assert d=={2:60,3:540,4:240} and not bad
(o/'Bearings.tsv').write_text('mesh\tpart\tface\tsides\tx\ty\tz\tdepth\terror\n'+''.join('\t'.join(map(str,r))+'\n' for r in out),encoding='utf8')

