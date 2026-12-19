from pathlib import Path
import csv
root=Path('Tools/Visit/Output/bench/Output')
save=Path('Tools/ThirdVisit/Evidence/Shunt')
summ=['route\tpass\tlocation\tfirst_wait\tinterval1\tinterval2\tpeak_after0\tmean6plus']
raw=[]
for route in ['YarnD','ShuntD']:
 for lap in ['NormalSweep','NormalBack','NormalStress','NormalTurns','NormalRevisit']:
  rows=list(csv.reader((root/route/(lap+'.tsv')).open(),delimiter='\t'))
  if lap=='NormalSweep':
   assert len(set(r[0] for r in rows))==124
   print(route,rows[0][0],len(rows))
  for key in dict.fromkeys(r[0] for r in rows):
   group=[r for r in rows if r[0]==key]
   times=[float(r[-1]) for r in group]
   if key in ('Lark','Rain','ReverseCrest','Pier','Backwash','Water_Backwash','Water_LowRain','Thread','ReverseArc') or max(times[1:])>18 or key.startswith('Water_Foam'):
    raw.extend([[route,lap]+r for r in group])
    summ.append('\t'.join(map(str,[route,lap,key,*[round(q,5) for q in times[:3]],round(max(times[1:]),5),round(sum(times[6:])/len(times[6:]),5)])))
    if key in ('Lark','Rain') or max(times[1:])>40 or key=='Water_Foam_2_1':print(summ[-1])
(save/'Start.tsv').write_text('\n'.join(summ)+'\n')
(save/'Poses.tsv').write_text(''.join('\t'.join(r)+'\n' for r in raw))

