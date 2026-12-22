"""Verify the raw, packed and view-dependent cases. Reads the retained records by default."""
from pathlib import Path
import csv,sys,shutil
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'TideMarks'
if '--collect' in sys.argv:
 for stage in ('Contacts','Angle','Finish'):
  src=O/('Range'+stage)
  dst=E/stage;dst.mkdir(parents=True,exist_ok=True)
  shutil.copyfile(src.with_suffix('.txt'),dst/'Restore.txt')
  for file in src.iterdir():
   if file.name in ('Contacts.tsv','Angles.tsv') or file.suffix=='.jpg' and (
     file.stem in ['D314_194A','D314_194B','D314_194A0','D314_194A0L','D295_110A','D295_110B','D233_608A','D233_608B'] or
     file.stem.startswith(('D233_608A0','D233_608A3','D233_608B2','D233_608B8','D233_608A10'))):
    shutil.copyfile(file,dst/file.name)
def rows(p):
 with (E/(p+'.tsv')).open() as f:return list(csv.DictReader(f,delimiter='\t'))
def check():
 for stage in ('Contacts','Angle','Finish'):
  assert all(k in (E/stage/'Restore.txt').read_text() for k in ['restored = True','same = True','isDirty = False'])
  d=rows(stage+'/Contacts')
  assert len(d)==(24 if stage=='Contacts' else 12)
  assert all(int(r['Pixels'])>0 and int(r['Repeat'])==0 for r in d)
  for r in d:
   key=int(r['District'])
   assert key in [233,295,314]
   if key==314:assert r['Up']==r['Down']==r['Front']=='0' and r['Buried']=='25'
   else:
    assert r['Up']=='2'
    assert r['Down']==('0' if key==233 and stage=='Finish' else '2')
   if key==233:assert int(r['Packed'])==(1230 if stage=='Finish' else 1232)
 for stage in ('Angle','Finish'):
  d=rows(stage+'/Angles')
  assert len(d)==(72 if stage=='Angle' else 84)
  assert all(int(r['Repeat'])==0 and int(r['Pixels'])>0 for r in d)
  for name in ['Range 08','Quarter 295','Quarter 314']:
   g=[r for r in d if r['Mesh']==name]
   def peak(k):return max(int(r[k]) for r in g)
   print(stage,name,len(g),*[peak(k) for k in ['Above8','Below8','Above60','Below60','Delta047','Delta083','Near003']])
   if name=='Quarter 295':assert peak('Above60')==peak('Below60')==0
   if name=='Quarter 314':assert peak('Above8')==peak('Below8')==peak('Near003')==0
   if name=='Range 08':
    assert {int(r['Azimuth']) for r in g}==set(range(6 if stage=='Angle' else 12))
    if stage=='Angle':assert peak('Above60')>50000
    else:assert peak('Above8')==0
if __name__=='__main__':check()
