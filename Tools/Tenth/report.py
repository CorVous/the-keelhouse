from pathlib import Path
import statistics as stats
base=Path('Tools/Tenth')
def report(stage):
 inp=base/'Output'/stage/'Route.tsv'
 table={}
 for r in inp.read_text().splitlines():
  name,mode,j,count,sub,t=r.split('\t')
  if int(j)<0:continue
  table.setdefault(name,[]).append(float(t))
 if not table:return
 med={k:stats.median(t) for k,t in table.items()}
 print(len(table),min(map(len,table.values())),sum(t<=10 for t in med.values()),sorted([(round(t,2),k)for k,t in med.items()],reverse=True))
 if len(table)==25 and all(len(t)==6 for t in table.values()):
  (base/(stage+'.tsv')).write_text('View\tMedianMs\tWorstBlockMs\tRunsAt10\n'+''.join(f'{k}\t{med[k]:.3f}\t{max(t):.3f}\t{sum(x<=10 for x in t)}\n'for k,t in sorted(table.items())),newline='\n')
if __name__=='__main__':report('Saved')
