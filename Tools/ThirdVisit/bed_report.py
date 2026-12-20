import sys
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
def parse(key):
 path=t/'Evidence'/'Tuning' if key=='BedCheck' and (t/'Evidence'/'Tuning'/key).is_dir() else o
 lines=(path/key/'BedStats.tsv').read_text().splitlines()
 assert 'restored = True' in (path/(key+'.txt')).read_text()
 stats={}
 for row in lines:
  name,k,near,prev,change,free,ctrl,on,total,thresh,size,rad=row.split('\t')
  assert int(ctrl)==0 and (total==on or (on=="0" and "Swap" in name and int(change)==0))
  stats[name,int(k)]=tuple(map(int,[near,prev,change,free,on]))
 return stats
baseline=parse('BedCheck')
def run(key):
 current=parse(key)
 fresh=current
 if key=='BedFinal':
  current={(n.replace('Old','Swap'),k):v for (n,k),v in fresh.items() if 'Swap' not in n}
 rows=[]
 for group in ['4','9','23']:
  rg='Beds'+group
  if (rg+'Crane64',0) not in current:continue
  keys=[k for k in current if k[0].startswith(rg)]
  assert sorted(keys)==sorted(k for k in baseline if k[0].startswith(rg))
  for level in (1,2):
   for sample in ('Swap'+str(level-1),'Eye','Crane64'):
    test=[k for k in keys if k[1]==level and k[0].startswith(rg+sample)]
    if not test:continue
    a=sum(baseline[k][1] for k in test)
    b=sum(current[k][1] for k in test)
    r=sum(baseline[k][0] for k in test)
    s=sum(current[k][0] for k in test)
    worst=max((current[k][1]-baseline[k][1],k[0]) for k in test)
    row=[group,level,sample,len(test),a,b,r,s,*worst,sum(fresh[k][1] for k in test) if any(fresh[k][4] for k in test) else "District",sum(bool(fresh[k][4]) for k in test)]
    print(*row)
    rows.append('\t'.join(map(str,row)))
 (o/key/'Summary.tsv').write_text('group\tlevel\tpose\tviews\tswapBefore\tswapAfter\tvsNearBefore\tvsNearAfter\tmaxIncrease\tview\tactualSwap\tactiveViews\n'+'\n'.join(rows)+'\n')
if __name__=='__main__':run(sys.argv[1])

