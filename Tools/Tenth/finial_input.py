from pathlib import Path
import hashlib,sys,collections,re
sys.path.insert(0,'Tools')
from Range.verify import split,git
out=Path("Tools/Tenth/Output")
folder=out/'Finial'
folder.mkdir(exist_ok=True)
scene='Assets/Scenes/Keelhouse.unity'
snap=folder/'Before.unity'
base=split(git('show','dca89550:'+scene))
src=Path(scene).read_bytes()
assert hashlib.sha256(src).hexdigest()=='d2fb6bba753d9c2715c0cb7a7f9a90ca0ee749d541e31d735668630ceaa974c6'
if snap.exists():assert snap.read_bytes()==src
else:snap.write_bytes(src)
pre=split(src)
assert pre.keys()==base.keys()
assert all(pre[k]==base[k]for k in pre if k[0]==205)
print('Backed up unchanged source',len(src),len(pre))
