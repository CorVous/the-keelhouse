from pathlib import Path
import json,zipfile,shutil
root=Path('Tools/Sounding')
src=root/'Output'
dest=Path('Concepts/Keelhouse/The Listening Strand')
dest.mkdir(exist_ok=True)
items=[
 ('Loom','The last whorl','The living chamber of the oldest shell on the beach is open to the sea. The two gold specks under its lip are listening horns.'),
 ('Reach','The crossing','Look past the ribs on the left and the spiral on the right. The ferry lands between them.'),
 ('Ferry','From the deck','From the far terminal the two drums frame the fossil. Walk up the gangway, under the tide hut and down the boards to the sand.'),
 ('Bird','The two walks','Turn right for the chamber and left for the ribs. The tide line brings you back along the seaward side of the bones.'),
 ('Hut','From the tide reader','The first striped stakes mark the path away from the hut. Stay on the sand as it bends towards the shelter of the whorl.'),
 ('Gate','Under the lip','The chalk rim catches the sun first. A changing film of colour reaches deeper into the shell as you move.'),
 ('Eye','The chambers','Each curved wall meets the next turn of the spiral. The oldest chambers crowd around the opening in the centre.'),
 ('Floor','The lee side','The pale plinth supports the only pair of instruments here. Walk up onto it from either side.'),
 ('Throat','The broken edge','From below, the backs of the chambers become a ribbed ceiling. The rounded edge shows where each one broke open.'),
 ('Ear','Listening for an echo','Two horns face the channel from different angles. Come within a few steps of the table to hear the low tones in the recording.'),
 ('Table','Last reading','The pens rest above two traces. The curves are fixed on the page. Use the player below for the 54-second recording.'),
 ('Spine','West of the landing','The first ribs rise in pairs. Walk between them towards the tallest arch.'),
 ('Bend','A moon between the ribs','On the inland side, the tips bend over the path. Sea flowers take root beside the broken stumps.'),
 ('Flower','The high line','Look among the fronds for the small gold flowers above the spray.'),
 ('Reeds','The middle passage','Here the surviving ribs are nearly thirty metres tall. There is room to walk along either side of them.'),
 ('Far','Beyond the last arch','At the end of the row a brass circle stands in the sand. Turn towards the water.'),
 ('Sight','Three transits','Find the three coloured discs on the rim. The little teeth below them divide the ring into equal angles.'),
 ('Lens','The view home','Stand on the landward side and look through the sight. The centre marks line up with the water below the great roof.'),
 ('Spur','The return walk','The short striped posts skirt the outcrops on the lower beach. Follow them back towards the boat.'),
 ('Wrack','Where the tide stopped','Look down at the wash line for kelp and small colonies of goose barnacles among the wet stones.')]
assert {r[0] for r in items}=={l.split('\t')[0] for l in (root/'Hero.tsv').read_text().splitlines()}
shutil.copyfile(Path('Assets/Nightjar/Keelhouse/Transit/Echo.wav'),dest/'Echo.wav')
paths=['Index.html','Echo.wav']
for key,title,summary in items:
 for stage in ['Before','Saved']:
  image=src/stage/(key+'.jpg')
  assert image.stat().st_size>12000
  name=stage+'-'+key+'.jpg'
  shutil.copyfile(image,dest/name)
  paths.append(name)
html=(root/'Guide.html').read_text(encoding='utf8').replace('@DATA@',json.dumps(items))
(dest/'Index.html').write_text(html,encoding='utf8')
with zipfile.ZipFile(dest/'The Listening Strand.zip','w')as z:
 for name in paths:z.write(dest/name,name)
with zipfile.ZipFile(dest/'The Listening Strand.zip')as z:assert not z.testzip()and len(z.namelist())==42
print(dest, (dest/'The Listening Strand.zip').stat().st_size)
