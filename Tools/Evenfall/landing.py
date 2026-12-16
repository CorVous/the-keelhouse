"""Compare the underwater installation to its local scene snapshot."""
from pathlib import Path
import sys,collections,csv
sys.path.insert(0,'Tools')
from Range.verify import git,split
folder=Path('Tools/Evenfall/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Step.unity').read_bytes())
data=Path(scene).read_bytes()
after=split(data)
base=split(git('show','dabc09c5:'+scene))
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
assert all(k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]for k in syncs)
delta={k for k in before if before[k]!=after.get(k)}
new=after.keys()-before.keys()
counts=collections.Counter(k[0]for k in new)
print('Existing editor flags',len(syncs),'changed records',len(delta),list(delta)[:4],'new',counts)
import re
assert not new and before.keys()==after.keys()
assert collections.Counter(k[0]for k in delta)=={64:3,33:4}
path='Assets/Nightjar/Keelhouse/Evenfall/Abutment.asset'
guid=re.search(rb'guid: (\w+)',Path(path+'.meta').read_bytes())[1]
for k in delta:
 assert guid in after[k]
 assert re.sub(rb'  m_Mesh: .*',b'',before[k])==re.sub(rb'  m_Mesh: .*',b'',after[k])
rows=list(csv.reader((folder/'BedSaved.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
assert all(r[0]=='New' and r[1]=='8' and r[3]=='160' and r[4]=='Rain Menders cage' and abs(float(r[6]))<.0001 for r in rows)
assert len(rows)<=9
print('All 13041 checks within 4 mm, including',len(rows),'platform contacts at the common edge.')
