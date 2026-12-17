"""Build Keelhouse desktop water variants from the licensed pool specialization."""
from pathlib import Path
import sys,subprocess,re
sys.path.insert(0,'Tools')
from Breakwater.derive import build
root=Path("Assets/Nightjar")
out=Path("Tools/Tenth/Output")
def original(path):
 return subprocess.check_output(['git','show','746beed0:'+path.as_posix()])
def build_shaders():
 src=build()
 assert src==original(root/'KeelPools.shader').decode().replace('\r\n','\n')
 hook='#include "Packages/com.mochie.shaders/Water Shader/WaterFrag.cginc"'
 assert src.count(hook)==3
 src=src.replace(hook,'#include "Assets/Nightjar/KeelWet.cginc"\n            '+hook)
 for name in ('Pools','Sea','Runoff'):
  text=src
  if name!='Pools':
   text=text.replace('(Keelhouse pools)','(Keelhouse '+name.lower()+')')
   text=text.replace('// Keelhouse level pools only. Common refraction behind the pool surfaces.', '// Keelhouse runoff with its own shared refraction.' if name=='Runoff' else '// Keelhouse opaque sea. No screen capture.')
   if name=='Sea':
    start=text.index('        GrabPass {')
    text=text[:start]+text[text.index('        Pass {',start):]
    text=re.sub(r'            #define _GrabTexture.*\n','',text)
    assert 'GrabPass {' not in text
   else:
    text=text.replace('_NightjarPoolScene','_KeelRunoff')
  p=root/('Keel'+name+'.shader')
  assert not p.exists() or p.read_text(encoding='utf8')==text or (name=='Pools' and p.read_text(encoding='utf8')==build())
  yield p,text
def data():
 for line in Path('Tools/Tenth/Water.tsv').read_text(encoding='utf8').splitlines():
  queue,mat,cau,under,z,kw=line.split('\t')
  assert (queue,z)in[('2000','1'),('3005','0'),('2900','1')] and cau==under=='0'
  assert ('_OPAQUE_MODE_ON'in kw)==(queue=='2000')and '_SCREENSPACE_REFLECTIONS_ON'not in kw
  if queue=='2900':continue
  path=Path(mat)
  old=original(path)
  guid=re.search(rb'^guid: (\w+)',(root/('Keel'+('Sea'if queue=='2000'else 'Runoff')+'.shader.meta')).read_bytes(),re.M)[1]
  token=b'guid: 7e018b47cc1d059439656129107b3445'
  assert old.count(token)==1
  raw=path.read_bytes()
  want=old.replace(token,b'guid: '+guid)
  def stable(b):return re.sub(rb'^    (MochieWaterMap|- _WaterMap(Height|ShoreFixUV|UV)): .*$',b'',b.replace(b'\r\n',b'\n'),flags=re.M)
  assert stable(raw) in (stable(old),stable(want)),mat
  yield path,raw.replace(token,b'guid: '+guid)
if __name__=='__main__':
 if sys.argv[1]=='shaders':
  for p,text in list(build_shaders()):p.write_text(text,encoding='utf8',newline='\n')
 elif sys.argv[1]=='materials':
  changes=list(data())
  assert len(changes)==14
  for p,text in changes:p.write_bytes(text)
 elif sys.argv[1]=='check':
  assert all(p.read_text(encoding='utf8')==text for p,text in build_shaders())
  changes=list(data())
  assert len(changes)==14 and all(p.read_bytes()==text for p,text in changes)
  print('Three desktop shaders and fourteen material shader references verified')
