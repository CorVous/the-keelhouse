from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Walking the grades'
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
 ('Grass sill','The first span emerges from the bank at the end of the rails.'),
 ('Over the peat','The lower boards are clear of the grass and all six crossbeams sit under the deck.'),
 ('Crossbeam','Compare the orange beam at the first bend. Its bearing now sits beneath the oak.'),
 ('Upper landing','The posts tie the oak handrails into the copper landing.'),
 ('Last boards','The flush joint follows the edge of the platform.'),
 ('Climb','Whistling Road. The narrow bands remain visible while the collision surface runs smoothly beneath them.'),
 ('Turn','At the Pools spiral, turn right and walk the inner edge. The repaired corner follows the inside post.'),
 ('From the ramp','Try the same turn coming up. The last three comparisons mostly show unchanged visible surfaces over the reshaped collision.')]:
 add(here,'Bank' if len(rows)<5 else 'Before','Fitted',key,key,note)
assert len(rows)==8
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""WALKING THE GRADES   /   16 DEC 2026

Open Index.html after extracting. Use the slider or the Before and After buttons.
The first five pairs show Rain Comb. The final three are walk-test locations.

Unity ray measurements from three lines across 1,248 curved sections on
81 collision meshes. The target follows the level cross-sections at either
end. Absolute height error at the 99th percentile across 123,552 samples
fell from 59.84 mm to 0.73 mm before the separate Rain Comb fitting.
At Rain Comb, a further nine lines over nine spans test 13,041 points.

This covers selected slopes. Adjacent objects can still intersect some
walkways. Check the service walk by the archive and Return from slip.
These are local editor captures. Headset motion and performance still need
a client test. No upload or SDK bundle was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Walking the grades.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Walking the grades.zip')as z:
 assert len(z.namelist())==18 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Walking the grades.zip').stat().st_size,'bytes')
