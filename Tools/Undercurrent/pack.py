from pathlib import Path
import csv,zipfile,json,shutil
here=Path(__file__).resolve().parent
dest=here.parents[1]/'Concepts/Keelhouse/Undercurrent'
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
for j,(key,caption) in enumerate([["Forest","The forest piers lose daylight as they descend."],["Channel","The edge of the canopy from below."],["Basin","The deepest piles fade towards the floor."],["Cross","Soft patches collect around the toes of the largest roots."],["Foot","Sediment between the roots."],["Garden","Shallow water still carries rippled light."],["Pearl","A view beneath the White Beds."],["Bight","The shelf recedes beneath the walk."],["Sound","The sounding run crosses deeper water."],["Cove","Grain and occlusion at the foot of a pier."],["Sea","The surface above the bath."],["Rain","Older rain seat braces use their original finish."],["Deck","The ramp above the water is unchanged."],["Bell","The forest discovery, seen through the new lighting."],["Swim","The outer crossing."],["Sky","The crown and deck retain their original materials."]]):
 add(here,"Before","Saved",key,str(j+1).zfill(2)+"  "+key,caption)

(dest/'Index.html').write_text((here/'Guide.html').read_text(encoding='utf-8').replace('@rows@',json.dumps(rows)),encoding='utf-8')
(dest/'Notes.txt').write_text("""Extract and open Index.html. The two finishes share one 1024 by 768 linear mask. Its red channel marks the influence of 1,164 foundations, including the two at the rain seat. Green records depth. The shelf and both levels of 27 support groups changed. The older rain seat mesh shares its finish with dry wood and was left alone. These are editor renders. No headset test or build.""",encoding="utf-8")
files+=['Notes.txt','Index.html']
with zipfile.ZipFile(dest/'Undercurrent.zip','w',zipfile.ZIP_DEFLATED)as z:
 for f in files:z.write(dest/f,f)
with zipfile.ZipFile(dest/'Undercurrent.zip')as z:
 assert len(z.namelist())==34 and z.testzip()is None
 print('Verified',len(rows),'pairs')
