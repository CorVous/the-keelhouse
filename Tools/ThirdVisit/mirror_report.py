from pathlib import Path
import csv,sys,collections,math
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Mirror'
e.mkdir(exist_ok=True)
def read(k):
 f=o/('Mirror'+k)
 report=f.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(w in report for w in ['same = True','isDirty = False','restored = True','Count = 1370']),report[:300]
 rows=list(csv.DictReader((f/'Audit.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 assert len(rows)==1370
 return rows
def metrics(r):
 return dict(geometry=r['faces']!=r['shown_faces'] or not 0<=float(r['max_corner_m'])<0.0006,faces=r['faces']!=r['shown_faces'],range=float(r['max_cut_m'])>.001,pivot=float(r['center_error_m'])>.0001,material=r['material_match']!='True',unbatched=r['is_batch']!='True')
def stats(label,rows):
 print(label,len(rows),{k:sum(metrics(r)[k] for r in rows) for k in metrics(rows[0])},'any',sum(any(metrics(r).values()) for r in rows),'faces',sum(int(r['faces']) for r in rows),sum(int(r['shown_faces']) for r in rows))
 print('max corner error',max(float(r['max_corner_m']) for r in rows))
if __name__=='__main__':
 rows=read('Control') if len(sys.argv)>1 else read('Stock')
 if len(sys.argv)==1:
  chosen=[r for r in rows if r['partition']=='diagnose']
  stats('diagnosis',chosen)
  for k in ['faces','geometry','range','material']:
   print(k,[(r['group'],r['faces'],r['shown_faces'],r['max_corner_m'],r['max_cut_m']) for r in chosen if metrics(r)[k]][:3])
 else:
  fixed=read('Walk') if 'walk' in sys.argv else read('Aligned')
  for a,b in zip(rows,fixed):
   assert all(a[k]==b[k] for k in ('ordinal','partition','renderer','group','faces','source_ranges','material','profile')),(a,b)
  for tag,entries in [('Stock',rows),('Aligned',fixed)]:
   for k in ['diagnose','reserve','all']:stats(tag+' '+k,[r for r in entries if k=='all' or r['partition']==k])
   label='Control' if tag=='Stock' else ('Walk' if 'walk' in sys.argv else 'Aligned')
   for f in [label+'.txt',label+'/Audit.tsv']:
    (e/(tag+Path(f).suffix)).write_bytes((o/('Mirror'+f)).read_bytes())
  assert all(not any(metrics(r).values()) for r in fixed)

