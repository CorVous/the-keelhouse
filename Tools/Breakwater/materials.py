from pathlib import Path
import sys,re,hashlib
folder=Path('Tools/Breakwater')
output=folder/'Output'
pools=[Path(x)for x in (folder/'Pools.txt').read_text(encoding='utf-8-sig').splitlines()]
assert len(set(pools))==len(pools)==42 and all(p.parent==Path('Assets/Nightjar/Keelhouse/Lace/Water') for p in pools)
shader=Path('Assets/Nightjar/KeelPools.shader')
meta=Path(str(shader)+'.meta')
old=b'm_Shader: {fileID: 4800000, guid: 7e018b47cc1d059439656129107b3445, type: 3}'
guid=re.search(rb'guid: ([0-9a-f]{32})',meta.read_bytes())[1]
new=old.replace(b'7e018b47cc1d059439656129107b3445',guid)
def changed(b):
 assert b.count(old)==1 and new not in b
 assert b'm_CustomRenderQueue: 2900' in b
 for k,v in [(b'_UnderwaterToggle',0),(b'_CausticsToggle',0),(b'_DoFToggle',0),(b'_ZWrite',1),(b'_TransparencyMode',2)]:
  assert re.search(rb'    - '+k+rb': '+str(v).encode()+rb'\r?\n',b),k
 return b.replace(old,new)
def backup(p):
 return output/'Original'/p.name
def digest(b):return hashlib.sha256(b).hexdigest()
def verify():
 for p in pools:assert changed(backup(p).read_bytes())==p.read_bytes(),p
 assert (output/'scene.sha').read_text()==digest(Path('Assets/Scenes/Keelhouse.unity').read_bytes())
 print('42 material references checked. Scene hash unchanged.')
if __name__=='__main__':
 if sys.argv[1]=='prepare':
  plan={p:changed(p.read_bytes())for p in pools}
  (output/'Original').mkdir(exist_ok=False)
  for p in pools:backup(p).write_bytes(p.read_bytes())
  (output/'scene.sha').write_text(digest(Path('Assets/Scenes/Keelhouse.unity').read_bytes()))
  print('Prepared',len(plan))
 elif sys.argv[1]=='apply':
  plan={p:changed(backup(p).read_bytes())for p in pools}
  assert all(p.read_bytes()==backup(p).read_bytes()for p in pools)
  for p,b in plan.items():p.write_bytes(b)
  verify()
 elif sys.argv[1]=='check':verify()
