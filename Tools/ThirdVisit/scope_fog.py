"""Construct an isolated scene blob for the reservoir checkpoint from the prior Git tree."""
from pathlib import Path
import re, subprocess, csv, collections, hashlib, sys
O=Path('Tools/ThirdVisit/Output')
scene='Assets/Scenes/Keelhouse.unity'
base=sys.argv[1] if len(sys.argv)>1 else '6ebd8d39'
def parts(d):
 blocks=re.split(rb'(?m)(?=^--- !u!)',d)
 out={k.partition(b'\n')[0]:k for k in blocks}
 assert len(blocks)==len(out)
 return out
before=(O/'FathomBackup/Keelhouse.unity').read_bytes()
assert hashlib.sha256(before).hexdigest()=='d9328c92b3b1de5cad51894f564d2e55e22a25f882bc80722ea6fcf2282a75d2'
prior=parts(subprocess.check_output(['git','show',base+':'+scene]))
a,b=parts(before),parts(Path(scene).read_bytes())
assert prior.keys()==a.keys()==b.keys()
fog=b'--- !u!1001 &1648505890'
desc=b'--- !u!114 &7111575897785925491'
old=b'd453a612fbee472293c7b0988266cbd1'
new=b'bcaac0cf42af88f41adf46279ffe1c67'
assert {k for k in a if a[k]!=b[k]}=={fog,desc}
assert a[fog]==prior[fog] and b[fog].count(new)==3 and old not in b[fog]
assert a[desc].count(old)==prior[desc].count(old)==1 and a[desc].replace(old,new)==b[desc]
out=b''.join(b[k] if k==fog else prior[k].replace(old,new) if k==desc else prior[k] for k in prior)
scoped=parts(out)
assert {k for k in prior if scoped[k]!=prior[k]}=={fog,desc}
assert out.count(new)==4 and old not in out
(O/'FathomScoped.unity').write_bytes(out)
print('Blocks',len(scoped),'excluded unrelated changes',sum(a[k]!=prior[k] for k in prior))

