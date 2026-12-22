"""Collect all same-eye runs and independently reconstruct differences from PNGs."""
from pathlib import Path
import csv,shutil,sys
import numpy as np
from PIL import Image
t=Path(__file__).resolve().parent
o=t/'Output'
e=t/'Evidence'/'Laneway'
for tag in sys.argv[1:]:
 assert tag in ('Aisle','AisleHold','AisleDesk','Periphery','PeripheryCheck','PeripheryHold','PeripheryFinal')
 a=o/tag
 b=e/tag
 b.mkdir(exist_ok=True)
 session=(o/(tag+'.txt')).read_text(encoding='utf-8-sig')
 assert all(k in session for k in ('same = True','isDirty = False','restored = True'))
 (b/'Session.txt').write_text(session.rstrip()+'\n')
 def table(name):
  with (a/(name+'.tsv')).open(encoding='utf-8-sig') as f:
   return list(csv.DictReader(f,delimiter='\t'))
 models=table('Models')
 rows=table('Views')
 edge=tag.startswith('Periphery')
 final=tag=='PeripheryFinal'
 n=0 if final else 12 if tag=='PeripheryHold' else 9 if edge else 67 if tag=='Aisle' else 37 if not edge else 0
 groups=sorted(set(r['group'] for r in rows))
 assert len(groups)==(1 if tag=='Aisle' else 22 if edge else 3)
 assert len(rows)==len(set(r['key'] for r in rows)) and (not n or len(rows)==n*len(groups))
 assert all(r['part']=='Mending Spare cloth '+str(int(r['index'])-3768) and r['level']=='0' for r in models)
 assert set(groups)<=set(r['index'] for r in models)
 assert all(int(r['noDraw'])==int(r['repeat'])==int(r['forcedNearError'])==int(r['forcedFarError'])==0 for r in rows)
 assert all(int(r['mask'])>=int(r['inside']) and int(r['cut'])>=int(r['inside']) for r in rows)
 assert int(session.split('built = ')[1].split(',')[0])==len(rows)*8+(21 if final else 0)
 for name in ['Views.tsv','Models.tsv']:shutil.copyfile(a/name,b/name)
 def image(key,r,output):
  frames=[np.asarray(Image.open(a/(key+suffix+'.png')).convert('RGB')).astype('int16') for suffix in ['A','B','Mask']]
  diff=np.abs(frames[0]-frames[1]).sum(axis=2)
  mask=frames[2][:,:,0]>0
  assert int((diff>60).sum())==int(r['cut']) and int((diff[mask]>60).sum())==int(r['inside'])
  assert mask.sum()==int(r['mask']) and int(diff[mask].max(initial=0))==int(r['maskedPeak'])
  yy,xx=np.where(mask)
  if len(xx):
   x,y=(xx.min()+xx.max())//2,(yy.min()+yy.max())//2
   size=max(32,int(xx.max()-xx.min())//2+10,int(yy.max()-yy.min())//2+10)
   box=np.s_[max(0,y-size):y+size,max(0,x-size):x+size]
   panels=[v[box] for v in frames]
   pic=Image.fromarray(np.hstack(panels).astype('uint8'))
   pic.save(b/(output+'.png'))
 summary=['group\tviews\tlit\tunobserved\tpeak\tinside\tworst\tflags\tclose\toutsideMask']
 for group in groups:
  cases=[r for r in rows if r['group']==group]
  remote=[r for r in cases if float(r['distance'])>30]
  near=[r for r in cases if float(r['distance'])<3]
  assert len(near)==(4 if final and group=='3771' else 0 if edge else 1)
  if final and group=='3771':assert max(int(q['inside']) for q in near)>120
  assert final or all(int(r['inside'])>120 or (group=='3771' and int(r['inside'])==0) for r in near)
  k='Peak'+group
  key=(a/(k+'.txt')).read_text(encoding='utf-8-sig').strip()
  r=next(r for r in remote if r['key']==key)
  assert int(r['cut' if edge else 'inside'])==max(int(q['cut' if edge else 'inside']) for q in remote)
  if tag!='Aisle':
   image(k,r,k)
   for q in near:
    if not final or int(q['cut'])>0:image(q['key'],q,'Close'+group+('_'+q['key'] if final else ''))
  lit=sum(int(q['inside'])>0 for q in remote)
  flags=[q for q in remote if int(q['cut'])>120]
  for q in flags:image(q['key'],q,q['key'])
  summary.append('\t'.join(map(str,[group,len(remote),lit,len(remote)-lit,max(int(q['cut']) for q in remote),r['inside'],key,len(flags),max(int(q['inside']) for q in near) if near else '-',sum(int(q['cut'])-int(q['inside']) for q in remote)])))
 print(tag,len(rows),sum(int(r['inside'])>0 for r in rows if float(r['distance'])>30),sum(int(r['cut'])>120 for r in rows if float(r['distance'])>30),max(int(r['cut']) for r in rows if float(r['distance'])>30))
 (b/'Summary.tsv').write_text('\n'.join(summary)+'\n')

