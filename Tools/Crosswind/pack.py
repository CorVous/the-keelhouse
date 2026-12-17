from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Rain register'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
assert (D/'FitWalk.tsv').read_bytes()==(D/'SavedWalk.tsv').read_bytes()
assert all(float(r[6])<.055 for r in table('SavedWalk'))
for suffix in ['Walk']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save'])
assert len(table('SavedWalk'))==108 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==24
rows=[];files=[]
def add(key,title,note):
 id=str(len(rows)+1).zfill(2)
 for mode in ('High','Night'):
  for stage,folder in [('Before','Before'),('Saved','After')]:
   path=folder+'/'+mode+'/'+id+'.jpg'
   src=D/stage/mode/(key+'.jpg')
   assert src.stat().st_size>3000
   (dest/path).parent.mkdir(exist_ok=True,parents=True)
   shutil.copyfile(src,dest/path);files.append(path)
 rows.append([id,id+'   '+title,note])

for shot in [
 ('Wet','The rain register','The measuring tubes follow the descending road.'),
 ('Climb','Uphill','The brass line leads past the station.'),
 ('Gate','At the fork','The level walk on the left passes beneath the sign.'),
 ('Landing','A brass saddle','The sill meets the top of the sloping road.'),
 ('Bench','Six cups','Copper tubes carry the readings down through the keeper’s table.'),
 ('Back','Leaving the shelter','Walk back through the sign to rejoin the road.'),
 ('Down','Downhill','The gauge frame braces the edge of the cantilever.'),
 ('Road','Upper bays','Brass ticks above the first run of diagonal braces follow the slope.'),
 ('Gauge','Reading the columns','Pale bands mark the six water levels. The tubes empty into one drain.'),
 ('Corner','Lower end','The last bay leaves a clear turn onto the lower bridge.'),
 ('Return','The lower bridge','The dark curb and orange line stop at the two posts.'),
 ('Split','Two ways up','The covered station sits above the landing for the round dial.')]:
 add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','lane_coordinate_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],r[1],*r[2:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Rain register.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==51 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
