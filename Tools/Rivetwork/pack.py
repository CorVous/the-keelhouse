from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Rivetwork'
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
for j,(key,caption) in enumerate([["Elbow","The straps bridge the flutes. Rust-red knees bear against the stone."],["Shoes","Paired straps and keepers on the collar above the market."],["Storm","A bearing seen through the White Forest. Mineral layers follow the shaft around its bends."],["West","The outer plates stop short of the high crossing."],["Side","Two sloping ducts pass between the galleries on a port buttress."],["Forebay","Pour joints, lifting points, inspection caps and traces of runoff."],["Roof","Rain Comb’s folded canopy and the starboard wall."],["Entry","The upper turn from the east service gallery. The ramp keeps its original grade."],["Shelter","Under the roof, a tally rod, cup chain and a place to rest."],["Landing","Approach from the ramp."],["Header","The lower bay looks back across the supply channel."],["Gauge","The inspector’s dial and level glasses."]]):
 add(here,"Before","Saved",key,str(j+1).zfill(2)+"  "+key,caption)

(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""Rivetwork
12 matched Unity editor camera pairs from the Keelhouse scene. Select a view and drag the divider. Water and other moving surfaces may differ between captures.

Nine bearing collars. On two, the original belt is exposed at occupied crossings. 217 sections of wall ducting fit around existing structures on the two caisson walls. The new finishes reuse existing textures. The original structural colliders remain in place and the new fittings use simplified geometry for collision.

The east service gallery at Rain Comb has two new stops near Z 715 and 785. Both keep the original grade on the main ramp. The viewing instruments and bench are static scenery. Each entrance passed seven lines of 71 Unity floor and capsule checks, repeated after saving. No VRChat client or performance test in this pass.""",encoding="utf-8")
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Rivetwork.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Rivetwork.zip')as z:
 assert len(z.namelist())==26 and z.testzip()is None
 print('Verified',len(rows),'pairs')
