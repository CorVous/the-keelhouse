from pathlib import Path
import struct,csv,collections,math
out=Path('Tools/Undertow/Output')
stats={int(r[0]):r[1:]for r in csv.reader((out/'Grades.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t')}
def tris():
 yield from struct.iter_unpack('<i9f',(out/'Grades.bin').read_bytes())

import re
def select():
 for r in tris():
  i=r[0];p=r[1:4];q=r[4:7];s=r[7:10]
  if i not in groups:continue
  yield i,p,q,s
groups={i for i,st in stats.items()if re.search(r'walk|stair|step|ramp|track|landing|bridge|climb|board|trail|incline|path|crossing|approach|riser|throat|road|deck|causeway|exchange piles|highway|strip|foot|span|passage',st[1],re.I)and not re.search('islands|caisson wall|brace|frames',st[1],re.I)}
def spans():
 for i,p,q,s in select():
  edges=[(a,b)for a,b in [(p,q),(q,s),(s,p)]if abs(a[1]-b[1])<.002 and 1.14<math.dist(a,b)<42]
  if len(edges)!=1:continue
  a,b=edges[0];d=next(c for c in [p,q,s]if c!=a and c!=b)
  if not .02<abs(d[1]-a[1]):continue
  u=math.dist(a,b);w=((b[0]-a[0])/u,(b[2]-a[2])/u)
  x=((a[0]+b[0])/2,a[1],(a[2]+b[2])/2)
  l=(d[2]-x[2])*w[0]-(d[0]-x[0])*w[1]
  if not .7<abs(l)<1100 or abs(d[1]-a[1])>abs(l)*.71:continue
  yield i,x,(x[0]-l*w[1],d[1],x[2]+l*w[0]),w,u
cnt=collections.Counter((s[0],s[1])for s in stats.values())
ids=sorted(set(i for i,*_ in spans()if cnt[tuple(stats[i][:2])]==1 and re.search('Spindle|spiral|helical|wash |ramp|stairs?|walk|cliff|deck|approach|path|ascent|incline|bridge|road',stats[i][1],re.I) and not re.search('^11  Walking|ribs|approach masonry|footings|passage traffic|meridian traffic|Lido|crossing|Soundings Rising',stats[i][1],re.I)),key=lambda i:stats[i][1])
print(len(ids))
names={int(r[0]):r[6]for r in csv.reader((out/'Walk.tsv').read_text(encoding="utf-8-sig").splitlines(),delimiter='\t')}
with Path("Tools/Evenfall/Selection.tsv").open("w",newline="")as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows([*stats[i][:3],str(j+1).zfill(3),names[i]]for j,i in enumerate(ids))
