from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Open crossings'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Motion']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==216 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==150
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
 ('Spool','The Spool landing','The red sill marks the north walk into Molt.'),
 ('SpoolBack','Returning to the pier','The posts stop at the edges of the approaching path.'),
 ('SpoolTop','A third exit','Follow the northern boards past the round inlay.'),
 ('Under','Underpass','The path descends at a slight angle to the platform.'),
 ('UnderBack','From the slope','The handrail ends follow the offset of the walk.'),
 ('UnderStep','Fitted boards','A short run of boards eases the drop beyond the threshold.'),
 ('South','Southern road','The road rises between the guard posts.'),
 ('SouthBack','Market approach','The center of the pier stays open to crossing traffic.'),
 ('SouthTop','Meeting the road','The first planks of the slope stop at the pier edge.'),
 ('Flaring','Salt Harp','Cross the full width of the deck here to reach the swimming stair.'),
 ('Brine','Shared timber','The boards span both walks as far as the split.'),
 ('Divide','Two arrows','The two inner ropes begin at a single post.'),
 ('Left','Returning along the first branch','Follow the inside rope back to the junction.'),
 ('Right','The other approach','Look across the junction toward the striped beacon.'),
 ('Rescue','Swimming stair','A low view from the side of the walk.'),
 ('UnderTop','The angled crossing','Notice where the opening falls relative to the center of the pier.')]:
 add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible rails'][int(r[0])],['Spool','South','Under','Branch A','Branch B','Crossing'][int(r[1])],*r[2:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Open crossings.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==67 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
