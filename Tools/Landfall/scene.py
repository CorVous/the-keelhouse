from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Landfall/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','27522697:'+scene))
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

assets=Path('Assets/Nightjar/Keelhouse/Landfall')
files={assets.as_posix()+'.meta'}
for filename in ('Weather.shader','Cape sky.mat','Front.png','Chalk.png'):
 p=assets/filename
 files.update([p.as_posix(),p.as_posix()+'.meta'])
assert all(Path(f).is_file()for f in files)
def guid(p):return re.search(rb'guid: (\w+)',Path(str(p)+'.meta').read_bytes())[1]
k=(104,2)
material=assets/'Cape sky.mat'
assert not new and not normal and delta=={k} and before.keys()==after.keys()
assert after[k]==before[k].replace(guid('Assets/Nightjar/Evening sky.mat'),guid(material))
for f in ['Front.png','Chalk.png','Weather.shader']:
 assert guid(assets/f) in material.read_bytes()
assert (assets/'Weather.shader').read_text().strip()==Path('Tools/Landfall/Weather.shader.txt').read_text().strip()
assert all(len(list((folder/x).glob('*.jpg')))==15 for x in ('Before','Compressed','Saved'))
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
