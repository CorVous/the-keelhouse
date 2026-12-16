from pathlib import Path
import json,zipfile,shutil
root=Path('Tools/Crossing')
src=root/'Output'
dest=Path('Concepts/Keelhouse/Tide gate ferry')
dest.mkdir(exist_ok=True)
items=[
 ('FromSea','One mark','The two launches share a route just over a kilometre long. Each pulls itself along a submerged pair of lines.'),
 ('Slip','The north slip','The turn to the ferry branches off just before the broad striped ramp. You can still swim out from the end.'),
 ('Turn','The new fork','Look between the paired lamps for the descending walk.'),
 ('Channel','Out past the reeds','The striped poles on the pier show the last place to board before the open crossing.'),
 ('Pier','The two berths','Look for the bar that drops through the deck. The two signs match the marks on the boats.'),
 ('Approach','All aboard','The pier and deck gates open together. Each boat spends 24 seconds alongside, including the time it takes to open and close the gates.'),
 ('Riding','Outward bound','The centre aisle stays clear. Six seats face each other under the canopy. The run takes 102 seconds.'),
 ('Sail','The hauling gear','The painted housings stand over the guide lines. Listen beside the aft drum as the launch leaves.'),
 ('Land','The far pier','On the island side, take the rising walk towards the measuring hut.'),
 ('Hut','The tide reader','The curved shelter faces the channel, with a bench for three and a clear walk around the back.'),
 ('Record','A trace on paper','Under the dial, a pen rests over the last pair of curves. The brass rollers hold the paper down.'),
 ('Gauge','Shell samples','The collectors keep their finds in shallow trays beside the caliper.'),
 ('Ashore','Looking back','From the bench you can watch for the next boat under the roof of the Keelhouse.'),
 ('Apron','The last few boards','The last boards follow the slope of the sand. Walk to either side of the path to reach the water.'),
 ('Beach','Return passage','The dark arch of the shelter marks the way home. A launch leaves this shore every 126 seconds.')]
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
with zipfile.ZipFile(dest/'Tide gate ferry.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Tide gate ferry.zip')as z:assert not z.testzip()and len(z.namelist())==31
print(dest, (dest/'Tide gate ferry.zip').stat().st_size)
