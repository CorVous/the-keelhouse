from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Undercurrent/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','20d47e7c:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
prefix='Assets/Nightjar/Keelhouse/Skein/'
outputs=["Bed channels.mat","Drowned supports.mat","Toe field.asset","Undercurrent.shader"]
files={prefix+name+end for name in outputs for end in ['','.meta']}
expected=[1,54]
assert not new and not before.keys()-after.keys()
assert collections.Counter(k[0] for k in delta)=={23:sum(expected)}
guids=[re.search(rb'guid: (\w+)',Path(prefix+name+'.meta').read_bytes())[1]for name in outputs[:len(expected)]]
for g,n in zip(guids,expected):assert data.count(g)==n
for k in delta:
 a,b=before[k],after[k]
 def neutral(x):return re.sub(rb'  - \{fileID: 2100000, guid: \w+, type: 2\}',b'',x)
 assert any(g in b for g in guids)and neutral(a)==neutral(b)
assert all(before[k]==after[k]for k in syncs)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs else v for k,v in after.items())
