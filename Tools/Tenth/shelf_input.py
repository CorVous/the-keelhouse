from pathlib import Path
import hashlib,sys,collections,re
sys.path.insert(0,'Tools')
from Range.verify import split,git
out=Path("Tools/Tenth/Output")
folder=out/'Shelf'
folder.mkdir(exist_ok=True)
scene='Assets/Scenes/Keelhouse.unity'
snap=folder/'Before.unity'
base=split(git('show','6d80d4b0:'+scene))
src=Path(scene).read_bytes()
assert hashlib.sha256(src).hexdigest()=='c5e2ecc5971842b51d8891e68171a420fda18728c9c1e256877706a5f10a80db'
if snap.exists():assert snap.read_bytes()==src
else:snap.write_bytes(src)
pre=split(src)
assert pre.keys()==base.keys()
assert all(pre[k]==base[k]for k in pre if k[0]==205)
print('Backed up unchanged source',len(src),len(pre))
