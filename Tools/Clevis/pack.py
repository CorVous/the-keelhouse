from pathlib import Path
import json,zipfile,shutil
root=Path('Tools/Clevis')
src=root/'Output'
dest=Path('Concepts/Keelhouse/Cape weather')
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
sky=set(x[0] for x in items)
items[1:1]=[
 ('Wide','The fork','The ramp used to meet the side path at different heights. The two decks now share a slope through the turn.'),
 ('Approach','Going down','The inside corner is 58 cm wider. Notice how the dark rails return to the edge of the ramp.'),
 ('Side','Port slip','Look along the timber and compare both sides of the crossing.'),
 ('East','From the sea','Looking uphill from the bottom of the port slip.'),
 ('Lookout','At the turn','The brass collars mark both ends of the opening. Compare the top rails against the horizon.'),
 ('WestSlip','West landing','The other ramp serves as a control.')]
assert len({x[0] for x in items})==21
paths=['Index.html']
for key,title,summary in items:
 for stage in ['Before','Saved']:
  image=src/stage/(('West' if key=='WestSlip' else key)+'.jpg')
  if key in sky:
   image=(Path('Tools/Landfall/Output/Before')if stage=='Before'else src/'Weather')/(key+'.jpg')
  assert image.stat().st_size>12000
  name=stage+'-'+key+'.jpg'
  shutil.copyfile(image,dest/name)
  paths.append(name)
html=(root/'Guide.html').read_text(encoding='utf8').replace('@DATA@',json.dumps(items))
(dest/'Index.html').write_text(html,encoding='utf8')
with zipfile.ZipFile(dest/'Cape weather.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Cape weather.zip')as z:assert not z.testzip()and len(z.namelist())==43
print(dest, (dest/'Cape weather.zip').stat().st_size)
