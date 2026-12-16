from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Beaconfield/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','e0d2cb99:'+scene))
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

files=set()
assert not normal
assert collections.Counter(k[0] for k in new)=={4:49,1:49,220:48}
assert delta=={(1660057539,9223372036854775807)}
key=next(iter(delta))
root=int(after[key].splitlines()[-1].split(b'fileID: ')[1].split(b'}')[0])
assert (4,root) in new and after[key].startswith(before[key]) and after[key].count(b'fileID')==before[key].count(b'fileID')+1
def ref(src,label):
 return int(re.search(label+rb': \{fileID: (-?\d+)',src)[1])
def xyz(row):
 return tuple(map(float,re.search(rb'x: (.*?), y: (.*?), z: ([^}]+)',row).groups()))
def point(p):
 return tuple(round(f,3) for f in p)
trans={ref(after[k],b'm_GameObject'):k[1] for k in new if k[0]==4}
assert b'Beaconfield - Unity light probes' in after[1,ref(after[4,root],b'm_GameObject')]
cloud=[]
for k in new:
 if k[0]!=220:continue
 t=after[4,trans[ref(after[k],b'm_GameObject')]]
 assert ref(t,b'm_Father')==root
 origin=xyz(next(s for s in t.splitlines() if b'm_LocalPosition:'in s))
 for row in after[k].splitlines():
  if row.startswith(b'  - {x: '):cloud.append(point([v+d for v,d in zip(xyz(row),origin)]))
targets=[point(map(float,L.split()[:3]))for L in (folder/'Probes.tsv').read_text().splitlines()]
assert len(cloud)==len(set(cloud))==22998 and sorted(cloud)==sorted(targets)
print('Verified all serialized points within rounding to 1 mm.')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
