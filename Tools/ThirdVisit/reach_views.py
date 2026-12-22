from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
out=t/'Output'
target=t/'Evidence'/'Reach'
for tag,expected in [('ReachViews',21),('ReachWide',27),('ReachFixed',39)]:
 ref=out/tag;dest=target/tag
 dest.mkdir(parents=True,exist_ok=True)
 result=ref.with_suffix('.txt').read_text()
 assert all(k in result for k in ['restored = True','same = True','isDirty = False'])
 shutil.copyfile(ref.with_suffix('.txt'),dest/'Restore.txt')
 for f in ref.iterdir():
  if f.suffix in ['.jpg','.tsv'] or f.name=='Basis.txt':shutil.copyfile(f,dest/f.name)
 if tag!='ReachViews':assert (ref/'Basis.txt').read_text().endswith('6\tTrue')
 rows=list(csv.reader((ref/'Marks.tsv').open(),delimiter='\t'))
 assert len(rows)==expected
 assert all(x[4:6]==['True','False'] for x in rows)
 print(tag,len(rows),'visible',sum(int(x[7])>0 for x in rows),'zero',[x[0] for x in rows if int(x[7])==0 and x[1]=='0'],'minimum hard',min(int(x[7]) for x in rows))
 if tag=='ReachFixed':
  print('known',sum(int(x[7])>0 for x in rows[:27]),'fresh',sum(int(x[7])>0 for x in rows[27:]))

  poses={r[0]:float(r[1].strip('()').split(',')[0]) for r in csv.reader((target/'ReachTrial'/'Marks.tsv').open(),delimiter='\t') if r[0].startswith('Splice Pier frames') and r[2]=='(1.00, 0.00, 0.00)'}
  assert len(poses)==2
  assert all(int(x[7])>0 for x in rows[:27])
  fronts=[float(x[3].strip('()').split(',')[0])>poses[x[2]] for x in rows[27:]]
  assert sum(fronts)==6
  assert all((int(x[7])>0)==front for x,front in zip(rows[27:],fronts))
  print('Fresh views matched all six marked faces and six unmarked backs')
