from pathlib import Path
import csv,shutil
T=Path(__file__).resolve().parent
E=T/'Evidence'
o=T.parent/'Visit'/'Output'/'bench'/'Output'
lines=['Trial\tRoute\tPlace\tSample\tMs']
for prefix in ['OakSides','OakRepeat']:
 key=prefix+'D'
 source=o/key
 dest=E/prefix
 a=[]
 for route in ('Sweep','Back','Turns','Stress','Revisit'):
  p=source/('Normal'+route+'.tsv')
  with p.open() as f:
   for i,r in enumerate(csv.reader(f,delimiter='\t')):
    t=float(r[-1])
    a.append((t,r[0],route,i))
    if t>=15:lines.append('\t'.join(map(str,(key,route,r[0],i,t))))
 assert len(a)==20796
 print(key,sorted(a,reverse=True)[:4])
 for f in ('Aspects.txt','Ranges.txt'):shutil.copyfile(source/f,dest/f)
 shutil.copyfile(source/'NormalSweep.tsv',dest/'NormalSweep.tsv')
 report=(o/(key+'.txt')).read_text()
 assert 'restored = True' in report and 'isDirty = False' in report and 'same = True' in report
 (dest/'Restore.txt').write_text(report)
 print([r.strip() for r in (dest/'Change.tsv').read_text().splitlines() if r.startswith(('ReverseBottom\t','Pier\t','Right\t','Lark\t'))])
(E/'OakRepeat'/'Pauses.tsv').write_text('\n'.join(lines)+'\n')
