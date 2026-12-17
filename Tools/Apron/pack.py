from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Assay Well'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Tracks','Check','Slopes']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Final'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedCheck'))==674 and all(row[-1]=='True'for row in table('SavedCheck'))
assert len(table('SavedTracks'))==12 and all(row[-1]=='ok'for row in table('SavedTracks'))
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
 ('Boathouse','The Assay Well','Swim toward the red handrails under the middle arch.'),
 ('Steps','The submerged approach','The ramp descends to about two and a half metres below sea level.'),
 ('Pool','Three gauges','The floats hang from the central beam. Each stem has a different distance to travel before its stop.'),
 ('Bench','Along the guides','The guide bars keep the keels apart. A row of short ticks faces each float.'),
 ('Back','Facing home','The bench faces the open water and the two long walks.'),
 ('Swim','Sea level','The copper roof marks the entrance.'),
 ('Sounding','From the near shore','Aim between the rising walks toward the middle of the wall.'),
 ('Road','The high road','The rhythm of arches follows the uneven curve of the pans.'),
 ('Air','The whole bend','The long ramps meet the salt flats at different points on the arc.'),
 ('Flank','Western reach','Tall timber bents stand in front of the raised beds.'),
 ('Bypass','Western bypass','The bypass pipe crosses above the wall.'),
 ('WestRamp','West climb','The timber deck rises clear of the new braces.'),
 ('EastRamp','East climb','The landing roof appears to the left as the ramp flattens.'),
 ('Legs','Under the walk','Diagonal braces tie the legs together. The gaps between bents remain open.'),
 ('FromEast','Behind the walk','Copper grilles protect the brine inlets.'),
 ('Portal','Western cutwater','The sloping nose faces the sea.'),
 ('East','Eastern bends','Low arches alternate with taller ones.'),
 ('Under','Below the landing','The columns continue past the sea surface down to the bed.'),
 ('Shoe','At the joint','The sleeves meet the existing forked supports.'),
 ('Reef','Under the timber','The old iron branches spread the load across the sand.'),
 ('Braces','Looking up','The upper braces cross above the old yokes.'),
 ('Tunnel','Under the pan','The sea continues under the stockade between the piers.')]:
 add(*shot)
shutil.copyfile(D/'SavedCheck.tsv',dest/'Routes.tsv')
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Routes.tsv']
archive=dest/'Assay Well.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==91 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
