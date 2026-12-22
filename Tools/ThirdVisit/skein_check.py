"""Compare the temporary layout with the preceding ordinary course."""
from pathlib import Path
import statistics as st, csv
t=Path(__file__).resolve().parent
e=t/'Evidence'
def read(tag,report):
    path=e/tag/(tag+'D'+report+'.tsv')
    with path.open(encoding='utf-8-sig') as f:return list(csv.DictReader(f,delimiter='\t'))
def turn_clock(tag):
    a=read(tag,'Times')
    assert len(a)==362 and sum(int(r['Renders']) for r in a)==20796
    return {(r['Run'],r['View']):float(r['MeanMs']) for r in a}
def site_clock(tag):
    a=read(tag,'Areas')
    assert len(a)==124
    return {r['View']:float(r['MeanMs']) for r in a}
old=site_clock('Swivel')
ref=site_clock('Skein')
assert old.keys()==ref.keys()
lines=[]
for name,fn in [('Area',site_clock),('Turn',turn_clock)]:
    a,b=fn('Swivel'),fn('Skein')
    assert a.keys()==b.keys()
    diff=sorted((b[k]-a[k],k) for k in a)
    lines.append(f'{name} faster {sum(v<0 for v,_ in diff)} of {len(diff)}. Median delta {st.median(v for v,_ in diff):+.6f} ms.')
    lines.append('Crossed to under 5 ms '+str(sum(a[k]>=5>b[k] for k in a)))
    lines.append('Crossed to at least 5 ms '+str(sum(a[k]<5<=b[k] for k in a)))
    lines.append('Largest increases '+str(diff[-4:]))
for k in ['Rain','Water_Down','ReverseCrest','Arc','Pier']:
    lines.append(f'{k} {old[k]:.4f} to {ref[k]:.4f}')
dest=e/'Skein'
with (dest/'Study.tsv').open(encoding='utf-8-sig') as f:
    rows=list(csv.reader(f,delimiter='\t'))
count=sum(int(r[1]) for r in rows)
lines.append(f'{len(rows)} transient meshes, {count} vertices. {count*4} fewer raw vertex bytes. Peak component difference {max(float(r[5]) for r in rows)}')
print(*lines,sep='\n')
(dest/'Comparison.txt').write_text('\n'.join(lines)+'\n')

