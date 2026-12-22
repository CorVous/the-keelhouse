from pathlib import Path
import sys,collections,statistics,csv
O=Path('Tools/ThirdVisit/Output')
E=Path('Tools/ThirdVisit/Evidence/ChordRepeat')
E.mkdir(exist_ok=True)
if len(sys.argv)>1:
 s=(O/'ChordD.cs.txt').read_text()
 i=s.index('results.Clear();')
 j=s.rindex('results.Clear();',0,s.index('var seq=new[]{"Pier"'))
 assert j>i
 s=s[:i]+s[j:]
 s=s.replace('"Intake","Water_Foam","Water_Diving","WatchRoof","Lark","ReverseYard"','"ReverseCrest","Water_Down","Backwash","Arc","Pier","Down"').replace('ChordD','ChordRepeat')
 (O/'ChordRepeat.cs.txt').write_text(s)
else:
 summary=[]
 for key in ['Stress','Revisit']:
  data=collections.defaultdict(list)
  for row in csv.reader(open('Tools/Visit/Output/bench/Output/ChordRepeat/Normal'+key+'.tsv'),delimiter='\t'):
   data[row[0]].append(float(row[-1]))
  assert len(data)==(48 if key=='Stress' else 18)
  total=collections.defaultdict(list)
  for name,vs in data.items():
   assert len(vs)==114
   total[name.rsplit('_',2)[0]]+=vs[3:]
  def info(n,v):return [key,n,len(v),round(statistics.mean(v),5),round(statistics.median(v),5),round(sorted(v)[int(len(v)*.95)],5),max(v),sum(x>=10 for x in v)]
  for name,v in total.items():print(*info(name,v));summary.append(info(name,v))
  for name,v in data.items():summary.append(info(name,v[3:]))
 with (E/'Intervals.tsv').open('w',newline='') as f:
  w=csv.writer(f,delimiter='\t');w.writerow(['Series','View','Intervals','Mean','Median','P95','Max','AtLeast10']);w.writerows(summary)

