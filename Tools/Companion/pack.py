from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/The rain collector'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Anchors']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Preview'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedWalk'))==396 and all(row[-1]=='ok'for row in table('SavedWalk'))
assert sum(row[-1]=='review'for row in table('OldWalk'))==41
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
 ('Foot','The gallery collector','A pressure dial and drain wheel now sit on the end of the supply line.'),
 ('Manometer','Valve assembly','The small brass needle sits above the drain handwheel.'),
 ('Flange','The drain wheel','Look behind the wheel for the six bolts around the pipe flange.'),
 ('Dial','The low end of the scale','Four short red divisions mark the low end.'),
 ('Catch','On the other side','The glass tube shows the level in the tank.'),
 ('Inlet','End of the service rail','A cast shoe now secures the last post to the deck.'),
 ('Court','On approach','The pipe passes through the rail into the tank.'),
 ('Gate','Through the entrance','The centre of the pale walk stays open to the downhill stretch.'),
 ('Bowl','Under the funnel','Look up at the ribs of the collector from the back of the tank.'),
 ('Hook','The west cradle','The cradle hangs 1.34 metres higher at the bend.'),
 ('Climb','Down the return','The raised rim clears the uphill side of the path.'),
 ('Slow','Looking up the walk','The route curves beneath the lifting frame.'),
 ('Glow','The blue lens','The light, glass and cradle moved together.'),
 ('Fine','Beneath the rim','The bottom of the sling passes overhead just before the incline.'),
 ('Crane','From the other side','The stays meet the original anchors at the top of the frame.'),
 ('Gatehouse','Gale stair','The framed blue board hangs 66 cm higher over the stair.'),
 ('Transit','From the painted mark','From the foot of the stair, the wayfinding board now sits to the right.'),
 ('East','On the east walk','The smaller sign stands to one side of the passing lane.'),
 ('Sign','Turning in','Look for the station emblem above the blue lantern.'),
 ('Outbound','On the way down','The higher board gives more headroom as you descend.')]:
 add(*shot)
with (dest/'Routes.tsv').open('w',encoding='utf-8')as file:
 print('stage','geometry','route','direction','offset_m','height_m','samples','max_horizontal_error_m','max_height_error_m','max_vertical_step_m','position','height_position','result',sep=chr(9),file=file)
 for phase in ['Old','Saved']:
  for r in table(phase+'Walk'):
   print(phase,['scene','scene plus visible geometry'][int(r[0])],*r[1:],sep=chr(9),file=file)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
shutil.copyfile(D/'Clearance.tsv',dest/'Clearance.tsv')
files+=['Clearance.tsv','Index.html','Notes.txt','Routes.tsv']
archive=dest/'The rain collector.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==84 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
