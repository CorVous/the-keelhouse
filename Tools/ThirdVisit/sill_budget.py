"""Separate sightline costs from total cost. Never ship the omission probe."""
from sill_report import *
import statistics as st
src=t/'Output'/'SillCost'
report=src.with_suffix('.txt').read_text(encoding='utf8')
assert all(x in report for x in ('same = True','isDirty = False','restored = True','results = 9936')),report
assert sorted(read(src/'Roster.tsv'))==sorted(read(e/'Walk'/'Roster.tsv'))
p=e/'Cost'
p.mkdir(exist_ok=True)
shutil.copyfile(src.with_suffix('.txt'),p/'Run.txt')
for name in ['Intervals','Differences','Sight','Roster']:shutil.copyfile(src/(name+'.tsv'),p/(name+'.tsv'))
diff={(r[0],r[1]):int(r[2]) for r in read(p/'Differences.tsv')[1:]}
assert len(diff)==54
active=read(p/'Sight.tsv')[1:]
assert len(active)==92*9
groups=collections.defaultdict(list)
for site,mode,k,i,submit,gap in read(p/'Intervals.tsv'):
 sequence=groups[site,mode,int(k)]
 assert len(sequence)==int(i)
 sequence.append(float(gap))
assert len(groups)==216 and all(len(r)==46 for r in groups.values())
med={key:st.median(seq[3:]) for key,seq in groups.items()}
summary=[['site','mode','triangles_in_bounds','changed_groups','visible_changes','median_ms','paired_saving_ms','wins','rounds','center_delta_px','mean_with_fill']]
for site in dict.fromkeys(r[0] for r in groups):
 rows=[r for r in active if r[0]==site]
 for mode in dict.fromkeys(r[1] for r in groups):
  affected=[r for r in rows if mode=='Omit' or (r[3]!=r[4] and (mode=='OldRanges' or (mode=='OldBath' and r[2]=='bath') or (mode=='OldOther' and r[2]!='bath')))]
  trials=[med[site,mode,k] for k in range(4)]
  gains=[(med[site,'Standard',k]+med[site,'Repeat',k])*.5-trials[k] for k in range(4)]
  overall=st.mean(v for k in range(4) for v in groups[site,mode,k])
  summary.append([site,mode,sum(int(x[6]) for x in affected),len(affected),sum(int(x[5])>0 for x in affected),round(st.median(trials),5),round(st.median(gains),5),sum(g>0 for g in gains),4,diff[site,mode],round(overall,5)])
 print(site,*[r[6] for r in summary[-6:]],'old pixels',diff[site,'OldRanges'],'repeat',diff[site,'Repeat'])
save(p/'Summary.tsv',summary)
for mode in ('OldBath','OldOther','OldRanges','Omit','Repeat'):
 rows=[r for r in summary if r[1]==mode]
 print(mode,st.median(r[6] for r in rows),sum(r[6]>0 for r in rows),sum(r[7] for r in rows),sum(r[9] for r in rows))

