import collections,struct
from pathlib import Path
def read(f):
    raw=Path(f).read_bytes()
    return collections.Counter(struct.iter_unpack('<9f',raw))
a=read('Tools/Meridian/Output/Surface.bin')
b=read('Tools/Passage/Output/Joints.bin')
for name,data in [('removed',a-b),('added',b-a)]:
    print(name,data.total())
    for west in [True,False]:
        ts=[v for v in data.elements()if (v[0]<500)==west]
        print(len(ts),[(round(min(t),1),round(max(t),1))for t in [[q for v in ts for q in v[j::3]] for j in range(3)]])
