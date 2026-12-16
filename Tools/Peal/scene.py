from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Peal/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','c4169f3f:'+scene))
import gzip
data=Path(scene).read_bytes()
after=split(data)
assert before.keys()==base.keys() and not (before.keys()-after.keys())
syncs={k for k in base if base[k]!=before[k]}
fog=(1001,1648505890)
assert fog in syncs and len(syncs)==81
for k in syncs-{fog}:
 assert k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]
mixer=(114,1812540496)
delta={k for k in before if after[k]!=before[k]}
assert delta=={(4,1072781466),(33,1072781470),mixer}
assert before[mixer].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==after[mixer]
syncs.add(mixer)
new=after.keys()-before.keys()
assert collections.Counter(k[0]for k in new)=={1:17,4:17,23:8,33:8,114:3,82:1,205:1}
k=(4,1072781466)
assert after[k].replace(b'  - {fileID: 1722498928}\n',b'')==before[k]
k=(33,1072781470)
assert re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k])
prefix='Assets/Nightjar/Keelhouse/Tide/'
program=prefix+'KeelPeal.asset'
def guid(path):return re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
binary='Assets/SerializedUdonPrograms/'+guid(program).decode()+'.asset'
files={p+ext for p in [program,binary,prefix+'KeelPeal.cs',prefix+'Sound bow.asset',prefix+'The bronze tide.wav']for ext in ('','.meta')}
assert data.count(guid(prefix+'Sound bow.asset'))==9
assert data.count(guid(prefix+'The bronze tide.wav'))==1
u=after[114,1722498929]
assert guid(program) in u and guid(binary) in u
raw=gzip.decompress(bytes.fromhex(re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)',Path(binary).read_text())[1])).replace(b'\0',b'')
assert all(s in raw for s in [b'timeSamples',b'localRotation',b'GetPosition',b'KeelPeal',b'tongues'])
print('Verified original colliders, one tree mesh, eight pendulums, music clip and compiled program')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
