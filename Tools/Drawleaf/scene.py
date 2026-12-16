from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Drawleaf/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','caf59862:'+scene))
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

asset='Assets/Nightjar/Keelhouse/Lace/Drawleaf.asset'
files={asset,asset+'.meta'}
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
assert not normal
assert collections.Counter(k[0] for k in new)=={4:19,1:19,23:18,33:18,65:18}
assert delta=={(1660057539,9223372036854775807)}
key=next(iter(delta))
root=int(after[key].splitlines()[-1].split(b'fileID: ')[1].split(b'}')[0])
assert (4,root) in new and after[key].startswith(before[key]) and after[key].count(b'fileID')==before[key].count(b'fileID')+1
for k in new:
 if k[0]==33:assert guid in after[k]
 if k[0]==1:assert b'm_Name: Drawleaf ' in after[k]
 if k[0]==4 and k[1]!=root:assert b'm_Father: {fileID: %d}'%root in after[k]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==6
assert len({(folder/(phase+'.tsv')).read_bytes()for phase in ('Turn','Save','Saved')})==1
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
