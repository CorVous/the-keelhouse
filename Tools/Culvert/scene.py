from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Culvert/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','7dd02b60:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={33:4,64:3}
assert not new and len(syncs)==82 and not delta.intersection(syncs)
asset='Assets/Nightjar/Keelhouse/Evenfall/Culvert.asset'
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
for k in delta:
 assert re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k]) and guid in after[k]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==5
files={asset,asset+'.meta','Assets/Nightjar/BasinAir.cginc'}
# The installation sizes piles against the old shelf. Remeasure the new
# shelf on readback. Only the silt heights within the cut may change.
def toes(stage):
 return {(float(x),float(z)):(float(y),float(t)) for x,z,y,t in (row.split() for row in (folder/(stage+'Piles.tsv')).read_text(encoding='utf-8-sig').splitlines())}
p=toes('Preview')
assert len(p)==40 and p==toes('Save')
s=toes('Saved')
assert p.keys()==s.keys()
for (x,z),(y,t) in s.items():
 orig,expected=p[(x,z)]
 assert expected==t and y-t>=.8
 assert orig==y or (252<=z<=439 and y<orig)
assert sum(t<-37 for y,t in s.values())==12
for ext in ('Bed','Motion'):
 assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Preview','Save','Saved')})==1
dir=Path('Assets/Nightjar/Keelhouse/Tide')
for title in ['KeelTide','KeelWash']:
 a=dir/(title+'.asset')
 program=Path('Assets/SerializedUdonPrograms')/(re.search(r'^guid: ([a-f0-9]+)',Path(str(a)+'.meta').read_text(),re.M)[1]+'.asset')
 binary=gzip.decompress(bytes.fromhex(re.search(r'serializedProgramCompressedBytes: ([a-f0-9]+)',program.read_text())[1])).replace(b'\0',b'')
 print(title,str(program),len(binary),b'InDryGallery' in binary)
 assert b'InDryGallery' in binary
 for sc in ['Keelhouse','Keelhouse Trials']:
  doc=Path('Assets/Scenes',sc+'.unity').read_bytes()
  for p in (a,a.with_suffix('.cs'),program):
   guid=re.search(rb'guid: (\w+)',Path(str(p)+'.meta').read_bytes())[1]
   assert doc.count(guid)==1
 files.update(map(str,[a.with_suffix('.cs').as_posix(),program.as_posix()]))
print('Two live programs linked in both scenes, seven mesh bindings and matching route tests')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
