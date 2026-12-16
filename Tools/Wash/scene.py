from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Wash/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','022dad54:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))

import gzip
fog=(1001,1648505890)
parent=(4,1637521274)
assert not (before.keys()-after.keys())
assert delta=={parent,fog}
assert split((folder/'Recover.unity').read_bytes())[fog]==after[fog]
assert after[parent].replace(b'  - {fileID: 1812540495}\n',b'')==before[parent]
assert collections.Counter(k[0] for k in new)=={1:4,4:4,114:5,82:3,169:3}
assert all(before[k]==after[k]for k in syncs)
prefix='Assets/Nightjar/Keelhouse/Tide/'
program=prefix+'KeelWash.asset'
def guid(path): return re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
binary='Assets/SerializedUdonPrograms/'+guid(program).decode()+'.asset'
names=['Quay wash','Vault draft','Weather side']
files={p+ext for p in [program,binary,prefix+'KeelWash.cs']+[prefix+n+'.wav' for n in names] for ext in ('','.meta')}
raw=gzip.decompress(bytes.fromhex(re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)',Path(binary).read_text())[1])).replace(b'\0',b'')
assert all(s in raw for s in [b'cutoffFrequency',b'GetTrackingData',b'Surface',b'set_volume',b'KeelWash'])
u=after[114,1812540496]
assert guid(program) in u and guid(binary) in u
refs=list(map(int,re.findall(rb'  - {fileID: (\d+)}',u.split(b'publicVariablesUnityEngineObjects:')[1])))
assert refs==[1637521272,134364492,2006477650,474874029,134364490,2006477648,474874027]
for i,n in enumerate(names):
 src=after[82,refs[i+1]]
 filt=after[169,refs[i+4]]
 assert guid(prefix+n+'.wav') in src
 assert all(s in src for s in (b'm_PlayOnAwake: 1',b'Loop: 1',b'DopplerLevel: 0',b'Mute: 0',b'BypassEffects: 0'))
 assert re.search(rb'm_GameObject: .*',src)[0] in filt and b'm_Enabled: 1' in filt
print('Verified the saved sources, filters, water link, compiled mixer and parent')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs or k==fog else v for k,v in after.items())
