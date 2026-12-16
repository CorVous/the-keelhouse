from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Earshot/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','322687b7:'+scene))
import gzip
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
fog=(1001,1648505890)
print('existing',len(syncs),collections.Counter(k[0]for k in syncs))
for k in syncs-{fog}:assert k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]
live=split((folder/'Live.unity').read_bytes())
assert live.keys()==before.keys()
normal={k for k in live if live[k]!=before[k]}
before=live
delta={k for k in before if after.get(k)!=before[k]}
new=after.keys()-before.keys()
print('delta',collections.Counter(k[0]for k in delta),'new',collections.Counter(k[0] for k in new))

assert not new and not normal and delta=={(4,89171000000003051),(4,1980532533),(4,799815893),(82,1980532534),(82,799815894)}
for k in delta:
 field=b'm_LocalPosition:' if k[0]==4 else b'MaxDistance:'
 strip=lambda v:re.sub(b'(?m)^  '+field+b'.*$',b'',v)
 assert strip(before[k])==strip(after[k])
assert b'  MaxDistance: 30\n' in after[82,1980532534]
assert b'  MaxDistance: 34\n' in after[82,799815894]
assert len((folder/'After.tsv').read_text().splitlines())==3
files=set()
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
