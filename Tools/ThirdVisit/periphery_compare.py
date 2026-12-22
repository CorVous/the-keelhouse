"""Identify changes in the actual installed replays, including the original three positions."""
from pathlib import Path
import csv,shutil,math
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Laneway'
f=e/'PeripheryFinal'
o=t/'Output'/'PeripheryFinal'
def read(path):
 with path.open(encoding='utf-8-sig') as s:return list(csv.DictReader(s,delimiter='\t'))
rows=read(f/'Views.tsv')
assert len(rows)==502
key={r['key']:r for r in rows}
original=read(o/'Original.tsv')
assert len(original)==3
base={r['key']:r for r in read(e/'Periphery'/'Views.tsv')}
assert {r['key'] for r in original}=={r['key'] for r in base.values() if int(r['cut'])>120}
for r in original:
 assert int(r['stillVisible'])>0 and int(r['jump'])==int(r['insideError'])==int(r['repeat'])==0
 assert abs(float(base[r['key']]['distance'])-float(r['originalDistance']))<.001
shutil.copyfile(o/'Original.tsv',f/'Original.tsv')
summary=['set\tkey\tfinalKey\toldInside\tnewInside\toldCut\tnewCut\toldMask\tnewMask']
for name,offset in [('PeripheryCheck',0),('PeripheryHold',9)]:
 for r in read(e/name/'Views.tsv'):
  stem,j=r['key'].split('v')
  q=key[stem+'v'+str(int(j)+offset)]
  assert all(abs(float(q[k])-float(r[k]))<.001 for k in ('distance','degrees','pitch','viewportX','viewportY'))
  summary.append('\t'.join([name,r['key'],q['key']]+[a[k] for k in ('inside','cut','mask') for a in (r,q)]))
assert len(summary)==463
(f/'Replay.tsv').write_text('\n'.join(summary)+'\n')
old=read(e/'Periphery'/'Models.tsv')
new=read(f/'Models.tsv')
assert len(old)==len(new)==22
for a,b in zip(old,new):
 assert all(a[k]==b[k] for k in a if k!='range')
 assert abs(float(b['range'])-float(a['range'])-56.7)<.001
remote=[r for r in rows if float(r['distance'])>30]
print('cutoffs',len(remote),'lit',sum(int(r['inside'])>0 for r in remote),'peak',max(int(r['cut']) for r in remote))
delta=[int(r['newCut'])-int(r['oldCut']) for r in read(f/'Replay.tsv')]
print('different scores',sum(bool(x) for x in delta),min(delta),max(delta))
print('old views',[(r['key'],base[r['key']]['cut'],r['stillVisible'],r['jump']) for r in original])
print('unmeasured groups',[r['group'] for r in read(f/'Summary.tsv') if int(r['lit'])==0])
print('close check',[(r['key'],r['inside']) for r in rows if float(r['distance'])<3])
assert all(int(r['cut'])<=120 for r in remote)
