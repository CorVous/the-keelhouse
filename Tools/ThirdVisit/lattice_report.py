"""Final run with the district-level cull removed. Preserve the failed version as a control."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Lattice'
def read(p):
 return list(csv.DictReader(p.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def keep(tag,case,num):
 s=o/tag
 d=e/case
 d.mkdir(exist_ok=True)
 report=s.with_suffix('.txt')
 message=report.read_text(encoding='utf-8-sig')
 assert all(w in message for w in ['same = True','isDirty = False','restored = True','built = '+str(num)]),message
 shutil.copy(report,d/'Restore.txt')
 return s,d
sp,dp=keep('LatticeProbe','Probe',480)
shutil.copy(sp/'Probe.tsv',dp)
probes=read(dp/'Probe.tsv')
assert len(probes)==48 and all(int(r['restored'])==0 for r in probes)
hidden=[r for r in probes if float(r['actual'])>float(r['range'])]
assert all(r['hidden']=='0' for r in hidden)
print('Beyond screen cutoff',len(hidden),[sum(int(r[k]) for r in hidden) for k in ['old','forced']])
s,d=keep('LatticeSky','Sky',1680)
for f in ['Verified','Members','Owners','Sight']:
 shutil.copy(s/(f+'.tsv'),d)
assert read(d/'Verified.tsv')==read(e/'Final'/'Verified.tsv')
assert len(read(d/'Sight.tsv'))==88 and all(int(r['restored'])==0 for r in read(d/'Sight.tsv'))
out=[['sample','code','yaw','travel','offset','eye','old_signal','new_signal','old_shape','new_shape','old_total','first_repair','final_total','delta']]
for key,orig,trial in [('First','Sight','Final'),('Hold','Hold','FinalHold')]:
 dest=d/key
 dest.mkdir(exist_ok=True)
 shutil.copy(s/key/'Trips.tsv',dest)
 new=read(dest/'Trips.tsv')
 old=read(e/orig/'Trips.tsv')
 prior=read(e/trial/'Trips.tsv')
 assert len(new)==len(old)==len(prior)==48
 for x,y,z in zip(old,prior,new):
  assert all(x[k]==y[k]==z[k] for k in 'code zone azimuth height fov bias travel offset distance district_far eye'.split())
  assert int(z['residual'])==0
  out.append([key]+[x[k] for k in ['code','azimuth','travel','offset','eye']]+[int(r[k]) for k in ['visible','travel_pop'] for r in [x,z]]+[int(r['all_pop']) for r in (x,y,z)]+[int(z['all_pop'])-int(x['all_pop'])])
 g=[x for x in out if x[0]==key]
 print(key,len(g),'visible pairs',sum(min(x[6:8])>0 for x in g),'shape and total',[sum(r[i] for r in g) for i in range(8,13)],'worse',sum(r[-1]>0 for r in g),'max',max(r[-1] for r in g))
 print('worst',sorted(g,key=lambda r:-r[-1])[:2])
 for code in ['314','315']:
  for yaw,travel in ([('321','-1')] if key=='First' else [('161','1'),('117','1'),('46','-1')]):
   for which in ['local','far']:
    name=code+'_'+yaw+'_'+travel+which+'.jpg'
    shutil.copy(s/key/name,dest)
    if key=='Hold' and yaw!='46':shutil.copy(o/'LatticeFinalHold'/name,e/trial)
with (d/'Transitions.tsv').open('w',newline='') as f:
 csv.writer(f,delimiter='\t',lineterminator='\n').writerows(out)
print('Old failures',[r for r in out if r[0]=='Hold' and r[1]=='314' and r[2]=='161' and r[3]=='1'])

