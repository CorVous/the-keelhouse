from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Changing Bench'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Walk','Motion']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Final'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedPoint'))==3
assert len(table('SavedWalk'))==90 and all(row[-1]=='ok'for row in table('SavedWalk'))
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
 ('Bench','The changing bench','The middle of the bench stays clear for visitors.'),
 ('Ties','The creel','The short bands around the folded linen pick up the colours of the shelter.'),
 ('Tea','Water break','A glazed jug and stacked cups share the far end of the bench.'),
 ('Eaves','Under the awning','The wind screens leave an open gap under the roof.'),
 ('Cross','Where the rail used to cross','Compare the opening on the left edge of the ramp.'),
 ('Crown','From above','The lower end of the high span now meets the face of the turning platform.'),
 ('Landing','Down from the salt pans','Turn left at the rail to reach the changing bench.'),
 ('Height','Above the fans','Look for the striped awning.'),
 ('Lip','At the west joint','The fitted boards carry the slope over the old step.'),
 ('West','West approach','Follow the sloping walk up from the shallows.'),
 ('Turn','Down to the bath','The slope starts just beyond the lip of the deck.'),
 ('Bath','From below','The east ramp climbs next to the high span.'),
 ('Across','Looking out','There is room to pass straight through without stepping around the bench.'),
 ('View','From the open side','Look below the platform for the new knees.'),
 ('Spar','Beside the wall','The pile collars follow the change in water level.'),
 ('Water','From the shallows','The two corner posts tie back into the platform.'),
 ('Deck','The rear frame','Short timbers pick up the ends of the deck.'),
 ('Side','The upper span','Paired supports run along the edge of the beds.'),
 ('Foam','Salt and spray','Crossbeams connect the old post ends.'),
 ('Skirts','The long gallery','A lower line of bracing runs just over the sea.'),
 ('Pair','Between levels','The piles pass through the rock slab.'),
 ('Wall','The long view','The high salt beds stand above the lower channel.')]:
 add(*shot)
shutil.copyfile(D/'SavedWalk.tsv',dest/'Routes.tsv')
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Changing Bench.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==91 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
