from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Coppice/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','b12b5dd6:'+scene))
before=split((D/'Before.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys() and before.keys()<=after.keys()
def same(k,a,b):
 if k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b:
  return re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
 if k[0]==114 and b'guid: bd60f315ac85c994cabd7343747235d9' in b:
  def strip(t):
   return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',t).replace(b'  - {fileID: 2025913805}\n',b'')
  if strip(a).replace(b"  _syncMethod: 0\n",b"  _syncMethod: 1\n")==strip(b):return True
 return k[0]==114 and a.replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b

dirty=[k for k in base if base[k]!=before[k]]
print('prior changes',collections.Counter(k[0]for k in dirty),'unexplained',[k for k in dirty if not same(k,base[k],before[k])][:4])
added=after.keys()-before.keys()
delta={k for k in before if before[k]!=after[k] and not same(k,before[k],after[k])}
print('new',collections.Counter(k[0]for k in added),'changed',collections.Counter(k[0] for k in delta))

assert all(same(k,base[k],before[k]) for k in dirty)

# Preserve Unity's transient fog texture reference on disk. It predates
# installation and belongs to a separate prefab, so leave it out of Git.
fog=(1001,1648505890)
if fog in delta:
 assert b'      value: Volumetric Fog\n' in before[fog]
 assert after[fog]==split((D/'Review.unity').read_bytes())[fog]
 delta.remove(fog)
fresh=added
assert collections.Counter(k[0]for k in fresh)=={1:48,4:48,23:48,33:48,205:27}
assert collections.Counter(k[0]for k in delta)=={1:27,4:48,205:21}
assert delta.isdisjoint(dirty)
choices=[x.split('\t') for x in (D.parent/'Choices.tsv').read_text().splitlines()]
ids={(205,int(x[2]))for x in choices if x[2]!='-'}
assert ids=={k for k in delta if k[0]==205}
def strip(k,b):
 typ=205 if k[0]==1 else 4
 pattern=rb'(?m)^  - '+(rb'component: ' if k[0]==1 else b'')+rb'\{fileID: (-?\d+)\}\n'
 def repl(m):
  return b'' if (typ,int(m[1])) in added else m[0]
 return re.sub(pattern,repl,b).replace(b'm_Children: []',b'm_Children:')
for k in delta:
 if k[0]!=205:
  assert strip(k,before[k])==strip(k,after[k]),k
  continue
 head,one,two=before[k].split(b'  - screenRelativeHeight: ')
 now,a,b,c=after[k].split(b'  - screenRelativeHeight: ')
 assert (head,one)==(now,a) and float(b.splitlines()[0])>0 and float(b.splitlines()[0])<float(a.splitlines()[0])
 assert two==b"0\n"+b.split(b"\n",1)[-1]+b"  m_Enabled: 1\n"
 assert c.startswith(b'0\n') and (23,int(re.search(rb'renderer: \{fileID: (\d+)',c)[1]))in added
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Coppice.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k] for k in fresh if k[0]==33)
assert all(b'  m_Name: Coppice - ' in after[k] for k in fresh if k[0]==1)
assert all(b'  m_Enabled: 1' in after[k] for k in fresh if k[0]in(205,23))
for suffix in ('Buffers','Silhouettes'):
 assert (D/('Saved'+suffix+'.tsv')).read_bytes()==(D/('Final'+suffix+'.tsv')).read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
