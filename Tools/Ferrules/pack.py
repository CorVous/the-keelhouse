from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Acorn gate'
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
for key,note,num in [
 ('Through the posts','Approaching the Walking Wood. Look at the two short posts at the stone edge and the unsupported rail on the right.',0),
 ('Gate','Heading out from the Wood. The last timber ends at the stone. The green strip carries a pair of brass marks.',0),
 ('Acorn','The two rails run into the same pile. Follow the brass collar up to its green cap.',0),
 ('Wood','The new posts line up with the rail ends, leaving the outside walking lanes clear.',0),
 ('Bird','The turn towards Winnowing. The field of boards used to run well past the edge of the walkway.',1),
 ('Landing','The crosswalk meets a square bearing. The incline rises on the far side of the brass line.',1),
 ('Below Bird','Look underneath to see the shortened beams on either side of the new sill.',1),
 ('Crab','Even on a skew bridge the first plank fits square to the path. The red strip picks up the colour of the crab dial.',2),
 ('Pier','The first two metres take up the change in direction, leaving the compass clear.',2),
 ('Nest','On the way up Seedfall. The bridge drops into the landing between the lamps.',3),
 ('Threshold','Follow the leading edge of the red walk to the drum on the way down.',3),
 ('Side of Nest','The join from the outside. The red span and its distant model share the same taper.',3),
 ('Return','The top of the striped slipway near Quiet. The timber eases over the shoulder without moving the lower end.',4),
 ('From the slip','Look across the top boards below the rail. The smaller change here is easier to feel in motion.',4)]:
 add(here,'Original','Saved',key,key,note)
 rows[-1]=(*rows[-1],num)
assert len(rows)==14
from report import runs
def trace(tag):
 result=[]
 for n,h,d,pts,fail in runs(tag):
  if n in ['Wood 1','Bird 0','Crab 0','Nest 0','Quiet slip 0'] and h=='1.85'and d=='1':
   assert not fail
   result.append((n,[round(1000*(b[4]-a[4]),4)for a,b in zip(pts,pts[1:])]))
 return dict(result)
a,b=trace('Original'),trace('Saved')
traces=[[label,a[key],b[key]]for key,label in [
 ('Wood 1','Walking Wood · outside lane towards First Soil'),
 ('Bird 0','Bird · up the middle'),
 ('Crab 0','Crab · towards Punt'),
 ('Nest 0','Nest · arriving at the drum'),
 ('Quiet slip 0','Quiet · down to the water')]]
(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@traces@',json.dumps(traces)),encoding='utf-8')
(dest/'Notes.txt').write_text("""THE ACORN GATE  /  FIRST SOIL  /  16 DEC 2026

Extract and open Index.html. Select a view, then drag the slider or
press Before and After. Scroll down for a plot of a single controller
walk at that location. Each trace uses a 1.85 m controller.

The charts show signed vertical movement per sample in millimetres.
The peak statistic is the largest absolute difference between adjacent
vertical movements. A rising path can have a steady positive trace.
A sudden up-and-down movement indicates a bump. A single abrupt turn
in a slope also shows up here.

The broader check uses 892 walks in both directions at two heights.
284 follow the 71 longer routes, 432 cross the round landings and 96
approach the water. The last 80 check five lines at each new threshold.
The target spacing was 48 mm or less. The water checks stop at a depth
of 78 cm. These are editor measurements and do not simulate swimming.
The Bird incline and the ramp shoulders are a little steeper in places.
Check them at walking and running speed in a headset.

No VRChat build or upload was made.
""",encoding='utf-8')
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Acorn gate.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Acorn gate.zip')as z:
 assert len(z.namelist())==30 and z.testzip()is None
print(len(rows),'pairs,',(dest/'Acorn gate.zip').stat().st_size,'bytes')
