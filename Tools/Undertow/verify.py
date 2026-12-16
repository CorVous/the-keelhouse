"""Compare the underwater installation to its local scene snapshot."""
from pathlib import Path
import sys,collections,csv
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Undertow/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','1762717f:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
counts=collections.Counter(k[0]for k in new)
print('Existing editor flags',len(syncs),'changed records',len(delta),list(delta)[:4],'new',counts)
assert delta=={(1660057539,9223372036854775807)}
k=next(iter(delta))
assert after[k].startswith(before[k])and len(after[k].splitlines())==len(before[k].splitlines())+1
assert counts=={1:42,4:42,33:40,23:40,205:20,64:1}
assert not (folder/'Check.tsv').read_text(encoding='utf-8-sig').strip()
assert len((folder/'Samples.tsv').read_text().splitlines())==4554
assert len(list(Path('Assets/Nightjar/Keelhouse/Lantern Brood').glob('*.asset')))==41
