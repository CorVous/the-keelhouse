"""Rank each side by changed pixels lost when one mesh is taken out."""
from mirror_report import *
import shutil
where=o/'Prism'
out=e/'Prism'
out.mkdir(exist_ok=True)
state=where.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(x in state for x in ('same = True','isDirty = False','restored = True')),state[:400]
for k in ['Parts.tsv','Shapes.tsv','Audit.tsv']:shutil.copy(where/k,out)
shutil.copy(where.with_suffix('.txt'),out)
rows=list(csv.DictReader((out/'Parts.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
assert len({r['step'] for r in rows})==39 and all(r['control']=='0' for r in rows)
summary=[['step','group','delta','near_tier','near','near_changed','near_distance','far','far_changed','far_distance']]
for step in sorted(set(r['step'] for r in rows)):
 group=[r for r in rows if r['step']==step]
 a,b=sorted(set(r['k'] for r in group))
 near,far=[max([r for r in group if r['k']==k],key=lambda r:int(r['changed'])) for k in (a,b)]
 summary.append([step,near['idx'],int(near['delta']),a,near['name'],near['changed'],near['distance'],far['name'],far['changed'],far['distance']])
summary[1:]=sorted(summary[1:],key=lambda x:-x[2])
with (out/'Causes.tsv').open('w',newline='') as f:csv.writer(f,delimiter='\t',lineterminator='\n').writerows(summary)
for x in summary[1:14]:
 print(x[0],x[1],x[2],x[4],x[5],x[7],x[8])
 for ty in ('Near','Far'):shutil.copy(where/(x[0]+ty+'.jpg'),out)

