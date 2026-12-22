"""Audit paired switches at each model's own cut, in isolation and inside the ship."""
from pathlib import Path
import csv,shutil,collections,sys
from mirror_report import metrics
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Offing'
def read(f):
 return list(csv.reader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def save(f,rows):
 with f.open('w',newline='',encoding='utf8') as out:csv.writer(out,delimiter='\t',lineterminator='\n').writerows(rows)
def load(tag,files,frames=None):
 f=t/'Output'/('Offing'+tag)
 msg=f.with_suffix('.txt').read_text(encoding='utf-8-sig')
 assert all(s in msg for s in ['restored = True','isDirty = False','same = True','Count = 1370']),msg
 if frames:assert f'built = {frames},' in msg
 if tag in ('Verify','Edges'):
  p=e/tag
  p.mkdir(exist_ok=True,parents=True)
  assert sorted(read(f/'Roster.tsv'))==sorted(read(t/'Evidence'/'Lintel'/'Walk'/'Roster.tsv'))
  for item in ['Roster',*files]:shutil.copyfile(f/(item+'.tsv'),p/(item+'.tsv'))
  shutil.copyfile(f.with_suffix('.txt'),p/'Run.txt')
  return p
 a=list(csv.DictReader((f/'Audit.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
 singles={r['group'] for r in a if metrics(r)['unbatched']}
 print('unbatched',tag,singles)
 original={'Long view 1220','Long view 1221'}
 assert original<=singles and all(r['material']=='The Exchange' and r['faces']==r['shown_faces'] and r['material_match']=='True' for r in a if r['group'] in singles-original)
 assert len(a)==1370 and not any(any(v for k,v in metrics(r).items() if k!='unbatched') for r in a)
 p=e/tag
 p.mkdir(exist_ok=True,parents=True)
 roster=read(f/'Roster.tsv')
 baseline=read(t.parent/'Tenth'/'JoinedList.tsv')
 assert {r[0] for r in roster if r[2]=='False' and r[1]!='The Exchange'}=={'953960914','1032070106'}
 assert {r[3] for r in roster if r[2]=='False'}==singles
 assert sorted((r[0],r[1],r[3]) for r in roster)==sorted((r[0],r[1],r[3]) for r in baseline)
 for item in ['Audit','Roster',*files]:shutil.copyfile(f/(item+'.tsv'),p/(item+'.tsv'))
 shutil.copyfile(f.with_suffix('.txt'),p/'Run.txt')
 return p
