"""Separate sightline costs from total cost. Never ship the omission probe."""
from lintel_report import *
import statistics as st
src=t/'Output'/'BreakCost'
report=src.with_suffix('.txt').read_text(encoding='utf8')
assert all(x in report for x in ('same = True','isDirty = False','restored = True','results = 6624')),report
assert sorted(read(src/'Roster.tsv'))==sorted(read(e/'Walk'/'Roster.tsv'))
p=t/'Evidence'/'Breakwater'
e=p
p.mkdir(exist_ok=True)
shutil.copyfile(src.with_suffix('.txt'),p/'Run.txt')
for name in ['Intervals','Differences','Sight','Roster']:shutil.copyfile(src/(name+'.tsv'),p/(name+'.tsv'))
diff={(r[0],r[1]):int(r[2]) for r in read(p/'Differences.tsv')[1:]}
assert len(diff)==36
active=read(p/'Sight.tsv')[1:]
assert len({r[0] for r in active})==6
groups=collections.defaultdict(list)
for site,mode,k,i,submit,gap in read(p/'Intervals.tsv'):
 sequence=groups[site,mode,int(k)]
 assert len(sequence)==int(i)
 sequence.append(float(gap))
assert len(groups)==144 and all(len(r)==46 for r in groups.values())
med={key:st.median(seq[3:]) for key,seq in groups.items()}
summary=[['site','mode','triangles_in_bounds','center_draw_candidates','candidate_vertices','median_ms','paired_saving_ms','wins','rounds','center_delta_px','mean_with_fill']]
for site in dict.fromkeys(r[0] for r in groups):
 rows=[r for r in active if r[0]==site]
 for mode in dict.fromkeys(r[1] for r in groups):
  affected=[r for r in rows if mode=='Profiles' and r[1].startswith('profile.') or mode=='Heavy' and r[1].endswith('far') and int(r[5])>24000 or mode=='Districts' and r[1].endswith('far') or mode=='Middle' and r[1].endswith('middle')]
  trials=[med[site,mode,k] for k in range(4)]
  gains=[(med[site,'Normal',k]+med[site,'Repeat',k])*.5-trials[k] for k in range(4)]
  overall=st.mean(v for k in range(4) for v in groups[site,mode,k])
  summary.append([site,mode,'' if any(x[4].startswith('Combined Mesh') for x in affected) else sum(int(x[5]) for x in affected),len(affected),'' if any(x[4].startswith('Combined Mesh') for x in affected) else sum(int(x[6]) for x in affected),round(st.median(trials),5),round(st.median(gains),5),sum(g>0 for g in gains),4,diff[site,mode],round(overall,5)])
 print(site,*[r[6] for r in summary[-6:]],'profile pixels',diff[site,'Profiles'],'repeat',diff[site,'Repeat'])
assert all(diff[site,'Repeat']==0 for site in set(r[0] for r in groups))
save(p/'Summary.tsv',summary)
for mode in ('Profiles','Districts','Heavy','Middle','Repeat'):
 rows=[r for r in summary if r[1]==mode]
 print(mode,st.median(r[6] for r in rows),sum(r[6]>0 for r in rows),sum(r[7] for r in rows),sum(r[9] for r in rows))
