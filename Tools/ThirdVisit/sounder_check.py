"""Summarise transitions, including the step to an empty profile. Preserve unfavourable directions."""
import shutil,csv,statistics,sys
from pathlib import Path
t=Path(__file__).resolve().parent
o=t/'Output'
p=t/'Evidence'/'Sounder'
def save(src,dest):
 dest.parent.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(src,dest)
def log(key,files,folder=None):
 d=p/(folder or key)
 record=(o/(key+'.txt')).read_text()
 assert all(s in record for s in ('same = True','isDirty = False','restored = True')),record
 save(o/(key+'.txt'),d/'Restore.txt')
 for f in files:save(o/key/f,d/f)
def roofs():
 dirs=['ShoalSavedMaskSounder'+k for k in ['Old','New']]
 scans=[]
 for name in dirs:
  d=o/name
  log(name,['Changed.tsv','Pairs.tsv','Pool.tsv']+[x.name for x in d.glob('*.jpg') if x.name.startswith(('View','East','Pair'))],name[-3:])
  data={}
  for row in csv.reader((d/'Pairs.tsv').open(encoding='utf-8-sig'),delimiter='\t'):
   i,n,k,a,mode,dist,fov,before,after,lost,added,c=row
   key=int(i),n,int(k),int(a)
   assert key not in data
   data[key]=(float(dist),int(before),int(after),int(lost)+int(added))
  assert len(data)==440
  scans.append(data)
 before,after=scans
 assert before.keys()==after.keys()
 old=(o/dirs[0]/'Pool.tsv').read_text().splitlines()
 new=(o/dirs[1]/'Pool.tsv').read_text().splitlines()
 assert len(old)==len(new)==4124
 def parts(line):
  a=line.split('\t');return a[:4],list(map(float,a[4].split()))
 changed=set()
 for i,(x,y) in enumerate(zip(old,new)):
  a,u=parts(x);b,v=parts(y)
  assert a==b and len(u)==len(v)
  if any(abs(q-r)>.001 for q,r in zip(u,v)):
   assert b[1].endswith((' canopy',' landing')) and abs(v[-1]-(286 if b[1].endswith(' canopy') else 320))<.005
   assert all(abs(q-r)<.001 for q,r in zip(u[:-1],v[:-1]))
   changed.add(i)
 assert len(changed)==40,len(changed)
 out=['id\tstation\tlevel\tview\tstep\tprior_m\tcurrent_m\tprior_xor\tcurrent_xor\tdifference']
 by={}
 for key,x in before.items():
  i,n,k,a=key
  end=(i,n,k+1,a) not in before
  stage=('roof end' if n.endswith(' canopy') else 'landing end') if end else ('second' if k==1 else 'first')
  y=after[key]
  by.setdefault(stage,[]).append((x[3],y[3]))
  out.append('\t'.join(map(str,(*key,stage,x[0],y[0],x[3],y[3],y[3]-x[3]))))
 (p/'Roofs.tsv').write_text('\n'.join(out)+'\n')
 for k,pairs in by.items():
  print(k,len(pairs),'old new',sum(x for x,y in pairs),sum(y for x,y in pairs),'worse',sum(y>x for x,y in pairs),'max delta',max(y-x for x,y in pairs))
 print('worst',sorted(out[1:],key=lambda r:-int(r.split('\t')[-1]))[:3])
if sys.argv[1]=='roofs':roofs()
if sys.argv[1]=='rail':
 for k in ('Survey','Weld','Roof'):save(o/('Sounder'+k+'.tsv'),p/(k+'.tsv'))
 log('Sounder',['Bench.tsv','Rail2_5.tsv','Rain.tsv','Pier.tsv','ReverseCrest.tsv']+[x.name for x in (o/'Sounder').glob('*.jpg')],'Views')
 for name in ('Cross','Flip'):log('Sounder'+name,['Cross.tsv','Labels.tsv'],name)
 log('SounderPush',['Uploads.tsv','Angles.tsv'],'Push')
 print('rail checks saved')

if sys.argv[1]=='order':
 from PIL import Image,ImageChops
 import numpy as np
 summary=['cohort\tsite\trender_queue\tn\tmedian_ms\tpaired_delta_ms\tfaster_pairs\tchanged_pixels\tmax_channel_delta']
 for group,sites in [('Order',['Rain','Pier','ReverseCrest']),('Held',['Backwash','Down','Orchard'])]:
  name='Sounder'+group
  log(name,['Order.tsv']+(['Hull.txt'] if group=='Held' else []),group)
  for site in sites:
   times={}
   for loc,g,n,f,s,m in csv.reader((o/name/'Order.tsv').open(encoding='utf-8-sig'),delimiter='\t'):
    if loc==site and int(n)>0:times.setdefault(int(g),[]).append(float(m))
   ref=Image.open(o/name/(site+'_0.png'))
   for k,clock in sorted(times.items()):
    pix=Image.open(o/name/(site+'_'+str(k)+'.png'))
    diff=np.array(ImageChops.difference(ref,pix))
    assert len(clock)==(12 if group=='Held' else 8)
    pairs=[a-b for a,b in zip(clock,times[0])]
    summary.append('\t'.join(map(str,[group,site,2000+k,len(clock),round(statistics.median(clock),5),round(statistics.median(pairs),5),sum(x<0 for x in pairs),int((diff.max(2)>0).sum()),diff.max()])))
    if k==10:pix.resize((640,360)).save(p/group/(site+'.jpg'),quality=93)
 (p/'Order.tsv').write_text('\n'.join(summary)+'\n')
 print('\n'.join(summary))
if sys.argv[1]=='final':
 key='ShoalSavedMaskSounderFinal'
 d=o/key
 log(key,['Pairs.tsv','Changed.tsv','Moves.tsv','Cuts.tsv','Eyes.tsv','Pool.tsv']+[x.name for x in d.glob('*.jpg') if x.name.startswith(('View','East','Pair'))],'Final')
 for f in ['Pairs.tsv','Changed.tsv','Pool.tsv']:
  assert (d/f).read_bytes()==(o/'ShoalSavedMaskSounderNew'/f).read_bytes(),f
 def read(q):
  return list(csv.reader(q.open(encoding='utf-8-sig'),delimiter='\t'))
 curr=read(d/'Moves.tsv')
 assert len(curr)==850,len(curr)
 lines=['step\tprior\tsaved\tdelta\trestore']
 for tag,stage in [('W','Saved'),('R','SavedReturn')]:
  previous=read(o/('Shoal'+stage)/'Moves.tsv')
  cohort=[r for r in curr if r[0][0]==tag]
  assert len(previous)==len(cohort)
  for a,b in zip(previous,cohort):
   assert tag+a[0]==b[0]
   lines.append('\t'.join([b[0],a[1],b[1],str(int(b[1])-int(a[1])),b[2]]))
  print(stage,sum(int(a[1]) for a in previous),sum(int(a[1]) for a in cohort),max(int(a[2]) for a in cohort))
 (p/'Route.tsv').write_text('\n'.join(lines)+'\n')
 diffs=sorted(lines[1:],key=lambda r:-int(r.split('\t')[3]))
 print('regressions',sum(int(r.split('\t')[3])>120 for r in diffs))
 print(diffs[:5],diffs[-5:])
 for line in set(diffs[:4]+diffs[-4:]):
  for suffix in ['Auto','Prior']:
   path=d/(line.split('\t')[0]+suffix+'.jpg')
   if path.exists():save(path,p/'Focus'/path.name)
if sys.argv[1]=='marsh':
 d=o/'SounderMarsh'
 for f in d.iterdir():
  if f.suffix in ('.tsv','.jpg'):save(f,p/'Marsh'/f.name)
 rows=list(csv.reader((d/'Mesh.tsv').open(encoding='utf-8-sig'),delimiter='\t'))
 for key,count in [('Reed island',39),('Bloom Red fen ',6)]:
  rows8=[x for x in rows if x[0].startswith(key)]
  assert len(rows8)==count and all(x[3]=='False' for x in rows8)
 print(rows[0])
 for tag in ['RShore61','RCrane21','RCloth70','WCloth58']:
  for suffix in ['Auto','Prior']:
   save(o/'ShoalSavedMaskSounderFinal'/(tag+suffix+'.jpg'),p/'Focus'/(tag+suffix+'.jpg'))
