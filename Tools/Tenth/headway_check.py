from pathlib import Path
import sys,collections,hashlib,re
sys.path.insert(0,'Tools')
from Range.verify import split,git
scene='Assets/Scenes/Keelhouse.unity'
snap=Path("Tools/Tenth/Output/Shelf/Headway.unity").read_bytes()
assert hashlib.sha256(snap).hexdigest()=="82ddfe6745ed42040cfda3f14e58653c4cbba39d0fdc6f1f597cc51e6134c9ea"
pre=split(snap)
post=split(Path(scene).read_bytes())
assert list(pre)==list(post)
delta={k for k in pre if pre[k]!=post[k]}
print('New differences',collections.Counter(k[0] for k in delta),len(delta))
driver=(114,1164375803)
descriptor=(114,7111575897785925491)
assert delta=={driver,descriptor}
assert pre[driver].replace(b'_syncMethod: 0',b'_syncMethod: 1')==post[driver]
pair=b'  - gameObject: {fileID: 1164375802}\n    ID: 467\n    SerializedTypeNames:\n    - VRC.Udon.UdonBehaviour\n'
def canonical(x):
 d=x.split(b'  DynamicMaterials:\n')
 assert len(d)==2
 lines=d[1].splitlines(keepends=True)
 n=0
 while n<len(lines) and lines[n].startswith(b'  - {fileID:'):n+=1
 assert n>100
 return d[0],sorted(lines[:n]),lines[n:]
assert pair in post[descriptor]
assert canonical(pre[descriptor])==canonical(post[descriptor].replace(pair,b''))
print('Only Udon sync, new ID 467 and material order changed')
