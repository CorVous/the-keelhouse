import re,sys
from pathlib import Path
sys.path.insert(0,'Tools')
from Range.verify import split
D=Path('Tools/Crosswind/Output')
old=split((D/'Installed.unity').read_bytes())
edit=split((D/'Editor.unity').read_bytes())
assert edit.keys()==old.keys()
delta={k for k in old if old[k]!=edit[k]}
print(delta)
assert len(delta)==6 and all(k[0]==114 for k in delta)
for k in delta:
 o=old[k];n=edit[k]
 assert b'Register lamp - ' in old[1,int(re.search(rb'm_GameObject: \{fileID: (\d+)\}',o)[1])]
 if b'RuntimeShadowResolution:' in n:
  assert o.replace(b'RuntimeShadowResolution: 128',b'RuntimeShadowResolution: 256').replace(b'ShadowMapUsesCubemap: 1',b'ShadowMapUsesCubemap: 0')==n
 else:
  def trim(q):return re.sub(rb'  serializedPublicVariablesBytesString: [^\n]+\n',b'',q)
  assert trim(o).replace(b'm_ObjectHideFlags: 0',b'm_ObjectHideFlags: 2')==trim(n)
print('only new lamp settings')
