from pathlib import Path
import html,shutil,zipfile,math
src=Path(__file__).parent/"Output"
dst=Path('Concepts/Keelhouse/The Gills')
dst.mkdir(parents=True,exist_ok=True)
def length(name):
 rows=[tuple(map(float,a.split()))for a in (src/(name+'.tsv')).read_text().splitlines()]
 return round(sum(math.dist(a,b)for a,b in zip(rows,rows[1:])))
body="""<!doctype html><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>The Gills · Keelhouse</title>
<style>body{background:#13272d;color:#e0eae6;margin:4% auto;width:92%;max-width:1250px;font:17px/1.56 system-ui}h1,h2{font:normal clamp(2rem,5vw,4rem) Georgia;margin:1em 0 .2em}h2{font-size:1.8rem}figure{margin:2em 0}figcaption{color:#edc09a}img{width:100%;display:block;margin-bottom:.6em}p{max-width:48em}small{letter-spacing:.18em;color:#eda579}a{color:inherit}</style>
<small>THE KEELHOUSE &nbsp; / &nbsp; NORTH INLET</small>
<h1>The Gills</h1><p>Follow Rain Comb’s last boardwalk toward the water. Turn left between the rope posts just before the swim stairs. The brass rail leads to the first colony.</p>"""
body+=f"<p>The main path runs {length('Track'):,} m to the chimes. The {length('Fork'):,} m lower branch loops back before the high crossing. Pale shelves at the waterline lead out of the shallows. The last seat faces the flood head.</p>"
imgs=[]
for key,caption in [('Inlet','The inlet looking north'),('Entry','A turn off Rain Comb'),('Fork','The paths divide'),('Forest','The high ridge'),('Shore','The lower branch'),('Water','Between the beds'),('Skyline','Upstream of the flood head'),('Crowns','The old siphon'),('Chimes','Seven ribs'),('Hollow','Looking back from the end of the walk'),('Sling','Blue inspection lights in the sling hall near Lockwater'),('Lens','The lamp above the return walkway')]:
 if key=='Sling':body+='<h2>Back at Lockwater</h2>'
 f=key+'.jpg'
 shutil.copyfile(src/'Saved'/f,dst/f)
 imgs.append(dst/f)
 body+=f'<figure><a href="{f}"><img loading="lazy" alt="{caption}" src="{f}"></a><figcaption>{caption}</figcaption></figure>'
body+='<p>Unity editor views from the saved Keelhouse scene. The route checks used a CharacterController in the editor. VRChat headset performance and the compressed world size still need testing.</p>'
(dst/'Index.html').write_text(body,encoding='utf8')
with zipfile.ZipFile(dst/'The Gills.zip','w',zipfile.ZIP_STORED)as z:
 for f in [dst/'Index.html']+imgs:z.write(f,f.name)
with zipfile.ZipFile(dst/'The Gills.zip') as z:assert len(z.namelist())==13 and z.testzip() is None
print(length('Track'),length('Fork'),sum(f.stat().st_size for f in imgs))
