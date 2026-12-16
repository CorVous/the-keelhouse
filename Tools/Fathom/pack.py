from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Sounding pool'
dest.mkdir(exist_ok=True)
for d in ['Before','After']:(dest/d).mkdir(exist_ok=True)
def read(src):
 return list(csv.reader(src.read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
rows=[]
files=[]
def add(folder,left,right,key,label,caption):
 name=str(len(rows)+1).zfill(2)
 for main,sub in [('Before',left),('After',right)]:
  f=folder/'Output'/sub/(key+'.jpg')
  path=main+'/'+name+'.jpg'
  assert f.stat().st_size>5000
  shutil.copyfile(f,dest/path);files.append(path)
 rows.append((name,label,caption))
for key,note in [
 ('Through','Dive between the two ramps. The shell sits on the floor of the pool. The arrows point to the lower ends of the ramps.'),
 ('Down','A fixed target for the descent. The first turn of the spiral contains the smallest chambers.'),
 ('Pips','The long lines indicate whole metres below the local water level. Count the dots underneath. The gold tick marks the half metre.'),
 ('East wall','On the higher side, swim along the line with two diamonds. Try turning to look at the mosaic without changing depth.'),
 ('West wall','On the lower side, try following the three diamonds. The floor is just under five metres below the surface.'),
 ('Between','The two surfaces meet along one vertical lip. There used to be a second horizontal sheet under the high side.'),
 ('Up','Look through the underside at the join while swimming back. The water is opaque.'),
 ('Surface','This change in level is intentional. It lets you test what happens when you swim across a boundary.'),
 ('Level','Try holding a depth before aiming up to climb. The two ramps run in opposite directions.'),
 ('Pool','From above, the two striped slips still meet the same quay. The new depth marks are below water.')]:
 add(here,'Original','Saved',key,key,note)
assert len(rows)==10
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE SOUNDING POOL   /   KEELHOUSE TRIALS

Extract the folder and open Index.html. The photographs come from the
Unity editor. Use the slider to compare the same view before and after.

The two upper faces meet at X 62. The 19.8 cm rise is intentional. The
lower surface now stops there. Its former extension under the high side
covered 50 square metres. 56,000 sampled points each saw one surface.
The depth marks are measured from each side's own waterline. The two
ramps and all of their contact surfaces retain their original geometry.

Try a forward dive, a level swim and two ways to surface. Check the
movement at eye height and the handoff from swimming to walking. Try
again after leaving a seat. This pass cannot establish comfort in VR.

No VRChat build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
for n in ['Programs.tsv']:
 shutil.copyfile(here/'Output'/n,dest/n);files.append(n)
with zipfile.ZipFile(dest/'Sounding pool.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Sounding pool.zip')as z:
 assert len(z.namelist())==23 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Sounding pool.zip').stat().st_size,'bytes')
