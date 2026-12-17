from pathlib import Path
import re,sys,hashlib
sys.path.insert(0,'Tools')
from Range.verify import split,git
D=Path('Tools/Tenth/Output/Now')
import collections
scene='Assets/Scenes/Keelhouse.unity'
base=split(git('show','d055d215:'+scene))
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
sdk=(114,7111575897785925491)
assert hashlib.sha256((D/'Before.unity').read_bytes()).hexdigest()=='ba149f4ac31d6959ccbaaf6e7f8fc328ede8fa9819a83dd14addcea33347dbc2'

if fog in delta:
 assert fog_unchanged(after[fog])
 delta.remove(fog)
assert delta.isdisjoint(dirty)
def read(name):return [l.split('\t')for l in(D/(name+'.tsv')).read_text(encoding='utf8').splitlines()]
def levels(text):return [re.findall(rb'renderer: {fileID: (-?\d+)}',z)for z in text.split(b'  - screenRelativeHeight: ')[1:]]
def owner(t):return int(re.search(rb'm_GameObject: {fileID: (\d+)}',t)[1])
models=read('Models')
plan=read('Distant')
made=read('Built')
assert made==read('LeanCost') and len(made)==1077
assert collections.Counter(k[0] for k in added)=={1:1078,4:1078,23:1077,33:1077,205:1077}
assert all(b'm_ObjectHideFlags: 0' in after[k]for k in added)
groups={owner(after[k]):after[k]for k in added if k[0]==205}
renders={owner(after[k]):k[1]for k in added if k[0]==23}
objects={int(m[1]):k[1]for k in added if k[0]==1 and (m:=re.search(rb'm_Name: Long view (\d+)\n',after[k]))}
assert len(groups)==len(renders)==len(objects)==1077
targets=set()
for row in made:
 j=int(row[0])
 ids=[(205,int(k))for k in plan[j][4].split(',')if k!='-']
 targets.update(ids)
 dst=objects[j]
 group=groups[dst]
 assert b'  m_Enabled: 1\n'in group and b'  - screenRelativeHeight: 0\n'in group
 l=levels(group)
 expected=[models[int(i)][0].encode() for i in plan[j][5].split(',')]
 assert l[-1]==[str(renders[dst]).encode()]and l[-2]==expected
 assert len(l)==len(plan[j][3].split(','))+1
 for k in ids:
  assert b'  m_LODs: []' in after[k] and b'  m_Enabled: 0'in after[k]
  assert len(levels(before[k]))==len(l)-1
 for z in range(len(l)-2):assert l[z]==sum((levels(before[k])[z]for k in ids),[])
root=(1660057539,9223372036854775807)
anchor=[k[1]for k in added if k[0]==4 and b'  m_Father: {fileID: 0}\n'in after[k]]
assert len(anchor)==1 and after[root]==before[root]+b'  - {fileID: %d}\n'%anchor[0]
targets.add(root)
assert delta==targets,(len(delta),len(targets),list(delta^targets)[:5])
print('Verified',len(made),'levels, intact originals, no changed colliders')
def for_git():
 prefix=data[:data.index(b'--- !u!')]
 assert prefix+b''.join(after.values())==data
 return prefix+b''.join(v if k in added or k in delta else base[k]for k,v in after.items())
