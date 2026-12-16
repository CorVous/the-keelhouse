from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Through/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','1b6858ad:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={33:4,64:2,4:5} and not new
asset='Assets/Nightjar/Keelhouse/Evenfall/Through.asset'
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
files={asset,asset+'.meta'}
assert {k[1] for k in delta if k[0]==4}=={815903902,389081448,1914869554,1401776336,1025925025}
for k in delta:
 if k[0]==4:
  assert re.sub(rb'  m_LocalPosition: .*',b'',after[k])==re.sub(rb'  m_LocalPosition: .*',b'',before[k])
  continue
 assert guid in after[k] and re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k])
for ext in ('Walk',):assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Final','Save','Saved')})==1
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
