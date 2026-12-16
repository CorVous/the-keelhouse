from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Shoal/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','48760fbd:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={33:1815,4:1}
assert collections.Counter(k[0]for k in new)=={4:287,1:287,23:286,33:286,205:143,64:143}
assert len(syncs)==82 and not delta.intersection(syncs)
asset='Assets/Nightjar/Keelhouse/Evenfall/Shoal.asset'
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
for k in delta:
 if k[0]==4:
  assert after[k].replace(b'  - {fileID: 1117014634}\n',b'')==before[k]
 else:
  assert re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k]) and guid in after[k]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==322
files={asset,asset+'.meta'}|{'Assets/Nightjar/'+s for s in ['BasinAir.cginc','Keelhouse.shader','Littoral.shader','Keelhouse/Swifts/Rivetwork.shader']}
for ext in ('Lanes','Links','Bank','Feet','Existing'):
 assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Final','Save','Saved')})==1
print('Verified the three tree meshes per trunk, roots and unchanged tests')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
