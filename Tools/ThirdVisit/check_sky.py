"""Check projection differentials and the actual matched Unity renders."""
from pathlib import Path
from math import sqrt
import numpy as np
from PIL import Image
d=Path(__file__).parent/'Output'
def load(p):return np.asarray(Image.open(p),dtype=float)
def chart(r):return r/(1+sqrt(1-r*r))
for r in [.1,.5,.9,.98,.999]:
    k=1e-7
    ratio=chart(r)/r/((chart(r+k)-chart(r-k))/(2*k))
    assert abs(ratio-sqrt(1-r*r))<1e-7
    print('radius',r,'radial/tangential',round(ratio,5))
for m in ['Chalk','Rust','Ice']:
    before,after=([load(d/p/(m+'-'+str(j)+'.png')) for j in range(6)] for p in ('before','after'))
    for old,new in zip(before,after):
        assert new.shape==old.shape==(512,512,3)
        assert np.abs(old-new).mean()>0.2
        assert np.abs(old[:32]-new[:32]).max()<=1
    # Preserve the original strict threshold and enumerate any failures.
    # A second, independent pair is at the cape (same altitude for both eyes).
    for key,a,b in [('centre',after[4],after[0]),('near',after[4],after[5]),
                    ('cape',load(d/'after'/(m+'-6.png')),load(d/'after'/(m+'-7.png')))]:
        err=np.abs(a-b)
        print(m,key,'max',int(err.max()),'mean',round(err.mean(),6),
              'channels over one level',int((err>1).sum()),'of',err.size)
        if key=='cape':assert err.max()<=1
