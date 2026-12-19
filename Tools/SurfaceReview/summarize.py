"""Summarize candidate overlaps. Count combinations, never claim visible defects."""
from pathlib import Path
import json,csv,collections,sys
root=Path('Tools/SurfaceReview/Output')
renders={str(r['id']):r for r in map(json.loads,open(root/'renderers.jsonl',encoding='utf8'))}
total=collections.Counter()
kinds=collections.Counter()
top=collections.Counter()
units=collections.Counter()
examples={}
with open(root/(sys.argv[1] if len(sys.argv)>1 else 'world.tsv'),encoding='utf8') as f:
    for row in csv.DictReader(f,delimiter='\t'):
        a,b=renders[row['renderer_a']],renders[row['renderer_b']]
        kind='internal' if a==b else 'between'
        same=int(row['same']);rev=int(row['opp']);exact=int(row['exact_same'])
        total[kind,'pairs']+=1
        total[kind,'same']+=same
        total[kind,'opposing']+=rev
        total[kind,'exact same']+=exact
        if not same:continue
        peak=float(row['peak_m2'])
        scope='proxy' if any(r['zone']<0 or any(l[1]>0 for l in r['lod']) for r in (a,b)) else 'primary'
        kinds[kind,scope]+=1
        if peak<.0001:continue
        names=tuple(sorted(r['path'].split('/')[0] for r in (a,b)))
        key=(kind,scope,*names)
        units[key]+=1
        top[key]+=same
        if key not in examples or peak>float(examples[key]['peak_m2']):examples[key]=row
for key,value in sorted(total.items()):print(*key,value)
print('renderer pairs with at least one same-facing candidate',kinds)
with (root/'areas.tsv').open('w',newline='',encoding='utf8') as f:
    w=csv.writer(f,delimiter='\t')
    w.writerow(['kind','scope','root_a','root_b','renderer_pairs','same_facing_pairs','peak_m2','x','y','z','path_a','path_b'])
    for key,n in top.most_common():
        w.writerow([*key,units[key],n,*[examples[key][v] for v in ('peak_m2','x','y','z','path_a','path_b')]])
for key,n in top.most_common(8):print(n,*key)

