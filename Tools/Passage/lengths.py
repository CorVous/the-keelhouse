from pathlib import Path
import csv, math,collections
out=Path("Tools/Passage/Output")
runs=collections.defaultdict(list)
for line in csv.reader((out/'Samples.tsv').read_text().splitlines(),delimiter='\t'):
    runs[line[0]].append(list(map(float,line[1:])))
def length(k):return sum(math.dist(x,y) for x,y in zip(runs[k],runs[k][1:]))
print([(k,length(k))for k in runs if k in ['8 seam 0.5','6 seam 0.5','Length 0','Spiral 0','Slip 1443.51']])
print([k for k in runs if 'Spiral' in k])
print([(k,runs[k][0],runs[k][-1])for k in ('8 seam 0.5','6 seam 0.5')])
