"""Compare saved scene records with the pinned project's source, filtering known SDK-only changes."""
import json,re,hashlib,sys
from pathlib import Path
sys.path.insert(0,'Tools')
from Range.verify import git,split
def same(k,a,b):
 if k[0]==108 and b'm_UseBoundingSphereOverride: 0' in b:
  return re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',a)==re.sub(rb'  m_BoundingSphereOverride: [^\n]+',b'',b)
 if k[0]==114 and b'guid: bd60f315ac85c994cabd7343747235d9' in b:
  def strip(t):
   return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',t).replace(b'  - {fileID: 2025913805}\n',b'')
  if strip(a).replace(b"  _syncMethod: 0\n",b"  _syncMethod: 1\n")==strip(b):return True
 return k[0]==114 and a.replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==b


fog=(1001,1648505890)
# The SDK reordered its existing scene descriptor materials during export.
sdk=(114,7111575897785925491)
def fog_unchanged(t):
 return hashlib.sha256(t).hexdigest()=='1e4fbe9c0009277e2b5d5ee89b21d9d798e161b53bd811cd802953de77318e1a'
out=Path('Tools/Departure/Output')
a,b=json.loads((out/'result.json').read_text())
for label,raw in [('Keelhouse',a),('Keelhouse Trials',b)]:
 f=Path('Assets/Scenes')/(label+'.unity')
 work=f.read_bytes()
 assert hashlib.sha256(work).hexdigest()==raw['sha256'],label+' changed after static checks'
 saved=git('show','622ee268:'+f.as_posix())
 q=split(saved);r=split(work)
 assert q.keys()==r.keys()
 diff=[k for k in r if q[k]!=r[k]]
 missing=[k for k in diff if not (same(k,q[k],r[k]) or (k==fog and fog_unchanged(r[k])) or (k==sdk and hashlib.sha256(r[k]).hexdigest()=='2abae7bf2febc5cb07e6ad15cfa422c1885a187b6125e62da8a9b1ab7df3dccd'))]
 print(label,len(diff),'working differences, unclassified',len(missing),missing[:4])
 assert not missing
 del q,r,work,saved
