from pathlib import Path
import json,zipfile,shutil
root=Path(__file__).resolve().parent
dest=root.parents[1]/'Concepts/Keelhouse/Long sightlines'
dest.mkdir(exist_ok=True)
def table(name):
 return {a:b for a,*b in (r.split('\t') for r in (root/(name+'.tsv')).read_text().splitlines()[1:])}
c=table('Counts');t=table('Times');p=table('Pixels')
files=['Index.html'];data=[]
names={'Harp':'Salt Harp','Reef':'Reef approach','Bank':'Above the bank','Arc':'Market arcade','Homes':'Nacre roofs','West':'West bridge','PNear':'Salt pans · near','PEast':'Salt pans · east','Rain':'Rain Comb','Bottom':'Under the walkway'}
for i,key in enumerate(['Reef','Bank','Harp','Homes']+[k for k in p if k not in ('Reef','Bank','Harp','Homes')]):
 img=[]
 for side in ('A','B'):
  name=f'{i:02}{side}.jpg'
  shutil.copyfile(root/'Output/Matched'/(side+key+'.jpg'),dest/name)
  files.append(name);img.append(name)
 data.append(dict(name=names.get(key,key),a=img[0],b=img[1],diff=int(p[key][0]),
  c=[int(c[key][2]),int(c[key][3]),float(c[key][5])] if key in c else None,
  ms=[float(t[key][0]),float(t[key][1]),int(t[key][3])] if key in t else None))
assert len(data)==19 and len(t)==8 and len(c)==16
(dest/files[0]).write_text((root/'Compare.html').read_text(encoding="utf-8").replace('@@DATA@@',json.dumps(data)),encoding='utf-8')
for n in ['Counts.tsv','Pixels.tsv','Views.tsv','Times.tsv','README.md']:
 shutil.copyfile(root/n,dest/n)
 files.append(n)
with zipfile.ZipFile(dest/'Long sightlines.zip','w',compression=zipfile.ZIP_DEFLATED)as z:
 for n in files:z.write(dest/n,n)
with zipfile.ZipFile(dest/'Long sightlines.zip')as z:
 assert z.testzip()==None and len(z.namelist())==44
 print(z.filename,Path(z.filename).stat().st_size)
