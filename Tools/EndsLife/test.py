"""Source contact by edge vs. triangle and centre ray tests in the recorded scene."""
import sys,struct,csv
from pathlib import Path
root=Path(__file__).resolve().parent
sys.dont_write_bytecode=True
sys.path.insert(0,str(root.parent/'Visit/Output/modules'))
from survey import tri,rows,np
from functools import lru_cache

def hits(p,d,t):
    # Moller-Trumbore, finite segments.
    a,b,c=t.transpose(1,0,2)
    u=b-a;v=c-a
    h=np.cross(d,v)
    dot=lambda a,b:(a*b).sum(-1)
    det=dot(h,u)
    det[abs(det)<1e-10]=np.nan
    w=p-a;q=np.cross(w,u)
    i=dot(h,w)/det
    j=dot(q,d)/det
    k=dot(q,v)/det
    return (k>0)&(k<1)&(i>=0)&(j>=0)&(i+j<=1)
def touching(t,other):
    lo=t.min(1);hi=t.max(1)
    for q in other:
        ok=((lo<q.max(0))&(hi>q.min(0))).all(1)
        if not ok.any():continue
        r=t[ok]
        for j in range(3):
            a=r[:,j];b=r[:,j-1]
            if hits(a,b-a,q[None]).any() or hits(q[j],q[j-1]-q[j],r).any():return True
    return False
@lru_cache(12)
def load(name):
    t=tri(name)
    return t,t.min(1),t.max(1)
def subset(name,lo,hi):
    t,a,b=load(name)
    return t[((a<hi)&(b>lo)).all(1)]
surfaces={}
for r in csv.DictReader(open(root.parent/'Visit/Output/all.tsv',encoding='utf8'),delimiter='\t'):
    name=r['path']
    if name not in rows or r['mesh']=='-' or name.startswith('Keelhouse - '):continue
    o=np.array([float(r[k]) for k in 'cx cy cz'.split()]);s=np.array([float(r[k]) for k in 'sx sy sz'.split()])*.5
    surfaces[name]=(o-s,o+s)
a,b=np.array(list(surfaces.values())).transpose(1,0,2)
names=np.array(list(surfaces))
maxrad=0
with open(root/'Life.bin','rb') as f:
    n=struct.unpack('<i',f.read(4))[0]
    for v in list(csv.reader(open(root/'Sites.tsv'),delimiter='\t'))[1:]:
        name=f.read(f.read(1)[0]).decode()
        assert v[0]==name
        xx,yy,zz,nv,ni=struct.unpack('<fffii',f.read(20))
        verts=np.fromfile(f,'<f4',nv*3).reshape(-1,3)
        maxrad=max(maxrad,np.linalg.norm(verts,axis=1).max())
        f.seek(nv*3,1)
        t=verts[np.fromfile(f,'<u2',ni).reshape(-1,3)].astype(float)+[xx,yy,zz]
        lo=t.min((0,1));hi=t.max((0,1))
        eye=np.array(v[2:5],float);target=np.array(v[5:8],float)
        lower=np.minimum(eye,lo)-.03;upper=np.maximum(eye,hi)+.03
        hit=[];blocked=[]
        for candidate in names[((a<upper)&(b>lower)).all(1)]:
            r=subset(candidate,lo,hi)
            if len(r) and touching(t,r):hit.append(str(candidate))
            r=subset(candidate,lower,upper)
            if '/Air/' not in rows[candidate]['asset'] and len(r) and hits(eye,(target-eye)*.90,r).any():blocked.append(str(candidate))

        assert not blocked,(name,blocked)
        if name.startswith('Cape brake'):expected=['Cape/Cape Launch rail 0','Cape/Cape Rollers 0']
        elif name.startswith('Cape crosswind'):expected=['Cape/Cape Launch rail '+('-1' if name.endswith('02') else '1')]
        elif name.startswith('Forewater'):expected=['The Visitors Book/Forewater Pressure mullions']
        elif name.startswith('Tide room'):expected=['Last Fire/Fire Tide room']
        elif name.startswith('Moon dial'):expected=['The eight galleries/Gallery NORTH '+str(int(name[-2:])-1)]
        elif name.startswith('Keel carving'):expected=['The eight galleries/Gallery REEF '+str(int(name[-2:])-1)]
        else:
            voice=name.rsplit(' ',1)[0]
            expected=['The eleven voices/'+voice+'/'+voice+' landing']
            if name=='Flight room observation':expected.append('The lee of the Sound/Root air West 2')
        assert sorted(hit)==sorted(expected),(name,hit,expected)
    assert not f.read()
print(n,'sites checked, max radius',maxrad)
