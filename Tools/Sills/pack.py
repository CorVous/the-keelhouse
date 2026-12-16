from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Thresholds'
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
 ('Bellows','Follow the yellow edge from the left lamp to the right. The timber used to project above the road like a step.'),
 ('Arc','West arc to Crown. The stone deck now meets the outside edge of the sloping road, beyond the drain.'),
 ('Wind','The rail ends meet the roadside lamps and the last boards land squarely against the road.'),
 ('Strainer','The narrow stair rail and timber previously reached past the drain. The deck starts at the yellow edge now.'),
 ('Archive join','The service walk meets the archive between two capped posts. Look for the inlaid dots and diamond.'),
 ('Archive above','Seen from above, the end grain follows a single line across the landing.'),
 ('Slip up','Approach the road from below. The handrails terminate in a pair of metal posts.'),
 ('Gutter','The shallow brass drain sits between the road and the top of the incline.'),
 ('Slip down','Take this joint in the opposite direction. Try walking at the edge, with a hand close to the rail.'),
 ('Neap above','The diagonal brace crossing the walking surface is now seated underneath it.'),
 ('Spring turn','The second brace on the other approach received the same repair.'),
 ('First step','The trim is still visible at the Exchange. Its raised edge is no longer part of the walking surface.')]:
 add(here,'Before','Saved',key,key,note)
assert len(rows)==12
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""AT THE THRESHOLD   /   16 DEC 2026

Extract the folder and open Index.html. Switch views with the arrows and
drag the slider to compare. The captures come from the local Unity editor.

Try ascending, descending and crossing the seam diagonally. At Bellows,
try the low side beside the lamp. On that entrance, 33 test lines across
3.2 metres of width gave a largest height change of about 5 mm over 5 cm
after the refit. The side entrance comparison uses the same road bed in
both tests so that it isolates the change to the first bridge span.

Other tests include 46 inclined road seams, nine chart plazas and 12 stair
entrances. The 22 through routes and 43 side routes had no blocked capsule
samples. An off-center line by the Orchard gauge still touches the gauge.
Some other side entrances and steep bends need further work. The route
checks sample ground and clearance. They cannot confirm comfort in VR.
No VRChat build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Thresholds.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Thresholds.zip')as z:
 assert len(z.namelist())==26 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Thresholds.zip').stat().st_size,'bytes')
