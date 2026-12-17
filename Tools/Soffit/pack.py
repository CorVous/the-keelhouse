from pathlib import Path
import zipfile,json,shutil
base=Path(__file__).parent
D=base/'Output'
dest=base.parents[1]/'Concepts/Keelhouse/Under the pans'
dest.mkdir(exist_ok=True)
def table(path):return [r.split('\t')for r in (D/(path+'.tsv')).read_text(encoding='utf-8-sig').splitlines()]
for suffix in ['Tracks']:
 assert all((D/(phase+suffix+'.tsv')).read_bytes()==(D/('Final'+suffix+'.tsv')).read_bytes()for phase in ['Save','Saved'])
assert len(table('SavedTracks'))==4451 and all(row[-1]=='ok'for row in table('SavedTracks'))
assert len({r[1]for r in table('Ends')})==42 and len(table('Rocks'))==1520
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
 ('First','The first tray','The deepest arches sit beneath the highest and heaviest span.'),
 ('Fourth','Below the fourth bed','Look up to see the facets sealing the undersides of the island and root rocks.'),
 ('Wader','Under the eastern slip','The short ends of the ramp posts now sit inside the bed. The long piles extend down through it.'),
 ('Under','Between the piles','From the surface you can follow the frames toward the retaining wall.'),
 ('Roof','In the upper chamber','The longitudinal beams follow the curve of the stockade.'),
 ('Second','Along the second tray','Look along the iron flanges for the drain plugs.'),
 ('Third','Third water','Each arch rises toward the middle to keep the water clear below.'),
 ('Fifth','A lower ceiling','At the fifth bed the frames narrow as the pans approach sea level.'),
 ('Entry','From the deeper channel','The old supports continue below the stockade and take the load down to the silt.'),
 ('Pipes','Under the grading house','The open passage below the return pipes remains accessible.'),
 ('Above','Up on the walk','The same eastern slip seen from above the water.'),
 ('Harbour','Looking back at the Harp','The final bed still holds the full planting. The fan geometry trial is documented separately.')]:
 add(*shot)
shutil.copyfile(D/'SavedTracks.tsv',dest/'Checks.tsv')
f=base.parent/'Fanlight'
shutil.copyfile(f/'README.md',dest/'Fanlight.txt')
files+=['Fanlight.txt']
for stage in ['TrialSilkPairs.tsv','TrialLacePairs.tsv','TrialMatPairs.tsv','PairedSilkTime.tsv','TrialSilk/NearFanPiers.jpg','TrialSilk/MidFanPiers.jpg','TrialMat/MidFanPiers.jpg','TrialLace/MidFanPiers.jpg']:
 path='Reed trial/'+stage
 (dest/path).parent.mkdir(exist_ok=True,parents=True)
 shutil.copyfile(f/'Output'/stage,dest/path)
 files.append(path)
(dest/'Index.html').write_text((base/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
shutil.copyfile(base/'README.md',dest/'Notes.txt')
files+=['Index.html','Notes.txt','Checks.tsv']
archive=dest/'Under the pans.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(archive)as z:assert len(z.namelist())==60 and z.testzip()is None
print(len(rows),'stops',archive.stat().st_size,'bytes')
