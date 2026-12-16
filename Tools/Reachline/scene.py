from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Reachline/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','829f14cd:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={1:16,4:16}
assert collections.Counter(k[0] for k in new)=={1:16,4:16,23:16,33:16,205:16}
assert len(syncs)==82 and not delta.intersection(syncs)
asset='Assets/Nightjar/Keelhouse/Evenfall/Reachline.asset'
files={asset,asset+'.meta'}
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
for k in delta:
 kind=205 if k[0]==1 else 4
 pattern=rb'(?m)^  - component: \{fileID: (-?\d+)\}\r?\n' if k[0]==1 else rb'(?m)^  - \{fileID: (-?\d+)\}\r?\n'
 cleaned=re.sub(pattern,lambda m:b'' if (kind,int(m[1]))in new else m[0],after[k])
 assert cleaned==before[k].replace(b'm_Children: []',b'm_Children:'),k
for k in new:
 if k[0]==33:assert guid in after[k]
 if k[0]==1:assert b'm_Name: Reachline - ' in after[k]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==16
for ext in ('Buffers','Silhouettes'):
 assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Final','Save','Saved')})==1
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
