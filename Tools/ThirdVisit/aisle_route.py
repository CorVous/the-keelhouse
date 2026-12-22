"""Bound potential additional submissions at the 124 benchmark eyes, before frustum clipping."""
from pathlib import Path
import csv,math,ast
t=Path(__file__).resolve().parent
e=t/'Evidence'
def table(p):
 with p.open(encoding='utf-8-sig') as s:return list(csv.DictReader(s,delimiter='\t'))
panels=table(e/'Laneway'/'Periphery'/'Models.tsv')
new=table(e/'Laneway'/'PeripheryFinal'/'Models.tsv')
assert len(panels)==len(new)==22
eyes=[line.split() for line in (t.parent/'Tenth'/'Traverse.tsv').read_text().splitlines() if line.strip()]
eyes+=[['Pier',0,1.7,-1.15,0,0,0,80],['Right',0,1.7,-5.65,0,0,0,80]]
for line in (t.parent/'Tenth'/'Shore.tsv').read_text().splitlines():
 if line.strip():eyes.append(('Water_'+line).split())
assert len(eyes)==124
sites={r['View'] for r in table(e/'AbutRepeat'/'AbutRepeatDAreas.tsv')}
assert sites=={r[0] for r in eyes}
summary=['site\tbias\told\tnew\taddedGroups\tadditionalTriangles\tnearestBoundaryMeters']
for bias in (1,1.5,2):
 deltas=[]
 for row in eyes:
  eye=list(map(float,row[1:4]))
  scale=bias/(2*math.tan(math.radians(float(row[7])/2)))
  count=0
  extra=[]
  nearest=1e6
  for a,b in zip(panels,new):
   assert a['index']==b['index']
   dist=math.dist(eye,ast.literal_eval(a['center']))
   lower,upper=[float(r['range'])*scale for r in (a,b)]
   nearest=min(nearest,abs(dist-lower),abs(dist-upper))
   count+=dist<=lower
   if lower<dist<=upper:extra.append(a)
  # Source positions are formatted to two decimal places.
  assert nearest>.01
  total=sum(int(a['triangles']) for a in extra)
  if total:deltas.append((total,row[0]))
  summary.append('\t'.join(map(str,[row[0],bias,count,count+len(extra),' '.join(a['index'] for a in extra),total,round(nearest,3)])))
 print(bias,len(deltas),sorted(deltas,reverse=True)[:5])
(e/'Laneway'/'CutsBySite.tsv').write_text('\n'.join(summary)+'\n')
