from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Clevis/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','2def6977:'+scene))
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

asset="Assets/Nightjar/Keelhouse/Cape/Turn irons.asset"
files={asset,asset+".meta"}
assert not normal and not new and collections.Counter(k[0] for k in delta)=={33:4,64:2}
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
pattern=rb'(?m)^  m_Mesh: \{fileID: (-?\d+), guid: (\w+), type: 2\}$'
for k in delta:
 assert re.sub(pattern,b'',before[k])==re.sub(pattern,b'',after[k])
 assert re.search(pattern,after[k])[2]==guid
assert len({re.search(pattern,after[k])[1]for k in delta})==5
assert len({(folder/(s+'.tsv')).read_bytes() for s in ('Proof','Save','Saved')})==1
rows=(folder/'Saved.tsv').read_text().splitlines()
assert len(rows)==12696 and sum(l.startswith('Lane') for l in rows)==10962
assert all(l.endswith(('Tide crossing deck','Port walk deck')) for l in rows)
assert not (folder/'Blocks.tsv').read_text().strip()
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
