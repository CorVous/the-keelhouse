from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/WestArc/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','8af34fa1:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={33:6,64:3} and not new
asset='Assets/Nightjar/Keelhouse/Evenfall/WestArc.asset'
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
files={asset,asset+'.meta'}
for k in delta:assert guid in after[k] and re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k])
for ext in ('Walk','Seam'):assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Final','Save','Saved')})==1
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
