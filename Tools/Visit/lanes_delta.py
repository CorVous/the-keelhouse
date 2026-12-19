"""Compare route contacts after ignoring only ordering of names returned by PhysX."""
import csv,collections
from pathlib import Path
def read(d):
 rows=collections.Counter()
 with open(Path(d)/'physics-lanes.tsv',encoding='utf-8-sig') as f:
  data=csv.reader(f,delimiter='\t')
  next(data)
  for row in data:
   rows[(*row[:-1],tuple(sorted(row[-1].split('|'))))]+=1
 return rows
a=read("Tools/SurfaceReview/Output/current")
b=read("Tools/Visit/Output")
print("Flag records on previous pass and current pass",sum(a.values()),sum(b.values()))
print("Added and removed",sum((b-a).values()),sum((a-b).values()))
if a!=b:
 print((b-a).most_common(10))
 raise SystemExit("Review changed routes")

