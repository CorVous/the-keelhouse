from pathlib import Path
from zipfile import ZipFile,ZIP_STORED,ZIP_DEFLATED
from html import escape
from shutil import copyfile
base=Path('Tools/Drawleaf/Output')
dest=Path('Concepts/Keelhouse/Drawleaf')
dest.mkdir(exist_ok=True)
shots=[]
html="""<!doctype html><html lang=en><meta charset=utf-8><meta name=viewport content="width=device-width,initial-scale=1"><title>The night berths</title>
<style>*{box-sizing:border-box}body{background:#09272c;color:#fff4da;font:17px/1.55 system-ui;margin:5vw auto;width:min(90vw,1300px)}header{max-width:680px}main{display:grid;gap:26px;grid-template-columns:repeat(auto-fit,minmax(min(420px,100%),1fr))}img{display:block;width:100%;aspect-ratio:16/9}h1{font:normal clamp(42px,6vw,88px)/1 Georgia;margin:15px 0}b{color:#f0ac67;letter-spacing:.13em;font-size:.76em}p{color:#bbd6cd;margin-bottom:2em}a{color:inherit;text-decoration:none;display:block}a:hover{color:#f0ac67}img{margin-bottom:9px}</style>
<header><b>LOCKWATER &nbsp; / &nbsp; THE LACE</b><h1>The night berths</h1><p>When the stalls close, the merchants sleep beside their work. Each berth has the curved rails of a little boat and a pair of dry drawers beneath the mattress. Open any photograph for the full Unity view.</p></header><main>"""
for row in (base/'Saved.tsv').read_text(encoding='utf-8-sig').splitlines():
 i,title,*_=row.split('\t')
 name=i.zfill(2)+'.jpg';shots.append(name)
 copyfile(base/'Saved'/name,dest/name)
 html+=f'<a href="{name}"><img loading="lazy" src="{name}" alt="{escape(title)}"><b>{int(i)+1:02d}</b> &nbsp; {escape(title)}</a>'
assert len(shots)==18
(dest/'Index.html').write_text(html+'</main></html>',encoding='utf-8')
with ZipFile(dest/'Night berths.zip','w')as z:
 for path in ['Index.html']+shots:z.write(dest/path,path,compress_type=ZIP_STORED if path.endswith('jpg') else ZIP_DEFLATED)
with ZipFile(dest/'Night berths.zip')as z:assert z.testzip() is None and len(z.namelist())==19
