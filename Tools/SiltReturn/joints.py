"""Seating against mesh triangles and millimetre steps across both joins."""
from survey import *
def load(stem):
    with (home/(stem+'.bin')).open('rb') as f:
        n,r,c=struct.unpack('<iii',f.read(12))
        p=np.frombuffer(f.read(16*n),'<f4').reshape(-1,4)[:,:3]
        tri=p[np.frombuffer(f.read(),'<i4').reshape(-1,3)]
    return tri,tri[:c//3]
ramp,shoe=load('Silt')
lip,_=load('Lip')
bed=get('First Soil/Soil Pontoons')
walk=get('First Soil/Soil Home past the roots')
dock=latest('Wash Caisson')
def seam(v,o,d,t,w):
    a,b=v.min(1),v.max(1)
    count=0;maximum=0
    for l in np.linspace(-w,w,19):
        prev=None
        for s in np.arange(-.058,.059,.001):
            x,y,z=o+d*s+t*l
            keep=(a[:,0]<=x)&(b[:,0]>=x)&(a[:,2]<=z)&(b[:,2]>=z)
            choices=floor(v[keep],x,z)
            q=choices[np.abs(choices-y)<.065]
            assert len(q),(x,y,z)
            h=q.max()
            if prev is not None:maximum=max(maximum,abs(h-prev))
            count+=1;prev=h
    return count,maximum
x,y,z=np.eye(3)
values=[]
for name,v,o,d,t,w in [('Settling slip',np.vstack([shoe,walk]),[701.644043,.62,-594.34],z,x,1.08),('Sounding stool',np.vstack([lip,dock]),[996,.329,-1442.99],x,z,.99)]:
    count,m=seam(v,o,d,t,w)
    values.append([name,count,round(1000*m,3)])
    print(values[-1])
    assert m<.035
for j in (6,9):
    _,sz,sx,sy,w=np.loadtxt(home/'Stations.tsv')[j]
    for sign in (-1,1):
        px=sx+sign*1.02
        b=floor(bed,px,sz)
        p=floor(shoe,px,sz)
        assert p.min() < b.max() < p.max()
        print('Bearing at',px,sz,p.min(),b.max())
with open(home/'Joins.tsv','w',newline='') as file:csv.writer(file,delimiter='\t').writerows(values)
