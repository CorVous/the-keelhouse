from pathlib import Path
import json,zipfile,shutil
root=Path('Tools/Landfall')
src=root/'Output'
dest=Path('Concepts/Keelhouse/Landfall')
dest.mkdir(exist_ok=True)
items=[
 ('Crown','The crown','Look northwest from the roof. The moon sits above the white ribs, almost level with the mouths of the stacks.'),
 ('Cape','The last bench','The broad storm under the ice plume marks the open sea beyond the cape. A second cell has just started to rain, far to the left.'),
 ('Tide','A swimmer’s view','Look back towards the chalk moon from the west waterline. A low cloud cuts across its lower limb.'),
 ('Fleet','The hull','The same high ice sweeps over the lifting towers on the outside of the ship.'),
 ('Windward','Windward','A line of rain falls through the gap between the deck rail and the sea.'),
 ('Harbour','The last station','The roof keeps the midday light off this platform. Compare the narrow strip of open sky below the signs.'),
 ('Sun','The sunward rail','The sun is in the same place in both views. Watch the opening between the two distant banks of cloud.'),
 ('Kites','The weather walk','Follow the white streaks above the kite walk. The moon hangs over the open benches.'),
 ('Reef','Seaward','The distant hull from outside the reef yard.'),
 ('West','West water','The moon seen from low on the west side.'),
 ('Weather','Beyond the slip','The eastern storms seen from low beside the crossing rail.'),
 ('Harp','Salt Harp','Looking back along the structure from beyond the gates.'),
 ('Inlet','North gate','The intake frames a sliver of sea between the ribs.'),
 ('Wash','The Lace','Deep in the Lace, the doorway points into the next room. This is an indoor control view.'),
 ('Gills','The Gills','A sheltered view for comparison. The changes are concentrated outside.')]
assert {r[0] for r in items}=={l.split('\t')[0] for l in (root/'Hero.tsv').read_text().splitlines()}
paths=['Index.html']
for key,title,summary in items:
 for stage in ['Before','Saved']:
  image=src/stage/(key+'.jpg')
  assert image.stat().st_size>12000
  name=stage+'-'+key+'.jpg'
  shutil.copyfile(image,dest/name)
  paths.append(name)
html=(root/'Guide.html').read_text(encoding='utf8').replace('@DATA@',json.dumps(items))
(dest/'Index.html').write_text(html,encoding='utf8')
with zipfile.ZipFile(dest/'Landfall.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Landfall.zip')as z:assert not z.testzip()and len(z.namelist())==31
print(dest, (dest/'Landfall.zip').stat().st_size)
