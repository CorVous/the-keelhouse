"""Pack local clumps in order of cohesion. No plants removed or added."""
import math, csv, statistics, itertools
from pathlib import Path
here=Path(__file__).resolve().parent
out=here/'Output'
rows=[list(map(float,r[3:])) for r in csv.reader((out/'Groups.tsv').read_text(encoding="utf-8-sig").splitlines(),delimiter='\t') if r[0]=='The Salt Harp']
assert len(rows)==1749
p=[row[8:11] for row in rows]
cut=[max(t[3:6])*t[6]/t[7] for t in rows]
def pack(radius,delta,name):
    # Disallow chains across a channel by enforcing the bound pairwise.
    near=[set([i]) for i in range(len(rows))]
    pairs=[]
    for i,j in itertools.combinations(range(len(rows)),2):
        d=math.dist(p[i],p[j])
        if d>radius:continue
        e=abs(cut[i]-cut[j])/min(cut[i],cut[j])
        if e>delta:continue
        near[i].add(j)
        near[j].add(i)
        pairs.append((d/radius+e/delta,i,j))
    cluster=[set([i])for i in range(len(rows))]
    for cost,i,j in sorted(pairs):
        a,b=cluster[i],cluster[j]
        if a==b or len(a)+len(b)>16 or any(not b.issubset(near[x])for x in a):continue
        together=a|b
        for x in together:cluster[x]=together
    result=sorted(set(tuple(sorted(g)) for g in cluster if len(g)>=3))
    print(name,len(result),sum(map(len,result)),max(map(len,result)))
    (out/(name+'.tsv')).write_text(''.join(','.join(map(str,g))+'\n'for g in result))
pack(22,.23,'Tight')
pack(34,.38,'Wide')
pack(15,.14,'Fine')
