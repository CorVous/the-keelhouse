from pathlib import Path
import sys,re,collections
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Peal/Output/Trial')
trial='Assets/Scenes/Keelhouse Trials.unity'
raw=(folder/'Before.unity').read_bytes()
before=split(raw)
editor=split((folder/'Editor.unity').read_bytes())
fit=split((folder/'Fitted.unity').read_bytes())
assert editor.keys()==before.keys()
delta={k for k in editor if editor[k]!=fit.get(k)}
new=fit.keys()-editor.keys()
print('Trials',delta,collections.Counter(k[0] for k in new))
parent=(4,1637521274)
assert delta=={parent} and collections.Counter(k[0] for k in new)=={114:5,1:4,4:4,82:3,169:3}
assert before[parent].replace(b'  m_Children: []\n',b'  m_Children:\n  - {fileID: 1689131512}\n')==fit[parent]
assert raw==git('show','c4169f3f:'+trial)
header=raw[:raw.index(b'--- !u!')]
assert header+b''.join(before.values())==raw
body=header+b''.join(fit[k] if k in new or k==parent else before[k] for k in fit)
check=split(body)
assert check.keys()==fit.keys() and all(v==check[k]for k,v in before.items()if k!=parent)
if __name__=='__main__' and '--apply' in sys.argv:
 assert Path(trial).read_bytes()==raw
 tmp=folder/'Verified.unity'
 tmp.write_bytes(body)
 tmp.replace(trial)
assert Path(trial).read_bytes()==body
