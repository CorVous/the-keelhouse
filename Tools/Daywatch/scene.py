from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Daywatch/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','7db23138:'+scene))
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
ready=split((folder/'Ready.unity').read_bytes())
assert not normal
assert ready.keys()==before.keys()
extras={k for k in before if ready[k]!=before[k]}
for k in extras:assert k[0]==114 and before[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==ready[k],k
syncs |= extras
print('SDK changed',len(extras),'combined',len(syncs))
delta={k for k in ready if after.get(k)!=ready[k]}
assert all(after[k]==ready[k] for k in syncs)
print('touched',list(delta)[:12], 'added',list(new)[:12])

assert delta=={(1660057539,9223372036854775807)}
root=next(iter(delta))
assert after[root]==ready[root]+b'  - {fileID: 1804074594}\n'
assert new=={(1,1804074591),(4,1804074594),(114,1804074592),(114,1804074593),(114,1648505893),(114,1648505896)}
assert b'Daywatch - the two hour sky' in after[1,1804074591]
u=after[114,1804074592]
proxy=after[114,1804074593]
for i,doc in [(1648505893,u),(1648505896,proxy)]:
 assert ('fileID: %d}'%i).encode() in doc and b'm_PrefabInstance: {fileID: 1648505890}' in after[114,i]
assert b'  key: {fileID: 1787983410}' in proxy
for name,count in [(b'chambers',8),(b'pools',57),(b'sources',57)]:
 group=re.search(rb'  '+name+rb':\n((?:  - .+\n)+)',proxy)[1]
 assert group.count(b'  - ')==count and b'{fileID: 0}' not in group
land='Assets/Nightjar/Keelhouse/Landfall/'
source=land+'KeelDaywatch.asset'
bound='Assets/SerializedUdonPrograms/14b7a65e88b7fbf4b8f363b8bd6d4744.asset'
def guid(path):
 return re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
assert guid(source) in u and guid(bound) in u and guid(bound) in Path(source).read_bytes()
assert guid(land+'KeelDaywatch.cs') in proxy
assert Path(bound).stat().st_size>12000
files=set((folder/'Sources.txt').read_text().splitlines())
assert len(files)==63
for p in files:
 assert Path(p).read_bytes().replace(b'\r',b'')==(folder/'Prepared'/p).read_bytes().replace(b'\r',b'')
for t in ['Hours.png','Stars.png']:
 assert guid(land+t) in Path(land+'Cape sky.mat').read_bytes()
files.update([land+'Weather.shader',land+'Cape sky.mat'])
for path in [bound,'Assets/Nightjar/Daywatch.cginc']+[land+s for s in ['KeelDaywatch.asset','KeelDaywatch.cs','Stars.png','Hours.png']]:
 files.update([path,path+'.meta'])
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
