from pathlib import Path
import json,zipfile,shutil,datetime
root=Path('Tools/Syzygy')
out=root/'Output'
dest=Path('Concepts/Keelhouse/Three moons')
dest.mkdir(exist_ok=True)
labels={
'Trio':('Three moons','The view above the cape at midnight on the alignment date. The large chalk moon still carries its bright ray crater.'),
'Rust':('Rust','A close look at the dark impact basin and its broken rim. This moon takes eleven Keelhouse days to complete its orbit.'),
'Ice':('Ice','The more distant companion has long fractures through pale blue ice. Its orbit takes thirty-one Keelhouse days.'),
'Drift':('One day later','The same local hour two real hours later. The smaller moons have moved on.'),
'Twilight':('Dusk','The end of the long day over the water. The companion moons catch sunlight above the darkening hull.'),
'West':('From the west rail','The western horizon from the ship. Look for the moons above the stacks.'),
'Crown':('Above the crown','Daylight over Longweather.'),
'Day':('Daylight','In daylight the moons fade into the blue. Clouds near the horizon can obscure them.')}
plates=[]
times={r.split('\t')[0]:r.split('\t')[1] for r in (out/'Clock.tsv').read_text().splitlines()[1:]}
for k,(label,caption) in labels.items():
 time=int(datetime.datetime.fromisoformat(times[k].replace('Z','+00:00')).timestamp())
 name=k+'.jpg'
 p=out/'Sky'/name
 assert p.stat().st_size>10000 and p.read_bytes()[-2:]==b'\xff\xd9'
 shutil.copyfile(p,dest/name)
 plates.append([k,time,label,caption])
(dest/'Index.html').write_text((root/'Guide.html').read_text(encoding='utf8').replace('@PHOTOS@',json.dumps(plates)),encoding='utf8')
with zipfile.ZipFile(dest/'Three moons.zip','w')as z:
 for name in ['Index.html']+[k+'.jpg' for k in labels]:z.write(dest/name,name)
with zipfile.ZipFile(dest/'Three moons.zip')as z:assert not z.testzip()and len(z.namelist())==len(labels)+1
print((dest/'Three moons.zip').stat().st_size)
