from pathlib import Path
import shutil,json,zipfile
root=Path(__file__).resolve().parent
out=root/'Output'
dest=root.parents[1]/'Concepts/Keelhouse/Bronze tide'
dest.mkdir(exist_ok=True)
score=[[int(r[0])/24000,int(r[1])]for r in [s.split()for s in (out/'Strikes.tsv').read_text().splitlines()]]
assert len(score)==42
(dest/'Index.html').write_text((root/'Guide.html').read_text(encoding='utf-8').replace('@events@',json.dumps(score)),encoding='utf-8')
files=['Index.html']
for n in ['Ring','Throat','Window','Rest','Strike']:
 name=n+'.jpg'
 shutil.copyfile(out/('Preview' if n=='Strike' else 'Saved')/name,dest/name)
 files.append(name)
name='The bronze tide.wav'
assert (out/name).read_bytes()==(root.parents[1]/'Assets/Nightjar/Keelhouse/Tide'/name).read_bytes()
shutil.copyfile(out/name,dest/name)
files.append(name)
with zipfile.ZipFile(dest/'The bronze tide.zip','w',zipfile.ZIP_DEFLATED)as z:
 for fn in files:z.write(dest/fn,fn)
with zipfile.ZipFile(dest/'The bronze tide.zip')as z:
 assert z.testzip() is None
 print(z.namelist())
