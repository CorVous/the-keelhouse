import csv,re,collections,math
from pathlib import Path
home=Path('Concepts/Keelhouse/Mile')
def rows(n):return list(csv.reader((home/(n+'.tsv')).read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
src=collections.defaultdict(dict)
for n,j,x,y,z,c in rows("source"):src[n][int(j)]=(float(x),float(y),float(z),c)

import json
out=collections.defaultdict(list)
for name,*ids in rows("faces"):
 v=[src[name][int(i)]for i in ids]
 if not all(z<-.554 and (x-.597)**2+(y-1.50)**2<.39**2 for x,y,z,c in v):continue
 (a,b,z,c),(u,w,_,_),(l,m,_,_)=v
 if (u-a)*(m-b)-(w-b)*(l-a)<0:v.reverse()
 out[name].append([c[:6],*[[round((x-.5975)/.78,5),round((y-1.50)/.78,5),round(-z-.554,6)] for x,y,z,_ in v]])
print({n:(len(ts),max(math.hypot(*p[:2]) for _,*v in ts for p in v))for n,ts in out.items()})
Path("Tools/Mile/Enamel.json").write_text(json.dumps(out,separators=(',',':')))

