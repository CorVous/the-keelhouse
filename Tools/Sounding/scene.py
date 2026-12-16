from pathlib import Path
import sys,re,collections,difflib
sys.path.insert(0,'Tools')
from Range.verify import split,git
folder=Path('Tools/Sounding/Output')
scene='Assets/Scenes/Keelhouse.unity'
before=split((folder/'Before.unity').read_bytes())
base=split(git('show','3a8269d8:'+scene))
import gzip
data=Path(scene).read_bytes()
after=split(data)
assert base.keys()==before.keys()
syncs={k for k in base if base[k]!=before[k]}
fog=(1001,1648505890)
print('existing',len(syncs),collections.Counter(k[0]for k in syncs))
for k in syncs-{fog}:assert k[0]==114 and base[k].replace(b'  _syncMethod: 0\n',b'  _syncMethod: 1\n')==before[k]
live=split((folder/'Live.unity').read_bytes())
assert live.keys()==before.keys()
normal={k for k in live if live[k]!=before[k]}
before=live
delta={k for k in before if after.get(k)!=before[k]}
new=after.keys()-before.keys()
print('delta',collections.Counter(k[0]for k in delta),'new',collections.Counter(k[0] for k in new))

assert not normal and not delta.intersection(syncs)
assert delta=={(23,540211440),(1660057539,9223372036854775807)}
p='Assets/Nightjar/Keelhouse/Transit/'
files={p+n for n in ['Chambers.asset','Remnant.mat','Shell sands.mat','Strand shade.asset','Stranded.shader','Echo.wav']}
files|={f+'.meta'for f in files}
files.add('Assets/Nightjar/Keelhouse/Landfall/Strandlines.shader')
def guid(name):return re.search(rb'guid: (\w+)',Path(p+name+'.meta').read_bytes())[1]
assert before[23,540211440].replace(b'8c1c4f9623ccf7a4884f1091b7829f81',guid('Shell sands.mat'))==after[23,540211440]
root=(1660057539,9223372036854775807)
assert after[root]==before[root]+b'  - {fileID: 598883636}\n'
assert collections.Counter(k[0]for k in new)=={4:116,1:116,23:101,33:101,64:21,205:13,65:9,82:1,114:1}
assert all(guid('Chambers.asset') in after[k]for k in new if k[0] in (33,64))
assert guid('Strand shade.asset') in Path(p+'Shell sands.mat').read_bytes()
assert guid('Stranded.shader') in Path(p+'Remnant.mat').read_bytes()
assert guid('Echo.wav') in next(after[k]for k in new if k[0]==82)
refs=set(re.findall(rb'fileID: (-?\d+), guid: '+guid('Chambers.asset'),data))
assert len(refs)==67 and refs==set(re.findall(rb'(?m)^--- !u!43 &(-?\d+)',Path(p+'Chambers.asset').read_bytes()))
for stem in ('Walk','Layout'):
 assert (folder/('Save-'+stem+'.tsv')).read_bytes()==(folder/('Saved-'+stem+'.tsv')).read_bytes()
runs=(folder/'Saved-Walk.tsv').read_text().splitlines()
assert len(runs)==63 and runs[-1]=='Faults 0'
assert {tuple(line.split('\t')[:4]) for line in runs[1:-2]}=={(a,b,c,d)for a in ['West','East','Side','Sight','Tide']for b in ('1','-1')for c in ('0','0.55','-0.55')for d in ('1.13','1.85')}
assert max(float(row.split('\t')[5])for row in runs[1:-2])<.023
def for_git():
 header=data[:data.index(b'--- !u!')]
 assert header+b''.join(after.values())==data
 return header+b''.join(base[k] if k in syncs else v for k,v in after.items())
