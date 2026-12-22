"""Check the compiled controller, its array order, mesh buffers and ordinary field of view."""
from offing_load import read,save,t,shutil
import offing_load,csv
import numpy as np
from PIL import Image
e=t/'Evidence'/'Offing'

p=offing_load.load('Verify',['Skyline','SkylineViews','Controller'],16)
src=t/'Output'/'OffingVerify'
def parse(f):
 return list(csv.DictReader(f.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
def ints(f):return [{k:int(v) for k,v in r.items()} for r in parse(f)]
inventory=ints(p/'Skyline.tsv')
exp=ints(t/'Evidence'/'Breakwater'/'BreakTurns'/'Inventory.tsv')
paths=parse(p/'SkylineViews.tsv')
acts=parse(p/'Controller.tsv')
assert len(acts)==len(inventory)==len(exp)==18
assert len(paths)==132 and len({r['view'] for r in paths})==124
for i,(a,b,c) in enumerate(zip(inventory,exp,acts)):
 assert i==a['index'] and a['district']==b['district']==int(c['group'])
 assert a['vertices']==b['trialVertices'] and a['full']==b['faces'] and a['reduced']==b['candidate']
 assert a['near']==b['entry'] and a['far']==b['exit']==a['near']+96
 assert int(c['passes'])==8 and int(c['teleports'])==16 and int(c['changes'])==16 and float(c['max_m'])<40
 assert float(c['near_outside'])<=a['near'] and float(c['far_inside'])>=a['far']
for r in paths:
 active=[a for a in inventory if (int(r['mask'])>>a['index'])&1]
 assert len(active)==int(r['count']) and int(r['faces_removed'])==sum(a['full']-a['reduced'] for a in active)
print('faces',sum(a['full'] for a in inventory),sum(a['reduced'] for a in inventory),'bytes',sum(a['bytes'] for a in inventory))
print('calls',sum(int(r['calls']) for r in acts),'changes',sum(int(r['changes']) for r in acts),'teleports',sum(int(r['teleports']) for r in acts),'max lag m',max(float(r['max_m']) for r in acts))
# Timing comparisons are based on raw frames. These JPEG comparisons only
# check that the installed code rendered the same camera and general content.
checks=[['view','original_mean_abs','trial_mean_abs','original_above_60','trial_above_60']]
for row in paths[124:]:
 name=row['view']
 f=src/(name+'.jpg')
 shutil.copyfile(f,p/f.name)
 def pixels(x):
  rgb=np.asarray(Image.open(x),np.int16)
  assert rgb.shape==(1080,1920,3)
  return rgb
 data=pixels(f)
 err=[np.abs(data-pixels(t/'Output'/'BreakTurns'/(name+tag+'.jpg'))) for tag in ['Original','Tapered']]
 checks.append([name,*[round(float(d.mean()),3) for d in err],*[int((d.sum(axis=2)>60).sum()) for d in err]])
 print(*checks[-1])
save(e/'Photos.tsv',checks)
