"""Count inside-envelope changes on recorded paths, separate from simulated angular coverage."""
from pathlib import Path
import math
p=Path(__file__).resolve().parent
o=p/'Output'
out=p/'Evidence'/'Rigging'
out.mkdir(exist_ok=True)
def read(f):return [x.split('\t') for x in f.read_text(encoding='utf-8-sig').splitlines()]
result=[['course','group','field_deg','bias','cutoff_m','poses','coarse_inside_bound','actual_inside_bound','observed_switches','prediction_errors']]
name='Slings Mending shell'
near,far=[x for x in read(o/'Rigging/Shells.tsv') if x[1]==name]
assert near[4]==far[4]=='Lustre' and float(near[9])==0 and float(near[8])==float(far[8])
radius=float(near[8])
for d in ('RiggingSaved','RiggingOuterSaved'):
 f=o/d
 groups=[x for x in read(f/'Groups.tsv') if x[0]==name]
 assert len(groups)==1
 nearcut,farcut=map(float,groups[0][3].split())
 eyes={x[0]:float(x[7]) for x in read(f/'Eyes.tsv')}
 traces={x[0]:(int(x[2]),float(x[-1])) for x in read(f/'Route.tsv') if x[1]==name and x[3]=='True'}
 assert len(traces)==len(eyes)
 for part in (['Road','West','Reverse']+[f'Walk{i}' for i in range(8)] if d=='RiggingSaved' else [f'Cross{i}' for i in range(4)]):
  names=[x for x in eyes if x.startswith(part)]
  original=eyes[names[0]]
  for fov,bias in [(original,2),(90,2),(105,2),(90,1)]:
   def scale(fov,bias):return bias/(2*math.tan(math.radians(fov)*.5))
   def predict(z,fov,bias):
    factor=scale(fov,bias)
    return 0 if z<=nearcut*factor else 1 if z<=farcut*factor else -1
   observed=sum(traces[x][0]==1 and traces[x][1]<radius for x in names)
   predicted=sum(predict(traces[x][1],fov,bias)==1 and traces[x][1]<radius for x in names)
   err=sum(predict(traces[x][1],eyes[x],2)!=traces[x][0] for x in names)
   assert err==0
   changes=sum(1 for x in read(f/'Events.tsv') if x[1]==name and x[0].startswith(part))
   row=[d,part,fov,bias,round(nearcut*scale(fov,bias),2),len(names),predicted,observed if (fov,bias)==(original,2) else '',changes if (fov,bias)==(original,2) else '',err]
   if row not in result:result.append(row)
for r in result:
 if r[6] or r[7] and r[8]:print(*r)
(out/'ShellBounds.tsv').write_text(''.join('\t'.join(map(str,r))+'\n' for r in result),encoding='utf-8')
