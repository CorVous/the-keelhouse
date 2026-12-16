from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Tarn/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','060c7a67:'+scene))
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

assert len(syncs)==81 and len(normal)==65 and not normal&delta
assert all(k[0]==114 and (b'RuntimeShadowResolution: 256' in live[k] or b'serializedPublicVariablesBytesString:' in live[k]) for k in normal)
assert {k[1] for k in delta if k[0]==4}=={872541916,2040733083}
assert {k[1] for k in delta if k[0]==33}=={1767076518,1955375977}
assert collections.Counter(k[0] for k in delta)=={4:2,33:2,1660057539:1}
assert collections.Counter(k[0] for k in new)=={4:79,1:79,33:72,23:72,205:31,64:8,82:6}
assert not live.keys()-after.keys()
files=set()
guids=set()
for suffix in ('','1','2','3'):
 asset='Assets/Nightjar/Keelhouse/Evenfall/Gills'+suffix+'.asset'
 files.update([asset,asset+'.meta'])
 guids.add(re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1])
for k in delta|new:
 if k[0] in {33,64}:
  assert any(g in after[k] for g in guids)
for ext in ('Walk','Meshes'):
 assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Proof','Save','Saved')})==1
assert len((folder/'SavedWalk.tsv').read_bytes().splitlines())==1784
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
