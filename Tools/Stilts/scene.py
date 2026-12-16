from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Stilts/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','0df29746:'+scene))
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
assert collections.Counter(k[0] for k in delta)=={4:1,33:8,64:4}
assert collections.Counter(k[0]for k in new)=={1:38,4:38,23:38,33:38,64:19,205:19}
assert len(syncs)==82 and not delta.intersection(syncs)
asset='Assets/Nightjar/Keelhouse/Evenfall/Stilts.asset'
guid=re.search(rb'guid: (\w+)',Path(asset+'.meta').read_bytes())[1]
parent=next(k for k in delta if k[0]==4)
record=after[parent]
for k in new:
 if k[0]==4 and b'm_Father: {fileID: %d}'%parent[1] in after[k]:
  record=record.replace(b'  - {fileID: %d}\n'%k[1],b'')
 if k[0] in (33,64):assert guid in after[k]
 if k[0]==1:assert b'm_Name: Reef profile' in after[k] or b'm_Name: Stilts - ' in after[k]
assert before[parent]==record
for k in delta-{parent}:
 assert re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k]) and guid in after[k]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==46
files={asset,asset+'.meta'}
for ext in ('Depth','Links','Lanes','Slips','Existing'):
 assert len({(folder/(stage+ext+'.tsv')).read_bytes()for stage in ('Final','Save','Saved')})==1
def table(s):return [line.split('\t')for line in (folder/('Saved'+s+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
assert len(table('Links'))==374 and all(a[-1]=='ok'for a in table('Links'))
assert len(table('Depth'))==216 and min(float(a[-1])for a in table('Depth'))>.4
assert len(table('Slips'))==12 and all(a[-1].endswith('pass')for a in table('Slips'))
assert len(table('Existing'))==715 and all(a[-1]=='ok'for a in table('Existing'))
assert all(a[-1]!='None' for a in table('Lanes'))
print('Checked',len(table('Lanes')),'lanes and all saved test sets')
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
