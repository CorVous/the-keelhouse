from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Lamplight/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','6dc27576:'+scene))
import gzip
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
fog=(1001,1648505890)
print('existing',len(syncs),collections.Counter(k[0]for k in syncs))
for k in syncs-{fog}:assert k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]
delta={k for k in before if after.get(k)!=before[k]}
new=after.keys()-before.keys()
print('delta',collections.Counter(k[0]for k in delta),'new',collections.Counter(k[0] for k in new))

assert delta-{fog}=={(4,290951511),(4,1045201981),(4,1530518651),(114,1045201979),(114,1045201980),(114,1530518649),(114,1530518650)}
assert collections.Counter(k[0] for k in new)=={114:64,1:34,4:34,23:1,33:1}
assert not before.keys()-after.keys()
asset="Assets/Nightjar/Keelhouse/Evenfall/Lamplight.asset"
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
files={asset,asset+'.meta'}
assert all(guid in after[k] for k in new if k[0]==33)
for k in new:
 if k[0]==1:assert re.search(b'm_Name: (Guard lamp |Orchard lamp |Sounding lenses|Lamplight - )',after[k])
assert len((folder/'SavedPoint.tsv').read_bytes().splitlines())==35
assert (folder/'SavedPoint.tsv').read_bytes()==(folder/'SavePoint.tsv').read_bytes()
for n in (1045201979,1045201980):
 o=after[(114,n)]
 refs={int(num)for num in re.findall(rb'fileID: (\d+)',o)}
 assert len({i for i in refs if (114,i) in new})==32
assert b'Position: {x: 96, y: 7.58, z: -244}' in after[(114,1530518649)]
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs|{fog} else v for k,v in after.items())
