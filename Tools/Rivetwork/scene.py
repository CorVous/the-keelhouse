from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Rivetwork/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','01708501:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
print('Editing flags',len(syncs),'changed',collections.Counter(k[0] for k in delta),'new',collections.Counter(k[0]for k in new))
prefix='Assets/Nightjar/Keelhouse/Swifts/'
outputs=["Caissons.mat","Piers.mat","Rivetwork.shader","Rivetwork.asset"]
files={prefix+name+end for name in outputs for end in ['','.meta']}
expected=[2,10]
assert not before.keys()-after.keys()
assert collections.Counter(k[0] for k in delta)=={23:sum(expected),4:2,33:7,64:1}
guids=[re.search(rb'guid: (\w+)',Path(prefix+name+'.meta').read_bytes())[1]for name in outputs[:len(expected)]]
for g,n in zip(guids,expected):assert data.count(g)==n
assert collections.Counter(k[0]for k in new)=={1:48,4:48,33:48,23:48,64:24,205:24}
guid=re.search(rb'guid: (\w+)',Path(prefix+'Rivetwork.asset.meta').read_bytes())[1]
assert len(set(re.findall(rb'fileID: (-?\d+), guid: '+guid,data)))==56
for k in new:
 if k[0]in (33,64):assert guid in after[k]
 if k[0]==1:assert b'm_Name: Long view' in after[k] or b'm_Name: Rivetwork - ' in after[k]
for k in delta:
 if k[0]==4:
  a=after[k]
  for j in new:
   if j[0]==4 and b'm_Father: {fileID: %d}'%k[1] in after[j]:
    a=a.replace(b'  - {fileID: %d}\n'%j[1],b'')
  assert a==before[k]
  continue
 if k[0]in(33,64):
  assert guid in after[k] and re.sub(rb'  m_Mesh: .*',b'',after[k])==re.sub(rb'  m_Mesh: .*',b'',before[k])
  continue
 a,b=before[k],after[k]
 def neutral(x):return re.sub(rb'  - \{fileID: 2100000, guid: \w+, type: 2\}',b'',x)
 assert any(g in b for g in guids)and neutral(a)==neutral(b)
assert all(before[k]==after[k]for k in syncs)
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(base[k] if k in syncs else v for k,v in after.items())
