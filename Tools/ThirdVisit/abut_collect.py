"""Check the exact old cameras and retain the worst trial images and three paired regressions."""
import csv,shutil
from pathlib import Path
T=Path(__file__).resolve().parent
O=T/'Output'
E=T/'Evidence'/'Laneway'
p=O/'AbutPilot'
d=E/p.name
def tab(folder,f):
 with (folder/(f+'.tsv')).open(encoding='utf-8-sig') as stream:return list(csv.DictReader(stream,delimiter='\t'))
log=(O/(p.name+'.txt')).read_text(encoding='utf-8-sig')
assert all(k in log for k in ('isDirty = False','restored = True','reverted = 0','Count = 1370'))
assert log.split('activeUndo = ')[1].split(',')[0]==log.split('afterUndo = ')[1].split(',')[0]
data=tab(p,'Trials')
assert len(data)==len(set(r['key'] for r in data))==960
assert all(int(r['repeat'])==0 and r['district']=='325' for r in data)
original={r['key']:r for r in tab(E/'CrossingFinal','Trials') if 'District325' in r['key']}
controls={r['key'][3:]:r for r in data if r['key'].startswith('A-1')}
assert len(original)==96 and original.keys()<=controls.keys()
budget={r['arm']:int(r['triangles']) for r in tab(p,'Mesh')}
assert budget['-1']==10930
d.mkdir(exist_ok=True)
for f in ('Mesh.tsv','Trials.tsv','Session.txt'):
 if f=='Session.txt':(d/f).write_text(log,encoding='utf-8')
 else:shutil.copyfile(p/f,d/f)
print('Prior vs new control max pixel count difference',max(abs(int(v['change'])-int(controls[k]['change'])) for k,v in original.items()))
out=['arm\tfaces\tprofile\tn\tvisible\tflags\tpeak\tview']
for arm,faces in budget.items():
 for profile,n in [('Wide',48),('High',48),('Reserve',64),('Deck',32)]:
  subset=[r for r in data if r['key'].startswith('A'+arm+profile)]
  assert len(subset)==n
  peak=max(subset,key=lambda r:int(r['change']))
  count=sum(int(r['nearArea'])+int(r['farArea'])>0 for r in subset)
  assert count>0
  flags=sum(int(r['change'])>120 for r in subset)
  out.append('\t'.join(map(str,[arm,faces,profile,n,count,flags,peak['change'],peak['key']])))
  for r in subset:
   if r==peak or r['key'].split('District')[-1] in ('325e0v1','325e0v2','325e0v6') and profile=='Reserve':
    for side in ['Near','Far']:
     f=r['key']+side+'.jpg'
     shutil.copyfile(p/f,d/f)
(d/'Summary.tsv').write_text('\n'.join(out)+'\n',encoding='utf8')
print('\n'.join(out))

