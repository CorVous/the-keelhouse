"""Validate all central camera captures, including a repeat to estimate residual motion."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
tag='BollardWaterSurvey'
p=t/'Output'/tag
d=t/'Evidence'/'Bollard'/tag
d.mkdir(exist_ok=True,parents=True)
report=p.with_suffix('.txt').read_text(encoding='utf-8-sig')
assert all(key in report for key in ['same = True','isDirty = False','restored = True'])
rows=list(csv.DictReader((p/'Frames.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
assert len(rows)==496 and len(set(r['site'] for r in rows))==124
for k in ['Standard','Middle','Long','Repeat']:
 group=[r for r in rows if r['mode']==k]
 assert len(group)==124 and len({r['site'] for r in group})==124
 print(k,'sites with pixels above 8',sum(int(r['over8'])>0 for r in group),'max',max(int(r['peak']) for r in group))
 for r in sorted(group,key=lambda r:-int(r['over8']))[:6]:
  if int(r['over8']):print(r['site'],r['peak'],r['over8'],r['over32'])
for name in ['Grid','Frames','Properties','Ownership']:shutil.copy(p/(name+'.tsv'),d/(name+'.tsv'))
shutil.copy(p.with_suffix('.txt'),d/'Restore.txt')
for view in ['Rail2_7','Rail0_7','Rail1_2']:
 for mode in ['Standard','Middle']:
  name=view+mode+'.jpg'
  shutil.copy(p/name,d/name)
shutil.copy(t/'Output'/'BollardMaps.tsv',d.parent/'BollardMaps.tsv')
for k in ('BollardWater','BollardWaterHold',tag):
 shutil.copy(t/'Output'/k/'Choice.tsv',d.parent/k/'Choice.tsv')

