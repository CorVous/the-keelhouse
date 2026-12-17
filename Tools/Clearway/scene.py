from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Clearway/Output')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','4a4d2f7e:'+scene))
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
print('prior changes',collections.Counter(k[0]for k in dirty))
added=after.keys()-before.keys()
delta={k for k in before if before[k]!=after[k] and not same(k,before[k],after[k])}
print('new',collections.Counter(k[0]for k in added),'changed',collections.Counter(k[0] for k in delta))


fog=(1001,1648505890)
def fog_unchanged(x):
 # Compare only with previously observed editor versions of this prefab.
 return b'      value: Volumetric Fog\n'in x and (x==base[fog] or hashlib.sha256(x).hexdigest()=='1e4fbe9c0009277e2b5d5ee89b21d9d798e161b53bd811cd802953de77318e1a')
assert all((k==fog and fog_unchanged(before[k])) or same(k,base[k],before[k])for k in dirty)
if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
def tab(k):return [l.split('\t') for l in (D/(k+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
filters={(33,int(r[0]))for r in tab('Changes')if r[1]=='patch'}
boxes={(65,i)for i in (89318000000000067,89318000000000045,89318000000000052)}
def obj(record):return (1,int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',record)[1]))
objects={obj(before[33,int(r[0])]) for r in tab('Guards')}
assert len(filters)==17 and len(objects)==3
assert delta==filters|boxes|objects,delta^(filters|boxes|objects)
assert delta.isdisjoint(dirty)
assert collections.Counter(k[0]for k in added)=={65:3,64:2}
assert all(b'  m_Enabled: 1' in after[k]and b'  m_IsTrigger: 0' in after[k] and obj(after[k]) in objects for k in added)
def strip(t,fields):return re.sub(rb'(?m)^  m_(?:'+fields+rb'): [^\n]+\n',b'',t)
for k in boxes|filters:
 fields=b'Mesh' if k in filters else b'Center|Size'
 assert strip(before[k],fields)==strip(after[k],fields),k
def repl(m):return b'' if int(m[1]) in {i for _,i in added}else m[0]
for k in objects:
 assert before[k]==re.sub(rb'(?m)^  - component: \{fileID: (-?\d+)\}\n',repl,after[k]),k
asset=Path('Assets/Nightjar/Keelhouse/Evenfall/Clearway.asset')
guid=re.search(rb'guid: (\w+)',Path(str(asset)+'.meta').read_bytes())[1]
assert all(guid in after[k]for k in added|filters if k[0]in(33,64))
for group in ['Walk','Motion']:
 assert (D/('Saved'+group+'.tsv')).read_bytes()==(D/('Save'+group+'.tsv')).read_bytes()
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
