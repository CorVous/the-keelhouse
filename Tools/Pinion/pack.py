from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Draft and Crown'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==324 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==57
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
 ('Engine','Draft steering gear','Trace the gap between the outer teeth and the new rail.'),
 ('Post','At the wheel','The arc below the rim marks the low point of the guard.'),
 ('Floor','Reading the scale','The brass divisions break into longer marks at intervals.'),
 ('Down','From above','The guard widens to take in the rear axle.'),
 ('Oil','Bearing housings','Inspect the fittings beneath the shaft.'),
 ('Teeth','Looking back','The outer rail rounds the corner beneath the gear.'),
 ('Aft','Lettering','The original sign remains visible at the back of the drive.'),
 ('West','The west walk','The long side of the mechanism leaves a path along the deck.'),
 ('View','Sound approach','The foot of the bent now lands to one side of the walking lane.'),
 ('Bents','The return','Look along the deck toward the crossing.'),
 ('Knee','The foot of the frame','Follow the gold band up from the base.'),
 ('Curve','The shoulder','The column curves back to meet the old frame.'),
 ('OtherEnd','Looking in from the side','The second support now lands on the platform.'),
 ('Cross','Across the deck','Look for the open lane between the posts.'),
 ('Support','Across the frame','The arch carries the upper structure over the crossing.'),
 ('Lower','The passage','Cross beneath the stair at this end of the lockers.'),
 ('Face','Locker doors','Brass vents step down with the slope.'),
 ('Under','The far side','The rising side plate closes the low gap beneath the rail.'),
 ('Toe','The landing','The raised sign clears the descent.'),
 ('StairUp','Back to Crown','Climb the stair or continue alongside the lockers.')]:
 add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Draft and Crown.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==83 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
