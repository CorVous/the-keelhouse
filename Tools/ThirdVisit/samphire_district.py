"""Audit both sides of district 14 with the same visibility controller as export."""
from samphire_collect import *
import re
for label in sys.argv[1:]:
 root=session(label)
 for f in ['Gate.tsv','Range.tsv','Angles.tsv','Inventory.tsv','Parts.tsv','Joins.tsv','Skyline.tsv','Aspects.txt']:
  if (root/f).exists():copy(root/f,e/label/f)
 gate=read(root/'Gate.tsv')
 modes=sorted({r['name'].split('Gate')[0] for r in gate})
 for mode in modes:
  records=[r for r in gate if r['name'].split('Gate')[0]==mode]
  assert len(set(r['name'] for r in records))==len(records)
  assert all((r['autoFar']=='True')==r['name'].endswith('Out') and int(r['redraw'])==0 for r in records)
  print(label,mode or 'Base',len(records),'seen',sum(int(r['near'])+int(r['far'])>0 for r in records))
  for bias in sorted(set(r['bias'] for r in records)):
   a=[r for r in records if r['bias']==bias]
   print('bias',bias,'sum',sum(int(r['changes']) for r in a),'over',sum(int(r['changes'])>120 for r in a),'worst',[(r['name'],r['changes']) for r in sorted(a,key=lambda r:-int(r['changes']))[:3]])
 for name in ('Gate84A180InNear','Gate84A180InFar'):
  if (root/(name+'.png')).exists():copy(root/(name+'.png'),e/label/(name+'.png'))
 if (root/'Joins.tsv').exists():print((root/'Joins.tsv').read_text())
