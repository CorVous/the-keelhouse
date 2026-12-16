from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Blue return'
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
 ('West end','From above the slope, watch the tram lane. The timber extended to the middle of the carriageway.'),
 ('West overhead','The road now carries through the junction. The track and the drain are clear.'),
 ('West from lamps','Standing on the roadway, follow the cut across the width of the bridge.'),
 ('West return','The upper and lower rails end in the posts on either side. The boards follow the road edge.'),
 ('Door North wash','The two posts used to stand in the lane, beyond the drain.'),
 ('Wash drain','Move right up to the yellow band. The sloping first boards follow the angle of the road.'),
 ('Fifth join','The shell path curves away to the left. Compare the last angled board with the road edge.'),
 ('Door Kite ascent','The foot of the incline now meets the raised roadway behind the drain.'),
 ('Door Seedfall','The red bridge meets the strip between the two pairs of lamps.'),
 ('Turn 3 overhead','At the narrow end on the right, the underlying road used to cut into the darker plate.'),
 ('Door Swing bridge','The hinged apron is beveled at both ends. Walk across the small brass details at the near edge.'),
 ('Gauge overhead','The wayfinding sign has moved off the marked dial, between the two walking routes.')]:
 add(here,'Before','Saved',key,key,note)
assert len(rows)==12
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE BLUE RETURN   /   16 DEC 2026

Extract the folder and open Index.html. Switch views with the arrows and
drag the slider to compare. The captures come from the local Unity editor.

The local tests checked both edges of 31 metal crossings on the Salt
and Meridian roads. Across 1,444 lines, the largest change over one
2 cm interval went from 71.6 mm to 8.2 mm. This includes the slope
of the road itself. Thin hardware and plate edges can still be visible
above the collision surface.

The 232,844 route samples include through lines, branch approaches
and radial lines at the plazas. The eight previously obstructed samples
at the Orchard sign now have clearance. Limits apply to these samples.
Only walking in a headset can confirm comfort.

No VRChat build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Blue return.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Blue return.zip')as z:
 assert len(z.namelist())==26 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Blue return.zip').stat().st_size,'bytes')
