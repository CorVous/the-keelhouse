"""Construct an isolated scene blob for the lift checkpoint from the prior Git tree."""
from pathlib import Path
import re, subprocess, csv, collections, hashlib, sys
O=Path('Tools/ThirdVisit/Output')
scene='Assets/Scenes/Keelhouse.unity'
base=sys.argv[1] if len(sys.argv)>1 else '24f2eaa9'
def parts(d):
 blocks=re.split(rb'(?m)(?=^--- !u!)',d)
 out={k.partition(b'\n')[0]:k for k in blocks}
 assert len(blocks)==len(out)
 return out
before=(O/'CageBackup/Keelhouse.unity').read_bytes()
assert hashlib.sha256(before).hexdigest()=='23a567b439e483973bb5700943e349d7efdbef1c67c54f73de8c55be5b9198fa'
prior=parts(subprocess.check_output(['git','show',base+':'+scene]))
a,b=parts(before),parts(Path(scene).read_bytes())
assert prior.keys()==a.keys() and a.keys()<=b.keys()
added={};screens={};owners=collections.defaultdict(list)
def key(t,idx):
 return f'--- !u!{t} &{idx}'.encode()
with (O/'CageInstall/IDs.tsv').open(encoding='utf-8-sig') as f:
 for action,idx,gid,name,center,size in csv.reader(f,delimiter='\t'):
  c,g=key(65,idx),key(1,gid)
  assert f'm_GameObject: {{fileID: {gid}}}'.encode() in b[c]
  assert f'm_Name: {name}\n'.encode() in b[g]
  assert b'm_Enabled: 1' in b[c] and b'm_IsTrigger: 0' in b[c]
  for field,expected in (('Center',center),('Size',size)):
   line=re.search('m_'+field+r': \{x: (.*?), y: (.*?), z: (.*?)\}',b[c].decode())
   assert all(abs(float(l)-float(r))<.000001 for l,r in zip(line.groups(),expected[1:-1].split(',')))
  if action=='added':
   owners[g].append(idx)
   added[c]=g
  else:
   assert action=='screen' and name=='Landing screen'
   assert a[c].split(b'  m_Size:')[0]==b[c].split(b'  m_Size:')[0]
   screens[c]=g
for g,items in owners.items():
 body=b[g]
 for idx in items:body=body.replace(f'  - component: {{fileID: {idx}}}\n'.encode(),b'')
 assert a[g]==body
assert collections.Counter(map(len,owners.values()))=={1:26,5:26}
assert len(added)==156 and len(screens)==78 and added.keys()==b.keys()-a.keys()
changed={k for k in a if a[k]!=b[k]}
assert changed==owners.keys()|screens.keys()
assert all(a[k]==prior[k] for k in changed)
out=b''.join(b[k] if k in changed or k in added else prior[k] for k in b)
scoped=parts(out)
assert {k for k in scoped if scoped[k]!=prior.get(k)}==changed|added.keys()
assert all(scoped[k]==b[k] for k in changed|added.keys())
(O/'CageScoped.unity').write_bytes(out)
print('Added',len(added),'screens',len(screens),'owners',len(owners),'excluded unrelated blocks',sum(a[k]!=prior[k] for k in prior))

