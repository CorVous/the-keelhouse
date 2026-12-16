"""Bundle the matched saved editor cameras and the field guide."""
from pathlib import Path
import zipfile,json,shutil
here=Path(__file__).resolve().parent
out=here/'Output'
target=here.parents[1]/'Concepts/Keelhouse/Seedfall'
target.mkdir(exist_ok=True,parents=True)
views={v[0]:v[1:4] for v in [line.split('\t') for line in (here/'Views.tsv').read_text().splitlines()]}
tour="""Long|Across the basin|The orange needle leans back towards Sound. Follow its stays down to the timber deck and trace the bend at the water.
Bird|The western beds|The crossing links the high road on the left with the round quay at the edge of First Soil.
Street|On the high road|At the road edge, look for the two leaves and their brass seed.
Pass|Under Sound|The upper gateway sits below the route of the passing trolley. The footway stays open in both directions.
Gate|From above|The high end runs level through the gateway before the first descent.
High|The first threshold|The Lettersea characters facing the road read guma, the beds. The reverse face names the Sound line.
Down|The long slope|Two lines of inlaid chevrons point in opposite directions. Each cable socket sits beyond the handrail.
Half|The leaning needle|The point of the mast sits above the western span. The twin legs leave space for a sheltered room between them.
Eaves|Under the cloth|A table and two benches share the level landing. The open passage between them continues downhill.
Seeds|Four stages|Seven kernels, then five, three and one. The tally changes as each shoot opens above its tray.
Room|At 82 cm|Read the numbers below each plant from the height of a short avatar.
Seats|The long view|Two slatted benches face the reefs. The rail keeps a clear strip along the front of the seats.
Rest|Between the stays|From the eastern bench, the opening in the reef fits between the mast and a post of the awning.
Landing|The outer collar|Look past the brass bands on the mast to the scalloped edge of the shelter.
Lower|Towards the trees|The amber crowns mark the approaching beds. The deck narrows as it comes down to the quay.
Bend|The last turn|The lower walk swings north to meet the round landing beside the striped return.
Low|Step ashore|The rail on the swim side ends early so someone climbing out can turn onto the bridge.
Mouth|Nest quay|The original bench and the path towards Coils are still on the far side of the landing.
Nest|The two approaches|From the water, follow the striped rails. From the upper road, descend past the seed table.
Pool|At the waterline|The lamps on the ramp mark the way out of the water below the quay.
Stripes|Swim exit|The striped ramp and the bridge land side by side.
Uphill|On the way back|Follow the seed sign marked lomu to return to Sound.
Return|From the bench on Nest|Follow the lamps back up the two inclines to the high road.
Water|The open channel|Look up at the copper sockets at the feet of the stays.
Gantry|The paired feet|Two broad piers carry the needle on either side of the shelter.
Bay|A view down the stays|The two sets of stays meet different parts of the mast.
Spine|The upper chords|The crossing spreads out at the centre to make room for the benches and the specimen table.
Side|Between districts|The high road, the suspended reefs and the low beds now share one crossing."""
data=[]
for line in tour.splitlines():
 key,title,note=line.split('|')
 data.append([key,title,note,'  /  '.join(f'{float(v):.1f}'for v in views[key])])
assert len(data)==len(views)==len(set(r[0]for r in data))==28
names=['Index.html']
for phase in ['Saved','Before']:
 (target/phase).mkdir(exist_ok=True)
 for key in views:
  name=phase+'/'+key+'.jpg'
  assert (out/name).read_bytes().startswith(b'\xff\xd8')
  shutil.copyfile(out/name,target/name)
  names.append(name)
(target/'Index.html').write_text((here/'field.html').read_text(encoding='utf-8').replace('/*VIEWS*/',json.dumps(data,ensure_ascii=False)),encoding='utf-8')
with zipfile.ZipFile(target/'Seedfall.zip','w',zipfile.ZIP_DEFLATED) as z:
 for name in names:z.write(target/name,name)
with zipfile.ZipFile(target/'Seedfall.zip') as z:
 assert z.testzip()==None and len(z.namelist())==57
print(len(names),'files',round((target/'Seedfall.zip').stat().st_size/1e6,1),'MB')

