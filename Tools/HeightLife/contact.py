"""Require an edge of each generated group to pierce its surveyed support."""
from probe import *
from functools import lru_cache
here=Path(__file__).parent
def read_bin(path):
 with open(path,'rb') as f:
    def read(fmt):return struct.unpack('<'+fmt,f.read(struct.calcsize('<'+fmt)))
    for _ in range(read('i')[0]):
        label=f.read(read('B')[0]).decode()
        origin=np.array(read('fff'))
        n,k=read('ii')
        v=np.frombuffer(f.read(12*n),dtype='<f4').reshape(n,3).astype(float)+origin
        f.read(3*n)
        t=np.frombuffer(f.read(2*k),dtype='<u2').reshape(-1,3)
        yield label,v[t]
@lru_cache(None)
def surface(suffix):
 name=next(k for k in r if k.endswith(suffix))
 p,t=mesh(name)
 return p[t]
def hit(p,q):
 # Vectorized Moller-Trumbore tests with triangle bounds rejection.
 q=q[((q.max(1)>p.min((0,1)))&(q.min(1)<p.max((0,1)))).all(1)]
 if not len(q):return False
 i,j=np.where(((p.max(1)[:,None]>q.min(1))&(p.min(1)[:,None]<q.max(1))).all(2))
 for a,b in [(p[i],q[j]),(q[j],p[i])]:
    v=b[:,1]-b[:,0];w=b[:,2]-b[:,0]
    dot=lambda u,v:np.einsum('ij,ij->i',u,v)
    for m in range(3):
        d=a[:,m-1]-a[:,m];h=np.cross(d,w)
        det=dot(v,h);det[abs(det)<1e-12]=np.nan
        s=a[:,m]-b[:,0];l=np.cross(s,v)
        u=dot(s,h)/det;t=dot(w,l)/det;z=dot(d,l)/det
        if ((u>=0)&(z>=0)&(u+z<=1)&(t>0)&(t<1)).any():return True
 return False
high=dict(read_bin(here.parent/'UpperVisit'/'Upper.bin'))
def support(label):
 a=label.split()
 if a[0]=='Gong':
    if a[2]=='lift':return surface('Splice Lift gates %d %d'%(-1 if a[1]=='Port' else 1,2 if a[-1]=='crown' else 1))
    return surface(' '.join(a[1:-1])+(' rim lifts' if a[-1]=='crown' else ' crossing lifts'))
 if a[0] in ['Sea','Lee']:return high[a[0]+' '+str(int(a[-1])-1)]
 if a[0]=='Cabinet':return surface('Cabinet '+a[1]+' rails')
 if a[0]=='Takeup':return surface('Splice Strand combs '+a[1])
 if a[0]=='Sample':return surface('Bridle Scale '+str(int(a[1])-1))
 if a[0]=='Wind':return surface(['Lofting floor','Wire house','The recording room'][int(a[1])]+' guard')
 return surface({'Kettle':'Swifts Stove','Hearth':'Spindle Bread ovens','Pitcher':'Spindle Drinking cistern','Market':'Spindle Produce exchange','Incoming':'Ridge Stone drawers','Stage':'Lantern Archive','Sieve':'Wash Sieve screen','Sounding':'Last sounding'}[a[0]])
failed=[]
radius=[]
for label,tri in read_bin(here/'Life.bin'):
 radius.append((np.linalg.norm(np.ptp(tri,axis=(0,1)))/2,label))
 if not hit(tri,support(label)):failed.append(label)
print(len(radius),'groups, largest half diagonal',max(radius),'unconfirmed contacts',failed)
assert not failed
rows=list(csv.DictReader((here/'Sites.tsv').open(),delimiter='\t'))
for label,tri in read_bin(here/'Life.bin'):
 group=[row for row in rows if row['Group']==label]
 assert group
 if len(group)==1:continue
 # Sites within each shared group are separated by at least 2.48 m.
 # Partition by nearest listed subject, then retest each mount.
 targets=np.array([[float(row['Target'+k]) for k in 'XYZ'] for row in group])
 nearest=np.linalg.norm(tri.mean(1)[:,None]-targets,axis=2).argmin(1)
 for j,row in enumerate(group):
    assert hit(tri[nearest==j],support(label)),row
print(len(rows),'individual support tests passed')
