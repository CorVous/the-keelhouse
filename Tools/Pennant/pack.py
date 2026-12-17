from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/The players door'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors','Skin']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==432 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==30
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
 ('Timber','On the climb','A timber lip follows the line of the gutter. The first boards are shorter on the uphill side.'),
 ('Tongue','From above','The mouth of the bridge follows the road edge between the two lamps.'),
 ('Sill','Slings','Compare the old diagonal cut with the new straight edge.'),
 ('Shin','Down the slope','Look along the low side of the crossing. The support beam sits under the blue deck.'),
 ('Port','Intake','A bronze expansion joint sits between the two lamps along the Intake.'),
 ('Spur','Head Reach','The pale spur now stops at the junction. A narrow band of metal spans the joint.'),
 ('Aisle','The side aisle','Follow the strip of boards between the hanging kites and the rail. The display stayed in place.'),
 ('Seat','From the drum','Pass the pointed end of the display before turning toward the bridge.'),
 ('Feather','North feeder','The lamps mark the opening for the wooden crossing. No changes here.'),
]:add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'The players door.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==39 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
