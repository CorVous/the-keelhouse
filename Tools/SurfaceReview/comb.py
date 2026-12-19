"""Fit the upstream reed between the three laid lines and the downstream saddle around the braid."""
from frame_mesh import Mesh,save,np
import sys
def part(m,a,b):
    ids=np.unique(m.t[a:b])
    assert len(ids)>0
    assert not np.intersect1d(ids,np.concatenate((m.t[:a],m.t[b:]))).size
    return ids

def fit(m,u,k,low,high):
    v=m.old[u,k].astype(float)
    m.v[u,k]=low+(high-low)*(v-v.min())/np.ptp(v)
def comb(i,far):
    m=Mesh(i)
    skip,step,n=(32,88,8) if far else (64,160,16)
    count,rem=divmod(len(m.t)-skip,step)
    assert not rem and count in (24,31)
    for a in range(skip,len(m.t),step):
        first=a+step-n*6
        u=part(m,first,first+n)
        x=m.v[u,0].mean()
        braid=x>766
        assert abs(m.v[u,2].mean()+2527.774)<.001
        plane=575+(.961 if braid else .992)
        fit(m,u,1,plane-.122,plane)
        for j in range(-2,3):
            u=part(m,first+(j+3)*n,first+(j+4)*n)
            assert abs(m.v[u,2].mean()+2527.774-.121*j)<.001
            if j==0: # recessed latch underneath the crossbar
                fit(m,u,1,plane-.206,plane-.095)
                fit(m,u,2,-2527.824,-2527.724)
                continue
            z=(1 if j>0 else -1)*((.122 if braid else .059) if abs(j)==1 else (.241 if braid else .192))
            w=.006 if not braid and abs(j)==1 else .017
            fit(m,u,1,plane-.015,plane+.166)
            fit(m,u,2,-2527.774+z-w,-2527.774+z+w)
            q=m.v[u,2].astype(float)+2527.774
            for center in ([0] if braid else [-.118,0,.118]):
                assert np.min(abs(q-center))>(.092 if braid else .05)
    assert m.finish()
    print(m.path.name,count)
def rolls(i,far):
    m=Mesh(i)
    step,a,b=(108,72,84) if far else (376,264,280)
    assert len(m.t)==2*step
    for j in range(2):
        u=part(m,j*step+a,j*step+b)
        low,hi=m.v[u].min(0),m.v[u].max(0)
        assert abs(hi[2]-low[2]-1.03)<.001
        # Independent cheeks take the strut thrust above each bearing.
        fit(m,u,2,-2527.774-.47,-2527.774-.346)
        fit(m,u,1,578.205,578.345)
        m.box(np.array([(hi[0]+low[0])*.5,578.205,-2527.774+.408],float),hi[0]-low[0],.14,.124,'27363B')
    assert m.finish()
for f,ids in enumerate(((540309636,340289908,169722966,540063833),(1227699983,1556449595,474584901,1723758710))):
    for i in ids[:3]:comb(i,f)
    rolls(ids[3],f)
save('--apply' in sys.argv)
