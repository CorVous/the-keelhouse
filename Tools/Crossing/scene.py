from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Crossing/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','4426731d:'+scene))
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

assert not normal and not delta.intersection(syncs)
assert delta=={(33,1151831695),(33,1684189834),(1660057539,9223372036854775807)}
assert data==(folder/'Saved.unity').read_bytes()
p='Assets/Nightjar/Keelhouse/Transit/'
files={p+n for n in ['Chain ferry.asset','Rope walk.mat','KeelCrossing.cs','KeelCrossing.asset','Crossing.shader']}
files.add('Assets/SerializedUdonPrograms/1ed801fb0121ba84cb4530bee8e6e705.asset')
files|={f+'.meta'for f in files}
guid=re.search(rb'guid: (\w+)',Path(p+'Chain ferry.asset.meta').read_bytes())[1]
for k in delta:
 if k[0]==33:
  assert guid in after[k]
  strip=lambda b:re.sub(rb'(?m)^  m_Mesh: .+$',b'',b)
  assert strip(before[k])==strip(after[k])
 else:
  assert after[k]==before[k]+b'  - {fileID: 1303582604}\n'
assert collections.Counter(k[0]for k in new)=={65:259,1:230,4:230,114:77,23:22,33:22,64:3,82:2}
assert all(guid in after[k]for k in new if k[0] in (33,64))
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==18
assert (folder/'Save-Check.txt').read_bytes()==(folder/'Final-Check.txt').read_bytes()
for phase in ('Saved','Save'):
 check=(folder/(phase+'-Check.txt')).read_text()
 assert 'Hull samples 3186' in check and check.strip().endswith('Issues 0')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
