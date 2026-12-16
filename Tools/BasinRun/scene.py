from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,"Tools")
from Range.verify import split
folder=Path('Tools/BasinRun/Output')
from Range.verify import git
path=Path('Assets/Scenes/Keelhouse Trials.unity')
raw=(folder/'Before.unity').read_bytes()
orig=split(raw)
editor=split((folder/'Editor.unity').read_bytes())
fitted=split((folder/'Fitted.unity').read_bytes())
added=fitted.keys()-editor.keys()
delta={k for k in editor if editor[k]!=fitted.get(k)}
print('delta',delta,'new',collections.Counter(k[0]for k in added))
water={(114,1637521272),(114,1637521273)}
root=(1660057539,9223372036854775807)
assert orig.keys()==editor.keys() and not(orig.keys()-fitted.keys())
assert raw==git('show','347ff5cb:'+path.as_posix())
assert delta==water|{root,(104,2)}
assert orig[root]+b'  - {fileID: 457290298}\n'==fitted[root]
assert all(editor[k]==orig[k]for k in water)
assert collections.Counter(i for i,j in added)=={65:180,1:159,4:159,114:62,33:19,23:19,82:2,64:1}
assert set(int(x)for k in added for x in re.findall(rb'\{fileID: (-?\d+)\}',fitted[k]))-{i for t,i in added}-{0}=={i for t,i in water}
backing={k for k in added if b'_syncMethod:' in fitted[k]}
assert len(backing)==25 and all(b'  interactText: use\n' in fitted[k]for k in backing)
def fragment(k):
 if k in backing:return fitted[k].replace(b'  m_ObjectHideFlags: 0\n',b'  m_ObjectHideFlags: 2\n')
 if k in added|water|{root}:return fitted[k]
 return orig[k]
header=raw[:raw.index(b'--- !u!')]
assert header+b''.join(orig.values())==raw
body=header+b''.join(fragment(k)for k in fitted)
check=split(body)
assert check.keys()==fitted.keys() and {k for k in orig if check[k]!=orig[k]}==water|{root}
if '--prepare' in sys.argv:
 assert path.read_bytes()==raw
 (folder/'Verified.unity').write_bytes(body)
else:
 loaded=(folder/'Loaded.unity').read_bytes()
 assert loaded==(folder/'Tested.unity').read_bytes()
 actual=split(loaded)
 assert actual.keys()==check.keys()
 for k in check:
  if k in orig and editor[k]==actual[k]:continue
  assert actual[k]==check[k] or (k[0]==114 and actual[k]==check[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')),k
 published=split(path.read_bytes())
 assert published.keys()==actual.keys()
 key=(114,7111575897785925491)
 assert {k for k in published if published[k]!=actual[k]}<={key}
 def fields(record):
  return {m[1]:m[0]for m in re.finditer(rb'(?ms)^  (\w+):.*?(?=^  \w+:|\Z)',record)}
 x=fields(actual[key]);y=fields(published[key])
 assert {k for k in x.keys()|y.keys() if x.get(k)!=y.get(k)}<={b'NetworkIDs',b'DynamicMaterials'}
 assert Path("Assets/Scenes/Keelhouse.unity").read_bytes()==(folder/"Main.unity").read_bytes()
 assert (folder/'Saved.txt').read_bytes()==(folder/'Fit.txt').read_bytes()
