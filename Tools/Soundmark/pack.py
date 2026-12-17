from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Between the fans'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==396 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==46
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
 ('Dune','The swim exit','The leaves are clear of the two poles and the first step.'),
 ('DuneTop','Down from the crossing','The green fans grow out to the right, away from the rope.'),
 ('Bed','The edge of the bed','A corridor of water beside the stair.'),
 ('Fans','The holdfast','Three fans now open away from the steps. Their roots stayed on the same rock.'),
 ('Fan','At the second stair','The low fans stop short of the landing.'),
 ('Swim','Looking back','The stair seen from across the shallows.'),
 ('Five','Past the life ring','Follow the strip of shallow water into the fifth pan.'),
 ('Slip','Between the blades','The tall leaves flank the exit.'),
 ('Stair','The short spur','The path from the timber walkway into the water.'),
 ('Gauge','The Bellows feeder','The walking surface runs across the join below the lamps.'),
 ('Joint','The seam','The ground slopes in two directions as it meets the main road.'),
 ('Road','Leaving the main road','The fix here changes collision only. The timber and lamp posts are unchanged.'),
]:add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
assert len(table('SavedSweep'))==504 and all(r[-1]=='ok' for r in table('SavedSweep'))
shutil.copyfile(D/'SavedSweep.tsv',dest/'Sweep.tsv')
files.append('Sweep.tsv')
archive=dest/'Between the fans.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==52 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
