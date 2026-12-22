"""Cross-run recurrence of ReverseHomes_1_3's slow interval and adjacent samples."""
from pathlib import Path
import csv,ast,statistics
from interval_clock import split_clock,validate
validate()
t=Path(__file__).resolve().parent
runs=ast.literal_eval((t/'lamplight_stalls.py').read_text(encoding='utf-8-sig').split('runs=',1)[1].splitlines()[0])
runs=runs[:runs.index('Selvage')+1] if 'Selvage' in runs else runs[:runs.index('Warp')+1]
target='ReverseHomes_1_3'
rows=[]
for run in runs:
 p=t.parent/'Visit'/'Output'/'bench'/'Output'/(run+'D')/'NormalStress.tsv'
 tests={}
 with p.open(encoding='utf-8-sig') as f:
  for label,i,s,e,submit,stamp,delta in csv.reader(f,delimiter='\t'):
   if not label.startswith('ReverseHomes_'):continue
   arr=tests.setdefault(label,[])
   assert len(arr)==int(i)
   arr.append((float(s),float(e),int(submit),float(stamp),float(delta)))
 assert target in tests and all(len(v)>71 for v in tests.values())
 for label,v in tests.items():
  a,cpu,rest=split_clock(v)[68]
  rows.append((run,label,len(v),v[68][-1],round(cpu,4),round(rest,4),max(x[-1] for x in v[65:72]),max(x[-1] for x in v[3:]),round(statistics.median(x[-1] for x in v[3:]),4)))
d=t/'Evidence'/'Selvage'
d.mkdir(parents=True,exist_ok=True)
with (d/'ReverseHomes.tsv').open('w',newline='') as f:
 w=csv.writer(f,delimiter='\t',lineterminator='\n')
 w.writerow('run turn samples interval68 submission68 other68 max65_71 peak_after_fill median_after_fill'.split())
 w.writerows(rows)
for current in ['prior','Warp','Selvage']:
 for label in [target,'all']:
  cohort=[r for r in rows if (r[0] if r[0] in ('Warp','Selvage') else 'prior')==current and (label=='all' or r[1]==label)]
  if not cohort:continue
  print(current,label,len(cohort),'median68',statistics.median(r[3] for r in cohort), 'over10,peak at index/window/turn',[(sum(r[k]>=10 for r in cohort),round(max(r[k] for r in cohort),3)) for k in [3,6,7]])

