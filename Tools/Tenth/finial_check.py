from pathlib import Path
import hashlib,sys,collections,re
sys.path.insert(0,'Tools')
from Range.verify import split,git
out=Path("Tools/Tenth/Output")
folder=out/'Finial'
folder.mkdir(exist_ok=True)
scene='Assets/Scenes/Keelhouse.unity'
snap=folder/'Before.unity'
base=split(git('show','dca89550:'+scene))

assert hashlib.sha256(snap.read_bytes()).hexdigest()=='d2fb6bba753d9c2715c0cb7a7f9a90ca0ee749d541e31d735668630ceaa974c6'
before=split(snap.read_bytes())
data=Path(scene).read_bytes()
after=split(data)
dirty={k for k in before if before[k]!=base[k]}
delta={k for k in before if before[k]!=after[k]}
print('Prior changes',collections.Counter(k[0] for k in dirty),'new',collections.Counter(k[0] for k in delta))
assert list(before)==list(after)==list(base)
targets={(205,int(r[0])):r for r in (x.split('\t') for x in (out/'FinialGroups.tsv').read_text(encoding='utf-8-sig').splitlines())}
assert delta==targets.keys() and not dirty&delta and len(delta)==268
pattern=rb'(?m)^  m_Size: [^\n]+|^  - screenRelativeHeight: [^\n]+'
for k,(_,name,_,s0,s1,h0,h1,_) in targets.items():
 assert re.sub(pattern,b'',before[k])==re.sub(pattern,b'',after[k]),k
 for d,s,h in [(before,s0,h0),(after,s1,h1)]:
  nums=[float(v.split()[-1])for v in re.findall(pattern,d[k])]
  expected=[float(s)]+list(map(float,h.split(',')))
  assert len(nums)==len(expected) and nums[-1]==0 and all(abs(x-y)<=abs(x)*1e-6 for x,y in zip(nums,expected)),(k,nums,expected)
def for_git():
 return data[:data.index(b'--- !u!')]+b''.join(after[k] if k in targets else v for k,v in base.items())
print('Thresholds and reference sizes verified')
