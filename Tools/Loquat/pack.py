from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/The Alder bridges'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==324 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==149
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
 ('Alder','The first bridge','Look between the railing posts at the new line of ferns along the bank.'),
 ('West','The way back','The path now opens onto a clear timber landing.'),
 ('WestHigh','Above the crossing','From here you can see where the two towpaths meet the bridge.'),
 ('Turn','Beside the northern bank','The taller fronds frame the approach from the river side.'),
 ('Meadow','On the south bank','The path follows the water past the bridgehead.'),
 ('Fern','Below the wash court','Look down the boards toward the open landing.'),
 ('Mid','The middle bridge','Under the shadow of the canopy, the stone and leaf tips have cleared the deck.'),
 ('Rim','Another way across','Looking back along the central span.'),
 ('Midair','Two signs','The sign heads on the middle span rise another 53.5 cm above their original posts.'),
 ('Winch','The eastern crossing','The fall is visible beyond the long timber span.'),
 ('Coming','From the far side','Look at the space between the two handrails.'),
 ('River','Above the water','You can follow either bank from here.'),
 ('FernRoad','Under the fronds','The tall fern beside the north walk now leaves more headroom.'),
 ('FrondBack','The inside bend','The lane runs alongside the shingle.'),
 ('Shingle','Toward the marker','The sign sits farther back from the southern path.'),
 ('Letter','Northern marker','Follow the water toward the bridge.'),
 ('Stone','Shingle bank','The stone in the tread has been set down into the bank.'),
 ('Track','Under the high line','The rain falls onto a low grate that drains toward the river.'),
 ('Cloth','Seed crossing','The sign now stands closer to the right rail.'),
 ('Gate','Toward Lockwater','The head of the sign stays clear of the middle lanes.')]:
 add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'The Alder bridges.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==83 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
