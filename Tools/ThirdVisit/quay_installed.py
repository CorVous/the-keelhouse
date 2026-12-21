"""Matched views and checks of previously unseen directions at the weather sheds."""
from quay_report import E,O,read,keep,recover,csv,shutil
def archive(tag):
 d=E/tag
 d.mkdir(exist_ok=True)
 recover(tag)
 p=O/tag
 for n in ('Colliders.txt','Skyline.tsv'):
  shutil.copyfile(p/n,d/n)
 assert int((p/'Colliders.txt').read_text(encoding='utf-8-sig'))==3524
 sky=read(p/'Skyline.tsv')
 assert len(sky)==36 and sky[2]['district']=='12' and sky[2]['full']=='30868' and sky[2]['reduced']=='7044'
 return p,d
def compare():
 p,d=archive('QuayFitted')
 for n in ('Parts.tsv','Frames.tsv','Bias.txt'):shutil.copyfile(p/n,d/n)
 parts=read(E/'Parts.tsv')
 fresh=read(p/'Parts.tsv')
 assert len(parts)==len(fresh) and len([r for r in parts if r['id']=='493'])==45
 for x,y in zip(parts,fresh):
  if x['id']!='493' or x['level']=='0':assert x==y
  else:assert x['name']==y['name'] and x['mat']==y['mat'] and x['mesh']!=y['mesh']
 before=read(E/'Frames.tsv')
 after=read(p/'Frames.tsv')
 assert len(before)==len(after)==150
 with (d/'Changes.tsv').open('w',newline='',encoding='utf8') as file:
  w=csv.writer(file,delimiter='\t',lineterminator='\n')
  w.writerow('id view cut side level force old32 new32 delta32'.split())
  for x,y in zip(before,after):
   fields='id view cut side level force'.split()
   assert all(x[k]==y[k] for k in fields)
   assert all(abs(float(x[k])-float(y[k]))<.002 for k in ('x','y','z','metres'))
   if y['force'] in ['-1',y['level']]:assert int(y['n8'])==0
   w.writerow([*[x[k] for k in fields],x['n32'],y['n32'],int(y['n32'])-int(x['n32'])])
 for n in ['493_Desktop_-1_0_2.jpg','493_Wide_0_1_auto.jpg','493_Wide_1_1_auto.jpg']:shutil.copyfile(p/n,d/n)
def reserve():
 p,d=archive('QuayCompare')
 for n in ('Meshes.tsv','Check.tsv'):shutil.copyfile(p/n,d/n)
 rows=read(p/'Check.tsv')
 assert len(rows)==480
 counts=['near','same','oldmiddle','middle','oldend','end','olddistrict','district','sky','hidden']
 groups={}
 for r in rows:
  v=(r['bearing'],r['view'],r['station'])
  groups.setdefault(v,{})[r['mode']]=r
 assert len(groups)==48 and all(set(g)==set(counts) for g in groups.values())
 for k,g in groups.items():
  assert int(g['same']['n8'])==0,(k,g['same'])
  arm=g['near']['active']
  assert int(g[arm]['auto8'])==0,(k,g[arm])
 visible={k:g for k,g in groups.items() if int(g['hidden']['n8'])>0}
 print(len(visible),'visible of',len(groups))
 with (d/'Checks.tsv').open('w',newline='',encoding='utf8') as file:
  w=csv.writer(file,delimiter='\t',lineterminator='\n')
  w.writerow('bearing view station active visible8 same8 expected8 middleBefore middleAfter endBefore endAfter districtBefore districtAfter sky'.split())
  for k,g in groups.items():
   a=g['near']['active']
   w.writerow([*k,a,g['hidden']['n8'],g['same']['n8'],g[a]['auto8'],*[g[r]['n32'] for r in counts[2:-1]]])
 for name in ['middle','end','district']:
  metrics={k:(int(g['old'+name]['n32']),int(g[name]['n32'])) for k,g in visible.items()}
  n=sum(a for a,b in metrics.values())
  m=sum(b for a,b in metrics.values())
  print(name,n,m,'largest new',max((b,k) for k,(a,b) in metrics.items()),'regressions',[(k,a,b) for k,(a,b) in metrics.items() if a<b])
  assert m<n
  sample=max((b,k) for k,(a,b) in metrics.items() if k[2] in ['close','before','middle'])[1]
  for label in ['near','old'+name,name]:
   n='_'.join((*sample,label))+'.jpg'
   shutil.copyfile(p/n,d/n)
if __name__=='__main__':compare();reserve()
