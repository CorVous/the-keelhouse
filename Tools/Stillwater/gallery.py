from pathlib import Path
import json,zipfile,shutil
root=Path(__file__).resolve().parent
dest=root.parents[1]/'Concepts/Keelhouse/Water and light'
dest.mkdir(exist_ok=True)
def table(name):
 return {(a,b):vals for a,b,*vals in (s.split('\t')for s in (root/(name+'.tsv')).read_text().splitlines()[1:])}
pix=table('Pixels')
times=table('Times')
names={'Harp':'Salt Harp','Reef':'Reef approach','Bank':'Above the bank','Arc':'Market arcade','West':'West bridge','Rain':'Rain Comb','Steps':'Stepped basins','BelowPool':'Inside the basin','Crest':'Sea fans','Fleece':'Fleece gardens','Start':'Nacre roofs'}
files=['Index.html'];data=[]
def include(group,key,label):
 i=len(data);imgs=[]
 for side in ('A','B'):
  n=f'{i:02}{side}.jpg'
  shutil.copyfile(root/'Output'/group/(side+key+'.jpg'),dest/n)
  files.append(n);imgs.append(n)
 t=times.get((group,key))
 ms=[float(t[0]),float(t[1]),int(t[3]),float(t[2])]if t else None
 data.append(dict(name=label+' · '+names.get(key,key),a=imgs[0],b=imgs[1],diff=int(pix[group,key][0]),note='Lighting comparison at '+('midnight' if label=='Night' else 'high sun'),ms=ms,w=times['Wide',key][:2]if t else None))
for key in ('Harp','Reef','Rain','Bank','Arc','Nursery','West','Steps','Crest','BelowPool','Lark','Intake'):include('Combined',key,'Both')
for g,label in [('High','Day'),('Night','Night')]:
 for key in ('Arc','Harp','Fleece','Start','Yard','Bank'):include('Saved/'+g,key,label)
(dest/files[0]).write_text((root/'Compare.html').read_text(encoding='utf8').replace('@@DATA@@',json.dumps(data)),encoding='utf8')
for n in ['Times.tsv','Pairs.tsv','Pixels.tsv','Views.tsv','README.md']:
 shutil.copyfile(root/n,dest/n);files.append(n)
with zipfile.ZipFile(dest/'Water and light.zip','w',compression=zipfile.ZIP_DEFLATED)as z:
 for n in files:z.write(dest/n,n)
with zipfile.ZipFile(dest/'Water and light.zip')as z:
 assert z.testzip()==None and len(z.namelist())==54
 print(z.filename,Path(z.filename).stat().st_size)
