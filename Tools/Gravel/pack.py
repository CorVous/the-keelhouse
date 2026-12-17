from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/By the bend'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==1968 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('CheckWalk'))==184
rows=[];files=[]
def add(key,title,note):
 id=str(len(rows)+1).zfill(2)
 for mode in ('High','Night'):
  for stage,folder in [('Check','Before'),('Saved','After')]:
   path=folder+'/'+mode+'/'+id+'.jpg'
   src=D/stage/mode/(key+'.jpg')
   assert src.stat().st_size>3000
   (dest/path).parent.mkdir(exist_ok=True,parents=True)
   shutil.copyfile(src,dest/path);files.append(path)
 rows.append([id,id+'   '+title,note])

for shot in [
 ('Bend','Bend','Watch the arrow beside the awning as you move the slider.'),
 ('Rise','From the bridge','The red face of the sign marks the return trip.'),
 ('Foot','By the foot of the sign','The heavy base sits on the grass between the path and the awning.'),
 ('Shingle','Shingle','The corner of this sign caught tall walkers coming back along the water.'),
 ('Basket','Basket','Look at the space below the left edge of the blue sign.'),
 ('South1','First crossing','From the bridge, follow the right edge of the path.'),
 ('South22','Alder bank','Check the stones before the bend on the right.'),
 ('South23','Alder bank, closer','The cluster at the edge of the grass now sits lower.'),
 ('South54','Under the cables','Follow the gravel beside the boulders.'),
 ('South72','Upper bend','The bank opens out ahead of the turn.'),
 ('South74','Around the turn','Look along the edge of the path beside the water.'),
 ('North123','Opposite bank','Look for the low stones on the approach to the bridge.'),
 ('North184','High line','The boards cross the track near the river.'),
 ('North203','Far bend','Follow the fern line around the corner.'),
 ('NorthTurn','Stair support','The support stayed in place. Try the outside edge here in VR.'),
 ('Post','Post to Seed','Walk up the slope to the orange strip. This crossing passed unchanged.'),
 ('Join','Looking back','The slope starts on the far side of the strip.'),
 ('Top','From overhead','Check where the two wooden approaches meet the road.'),
 ('Seed','Seed','Return along the arrows toward the Post.'),
]:add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Check','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'By the bend.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==79 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
