"""Archive the two face-lighting trials and their held-out checks."""
from pathlib import Path
import csv,shutil
t=Path(__file__).resolve().parent
e=t/'Evidence'/'Facet'
for tag,n in [('FaceCost',4320),('FaceHold',8640),('FacetCost',8640)]:
 r=t/'Output'/tag
 d=e/tag;d.mkdir(exist_ok=True,parents=True)
 note=r.with_suffix('.txt').read_text()
 assert all(s in note for s in ['isDirty = False','same = True','restored = True','results = '+str(n)+' '])
 assert len((r/'Probe.tsv').read_text().splitlines())==n
 shutil.copyfile(r.with_suffix(".txt"),d/'Restored.txt')
 for k in ['Difference','Median','Probe','Properties','Folded']+(['Close'] if tag!='FaceCost' else []):
  shutil.copyfile(r/(k+'.tsv'),d/(k+'.tsv'))
 if tag=='FaceHold':
  for name in ['Keel Pipe shoes 8Original','Keel Pipe shoes 8World','Keel Pipe shoes 8Offset','Keel Pipe shoes 9Original','Keel Pipe shoes 9Offset']:
   shutil.copyfile(r/(name+'.jpg'),d/(name+'.jpg'))
 if tag=='FacetCost':
  for name in ['Keel Pipe shoes 3Original','Keel Pipe shoes 3Facet','PierOriginal','PierFacet','ReverseRainOriginal','ReverseRainFacet']:
   shutil.copyfile(r/(name+'.jpg'),d/(name+'.jpg'))
 if tag!='FaceCost':
  with (d/'Close.tsv').open() as f:rows=list(csv.DictReader(f,delimiter='\t'))
  for option in sorted({q['label'] for q in rows}):
   checks=[q for q in rows if q['label']==option]
   print(tag,option,len(checks),sum(int(x['visible'])>0 for x in checks),sum(int(x['above8']) for x in checks),sum(int(x['above32']) for x in checks))

