from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Skerries/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','bf28bc23:'+scene))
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

assert not normal and not(before.keys()-after.keys())
assert delta=={(1660057539,9223372036854775807)}
key=next(iter(delta))
assert after[key]==before[key]+b'  - {fileID: 515007938}\n'
assert collections.Counter(k[0]for k in new)=={1:12,4:12,23:11,33:11,64:11}
dir='Assets/Nightjar/Keelhouse/Landfall/'
files={dir+n+s for n in ['Strandlines.shader','Strandlines.asset','Raised coast.mat'] for s in ('','.meta')}
files.add('Concepts/Keelhouse/Asset ledger.md')
def guid(n):
 return re.search(rb'guid: (\w+)',Path(dir+n+'.meta').read_bytes())[1]
assert guid('Strandlines.shader') in Path(dir+'Raised coast.mat').read_bytes()
links=[{},{}]
for k in new:
 row=after[k]
 if k[0] in (64,33):
  m=re.search(rb'm_Mesh: {fileID: (-?\d+), guid: (\w+)',row)
  assert m[2]==guid('Strandlines.asset')
  obj=re.search(rb'm_GameObject: {fileID: (\d+)',row)[1]
  links[k[0]==64][obj]=m[1]
 if k[0]==23:assert guid('Raised coast.mat') in row
assert links[0]==links[1] and len(set(links[0].values()))==11
assert set(links[0].values())==set(re.findall(rb'(?m)^--- !u!43 &(-?\d+)',Path(dir+'Strandlines.asset').read_bytes()))
for suffix in ['Model','Water']:
 assert (folder/('Save-'+suffix+'.tsv')).read_bytes()==(folder/('Saved-'+suffix+'.tsv')).read_bytes()
lines=(folder/'Saved-Water.tsv').read_text().splitlines()
assert len(lines)==19 and lines[-1]=='Arch channel\t344\t0'
for row in lines[:-1]:
 p,high,low,angle,step,top,miss,land=row.split('\t')
 assert float(high)>3 and float(low)<-2 and float(angle)<9 and float(step)<.08 and int(miss)==0 and int(land)>100
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
