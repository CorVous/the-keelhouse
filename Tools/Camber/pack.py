from trace import traces
a=traces('Before')
b=traces('Saved')
c=traces('FullSaved')
assert len(a)==len(b)==636 and len(c)==48
assert a.keys()==b.keys()
assert all(not v[1] for v in list(a.values())+list(b.values())+list(c.values()))
for k,v in b.items():
 assert v[0]<a[k][0] and v[0]<5
 assert [p[:3]for p in v[3]]==[p[:3]for p in a[k][3]]
assert max(v[0]for v in c.values())<4
def graph(table,i):
 peak=[0.]*71
 count=0
 for (name,h,side),v in table.items():
  if int(name[:2])!=i:continue
  count+=1
  pts=v[3];assert len(pts)==72
  for j in range(1,len(pts)-1):
   n=j+1 if side=='1'else 71-j
   peak[n-1]=max(peak[n-1],round(abs(pts[j-1][4]+pts[j+1][4]-2*pts[j][4])*1000,3))
 assert count==12
 return peak
ids=[31,48,49,50,53,0,1,5,13,2,16,20,33,34,43,52]
profiles=[[graph(a,i),graph(b,i)]for i in ids]
print('Peak motion',max(v[0]for v in a.values()),max(v[0]for v in b.values()),max(v[0]for v in c.values()),'improved',sum(b[k][0]<a[k][0]for k in a))
from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Camber'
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
for j,(key,caption) in enumerate([["Elbow","The orchard turn now has two capped rail ends and a timber landing set into the floor."],["Sill0","An inset threshold replaces the raised lip at the lower orchard."],["Sill1","The other landing meets the tile floor at the same height."],["Cross1","The east edge of the rising walk sets the line of the brass strip."],["Cross4","Banking starts on the bridge after the turn. This was the sharpest measured interruption."],["South","The curve finishes as the draw reaches the crossing, leaving the gallery flat."],["Draw","The foot of the south draw."],["North","The north draw crest."],["Archive","The bottom of the archive descent."],["Soundings","The last approach to the high crossing."],["Fruit","The orchard ramp changes slope beneath the rails."],["Apron","The incline at the Sun apron."],["Freshwater","The short approach through the White Forest."],["Bough","A small change in grade between the boughs."],["Fourth","The fourth rising walk was absent from the original shortlist."],["Cross3","The third crossing begins on level boards."]]):
 add(here,"Before","Saved",key,str(j+1).zfill(2)+"  "+key,caption)

(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)).replace('@profiles@',json.dumps(profiles)),encoding='utf-8')
(dest/'Notes.txt').write_text("""Camber
16 views taken in the Unity editor from matching cameras before and after the work. The graph for each view covers three parallel walking lines in both directions with controller heights of 1.13 and 1.85 m. Each trace traverses 2.88 metres. The curves show the maximum absolute change between successive vertical increments in the group of 12 at each sample, with the reverse direction realigned. The inside bend has one trace group covering two nearby triangles. Water and other moving scenery may differ.

The broader test covers 53 locations with 636 walks, plus 48 longer passes across the four banked bridges. It includes 48 changes of slope and six joins between separate paths. The worst absolute change of rise every 4 cm fell from 13.64 mm to 4.18 mm. All 48 longer passes cover 17.28 metres apiece and stay below 4 mm. No headset test, VRChat build or upload. The controller radius was 27 cm with 2.5 cm skin width, a 24 cm step offset and 45 degree slope limit. These tests do not model network movement, VR tracking or individual avatar locomotion.""",encoding="utf-8")
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Camber.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Camber.zip')as z:
 assert len(z.namelist())==34 and z.testzip()is None
 print('Verified',len(rows),'pairs')
